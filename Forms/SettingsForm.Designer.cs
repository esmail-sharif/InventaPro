namespace InventaPro.Forms
{
    partial class SettingsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabCompany;
        private System.Windows.Forms.TabPage tabSystem;
        private System.Windows.Forms.TabPage tabAppearance;
        private System.Windows.Forms.TabPage tabLicense;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtCompanyName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtCompanyAddress;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtCompanyPhone;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtCompanyEmail;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nudLowStockAlert;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown nudExpiryAlertDays;
        private System.Windows.Forms.CheckBox chkDarkMode;
        private System.Windows.Forms.Label labelDarkMode;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabCompany = new System.Windows.Forms.TabPage();
            this.label1 = new System.Windows.Forms.Label();
            this.txtCompanyName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtCompanyAddress = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtCompanyPhone = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtCompanyEmail = new System.Windows.Forms.TextBox();
            this.tabSystem = new System.Windows.Forms.TabPage();
            this.label5 = new System.Windows.Forms.Label();
            this.nudLowStockAlert = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.nudExpiryAlertDays = new System.Windows.Forms.NumericUpDown();
            this.tabAppearance = new System.Windows.Forms.TabPage();
            this.labelDarkMode = new System.Windows.Forms.Label();
            this.chkDarkMode = new System.Windows.Forms.CheckBox();
            this.tabLicense = new System.Windows.Forms.TabPage();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabCompany.SuspendLayout();
            this.tabSystem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudLowStockAlert)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudExpiryAlertDays)).BeginInit();
            this.tabAppearance.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabCompany);
            this.tabControl1.Controls.Add(this.tabSystem);
            this.tabControl1.Controls.Add(this.tabAppearance);
            this.tabControl1.Controls.Add(this.tabLicense);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.tabControl1.RightToLeftLayout = true;
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(576, 430);
            this.tabControl1.TabIndex = 0;
            // 
            // tabCompany
            // 
            this.tabCompany.Controls.Add(this.label1);
            this.tabCompany.Controls.Add(this.txtCompanyName);
            this.tabCompany.Controls.Add(this.label2);
            this.tabCompany.Controls.Add(this.txtCompanyAddress);
            this.tabCompany.Controls.Add(this.label3);
            this.tabCompany.Controls.Add(this.txtCompanyPhone);
            this.tabCompany.Controls.Add(this.label4);
            this.tabCompany.Controls.Add(this.txtCompanyEmail);
            this.tabCompany.Location = new System.Drawing.Point(4, 23);
            this.tabCompany.Name = "tabCompany";
            this.tabCompany.Size = new System.Drawing.Size(568, 403);
            this.tabCompany.TabIndex = 0;
            this.tabCompany.Text = "معلومات الشركة";
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(420, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(120, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "اسم الشركة:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtCompanyName
            // 
            this.txtCompanyName.Location = new System.Drawing.Point(50, 30);
            this.txtCompanyName.Name = "txtCompanyName";
            this.txtCompanyName.Size = new System.Drawing.Size(360, 22);
            this.txtCompanyName.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(420, 70);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(120, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "العنوان:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtCompanyAddress
            // 
            this.txtCompanyAddress.Location = new System.Drawing.Point(50, 70);
            this.txtCompanyAddress.Multiline = true;
            this.txtCompanyAddress.Name = "txtCompanyAddress";
            this.txtCompanyAddress.Size = new System.Drawing.Size(360, 60);
            this.txtCompanyAddress.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(420, 150);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(120, 20);
            this.label3.TabIndex = 4;
            this.label3.Text = "الهاتف:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtCompanyPhone
            // 
            this.txtCompanyPhone.Location = new System.Drawing.Point(50, 150);
            this.txtCompanyPhone.Name = "txtCompanyPhone";
            this.txtCompanyPhone.Size = new System.Drawing.Size(360, 22);
            this.txtCompanyPhone.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(420, 190);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(120, 20);
            this.label4.TabIndex = 6;
            this.label4.Text = "البريد الإلكتروني:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtCompanyEmail
            // 
            this.txtCompanyEmail.Location = new System.Drawing.Point(50, 190);
            this.txtCompanyEmail.Name = "txtCompanyEmail";
            this.txtCompanyEmail.Size = new System.Drawing.Size(360, 22);
            this.txtCompanyEmail.TabIndex = 7;
            // 
            // tabSystem
            // 
            this.tabSystem.Controls.Add(this.label5);
            this.tabSystem.Controls.Add(this.nudLowStockAlert);
            this.tabSystem.Controls.Add(this.label6);
            this.tabSystem.Controls.Add(this.nudExpiryAlertDays);
            this.tabSystem.Location = new System.Drawing.Point(4, 23);
            this.tabSystem.Name = "tabSystem";
            this.tabSystem.Size = new System.Drawing.Size(568, 403);
            this.tabSystem.TabIndex = 1;
            this.tabSystem.Text = "إعدادات النظام";
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(300, 30);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(240, 20);
            this.label5.TabIndex = 0;
            this.label5.Text = "تنبيه عند انخفاض المخزون إلى:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // nudLowStockAlert
            // 
            this.nudLowStockAlert.Location = new System.Drawing.Point(200, 30);
            this.nudLowStockAlert.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudLowStockAlert.Name = "nudLowStockAlert";
            this.nudLowStockAlert.Size = new System.Drawing.Size(90, 22);
            this.nudLowStockAlert.TabIndex = 1;
            this.nudLowStockAlert.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // label6
            // 
            this.label6.Location = new System.Drawing.Point(300, 70);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(240, 20);
            this.label6.TabIndex = 2;
            this.label6.Text = "تنبيه قبل انتهاء الصلاحية بـ (يوم):";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // nudExpiryAlertDays
            // 
            this.nudExpiryAlertDays.Location = new System.Drawing.Point(200, 70);
            this.nudExpiryAlertDays.Maximum = new decimal(new int[] {
            365,
            0,
            0,
            0});
            this.nudExpiryAlertDays.Name = "nudExpiryAlertDays";
            this.nudExpiryAlertDays.Size = new System.Drawing.Size(90, 22);
            this.nudExpiryAlertDays.TabIndex = 3;
            this.nudExpiryAlertDays.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            // 
            // tabAppearance
            // 
            this.tabAppearance.Controls.Add(this.labelDarkMode);
            this.tabAppearance.Controls.Add(this.chkDarkMode);
            this.tabAppearance.Location = new System.Drawing.Point(4, 23);
            this.tabAppearance.Name = "tabAppearance";
            this.tabAppearance.Size = new System.Drawing.Size(568, 403);
            this.tabAppearance.TabIndex = 2;
            this.tabAppearance.Text = "المظهر";
            // 
            // labelDarkMode
            // 
            this.labelDarkMode.Location = new System.Drawing.Point(300, 30);
            this.labelDarkMode.Name = "labelDarkMode";
            this.labelDarkMode.Size = new System.Drawing.Size(240, 20);
            this.labelDarkMode.TabIndex = 0;
            this.labelDarkMode.Text = "الوضع المظلم (Dark Mode):";
            this.labelDarkMode.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // chkDarkMode
            // 
            this.chkDarkMode.Location = new System.Drawing.Point(200, 30);
            this.chkDarkMode.Name = "chkDarkMode";
            this.chkDarkMode.Size = new System.Drawing.Size(90, 20);
            this.chkDarkMode.TabIndex = 1;
            this.chkDarkMode.Text = "تفعيل";
            this.chkDarkMode.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkDarkMode.CheckedChanged += new System.EventHandler(this.chkDarkMode_CheckedChanged);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(508, 450);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(80, 35);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "حفظ";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Gray;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(12, 448);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(80, 35);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "إلغاء";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // tabLicense
            this.tabLicense.Location = new System.Drawing.Point(4, 25);
            this.tabLicense.Name = "tabLicense";
            this.tabLicense.Padding = new System.Windows.Forms.Padding(3);
            this.tabLicense.Size = new System.Drawing.Size(568, 401);
            this.tabLicense.TabIndex = 3;
            this.tabLicense.Text = "🔑 الترخيص والمطور";
            this.tabLicense.UseVisualStyleBackColor = true;
            // 
            // SettingsForm
            // 
            this.ClientSize = new System.Drawing.Size(600, 500);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Font = new System.Drawing.Font("Tahoma", 9F);
            this.Name = "SettingsForm";
            this.Text = "الإعدادات";
            this.Load += new System.EventHandler(this.SettingsForm_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabCompany.ResumeLayout(false);
            this.tabCompany.PerformLayout();
            this.tabSystem.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudLowStockAlert)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudExpiryAlertDays)).EndInit();
            this.tabAppearance.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}
