namespace InventaPro.Forms
{
    partial class BackupForm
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
            this.grpInfo = new System.Windows.Forms.GroupBox();
            this.lblBackupReminder = new System.Windows.Forms.Label();
            this.lblLastBackup = new System.Windows.Forms.Label();
            this.lblBackupFolder = new System.Windows.Forms.Label();
            this.lblDatabaseSize = new System.Windows.Forms.Label();
            this.grpBackups = new System.Windows.Forms.GroupBox();
            this.lstBackups = new System.Windows.Forms.ListBox();
            this.lblBackupCount = new System.Windows.Forms.Label();
            this.grpActions = new System.Windows.Forms.GroupBox();
            this.btnCreateBackup = new System.Windows.Forms.Button();
            this.btnRestore = new System.Windows.Forms.Button();
            this.btnOpenFolder = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpInfo.SuspendLayout();
            this.grpBackups.SuspendLayout();
            this.grpActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpInfo
            // 
            this.grpInfo.Controls.Add(this.lblBackupReminder);
            this.grpInfo.Controls.Add(this.lblLastBackup);
            this.grpInfo.Controls.Add(this.lblBackupFolder);
            this.grpInfo.Controls.Add(this.lblDatabaseSize);
            this.grpInfo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpInfo.Location = new System.Drawing.Point(12, 60);
            this.grpInfo.Name = "grpInfo";
            this.grpInfo.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpInfo.Size = new System.Drawing.Size(760, 130);
            this.grpInfo.TabIndex = 0;
            this.grpInfo.TabStop = false;
            this.grpInfo.Text = "معلومات النظام";
            // 
            // lblBackupReminder
            // 
            this.lblBackupReminder.AutoSize = true;
            this.lblBackupReminder.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblBackupReminder.Location = new System.Drawing.Point(372, 95);
            this.lblBackupReminder.Name = "lblBackupReminder";
            this.lblBackupReminder.Size = new System.Drawing.Size(372, 19);
            this.lblBackupReminder.TabIndex = 3;
            this.lblBackupReminder.Text = "⚠ يُنصح بعمل نسخة احتياطية (لا توجد نسخ أو أقدم من 7 أيام)";
            this.lblBackupReminder.Visible = false;
            // 
            // lblLastBackup
            // 
            this.lblLastBackup.Location = new System.Drawing.Point(564, 76);
            this.lblLastBackup.Name = "lblLastBackup";
            this.lblLastBackup.Size = new System.Drawing.Size(180, 19);
            this.lblLastBackup.TabIndex = 2;
            this.lblLastBackup.Text = "آخر نسخة احتياطية: غير متوفر";
            // 
            // lblBackupFolder
            // 
            this.lblBackupFolder.Location = new System.Drawing.Point(20, 30);
            this.lblBackupFolder.Name = "lblBackupFolder";
            this.lblBackupFolder.Size = new System.Drawing.Size(724, 46);
            this.lblBackupFolder.TabIndex = 1;
            this.lblBackupFolder.Text = "مجلد النسخ الاحتياطي: ...";
            // 
            // lblDatabaseSize
            // 
            this.lblDatabaseSize.AutoSize = true;
            this.lblDatabaseSize.Location = new System.Drawing.Point(20, 0);
            this.lblDatabaseSize.Name = "lblDatabaseSize";
            this.lblDatabaseSize.Size = new System.Drawing.Size(135, 19);
            this.lblDatabaseSize.TabIndex = 0;
            this.lblDatabaseSize.Text = "حجم قاعدة البيانات: ...";
            // 
            // grpBackups
            // 
            this.grpBackups.Controls.Add(this.lstBackups);
            this.grpBackups.Controls.Add(this.lblBackupCount);
            this.grpBackups.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpBackups.Location = new System.Drawing.Point(12, 200);
            this.grpBackups.Name = "grpBackups";
            this.grpBackups.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpBackups.Size = new System.Drawing.Size(760, 235);
            this.grpBackups.TabIndex = 1;
            this.grpBackups.TabStop = false;
            this.grpBackups.Text = "النسخ الاحتياطية المتاحة";
            // 
            // lstBackups
            // 
            this.lstBackups.Font = new System.Drawing.Font("Consolas", 9F);
            this.lstBackups.FormattingEnabled = true;
            this.lstBackups.ItemHeight = 14;
            this.lstBackups.Location = new System.Drawing.Point(20, 60);
            this.lstBackups.Name = "lstBackups";
            this.lstBackups.Size = new System.Drawing.Size(720, 158);
            this.lstBackups.TabIndex = 1;
            // 
            // lblBackupCount
            // 
            this.lblBackupCount.AutoSize = true;
            this.lblBackupCount.Location = new System.Drawing.Point(599, 27);
            this.lblBackupCount.Name = "lblBackupCount";
            this.lblBackupCount.Size = new System.Drawing.Size(145, 19);
            this.lblBackupCount.TabIndex = 0;
            this.lblBackupCount.Text = "عدد النسخ الاحتياطية: 0";
            this.lblBackupCount.Click += new System.EventHandler(this.lblBackupCount_Click);
            // 
            // grpActions
            // 
            this.grpActions.Controls.Add(this.btnCreateBackup);
            this.grpActions.Controls.Add(this.btnRestore);
            this.grpActions.Controls.Add(this.btnOpenFolder);
            this.grpActions.Controls.Add(this.btnRefresh);
            this.grpActions.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpActions.Location = new System.Drawing.Point(12, 445);
            this.grpActions.Name = "grpActions";
            this.grpActions.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpActions.Size = new System.Drawing.Size(760, 100);
            this.grpActions.TabIndex = 2;
            this.grpActions.TabStop = false;
            this.grpActions.Text = "الإجراءات";
            // 
            // btnCreateBackup
            // 
            this.btnCreateBackup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnCreateBackup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateBackup.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCreateBackup.ForeColor = System.Drawing.Color.White;
            this.btnCreateBackup.Location = new System.Drawing.Point(580, 35);
            this.btnCreateBackup.Name = "btnCreateBackup";
            this.btnCreateBackup.Size = new System.Drawing.Size(160, 45);
            this.btnCreateBackup.TabIndex = 0;
            this.btnCreateBackup.Text = "إنشاء نسخة احتياطية";
            this.btnCreateBackup.UseVisualStyleBackColor = false;
            this.btnCreateBackup.Click += new System.EventHandler(this.btnCreateBackup_Click);
            // 
            // btnRestore
            // 
            this.btnRestore.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(152)))), ((int)(((byte)(0)))));
            this.btnRestore.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestore.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRestore.ForeColor = System.Drawing.Color.White;
            this.btnRestore.Location = new System.Drawing.Point(400, 35);
            this.btnRestore.Name = "btnRestore";
            this.btnRestore.Size = new System.Drawing.Size(160, 45);
            this.btnRestore.TabIndex = 1;
            this.btnRestore.Text = "استعادة نسخة";
            this.btnRestore.UseVisualStyleBackColor = false;
            this.btnRestore.Click += new System.EventHandler(this.btnRestore_Click);
            // 
            // btnOpenFolder
            // 
            this.btnOpenFolder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.btnOpenFolder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenFolder.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnOpenFolder.ForeColor = System.Drawing.Color.White;
            this.btnOpenFolder.Location = new System.Drawing.Point(220, 35);
            this.btnOpenFolder.Name = "btnOpenFolder";
            this.btnOpenFolder.Size = new System.Drawing.Size(160, 45);
            this.btnOpenFolder.TabIndex = 2;
            this.btnOpenFolder.Text = "فتح المجلد";
            this.btnOpenFolder.UseVisualStyleBackColor = false;
            this.btnOpenFolder.Click += new System.EventHandler(this.btnOpenFolder_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(125)))), ((int)(((byte)(139)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(40, 35);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(160, 45);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "تحديث (F5)";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(67)))), ((int)(((byte)(54)))));
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(12, 555);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(760, 45);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "إغلاق (ESC)";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(784, 50);
            this.lblTitle.TabIndex = 4;
            this.lblTitle.Text = "💾 إدارة النسخ الاحتياطي";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // BackupForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(784, 631);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.grpActions);
            this.Controls.Add(this.grpBackups);
            this.Controls.Add(this.grpInfo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "BackupForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "إدارة النسخ الاحتياطي - InventaPro";
            this.Load += new System.EventHandler(this.BackupForm_Load);
            this.grpInfo.ResumeLayout(false);
            this.grpInfo.PerformLayout();
            this.grpBackups.ResumeLayout(false);
            this.grpBackups.PerformLayout();
            this.grpActions.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpInfo;
        private System.Windows.Forms.Label lblBackupFolder;
        private System.Windows.Forms.Label lblDatabaseSize;
        private System.Windows.Forms.Label lblLastBackup;
        private System.Windows.Forms.Label lblBackupReminder;
        private System.Windows.Forms.GroupBox grpBackups;
        private System.Windows.Forms.ListBox lstBackups;
        private System.Windows.Forms.Label lblBackupCount;
        private System.Windows.Forms.GroupBox grpActions;
        private System.Windows.Forms.Button btnCreateBackup;
        private System.Windows.Forms.Button btnRestore;
        private System.Windows.Forms.Button btnOpenFolder;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblTitle;
    }
}
