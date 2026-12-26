# نظام تحويل العملات — Currency Converter Application

المشروع النهائي لمساق **البرمجة المرئية** — قسم نظم المعلومات الإدارية — جامعة الأقصى.

تطبيق مكتبي (Windows Forms / C#) يدير أسعار صرف العملات المخزنة في ملفات JSON يومية، ويعرضها حسب التاريخ، ويحوّل المبالغ بين العملات، ويحفظ أزواج التحويل المفضلة مؤقتاً، ويحلل تغيّر الأسعار تاريخياً مقابل الدولار برسم بياني. يعمل دون اتصال بالإنترنت ودون قاعدة بيانات.

---

## 1. التشغيل

| البند | القيمة |
|---|---|
| بيئة التطوير | Visual Studio 2012 (ويفتح أيضاً على 2013 / 2015 / 2017 / 2019 / 2022) |
| اللغة / التقنية | C# — Windows Forms |
| إطار العمل | .NET Framework 4.5 — لغة C# 5 |
| مكتبات خارجية | لا يوجد (JSON عبر `DataContractJsonSerializer` المدمجة في ‎.NET Framework، والرسم البياني مرسوم يدوياً بـ GDI+) |
| بيانات الدخول | اسم المستخدم: `Admin` — كلمة المرور: `123` |

**الخطوات:** افتح `CurrencyConverter.sln` ← اضغط `F5`.
النسخة التنفيذية الجاهزة موجودة في مجلد `Release` (شغّل `CurrencyConverter.exe` مع بقاء مجلد `Data` بجانبه).
ملفات الأسعار في مجلد `CurrencyConverter/Data` تُنسخ تلقائياً بجانب البرنامج عند البناء، وتُحمّل عند بدء التشغيل.

---

## 2. هيكل المشروع

```
CurrencyConverter/
├── Properties/AssemblyInfo.cs   معلومات البرنامج (الاسم والإصدار)
├── App.config                  إعداد إطار التشغيل .NET Framework 4.5
├── Program.cs                  نقطة البداية وحلقة (دخول ← شاشة رئيسية ← خروج)
├── Models/                     أصناف البيانات
│   ├── RateFileDto.cs          شكل ملف JSON كما هو
│   ├── RateSnapshot.cs         أسعار يوم واحد بعد التحقق
│   ├── CurrencyRate.cs         صف في جدول الأسعار
│   ├── TrendPoint.cs           نقطة في الرسم البياني
│   ├── TrendSummary.cs         إحصاءات الفترة
│   └── ImportResult.cs         نتيجة تحميل/استيراد الملفات
├── Interfaces/                 الواجهات البرمجية
│   ├── IRateRepository.cs
│   ├── ICurrencyConverter.cs
│   └── IAuthenticator.cs
├── Services/                   منطق النظام (منفصل عن الواجهات)
│   ├── JsonRateRepository.cs   قراءة ملفات JSON والتحقق منها
│   ├── CurrencyService.cs      الأرشيف + التحويل + التحليل
│   ├── FavoritesService.cs     المفضلة في الذاكرة
│   ├── SessionService.cs       الدخول والجلسة
│   ├── CurrencyNames.cs        أسماء العملات بالعربية
│   └── Validation/             قواعد التحقق (صنف مجرد + أصناف وارثة)
├── Views/                      الشاشات (Forms)
│   ├── ChildFormBase.cs        الصنف الأب للصفحات الداخلية
│   ├── LoginForm / MainForm / HomeForm
│   └── RatesForm / ConverterForm / FavoritesForm / TrendForm
├── Controls/TrendChart.cs      عنصر الرسم البياني الخطي
├── UI/Theme.cs, Msg.cs         الألوان والتنسيق ورسائل عربية
└── Data/2026-12-01 … 05.json   ملفات الأسعار اليومية
```

---

## 3. شرح الأصناف (Classes)

### النماذج (Models)
| الصنف | الوصف |
|---|---|
| `RateFileDto` | يحمل الوسوم `[DataContract]` و`[DataMember]` ويطابق ملف JSON حرفياً (`date`, `base`, `rates`) ويُستخدم فقط أثناء القراءة. |
| `RateSnapshot` | أسعار يوم واحد. القاموس الداخلي `private` ويُعرض للقراءة فقط (`IReadOnlyDictionary`)، و`GetRate` يرمي استثناء إذا كانت العملة غير موجودة. |
| `CurrencyRate` | صف جدول الأسعار: `Code`, `Name`, `Rate` (خصائص للقراءة فقط). |
| `TrendPoint` | تاريخ + سعر، نقطة واحدة في الرسم. |
| `TrendSummary` | عدد الأيام، أدنى، أعلى، المتوسط — يحسبها من النقاط الموجودة فعلاً فقط. |
| `ImportResult` | عدد الملفات الجديدة والمستبدلة وقائمة الأخطاء لكل ملف. |

### الخدمات (Services)
| الصنف | الوصف |
|---|---|
| `JsonRateRepository : IRateRepository` | يقرأ الملف بـ `DataContractJsonSerializer.ReadObject` ثم يمرره على قواعد التحقق، ويُنشئ `RateSnapshot`. |
| `CurrencyService : ICurrencyConverter` | يحتفظ بالأرشيف الزمني، ويوفر: جدول يوم محدد، أحدث الأسعار، التحويل، واستخراج نقاط الفترة للتحليل. |
| `FavoritesService` | إضافة زوج مع منع التكرار، حذف، مسح. لا يحفظ في ملف. |
| `SessionService : IAuthenticator` | التحقق من `Admin/123`، وعند الخروج يمسح المفضلة. |
| `RateFileRule` (مجرد) | الأب لقواعد التحقق: `DateFormatRule`, `BaseCurrencyRule`, `PositiveRatesRule`, `UsdRateRule`. |

### الشاشات (Views)
| الشاشة | الوظيفة |
|---|---|
| `LoginForm` | حقل كلمة مرور مخفي، رسالة عند الفشل ومسح كلمة المرور، إغلاقها دون نجاح ينهي البرنامج. |
| `MainForm` | قائمة جانبية يمينية قابلة للطي + `Panel` تُعرض داخله الصفحات (`TopLevel = false`). |
| `HomeForm` | صفحة ترحيب ووصف الوظائف وملخص البيانات المحمّلة. |
| `RatesForm` | قائمة تواريخ بصيغة `yyyy-MM-dd`، جدول بثلاثة أعمدة (4 منازل عشرية، للقراءة فقط)، استيراد عدة ملفات JSON. |
| `ConverterForm` | تحويل بأحدث الأسعار، تبديل العملتين، تحديث تلقائي عند تغيير المدخلات، إضافة للمفضلة. |
| `FavoritesForm` | جدول بعمودين، استخدام الزوج بالزر أو بالنقر المزدوج (مع تجاهل رؤوس الأعمدة)، حذف المحدد. |
| `TrendForm` | من تاريخ / إلى تاريخ / العملة (بدون USD)، رسم خطي وإحصاءات. |
| `TrendChart` | عنصر تحكم مخصص يرث `Control` ويرسم المحاور والشبكة والخط والنقاط في `OnPaint`. |

---

## 4. مبادئ البرمجة الكائنية (OOP) — أين طُبّقت؟

| المبدأ | الموضع في المشروع |
|---|---|
| **التغليف Encapsulation** | الحقول `private readonly` في كل الخدمات؛ `RateSnapshot` و`FavoritesService` تعرض البيانات للقراءة فقط (`IReadOnlyDictionary`, `IReadOnlyList`)؛ بيانات الدخول ثوابت خاصة داخل `SessionService`. |
| **التجريد Abstraction** | الصنف المجرد `RateFileRule` (لا يمكن إنشاء كائن منه)، والواجهات التي تخفي التفاصيل عن الشاشات. |
| **الوراثة Inheritance** | أربع قواعد تحقق ترث `RateFileRule`؛ كل الصفحات الداخلية ترث `ChildFormBase` (التي ترث `Form`)؛ `TrendChart` يرث `Control`. |
| **تعدد الأشكال Polymorphism** | `JsonRateRepository` يمر على `List<RateFileRule>` ويستدعي `Check` فتنفذ كل قاعدة نسختها (`override`)؛ `MainForm.ShowPage(ChildFormBase page)` يستقبل أي صفحة ويقرأ `PageTitle` المعاد تعريفها في كل صفحة. |
| **الواجهات Interfaces** | `IRateRepository` (يمكن استبدال مصدر JSON بآخر دون تعديل `CurrencyService`)، `ICurrencyConverter` (شاشة التحويل تستدعي الحساب عبرها)، `IAuthenticator` (شاشة الدخول لا تعرف كيف يتم التحقق). |
| **فصل المنطق عن الأحداث** | معادلة التحويل في `CurrencyService.Convert` فقط؛ أحداث الأزرار تقرأ المدخلات وتعرض الناتج. |

---

## 5. تراكيب البيانات (Data Structures)

| التركيب | الاستخدام | سبب الاختيار |
|---|---|---|
| `Dictionary<string, decimal>` | أسعار اليوم الواحد (رمز ← سعر) | بحث سريع عن سعر أي عملة بالرمز. |
| `SortedList<DateTime, RateSnapshot>` | الأرشيف الزمني | يبقى مرتباً تلقائياً حسب التاريخ؛ أحدث يوم هو آخر عنصر، ونقاط الرسم تخرج مرتبة. |
| `List<Tuple<string, string>>` | المفضلة (`Item1` = من، `Item2` = إلى) | قائمة مرتبة بترتيب الإضافة، وتُربط مباشرة بأعمدة الجدول. |
| `List<CurrencyRate>` | بيانات جدول الأسعار | مصدر بيانات `DataGridView`. |
| `List<TrendPoint>` | نقاط الرسم البياني | تمرر للرسم وللإحصاءات. |
| `List<RateFileRule>` | قواعد التحقق | تطبيق تعدد الأشكال. |
| `HashSet<string>` | جمع العملات دون تكرار للتحليل التاريخي | منع التكرار بسرعة. |

جميع المبالغ والأسعار من النوع `decimal` لتجنب أخطاء التقريب في `double`.

**قاعدة الحساب:** `الناتج = المبلغ × (سعر العملة الهدف ÷ سعر العملة المصدر)`

---

## 6. التحقق ومعالجة الأخطاء

- **ملفات JSON:** التاريخ بصيغة `yyyy-MM-dd` صحيحة، العملة المرجعية `USD`، كل الأسعار موجبة، وجود `USD` بسعر `1`. الملف المرفوض يُذكر باسمه وسبب رفضه ولا يوقف تحميل بقية الملفات. JSON التالف أو الملف الفارغ أو غير القابل للقراءة له رسالة واضحة. استيراد يوم موجود يستبدله.
- **المبلغ:** غير فارغ، رقمي، غير سالب (يقبل الأرقام العربية ٠-٩)، ويُمنع إدخال الحروف من لوحة المفاتيح.
- **الفترة الزمنية:** تاريخ البداية ≤ تاريخ النهاية، ورسالة عند عدم وجود بيانات دون اختلاق قيم للأيام الناقصة.
- **الأرقام والتواريخ** تُنسّق بثقافة ثابتة (`InvariantCulture`) فلا تتغير الفاصلة العشرية أو التقويم حسب لغة Windows.

---

## 7. حالات الاختبار (Test Cases)

| # | الشاشة | الخطوات | النتيجة المتوقعة | الحالة |
|---|---|---|---|---|
| 1 | الدخول | `Admin` / `123` | فتح الشاشة الرئيسية | ✔ |
| 2 | الدخول | `Admin` / `1234` | رسالة خطأ، مسح كلمة المرور، عدم فتح النظام | ✔ |
| 3 | الدخول | حقول فارغة | رسالة "يرجى إدخال اسم المستخدم وكلمة المرور" | ✔ |
| 4 | الدخول | إغلاق النافذة دون دخول | انتهاء البرنامج | ✔ |
| 5 | الأسعار | اختيار 2026-12-01 ثم 2026-12-05 | سعر ILS يتغير من 3.2482 إلى 3.2839 | ✔ |
| 6 | الأسعار | أي تاريخ | 11 عملة، 3 أعمدة، 4 منازل عشرية | ✔ |
| 7 | الأسعار | استيراد ملف تاريخه `2026-13-01` | رفض مع سبب واضح | ✔ |
| 8 | الأسعار | استيراد ملف بسعر سالب / بدون USD / USD ≠ 1 / base ≠ USD | رفض كل منها برسالته | ✔ |
| 9 | الأسعار | استيراد ملف صحيح بتاريخ جديد | يظهر التاريخ الجديد في القائمة | ✔ |
| 10 | التحويل | 100 USD ← ILS (أحدث ملف 12-05) | `328.3900 ILS` و `1 USD = 3.283900 ILS` | ✔ |
| 11 | التحويل | أمثلة الوثيقة بأسعار 12-01 | 324.82 ILS / 30.79 USD / 218.27 JOD | ✔ |
| 12 | التحويل | زر تبديل العملات | تبادل العملتين وإعادة الحساب | ✔ |
| 13 | التحويل | مبلغ `abc` أو فارغ | رسالة خطأ وعدم عرض ناتج | ✔ |
| 14 | المفضلة | إضافة USD ← ILS مرتين | صف واحد فقط | ✔ |
| 15 | المفضلة | نقر مزدوج على الصف | فتح شاشة التحويل بالزوج الصحيح | ✔ |
| 16 | المفضلة | نقر مزدوج على رأس العمود | لا يحدث شيء | ✔ |
| 17 | المفضلة | حذف المحدد | إزالة الزوج وتحديث الجدول | ✔ |
| 18 | المفضلة | تسجيل الخروج ثم الدخول | المفضلة فارغة | ✔ |
| 19 | التحليل | ILS من 2026-12-01 إلى 2026-12-05 | 5 نقاط، أدنى 3.2482، أعلى 3.2904، متوسط 3.2693 | ✔ |
| 20 | التحليل | تاريخ البداية بعد النهاية | رسالة تنبيه | ✔ |
| 21 | التحليل | فترة لا توجد فيها ملفات | رسالة "لا توجد بيانات" دون رسم | ✔ |
| 22 | الرئيسية | زر القائمة ☰ | طي القائمة إلى الرموز فقط ثم توسيعها | ✔ |

---

## 8. المصادر والمراجع

- Microsoft Learn — Windows Forms documentation: https://learn.microsoft.com/dotnet/desktop/winforms/
- Microsoft Learn — `DataContractJsonSerializer` Class: https://learn.microsoft.com/dotnet/api/system.runtime.serialization.json.datacontractjsonserializer
- Microsoft Learn — `ListControl.Format` event (تنسيق عناصر ComboBox): https://learn.microsoft.com/dotnet/api/system.windows.forms.listcontrol.format
- Microsoft Learn — `DataGridView.CellDoubleClick` event: https://learn.microsoft.com/dotnet/api/system.windows.forms.datagridview.celldoubleclick
- Microsoft Learn — `Form.TopLevel` property (عرض Form داخل Panel): https://learn.microsoft.com/dotnet/api/system.windows.forms.form.toplevel
- Microsoft Learn — Graphics and Drawing in Windows Forms (GDI+): https://learn.microsoft.com/dotnet/desktop/winforms/advanced/graphics-and-drawing-in-windows-forms
- Microsoft Learn — `SortedList<TKey,TValue>` و `Dictionary<TKey,TValue>`: https://learn.microsoft.com/dotnet/api/system.collections.generic
- Microsoft Learn — Object-oriented programming (C#): https://learn.microsoft.com/dotnet/csharp/fundamentals/tutorials/oop
- وثيقة المشروع النهائي لمساق البرمجة المرئية — أ. أسامة إنشاصي (2026-12-06).
