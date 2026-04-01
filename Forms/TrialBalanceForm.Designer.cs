namespace InventaPro.Forms
{
    partial class TrialBalanceForm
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
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelFilters = new System.Windows.Forms.Panel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dtpAsOfDate = new System.Windows.Forms.DateTimePicker();
            this.lblAsOfDate = new System.Windows.Forms.Label();
            this.dgvTrialBalance = new System.Windows.Forms.DataGridView();
            this.panelSummary = new System.Windows.Forms.Panel();
            this.lblSalesSummary = new System.Windows.Forms.Label();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.lblNetProfit = new System.Windows.Forms.Label();
            this.lblDifference = new System.Windows.Forms.Label();
            this.lblTotalCredit = new System.Windows.Forms.Label();
            this.lblTotalDebit = new System.Windows.Forms.Label();
            this.panelTop.SuspendLayout();
            this.panelFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrialBalance)).BeginInit();
            this.panelSummary.SuspendLayout();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1200, 60);
            this.panelTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1200, 60);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "⚖️ ميزان المراجعة";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelFilters
            // 
            this.panelFilters.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelFilters.Controls.Add(this.btnRefresh);
            this.panelFilters.Controls.Add(this.dtpAsOfDate);
            this.panelFilters.Controls.Add(this.lblAsOfDate);
            this.panelFilters.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFilters.Location = new System.Drawing.Point(0, 60);
            this.panelFilters.Name = "panelFilters";
            this.panelFilters.Padding = new System.Windows.Forms.Padding(10);
            this.panelFilters.Size = new System.Drawing.Size(1200, 60);
            this.panelFilters.TabIndex = 1;
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(20, 15);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(120, 35);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "🔄 تحديث";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // dtpAsOfDate
            // 
            this.dtpAsOfDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpAsOfDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpAsOfDate.Location = new System.Drawing.Point(635, 18);
            this.dtpAsOfDate.Name = "dtpAsOfDate";
            this.dtpAsOfDate.RightToLeftLayout = true;
            this.dtpAsOfDate.Size = new System.Drawing.Size(150, 25);
            this.dtpAsOfDate.TabIndex = 1;
            // 
            // lblAsOfDate
            // 
            this.lblAsOfDate.AutoSize = true;
            this.lblAsOfDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAsOfDate.Location = new System.Drawing.Point(810, 21);
            this.lblAsOfDate.Name = "lblAsOfDate";
            this.lblAsOfDate.Size = new System.Drawing.Size(70, 19);
            this.lblAsOfDate.TabIndex = 0;
            this.lblAsOfDate.Text = "حتى تاريخ:";
            // 
            // dgvTrialBalance
            // 
            this.dgvTrialBalance.AllowUserToAddRows = false;
            this.dgvTrialBalance.AllowUserToDeleteRows = false;
            this.dgvTrialBalance.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTrialBalance.BackgroundColor = System.Drawing.Color.White;
            this.dgvTrialBalance.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTrialBalance.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTrialBalance.Location = new System.Drawing.Point(0, 120);
            this.dgvTrialBalance.Name = "dgvTrialBalance";
            this.dgvTrialBalance.ReadOnly = true;
            this.dgvTrialBalance.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTrialBalance.Size = new System.Drawing.Size(1200, 245);
            this.dgvTrialBalance.TabIndex = 2;
            // 
            // panelSummary
            // 
            this.panelSummary.BackColor = System.Drawing.Color.AliceBlue;
            this.panelSummary.Controls.Add(this.lblSalesSummary);
            this.panelSummary.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelSummary.Location = new System.Drawing.Point(0, 365);
            this.panelSummary.Name = "panelSummary";
            this.panelSummary.Padding = new System.Windows.Forms.Padding(8);
            this.panelSummary.Size = new System.Drawing.Size(1200, 171);
            this.panelSummary.TabIndex = 4;
            // 
            // lblSalesSummary
            // 
            this.lblSalesSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSalesSummary.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSalesSummary.Location = new System.Drawing.Point(8, 8);
            this.lblSalesSummary.Name = "lblSalesSummary";
            this.lblSalesSummary.Size = new System.Drawing.Size(1184, 155);
            this.lblSalesSummary.TabIndex = 0;
            this.lblSalesSummary.Text = "حساب العملاء: المدفوع 0.00 | المتبقي 0.00  •  إيرادات المبيعات (جملة): 0.00  •  ا" +
    "لربح من المحصل: 0.00 | باقي الأرباح: 0.00";
            this.lblSalesSummary.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblSalesSummary.UseMnemonic = false;
            // 
            // panelBottom
            // 
            this.panelBottom.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelBottom.Controls.Add(this.btnClose);
            this.panelBottom.Controls.Add(this.btnPrint);
            this.panelBottom.Controls.Add(this.btnExport);
            this.panelBottom.Controls.Add(this.lblNetProfit);
            this.panelBottom.Controls.Add(this.lblDifference);
            this.panelBottom.Controls.Add(this.lblTotalCredit);
            this.panelBottom.Controls.Add(this.lblTotalDebit);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 536);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Padding = new System.Windows.Forms.Padding(10);
            this.panelBottom.Size = new System.Drawing.Size(1200, 157);
            this.panelBottom.TabIndex = 3;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(26, 57);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(130, 40);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "❌ إغلاق";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrint.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnPrint.ForeColor = System.Drawing.Color.White;
            this.btnPrint.Location = new System.Drawing.Point(166, 57);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(130, 40);
            this.btnPrint.TabIndex = 4;
            this.btnPrint.Text = "🖨️ طباعة";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Location = new System.Drawing.Point(306, 57);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(140, 40);
            this.btnExport.TabIndex = 3;
            this.btnExport.Text = "📤 تصدير";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // lblNetProfit
            // 
            this.lblNetProfit.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblNetProfit.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblNetProfit.Location = new System.Drawing.Point(20, 15);
            this.lblNetProfit.Name = "lblNetProfit";
            this.lblNetProfit.Size = new System.Drawing.Size(280, 25);
            this.lblNetProfit.TabIndex = 6;
            this.lblNetProfit.Text = "صافي الربح/الخسارة: 0.00";
            this.lblNetProfit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDifference
            // 
            this.lblDifference.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblDifference.ForeColor = System.Drawing.Color.Green;
            this.lblDifference.Location = new System.Drawing.Point(800, 65);
            this.lblDifference.Name = "lblDifference";
            this.lblDifference.Size = new System.Drawing.Size(380, 25);
            this.lblDifference.TabIndex = 2;
            this.lblDifference.Text = "الفرق: 0.00";
            this.lblDifference.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTotalCredit
            // 
            this.lblTotalCredit.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalCredit.Location = new System.Drawing.Point(800, 40);
            this.lblTotalCredit.Name = "lblTotalCredit";
            this.lblTotalCredit.Size = new System.Drawing.Size(380, 25);
            this.lblTotalCredit.TabIndex = 1;
            this.lblTotalCredit.Text = "إجمالي الدائن: 0.00";
            this.lblTotalCredit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTotalDebit
            // 
            this.lblTotalDebit.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalDebit.Location = new System.Drawing.Point(800, 15);
            this.lblTotalDebit.Name = "lblTotalDebit";
            this.lblTotalDebit.Size = new System.Drawing.Size(380, 25);
            this.lblTotalDebit.TabIndex = 0;
            this.lblTotalDebit.Text = "إجمالي المدين: 0.00";
            this.lblTotalDebit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // TrialBalanceForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1200, 693);
            this.Controls.Add(this.dgvTrialBalance);
            this.Controls.Add(this.panelSummary);
            this.Controls.Add(this.panelBottom);
            this.Controls.Add(this.panelFilters);
            this.Controls.Add(this.panelTop);
            this.Name = "TrialBalanceForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ميزان المراجعة";
            this.Load += new System.EventHandler(this.TrialBalanceForm_Load);
            this.panelTop.ResumeLayout(false);
            this.panelFilters.ResumeLayout(false);
            this.panelFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrialBalance)).EndInit();
            this.panelSummary.ResumeLayout(false);
            this.panelBottom.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelFilters;
        private System.Windows.Forms.DateTimePicker dtpAsOfDate;
        private System.Windows.Forms.Label lblAsOfDate;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvTrialBalance;
        private System.Windows.Forms.Panel panelSummary;
        private System.Windows.Forms.Label lblSalesSummary;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Label lblTotalDebit;
        private System.Windows.Forms.Label lblTotalCredit;
        private System.Windows.Forms.Label lblDifference;
        private System.Windows.Forms.Label lblNetProfit;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnClose;
    }
}
