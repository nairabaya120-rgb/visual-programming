namespace CurrencyConverter.Views
{
    partial class HomeForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblIntro = new System.Windows.Forms.Label();
            this.lblFeatures = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.lblDataInfo = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(66)))));
            this.lblTitle.Location = new System.Drawing.Point(30, 25);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(730, 45);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "نظام تحويل العملات";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblWelcome
            //
            this.lblWelcome.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(66)))));
            this.lblWelcome.Location = new System.Drawing.Point(30, 80);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(730, 36);
            this.lblWelcome.TabIndex = 1;
            this.lblWelcome.Text = "مرحباً بك في نظام تحويل العملات";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblIntro
            //
            this.lblIntro.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblIntro.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(135)))));
            this.lblIntro.Location = new System.Drawing.Point(30, 120);
            this.lblIntro.Name = "lblIntro";
            this.lblIntro.Size = new System.Drawing.Size(730, 28);
            this.lblIntro.TabIndex = 2;
            this.lblIntro.Text = "إدارة أسعار الصرف وتحويل العملات وتحليلها تاريخياً";
            this.lblIntro.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblFeatures
            //
            this.lblFeatures.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFeatures.BackColor = System.Drawing.Color.White;
            this.lblFeatures.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblFeatures.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(66)))));
            this.lblFeatures.Location = new System.Drawing.Point(30, 165);
            this.lblFeatures.Name = "lblFeatures";
            this.lblFeatures.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
            this.lblFeatures.Size = new System.Drawing.Size(730, 200);
            this.lblFeatures.TabIndex = 3;
            this.lblFeatures.Text = "≡  أسعار العملات: استعراض أسعار أي يوم متاح واستيراد ملفات JSON إضافية.\r\n\r\n⇄  تحويل العملات: تحويل أي مبلغ بين عملتين بأحدث الأسعار.\r\n\r\n★  المفضلة: حفظ أزواج التحويل المتكررة مؤقتاً لإعادة استخدامها.\r\n\r\n↗  التحليل التاريخي: رسم تغير سعر عملة مقابل الدولار خلال فترة مع الإحصاءات.";
            //
            // lblHint
            //
            this.lblHint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(155)))));
            this.lblHint.Location = new System.Drawing.Point(30, 380);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(730, 30);
            this.lblHint.TabIndex = 4;
            this.lblHint.Text = "اختر إحدى الوظائف من القائمة الجانبية";
            this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblDataInfo
            //
            this.lblDataInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDataInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(135)))));
            this.lblDataInfo.Location = new System.Drawing.Point(30, 545);
            this.lblDataInfo.Name = "lblDataInfo";
            this.lblDataInfo.Size = new System.Drawing.Size(730, 28);
            this.lblDataInfo.TabIndex = 5;
            this.lblDataInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // HomeForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(790, 600);
            this.Controls.Add(this.lblDataInfo);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.lblFeatures);
            this.Controls.Add(this.lblIntro);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblTitle);
            this.Name = "HomeForm";
            this.Text = "الرئيسية";
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblIntro;
        private System.Windows.Forms.Label lblFeatures;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Label lblDataInfo;
    }
}
