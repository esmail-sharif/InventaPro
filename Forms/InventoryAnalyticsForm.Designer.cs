namespace InventaPro.Forms
{
    partial class InventoryAnalyticsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabTurnover;
        private System.Windows.Forms.TabPage tabSlowMoving;
        private System.Windows.Forms.TabPage tabTopSelling;
        private System.Windows.Forms.TabPage tabABC;
        private System.Windows.Forms.DataGridView dgvTurnover;
        private System.Windows.Forms.DataGridView dgvSlowMoving;
        private System.Windows.Forms.DataGridView dgvTopSelling;
        private System.Windows.Forms.DataGridView dgvABC;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Label lblTitle;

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
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabTurnover = new System.Windows.Forms.TabPage();
            this.tabSlowMoving = new System.Windows.Forms.TabPage();
            this.tabTopSelling = new System.Windows.Forms.TabPage();
            this.tabABC = new System.Windows.Forms.TabPage();
            this.dgvTurnover = new System.Windows.Forms.DataGridView();
            this.dgvSlowMoving = new System.Windows.Forms.DataGridView();
            this.dgvTopSelling = new System.Windows.Forms.DataGridView();
            this.dgvABC = new System.Windows.Forms.DataGridView();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTurnover)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSlowMoving)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopSelling)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvABC)).BeginInit();
            this.tabControl.SuspendLayout();
            this.tabTurnover.SuspendLayout();
            this.tabSlowMoving.SuspendLayout();
            this.tabTopSelling.SuspendLayout();
            this.tabABC.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabTurnover);
            this.tabControl.Controls.Add(this.tabSlowMoving);
            this.tabControl.Controls.Add(this.tabTopSelling);
            this.tabControl.Controls.Add(this.tabABC);
            this.tabControl.Location = new System.Drawing.Point(20, 70);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1150, 540);
            this.tabControl.TabIndex = 1;
            // 
            // tabTurnover
            // 
            this.tabTurnover.Controls.Add(this.dgvTurnover);
            this.tabTurnover.Location = new System.Drawing.Point(4, 22);
            this.tabTurnover.Name = "tabTurnover";
            this.tabTurnover.Padding = new System.Windows.Forms.Padding(3);
            this.tabTurnover.Size = new System.Drawing.Size(1142, 514);
            this.tabTurnover.TabIndex = 0;
            this.tabTurnover.Text = "معدل الدوران";
            this.tabTurnover.UseVisualStyleBackColor = true;
            // 
            // tabSlowMoving
            // 
            this.tabSlowMoving.Controls.Add(this.dgvSlowMoving);
            this.tabSlowMoving.Location = new System.Drawing.Point(4, 22);
            this.tabSlowMoving.Name = "tabSlowMoving";
            this.tabSlowMoving.Padding = new System.Windows.Forms.Padding(3);
            this.tabSlowMoving.Size = new System.Drawing.Size(1142, 514);
            this.tabSlowMoving.TabIndex = 1;
            this.tabSlowMoving.Text = "المنتجات الراكدة";
            this.tabSlowMoving.UseVisualStyleBackColor = true;
            // 
            // tabTopSelling
            // 
            this.tabTopSelling.Controls.Add(this.dgvTopSelling);
            this.tabTopSelling.Location = new System.Drawing.Point(4, 22);
            this.tabTopSelling.Name = "tabTopSelling";
            this.tabTopSelling.Padding = new System.Windows.Forms.Padding(3);
            this.tabTopSelling.Size = new System.Drawing.Size(1142, 514);
            this.tabTopSelling.TabIndex = 2;
            this.tabTopSelling.Text = "الأكثر مبيعاً";
            this.tabTopSelling.UseVisualStyleBackColor = true;
            // 
            // tabABC
            // 
            this.tabABC.Controls.Add(this.dgvABC);
            this.tabABC.Location = new System.Drawing.Point(4, 22);
            this.tabABC.Name = "tabABC";
            this.tabABC.Padding = new System.Windows.Forms.Padding(3);
            this.tabABC.Size = new System.Drawing.Size(1142, 514);
            this.tabABC.TabIndex = 3;
            this.tabABC.Text = "تحليل ABC";
            this.tabABC.UseVisualStyleBackColor = true;
            // 
            // dgvTurnover
            // 
            this.dgvTurnover.AllowUserToAddRows = false;
            this.dgvTurnover.AllowUserToDeleteRows = false;
            this.dgvTurnover.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTurnover.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTurnover.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTurnover.Location = new System.Drawing.Point(3, 3);
            this.dgvTurnover.MultiSelect = false;
            this.dgvTurnover.Name = "dgvTurnover";
            this.dgvTurnover.ReadOnly = true;
            this.dgvTurnover.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTurnover.Size = new System.Drawing.Size(1136, 508);
            this.dgvTurnover.TabIndex = 0;
            // 
            // dgvSlowMoving
            // 
            this.dgvSlowMoving.AllowUserToAddRows = false;
            this.dgvSlowMoving.AllowUserToDeleteRows = false;
            this.dgvSlowMoving.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSlowMoving.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSlowMoving.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSlowMoving.Location = new System.Drawing.Point(3, 3);
            this.dgvSlowMoving.MultiSelect = false;
            this.dgvSlowMoving.Name = "dgvSlowMoving";
            this.dgvSlowMoving.ReadOnly = true;
            this.dgvSlowMoving.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSlowMoving.Size = new System.Drawing.Size(1136, 508);
            this.dgvSlowMoving.TabIndex = 0;
            // 
            // dgvTopSelling
            // 
            this.dgvTopSelling.AllowUserToAddRows = false;
            this.dgvTopSelling.AllowUserToDeleteRows = false;
            this.dgvTopSelling.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTopSelling.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTopSelling.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTopSelling.Location = new System.Drawing.Point(3, 3);
            this.dgvTopSelling.MultiSelect = false;
            this.dgvTopSelling.Name = "dgvTopSelling";
            this.dgvTopSelling.ReadOnly = true;
            this.dgvTopSelling.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTopSelling.Size = new System.Drawing.Size(1136, 508);
            this.dgvTopSelling.TabIndex = 0;
            // 
            // dgvABC
            // 
            this.dgvABC.AllowUserToAddRows = false;
            this.dgvABC.AllowUserToDeleteRows = false;
            this.dgvABC.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvABC.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvABC.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvABC.Location = new System.Drawing.Point(3, 3);
            this.dgvABC.MultiSelect = false;
            this.dgvABC.Name = "dgvABC";
            this.dgvABC.ReadOnly = true;
            this.dgvABC.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvABC.Size = new System.Drawing.Size(1136, 508);
            this.dgvABC.TabIndex = 0;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(20, 620);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(120, 35);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "تحديث";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);
            // 
            // btnExport
            // 
            this.btnExport.Location = new System.Drawing.Point(150, 620);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(120, 35);
            this.btnExport.TabIndex = 3;
            this.btnExport.Text = "تصدير";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.BtnExport_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(248, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "تحليلات المخزون المتقدمة";
            // 
            // InventoryAnalyticsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnExport);
            this.Name = "InventoryAnalyticsForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "تحليلات المخزون";
            this.Load += new System.EventHandler(this.InventoryAnalyticsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTurnover)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSlowMoving)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopSelling)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvABC)).EndInit();
            this.tabControl.ResumeLayout(false);
            this.tabTurnover.ResumeLayout(false);
            this.tabSlowMoving.ResumeLayout(false);
            this.tabTopSelling.ResumeLayout(false);
            this.tabABC.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
