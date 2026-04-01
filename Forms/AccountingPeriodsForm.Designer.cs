using System.Windows.Forms;
using System.Drawing;

namespace InventaPro.Forms
{
    partial class AccountingPeriodsForm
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

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTitle = new System.Windows.Forms.Label();
            this.dgvPeriods = new System.Windows.Forms.DataGridView();
            this.btnCreate = new System.Windows.Forms.Button();
            this.btnClosePeriod = new System.Windows.Forms.Button();
            this.btnReopen = new System.Windows.Forms.Button();
            this.btnArchive = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlCreate = new System.Windows.Forms.GroupBox();
            this.lblPeriodName = new System.Windows.Forms.Label();
            this.txtPeriodName = new System.Windows.Forms.TextBox();
            this.lblStartDate = new System.Windows.Forms.Label();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.lblEndDate = new System.Windows.Forms.Label();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.btnSaveNew = new System.Windows.Forms.Button();
            this.btnCancelNew = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPeriods)).BeginInit();
            this.pnlCreate.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(784, 48);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "إدارة الفترات المحاسبية";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dgvPeriods
            // 
            this.dgvPeriods.AllowUserToAddRows = false;
            this.dgvPeriods.AllowUserToDeleteRows = false;
            this.dgvPeriods.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPeriods.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPeriods.Location = new System.Drawing.Point(12, 60);
            this.dgvPeriods.MultiSelect = false;
            this.dgvPeriods.Name = "dgvPeriods";
            this.dgvPeriods.ReadOnly = true;
            this.dgvPeriods.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvPeriods.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPeriods.Size = new System.Drawing.Size(760, 340);
            this.dgvPeriods.TabIndex = 1;
            // 
            // btnCreate
            // 
            this.btnCreate.Location = new System.Drawing.Point(652, 410);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(120, 32);
            this.btnCreate.TabIndex = 2;
            this.btnCreate.Text = "فترة جديدة";
            this.btnCreate.UseVisualStyleBackColor = true;
            this.btnCreate.Click += new System.EventHandler(this.BtnCreate_Click);
            // 
            // btnClosePeriod
            // 
            this.btnClosePeriod.Location = new System.Drawing.Point(524, 410);
            this.btnClosePeriod.Name = "btnClosePeriod";
            this.btnClosePeriod.Size = new System.Drawing.Size(120, 32);
            this.btnClosePeriod.TabIndex = 3;
            this.btnClosePeriod.Text = "إغلاق الفترة";
            this.btnClosePeriod.UseVisualStyleBackColor = true;
            this.btnClosePeriod.Click += new System.EventHandler(this.BtnClosePeriod_Click);
            // 
            // btnReopen
            // 
            this.btnReopen.Location = new System.Drawing.Point(396, 410);
            this.btnReopen.Name = "btnReopen";
            this.btnReopen.Size = new System.Drawing.Size(120, 32);
            this.btnReopen.TabIndex = 4;
            this.btnReopen.Text = "إعادة فتح";
            this.btnReopen.UseVisualStyleBackColor = true;
            this.btnReopen.Click += new System.EventHandler(this.BtnReopen_Click);
            // 
            // btnArchive
            // 
            this.btnArchive.Location = new System.Drawing.Point(268, 410);
            this.btnArchive.Name = "btnArchive";
            this.btnArchive.Size = new System.Drawing.Size(120, 32);
            this.btnArchive.TabIndex = 5;
            this.btnArchive.Text = "أرشفة";
            this.btnArchive.UseVisualStyleBackColor = true;
            this.btnArchive.Click += new System.EventHandler(this.BtnArchive_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(140, 410);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(120, 32);
            this.btnRefresh.TabIndex = 6;
            this.btnRefresh.Text = "تحديث";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(12, 410);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(120, 32);
            this.btnClose.TabIndex = 7;
            this.btnClose.Text = "إغلاق";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // pnlCreate
            // 
            this.pnlCreate.Controls.Add(this.btnCancelNew);
            this.pnlCreate.Controls.Add(this.btnSaveNew);
            this.pnlCreate.Controls.Add(this.dtpEndDate);
            this.pnlCreate.Controls.Add(this.lblEndDate);
            this.pnlCreate.Controls.Add(this.dtpStartDate);
            this.pnlCreate.Controls.Add(this.lblStartDate);
            this.pnlCreate.Controls.Add(this.txtPeriodName);
            this.pnlCreate.Controls.Add(this.lblPeriodName);
            this.pnlCreate.Location = new System.Drawing.Point(12, 60);
            this.pnlCreate.Name = "pnlCreate";
            this.pnlCreate.Size = new System.Drawing.Size(760, 340);
            this.pnlCreate.TabIndex = 8;
            this.pnlCreate.TabStop = false;
            this.pnlCreate.Text = "إنشاء فترة محاسبية جديدة";
            this.pnlCreate.Visible = false;
            // 
            // lblPeriodName
            // 
            this.lblPeriodName.AutoSize = true;
            this.lblPeriodName.Location = new System.Drawing.Point(660, 40);
            this.lblPeriodName.Name = "lblPeriodName";
            this.lblPeriodName.Size = new System.Drawing.Size(64, 13);
            this.lblPeriodName.TabIndex = 0;
            this.lblPeriodName.Text = "اسم الفترة:";
            // 
            // txtPeriodName
            // 
            this.txtPeriodName.Location = new System.Drawing.Point(350, 37);
            this.txtPeriodName.Name = "txtPeriodName";
            this.txtPeriodName.Size = new System.Drawing.Size(300, 20);
            this.txtPeriodName.TabIndex = 1;
            // 
            // lblStartDate
            // 
            this.lblStartDate.AutoSize = true;
            this.lblStartDate.Location = new System.Drawing.Point(660, 80);
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.Size = new System.Drawing.Size(52, 13);
            this.lblStartDate.TabIndex = 2;
            this.lblStartDate.Text = "من تاريخ:";
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStartDate.Location = new System.Drawing.Point(500, 77);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(150, 20);
            this.dtpStartDate.TabIndex = 3;
            // 
            // lblEndDate
            // 
            this.lblEndDate.AutoSize = true;
            this.lblEndDate.Location = new System.Drawing.Point(660, 120);
            this.lblEndDate.Name = "lblEndDate";
            this.lblEndDate.Size = new System.Drawing.Size(54, 13);
            this.lblEndDate.TabIndex = 4;
            this.lblEndDate.Text = "إلى تاريخ:";
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEndDate.Location = new System.Drawing.Point(500, 117);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(150, 20);
            this.dtpEndDate.TabIndex = 5;
            // 
            // btnSaveNew
            // 
            this.btnSaveNew.Location = new System.Drawing.Point(550, 170);
            this.btnSaveNew.Name = "btnSaveNew";
            this.btnSaveNew.Size = new System.Drawing.Size(100, 30);
            this.btnSaveNew.TabIndex = 6;
            this.btnSaveNew.Text = "حفظ";
            this.btnSaveNew.UseVisualStyleBackColor = true;
            this.btnSaveNew.Click += new System.EventHandler(this.BtnSaveNew_Click);
            // 
            // btnCancelNew
            // 
            this.btnCancelNew.Location = new System.Drawing.Point(440, 170);
            this.btnCancelNew.Name = "btnCancelNew";
            this.btnCancelNew.Size = new System.Drawing.Size(100, 30);
            this.btnCancelNew.TabIndex = 7;
            this.btnCancelNew.Text = "إلغاء";
            this.btnCancelNew.UseVisualStyleBackColor = true;
            this.btnCancelNew.Click += new System.EventHandler(this.BtnCancelNew_Click);
            // 
            // AccountingPeriodsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(784, 461);
            this.Controls.Add(this.pnlCreate);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.dgvPeriods);
            this.Controls.Add(this.btnCreate);
            this.Controls.Add(this.btnClosePeriod);
            this.Controls.Add(this.btnReopen);
            this.Controls.Add(this.btnArchive);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnClose);
            this.Name = "AccountingPeriodsForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "إدارة الفترات المحاسبية";
            this.Load += new System.EventHandler(this.AccountingPeriodsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPeriods)).EndInit();
            this.pnlCreate.ResumeLayout(false);
            this.pnlCreate.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvPeriods;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Button btnClosePeriod;
        private System.Windows.Forms.Button btnReopen;
        private System.Windows.Forms.Button btnArchive;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.GroupBox pnlCreate;
        private System.Windows.Forms.Label lblPeriodName;
        private System.Windows.Forms.TextBox txtPeriodName;
        private System.Windows.Forms.Label lblStartDate;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.Label lblEndDate;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.Button btnSaveNew;
        private System.Windows.Forms.Button btnCancelNew;
    }
}
