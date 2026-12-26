using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using CurrencyConverter.Interfaces;
using CurrencyConverter.Models;
using CurrencyConverter.Services.Validation;

namespace CurrencyConverter.Services
{
    /// <summary>
    /// يطبق الواجهة IRateRepository: يقرأ ملفات JSON ويحولها إلى RateSnapshot.
    /// يستخدم DataContractJsonSerializer المدمج في .NET Framework 4.5.
    /// </summary>
    public class JsonRateRepository : IRateRepository
    {
        private readonly DataContractJsonSerializer _serializer;

        // قائمة القواعد من النوع الأب المجرد؛ كل عنصر ينفذ Check بطريقته
        private readonly List<RateFileRule> _rules = new List<RateFileRule>
        {
            new DateFormatRule(),
            new BaseCurrencyRule(),
            new PositiveRatesRule(),
            new UsdRateRule()
        };

        public JsonRateRepository()
        {
            DataContractJsonSerializerSettings settings = new DataContractJsonSerializerSettings();
            settings.UseSimpleDictionaryFormat = true; // قراءة "rates": { "USD": 1.0 } كقاموس
            _serializer = new DataContractJsonSerializer(typeof(RateFileDto), settings);
        }

        public IReadOnlyList<RateFileRule> Rules { get { return _rules; } }

        public string[] GetDataFiles(string folderPath)
        {
            if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath))
                return new string[0];

            string[] files = Directory.GetFiles(folderPath, "*.json");
            Array.Sort(files, StringComparer.OrdinalIgnoreCase);
            return files;
        }

        public RateSnapshot LoadFile(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("الملف غير موجود.", filePath);

            string json = File.ReadAllText(filePath, Encoding.UTF8);
            if (string.IsNullOrWhiteSpace(json))
                throw new InvalidDataException("الملف فارغ.");

            RateFileDto dto;
            try
            {
                using (MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(json)))
                {
                    dto = (RateFileDto)_serializer.ReadObject(stream);
                }
            }
            catch (SerializationException ex)
            {
                throw new InvalidDataException("صيغة JSON غير صحيحة: " + ex.Message, ex);
            }

            if (dto == null)
                throw new InvalidDataException("تعذر قراءة محتوى الملف.");

            foreach (RateFileRule rule in _rules)
                rule.Check(dto);

            DateTime date = DateTime.ParseExact(dto.Date.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture);
            return new RateSnapshot(date, dto.Base.Trim().ToUpperInvariant(), dto.Rates, filePath);
        }
    }
}
