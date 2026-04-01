namespace InventaPro.Forms
{
    partial class LicenseForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelBody = new System.Windows.Forms.Panel();
            this.lblMachineIdLabel = new System.Windows.Forms.Label();
            this.txtMachineId = new System.Windows.Forms.TextBox();
            this.btnCopy = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
            this.lblSeparator1 = new System.Windows.Forms.Label();
            this.lblLicenseLabel = new System.Windows.Forms.Label();
            this.txtLicense = new System.Windows.Forms.TextBox();
            this.lblSeparator2 = new System.Windows.Forms.Label();
            this.panelContact = new System.Windows.Forms.Panel();
            this.lblContactTitle = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.btnStartTrial = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnActivate = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            this.panelBody.SuspendLayout();
            this.panelContact.SuspendLayout();
            this.panelFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.panelHeader.Controls.Add(this.lblSubtitle);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(504, 80);
            this.panelHeader.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(195)))), ((int)(((byte)(199)))));
            this.lblSubtitle.Location = new System.Drawing.Point(0, 46);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(500, 22);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "أرسل Machine ID للمطوّر للحصول على كود التفعيل";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(500, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "🔐  تفعيل InventaPro";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelBody
            // 
            this.panelBody.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.panelBody.Controls.Add(this.lblMachineIdLabel);
            this.panelBody.Controls.Add(this.txtMachineId);
            this.panelBody.Controls.Add(this.btnCopy);
            this.panelBody.Controls.Add(this.lblHint);
            this.panelBody.Controls.Add(this.lblSeparator1);
            this.panelBody.Controls.Add(this.lblLicenseLabel);
            this.panelBody.Controls.Add(this.txtLicense);
            this.panelBody.Controls.Add(this.lblSeparator2);
            this.panelBody.Controls.Add(this.panelContact);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 80);
            this.panelBody.Name = "panelBody";
            this.panelBody.Size = new System.Drawing.Size(504, 223);
            this.panelBody.TabIndex = 1;
            this.panelBody.Paint += new System.Windows.Forms.PaintEventHandler(this.panelBody_Paint);
            // 
            // lblMachineIdLabel
            // 
            this.lblMachineIdLabel.AutoSize = true;
            this.lblMachineIdLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMachineIdLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblMachineIdLabel.Location = new System.Drawing.Point(278, 3);
            this.lblMachineIdLabel.Name = "lblMachineIdLabel";
            this.lblMachineIdLabel.Size = new System.Drawing.Size(196, 19);
            this.lblMachineIdLabel.TabIndex = 0;
            this.lblMachineIdLabel.Text = "Machine ID الخاص بهذا الجهاز:";
            // 
            // txtMachineId
            // 
            this.txtMachineId.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.txtMachineId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMachineId.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Bold);
            this.txtMachineId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.txtMachineId.Location = new System.Drawing.Point(150, 25);
            this.txtMachineId.Name = "txtMachineId";
            this.txtMachineId.ReadOnly = true;
            this.txtMachineId.Size = new System.Drawing.Size(320, 26);
            this.txtMachineId.TabIndex = 1;
            this.txtMachineId.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnCopy
            // 
            this.btnCopy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnCopy.FlatAppearance.BorderSize = 0;
            this.btnCopy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCopy.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCopy.ForeColor = System.Drawing.Color.White;
            this.btnCopy.Location = new System.Drawing.Point(30, 23);
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Size = new System.Drawing.Size(110, 28);
            this.btnCopy.TabIndex = 2;
            this.btnCopy.Text = "📋 نسخ";
            this.btnCopy.UseVisualStyleBackColor = false;
            this.btnCopy.Click += new System.EventHandler(this.btnCopy_Click);
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.lblHint.Location = new System.Drawing.Point(189, 54);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(281, 15);
            this.lblHint.TabIndex = 3;
            this.lblHint.Text = "انسخ هذا الرقم وأرسله للمطوّر للحصول على كود التفعيل";
            // 
            // lblSeparator1
            // 
            this.lblSeparator1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(195)))), ((int)(((byte)(199)))));
            this.lblSeparator1.Location = new System.Drawing.Point(30, 73);
            this.lblSeparator1.Name = "lblSeparator1";
            this.lblSeparator1.Size = new System.Drawing.Size(440, 1);
            this.lblSeparator1.TabIndex = 4;
            // 
            // lblLicenseLabel
            // 
            this.lblLicenseLabel.AutoSize = true;
            this.lblLicenseLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblLicenseLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblLicenseLabel.Location = new System.Drawing.Point(393, 74);
            this.lblLicenseLabel.Name = "lblLicenseLabel";
            this.lblLicenseLabel.Size = new System.Drawing.Size(81, 19);
            this.lblLicenseLabel.TabIndex = 5;
            this.lblLicenseLabel.Text = "كود التفعيل:";
            this.lblLicenseLabel.Click += new System.EventHandler(this.lblLicenseLabel_Click);
            // 
            // txtLicense
            // 
            this.txtLicense.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLicense.Font = new System.Drawing.Font("Courier New", 12F);
            this.txtLicense.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.txtLicense.Location = new System.Drawing.Point(27, 96);
            this.txtLicense.Name = "txtLicense";
            this.txtLicense.Size = new System.Drawing.Size(440, 26);
            this.txtLicense.TabIndex = 6;
            this.txtLicense.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblSeparator2
            // 
            this.lblSeparator2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(195)))), ((int)(((byte)(199)))));
            this.lblSeparator2.Location = new System.Drawing.Point(30, 127);
            this.lblSeparator2.Name = "lblSeparator2";
            this.lblSeparator2.Size = new System.Drawing.Size(440, 1);
            this.lblSeparator2.TabIndex = 7;
            // 
            // panelContact
            // 
            this.panelContact.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.panelContact.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelContact.Controls.Add(this.lblContactTitle);
            this.panelContact.Controls.Add(this.lblEmail);
            this.panelContact.Controls.Add(this.lblPhone);
            this.panelContact.Location = new System.Drawing.Point(30, 137);
            this.panelContact.Name = "panelContact";
            this.panelContact.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.panelContact.Size = new System.Drawing.Size(440, 71);
            this.panelContact.TabIndex = 8;
            // 
            // lblContactTitle
            // 
            this.lblContactTitle.AutoSize = true;
            this.lblContactTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblContactTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.lblContactTitle.Location = new System.Drawing.Point(310, 4);
            this.lblContactTitle.Name = "lblContactTitle";
            this.lblContactTitle.Size = new System.Drawing.Size(122, 15);
            this.lblContactTitle.TabIndex = 0;
            this.lblContactTitle.Text = "📞 للتواصل مع المطوّر:";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblEmail.Location = new System.Drawing.Point(156, 24);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(276, 17);
            this.lblEmail.TabIndex = 1;
            this.lblEmail.Text = "✉️  البريد الإلكتروني:  es.sharif1996@gmail.com";
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblPhone.Location = new System.Drawing.Point(249, 41);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(183, 17);
            this.lblPhone.TabIndex = 2;
            this.lblPhone.Text = "📱  واتساب / جوال:  780036970";
            // 
            // panelFooter
            // 
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.panelFooter.Controls.Add(this.btnStartTrial);
            this.panelFooter.Controls.Add(this.btnClose);
            this.panelFooter.Controls.Add(this.btnActivate);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 303);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(504, 100);
            this.panelFooter.TabIndex = 2;
            // 
            // btnStartTrial
            // 
            this.btnStartTrial.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(196)))), ((int)(((byte)(15)))));
            this.btnStartTrial.FlatAppearance.BorderSize = 0;
            this.btnStartTrial.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStartTrial.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnStartTrial.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnStartTrial.Location = new System.Drawing.Point(30, 54);
            this.btnStartTrial.Name = "btnStartTrial";
            this.btnStartTrial.Size = new System.Drawing.Size(440, 36);
            this.btnStartTrial.TabIndex = 2;
            this.btnStartTrial.Text = "🎁  بدء الفترة التجريبية (10 أيام مجاناً)";
            this.btnStartTrial.UseVisualStyleBackColor = false;
            this.btnStartTrial.Click += new System.EventHandler(this.btnStartTrial_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(30, 12);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(215, 36);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "إغلاق";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnActivate
            // 
            this.btnActivate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnActivate.FlatAppearance.BorderSize = 0;
            this.btnActivate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActivate.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnActivate.ForeColor = System.Drawing.Color.White;
            this.btnActivate.Location = new System.Drawing.Point(255, 12);
            this.btnActivate.Name = "btnActivate";
            this.btnActivate.Size = new System.Drawing.Size(215, 36);
            this.btnActivate.TabIndex = 0;
            this.btnActivate.Text = "✅  تفعيل البرنامج";
            this.btnActivate.UseVisualStyleBackColor = false;
            this.btnActivate.Click += new System.EventHandler(this.btnActivate_Click);
            // 
            // LicenseForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(504, 403);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LicenseForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "تفعيل البرنامج";
            this.panelHeader.ResumeLayout(false);
            this.panelBody.ResumeLayout(false);
            this.panelBody.PerformLayout();
            this.panelContact.ResumeLayout(false);
            this.panelContact.PerformLayout();
            this.panelFooter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel     panelHeader;
        private System.Windows.Forms.Label     lblTitle;
        private System.Windows.Forms.Label     lblSubtitle;
        private System.Windows.Forms.Panel     panelBody;
        private System.Windows.Forms.Label     lblMachineIdLabel;
        private System.Windows.Forms.TextBox   txtMachineId;
        private System.Windows.Forms.Button    btnCopy;
        private System.Windows.Forms.Label     lblHint;
        private System.Windows.Forms.Label     lblSeparator1;
        private System.Windows.Forms.Label     lblLicenseLabel;
        private System.Windows.Forms.TextBox   txtLicense;
        private System.Windows.Forms.Label     lblSeparator2;
        private System.Windows.Forms.Panel     panelContact;
        private System.Windows.Forms.Label     lblContactTitle;
        private System.Windows.Forms.Label     lblEmail;
        private System.Windows.Forms.Label     lblPhone;
        private System.Windows.Forms.Panel     panelFooter;
        private System.Windows.Forms.Button    btnActivate;
        private System.Windows.Forms.Button    btnStartTrial;
        private System.Windows.Forms.Button    btnClose;
    }
}
