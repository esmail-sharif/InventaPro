namespace InventaPro.Forms
{
    partial class AlertsForm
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
            this.lblSummary = new System.Windows.Forms.Label();
            this.grpFilter = new System.Windows.Forms.GroupBox();
            this.cmbFilter = new System.Windows.Forms.ComboBox();
            this.lblFilter = new System.Windows.Forms.Label();
            this.chkHighSeverity = new System.Windows.Forms.CheckBox();
            this.chkMediumSeverity = new System.Windows.Forms.CheckBox();
            this.chkLowSeverity = new System.Windows.Forms.CheckBox();
            this.grpAlerts = new System.Windows.Forms.GroupBox();
            this.lstAlerts = new System.Windows.Forms.ListView();
            this.colIcon = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colTitle = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colMessage = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colType = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colTime = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblCount = new System.Windows.Forms.Label();
            this.grpActions = new System.Windows.Forms.GroupBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.grpFilter.SuspendLayout();
            this.grpAlerts.SuspendLayout();
            this.grpActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(152)))), ((int)(((byte)(0)))));
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1200, 50);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "🔔 التنبيهات الذكية";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSummary
            // 
            this.lblSummary.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSummary.Location = new System.Drawing.Point(12, 60);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(1176, 30);
            this.lblSummary.TabIndex = 1;
            this.lblSummary.Text = "الملخص: ...";
            this.lblSummary.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpFilter
            // 
            this.grpFilter.Controls.Add(this.chkLowSeverity);
            this.grpFilter.Controls.Add(this.chkMediumSeverity);
            this.grpFilter.Controls.Add(this.chkHighSeverity);
            this.grpFilter.Controls.Add(this.cmbFilter);
            this.grpFilter.Controls.Add(this.lblFilter);
            this.grpFilter.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpFilter.Location = new System.Drawing.Point(12, 100);
            this.grpFilter.Name = "grpFilter";
            this.grpFilter.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpFilter.Size = new System.Drawing.Size(1176, 80);
            this.grpFilter.TabIndex = 2;
            this.grpFilter.TabStop = false;
            this.grpFilter.Text = "التصفية";
            // 
            // cmbFilter
            // 
            this.cmbFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilter.FormattingEnabled = true;
            this.cmbFilter.Items.AddRange(new object[] {
            "الكل",
            "نفذ من المخزون",
            "مخزون منخفض",
            "فاتورة متأخرة",
            "قارب الانتهاء",
            "ديون عميل",
            "مستحقات شركة",
            "منتج راكد"});
            this.cmbFilter.Location = new System.Drawing.Point(850, 35);
            this.cmbFilter.Name = "cmbFilter";
            this.cmbFilter.Size = new System.Drawing.Size(200, 25);
            this.cmbFilter.TabIndex = 1;
            this.cmbFilter.SelectedIndexChanged += new System.EventHandler(this.cmbFilter_SelectedIndexChanged);
            // 
            // lblFilter
            // 
            this.lblFilter.AutoSize = true;
            this.lblFilter.Location = new System.Drawing.Point(1070, 38);
            this.lblFilter.Name = "lblFilter";
            this.lblFilter.Size = new System.Drawing.Size(80, 19);
            this.lblFilter.TabIndex = 0;
            this.lblFilter.Text = "نوع التنبيه:";
            // 
            // chkHighSeverity
            // 
            this.chkHighSeverity.AutoSize = true;
            this.chkHighSeverity.Checked = true;
            this.chkHighSeverity.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkHighSeverity.Location = new System.Drawing.Point(650, 37);
            this.chkHighSeverity.Name = "chkHighSeverity";
            this.chkHighSeverity.Size = new System.Drawing.Size(90, 23);
            this.chkHighSeverity.TabIndex = 2;
            this.chkHighSeverity.Text = "🔴 عالي";
            this.chkHighSeverity.UseVisualStyleBackColor = true;
            this.chkHighSeverity.CheckedChanged += new System.EventHandler(this.chkSeverity_CheckedChanged);
            // 
            // chkMediumSeverity
            // 
            this.chkMediumSeverity.AutoSize = true;
            this.chkMediumSeverity.Checked = true;
            this.chkMediumSeverity.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkMediumSeverity.Location = new System.Drawing.Point(530, 37);
            this.chkMediumSeverity.Name = "chkMediumSeverity";
            this.chkMediumSeverity.Size = new System.Drawing.Size(100, 23);
            this.chkMediumSeverity.TabIndex = 3;
            this.chkMediumSeverity.Text = "🟡 متوسط";
            this.chkMediumSeverity.UseVisualStyleBackColor = true;
            this.chkMediumSeverity.CheckedChanged += new System.EventHandler(this.chkSeverity_CheckedChanged);
            // 
            // chkLowSeverity
            // 
            this.chkLowSeverity.AutoSize = true;
            this.chkLowSeverity.Checked = true;
            this.chkLowSeverity.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkLowSeverity.Location = new System.Drawing.Point(400, 37);
            this.chkLowSeverity.Name = "chkLowSeverity";
            this.chkLowSeverity.Size = new System.Drawing.Size(110, 23);
            this.chkLowSeverity.TabIndex = 4;
            this.chkLowSeverity.Text = "🟢 منخفض";
            this.chkLowSeverity.UseVisualStyleBackColor = true;
            this.chkLowSeverity.CheckedChanged += new System.EventHandler(this.chkSeverity_CheckedChanged);
            // 
            // grpAlerts
            // 
            this.grpAlerts.Controls.Add(this.lblCount);
            this.grpAlerts.Controls.Add(this.lstAlerts);
            this.grpAlerts.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpAlerts.Location = new System.Drawing.Point(12, 190);
            this.grpAlerts.Name = "grpAlerts";
            this.grpAlerts.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpAlerts.Size = new System.Drawing.Size(1176, 480);
            this.grpAlerts.TabIndex = 3;
            this.grpAlerts.TabStop = false;
            this.grpAlerts.Text = "قائمة التنبيهات";
            // 
            // lstAlerts
            // 
            this.lstAlerts.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colIcon,
            this.colTitle,
            this.colMessage,
            this.colType,
            this.colTime});
            this.lstAlerts.FullRowSelect = true;
            this.lstAlerts.GridLines = true;
            this.lstAlerts.HideSelection = false;
            this.lstAlerts.Location = new System.Drawing.Point(20, 30);
            this.lstAlerts.MultiSelect = false;
            this.lstAlerts.Name = "lstAlerts";
            this.lstAlerts.Size = new System.Drawing.Size(1136, 410);
            this.lstAlerts.TabIndex = 0;
            this.lstAlerts.UseCompatibleStateImageBehavior = false;
            this.lstAlerts.View = System.Windows.Forms.View.Details;
            this.lstAlerts.DoubleClick += new System.EventHandler(this.lstAlerts_DoubleClick);
            // 
            // colIcon
            // 
            this.colIcon.Text = "";
            this.colIcon.Width = 40;
            // 
            // colTitle
            // 
            this.colTitle.Text = "العنوان";
            this.colTitle.Width = 200;
            // 
            // colMessage
            // 
            this.colMessage.Text = "الرسالة";
            this.colMessage.Width = 500;
            // 
            // colType
            // 
            this.colType.Text = "النوع";
            this.colType.Width = 150;
            // 
            // colTime
            // 
            this.colTime.Text = "الوقت";
            this.colTime.Width = 150;
            // 
            // lblCount
            // 
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCount.Location = new System.Drawing.Point(20, 445);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(1136, 25);
            this.lblCount.TabIndex = 1;
            this.lblCount.Text = "عدد التنبيهات: 0";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpActions
            // 
            this.grpActions.Controls.Add(this.btnRefresh);
            this.grpActions.Controls.Add(this.btnExport);
            this.grpActions.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpActions.Location = new System.Drawing.Point(12, 680);
            this.grpActions.Name = "grpActions";
            this.grpActions.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpActions.Size = new System.Drawing.Size(1176, 80);
            this.grpActions.TabIndex = 4;
            this.grpActions.TabStop = false;
            this.grpActions.Text = "الإجراءات";
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(950, 25);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(200, 40);
            this.btnRefresh.TabIndex = 0;
            this.btnRefresh.Text = "تحديث (F5)";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Location = new System.Drawing.Point(730, 25);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(200, 40);
            this.btnExport.TabIndex = 1;
            this.btnExport.Text = "تصدير (Ctrl+E)";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(125)))), ((int)(((byte)(139)))));
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(12, 770);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(1176, 45);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "إغلاق (ESC)";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // AlertsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1200, 830);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.grpActions);
            this.Controls.Add(this.grpAlerts);
            this.Controls.Add(this.grpFilter);
            this.Controls.Add(this.lblSummary);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "AlertsForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "التنبيهات الذكية - InventaPro";
            this.Load += new System.EventHandler(this.AlertsForm_Load);
            this.grpFilter.ResumeLayout(false);
            this.grpFilter.PerformLayout();
            this.grpAlerts.ResumeLayout(false);
            this.grpActions.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.GroupBox grpFilter;
        private System.Windows.Forms.ComboBox cmbFilter;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.CheckBox chkHighSeverity;
        private System.Windows.Forms.CheckBox chkMediumSeverity;
        private System.Windows.Forms.CheckBox chkLowSeverity;
        private System.Windows.Forms.GroupBox grpAlerts;
        private System.Windows.Forms.ListView lstAlerts;
        private System.Windows.Forms.ColumnHeader colIcon;
        private System.Windows.Forms.ColumnHeader colTitle;
        private System.Windows.Forms.ColumnHeader colMessage;
        private System.Windows.Forms.ColumnHeader colType;
        private System.Windows.Forms.ColumnHeader colTime;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.GroupBox grpActions;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnClose;
    }
}
