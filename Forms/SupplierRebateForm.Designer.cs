namespace InventaPro.Forms
{
    partial class SupplierRebateForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage tabCreate;
        private System.Windows.Forms.TabPage tabWorkflow;
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.ComboBox cmbProduct;
        private System.Windows.Forms.Label lblLayer;
        private System.Windows.Forms.ComboBox cmbLayers;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label lblRebate;
        private System.Windows.Forms.NumericUpDown nudRebatePerUnit;
        private System.Windows.Forms.Label lblScope;
        private System.Windows.Forms.ComboBox cmbScope;
        private System.Windows.Forms.Button btnSaveDraft;
        private System.Windows.Forms.DataGridView dgvPending;
        private System.Windows.Forms.Button btnSubmitApproval;
        private System.Windows.Forms.Button btnApprove;
        private System.Windows.Forms.DataGridView dgvApproved;
        private System.Windows.Forms.Button btnPost;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel panTop;
        private System.Windows.Forms.Panel panBottom;
        private System.Windows.Forms.Panel panBtns;
        private System.Windows.Forms.Label lblPricesTitle;
        private System.Windows.Forms.DataGridView dgvPrices;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabs = new System.Windows.Forms.TabControl();
            this.tabCreate = new System.Windows.Forms.TabPage();
            this.tabWorkflow = new System.Windows.Forms.TabPage();
            this.lblProduct = new System.Windows.Forms.Label();
            this.cmbProduct = new System.Windows.Forms.ComboBox();
            this.lblLayer = new System.Windows.Forms.Label();
            this.cmbLayers = new System.Windows.Forms.ComboBox();
            this.lblInfo = new System.Windows.Forms.Label();
            this.lblRebate = new System.Windows.Forms.Label();
            this.nudRebatePerUnit = new System.Windows.Forms.NumericUpDown();
            this.lblScope = new System.Windows.Forms.Label();
            this.cmbScope = new System.Windows.Forms.ComboBox();
            this.btnSaveDraft = new System.Windows.Forms.Button();
            this.lblPricesTitle = new System.Windows.Forms.Label();
            this.dgvPrices = new System.Windows.Forms.DataGridView();
            this.dgvPending = new System.Windows.Forms.DataGridView();
            this.btnSubmitApproval = new System.Windows.Forms.Button();
            this.btnApprove = new System.Windows.Forms.Button();
            this.dgvApproved = new System.Windows.Forms.DataGridView();
            this.btnPost = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.panTop = new System.Windows.Forms.Panel();
            this.panBottom = new System.Windows.Forms.Panel();
            this.panBtns = new System.Windows.Forms.Panel();

            this.tabs.SuspendLayout();
            this.tabCreate.SuspendLayout();
            this.tabWorkflow.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudRebatePerUnit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrices)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPending)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvApproved)).BeginInit();
            this.panTop.SuspendLayout();
            this.panBottom.SuspendLayout();
            this.panBtns.SuspendLayout();
            this.SuspendLayout();

            // tabs
            this.tabs.Controls.Add(this.tabCreate);
            this.tabs.Controls.Add(this.tabWorkflow);
            this.tabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabs.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.tabs.Location = new System.Drawing.Point(0, 0);
            this.tabs.Name = "tabs";
            this.tabs.SelectedIndex = 0;
            this.tabs.Size = new System.Drawing.Size(1000, 700);
            this.tabs.TabIndex = 0;

            // tabCreate
            this.tabCreate.Controls.Add(this.btnSaveDraft);
            this.tabCreate.Controls.Add(this.cmbScope);
            this.tabCreate.Controls.Add(this.lblScope);
            this.tabCreate.Controls.Add(this.dgvPrices);
            this.tabCreate.Controls.Add(this.lblPricesTitle);
            this.tabCreate.Controls.Add(this.nudRebatePerUnit);
            this.tabCreate.Controls.Add(this.lblRebate);
            this.tabCreate.Controls.Add(this.lblInfo);
            this.tabCreate.Controls.Add(this.cmbLayers);
            this.tabCreate.Controls.Add(this.lblLayer);
            this.tabCreate.Controls.Add(this.cmbProduct);
            this.tabCreate.Controls.Add(this.lblProduct);
            this.tabCreate.Location = new System.Drawing.Point(4, 26);
            this.tabCreate.Name = "tabCreate";
            this.tabCreate.Padding = new System.Windows.Forms.Padding(10);
            this.tabCreate.Size = new System.Drawing.Size(992, 670);
            this.tabCreate.TabIndex = 0;
            this.tabCreate.Text = "إنشاء بونصة";
            this.tabCreate.UseVisualStyleBackColor = true;

            // tabWorkflow
            this.tabWorkflow.Controls.Add(this.panBottom);
            this.tabWorkflow.Controls.Add(this.panTop);
            this.tabWorkflow.Controls.Add(this.panBtns);
            this.tabWorkflow.Location = new System.Drawing.Point(4, 26);
            this.tabWorkflow.Name = "tabWorkflow";
            this.tabWorkflow.Padding = new System.Windows.Forms.Padding(3);
            this.tabWorkflow.Size = new System.Drawing.Size(992, 670);
            this.tabWorkflow.TabIndex = 1;
            this.tabWorkflow.Text = "الموافقة / الترحيل";
            this.tabWorkflow.UseVisualStyleBackColor = true;

            // lblProduct
            this.lblProduct.AutoSize = true;
            this.lblProduct.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblProduct.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblProduct.Location = new System.Drawing.Point(700, 18);
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.TabIndex = 0;
            this.lblProduct.Text = "المنتج (من المخزن):";

            // cmbProduct
            this.cmbProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProduct.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbProduct.Location = new System.Drawing.Point(10, 15);
            this.cmbProduct.Name = "cmbProduct";
            this.cmbProduct.Size = new System.Drawing.Size(680, 26);
            this.cmbProduct.TabIndex = 1;

            // lblLayer
            this.lblLayer.AutoSize = true;
            this.lblLayer.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblLayer.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblLayer.Location = new System.Drawing.Point(700, 58);
            this.lblLayer.Name = "lblLayer";
            this.lblLayer.TabIndex = 2;
            this.lblLayer.Text = "الطبقة (دفعة):";

            // cmbLayers
            this.cmbLayers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLayers.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbLayers.Location = new System.Drawing.Point(10, 55);
            this.cmbLayers.Name = "cmbLayers";
            this.cmbLayers.Size = new System.Drawing.Size(680, 26);
            this.cmbLayers.TabIndex = 3;

            // lblInfo
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblInfo.ForeColor = System.Drawing.Color.Gray;
            this.lblInfo.Location = new System.Drawing.Point(10, 90);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(970, 22);
            this.lblInfo.TabIndex = 4;
            this.lblInfo.Text = "اختر طبقة لعرض التفاصيل";

            // lblRebate
            this.lblRebate.AutoSize = true;
            this.lblRebate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRebate.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblRebate.Location = new System.Drawing.Point(300, 125);
            this.lblRebate.Name = "lblRebate";
            this.lblRebate.TabIndex = 5;
            this.lblRebate.Text = "البونصة لكل وحدة أساسية:";

            // nudRebatePerUnit
            this.nudRebatePerUnit.DecimalPlaces = 4;
            this.nudRebatePerUnit.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudRebatePerUnit.Location = new System.Drawing.Point(10, 122);
            this.nudRebatePerUnit.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
            this.nudRebatePerUnit.Name = "nudRebatePerUnit";
            this.nudRebatePerUnit.Size = new System.Drawing.Size(180, 26);
            this.nudRebatePerUnit.TabIndex = 6;

            // lblPricesTitle
            this.lblPricesTitle.AutoSize = true;
            this.lblPricesTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPricesTitle.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.lblPricesTitle.Location = new System.Drawing.Point(10, 162);
            this.lblPricesTitle.Name = "lblPricesTitle";
            this.lblPricesTitle.TabIndex = 7;
            this.lblPricesTitle.Text = "أسعار البيع لكل وحدة — أدخل السعر الجديد (اتركه 0 لعدم التغيير):";

            // dgvPrices
            this.dgvPrices.AllowUserToAddRows = false;
            this.dgvPrices.AllowUserToDeleteRows = false;
            this.dgvPrices.BackgroundColor = System.Drawing.Color.White;
            this.dgvPrices.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvPrices.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPrices.Location = new System.Drawing.Point(10, 185);
            this.dgvPrices.Name = "dgvPrices";
            this.dgvPrices.RowHeadersWidth = 30;
            this.dgvPrices.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPrices.Size = new System.Drawing.Size(970, 290);
            this.dgvPrices.TabIndex = 8;

            // lblScope
            this.lblScope.AutoSize = true;
            this.lblScope.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblScope.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblScope.Location = new System.Drawing.Point(400, 492);
            this.lblScope.Name = "lblScope";
            this.lblScope.TabIndex = 9;
            this.lblScope.Text = "تطبيق سعر البيع على:";

            // cmbScope
            this.cmbScope.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbScope.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbScope.Items.AddRange(new object[] {
                "الدفعة المحددة فقط",
                "كل الدفعات (جميع وحدات المنتج)"});
            this.cmbScope.Location = new System.Drawing.Point(10, 489);
            this.cmbScope.Name = "cmbScope";
            this.cmbScope.Size = new System.Drawing.Size(280, 26);
            this.cmbScope.TabIndex = 10;

            // btnSaveDraft
            this.btnSaveDraft.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
            this.btnSaveDraft.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveDraft.FlatAppearance.BorderSize = 0;
            this.btnSaveDraft.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSaveDraft.ForeColor = System.Drawing.Color.White;
            this.btnSaveDraft.Location = new System.Drawing.Point(10, 530);
            this.btnSaveDraft.Name = "btnSaveDraft";
            this.btnSaveDraft.Size = new System.Drawing.Size(220, 42);
            this.btnSaveDraft.TabIndex = 11;
            this.btnSaveDraft.Text = "💾 حفظ مسودة بونصة";
            this.btnSaveDraft.UseVisualStyleBackColor = false;
            this.btnSaveDraft.Click += new System.EventHandler(this.BtnSaveDraft_Click);

            // dgvPending
            this.dgvPending.AllowUserToAddRows = false;
            this.dgvPending.AllowUserToDeleteRows = false;
            this.dgvPending.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPending.BackgroundColor = System.Drawing.Color.White;
            this.dgvPending.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvPending.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPending.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvPending.Location = new System.Drawing.Point(10, 10);
            this.dgvPending.Name = "dgvPending";
            this.dgvPending.ReadOnly = true;
            this.dgvPending.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPending.Size = new System.Drawing.Size(972, 240);
            this.dgvPending.TabIndex = 0;

            // btnSubmitApproval
            this.btnSubmitApproval.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnSubmitApproval.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmitApproval.FlatAppearance.BorderSize = 0;
            this.btnSubmitApproval.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSubmitApproval.ForeColor = System.Drawing.Color.White;
            this.btnSubmitApproval.Location = new System.Drawing.Point(10, 258);
            this.btnSubmitApproval.Name = "btnSubmitApproval";
            this.btnSubmitApproval.Size = new System.Drawing.Size(140, 34);
            this.btnSubmitApproval.TabIndex = 1;
            this.btnSubmitApproval.Text = "📤 إرسال للموافقة";
            this.btnSubmitApproval.UseVisualStyleBackColor = false;
            this.btnSubmitApproval.Click += new System.EventHandler(this.BtnSubmitApproval_Click);

            // btnApprove
            this.btnApprove.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
            this.btnApprove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApprove.FlatAppearance.BorderSize = 0;
            this.btnApprove.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnApprove.ForeColor = System.Drawing.Color.White;
            this.btnApprove.Location = new System.Drawing.Point(160, 258);
            this.btnApprove.Name = "btnApprove";
            this.btnApprove.Size = new System.Drawing.Size(110, 34);
            this.btnApprove.TabIndex = 2;
            this.btnApprove.Text = "✔ موافقة";
            this.btnApprove.UseVisualStyleBackColor = false;
            this.btnApprove.Click += new System.EventHandler(this.BtnApprove_Click);

            // dgvApproved
            this.dgvApproved.AllowUserToAddRows = false;
            this.dgvApproved.AllowUserToDeleteRows = false;
            this.dgvApproved.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvApproved.BackgroundColor = System.Drawing.Color.White;
            this.dgvApproved.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvApproved.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvApproved.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvApproved.Location = new System.Drawing.Point(10, 40);
            this.dgvApproved.Name = "dgvApproved";
            this.dgvApproved.ReadOnly = true;
            this.dgvApproved.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvApproved.Size = new System.Drawing.Size(972, 240);
            this.dgvApproved.TabIndex = 0;

            // btnPost
            this.btnPost.BackColor = System.Drawing.Color.FromArgb(155, 89, 182);
            this.btnPost.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPost.FlatAppearance.BorderSize = 0;
            this.btnPost.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPost.ForeColor = System.Drawing.Color.White;
            this.btnPost.Location = new System.Drawing.Point(10, 10);
            this.btnPost.Name = "btnPost";
            this.btnPost.Size = new System.Drawing.Size(110, 34);
            this.btnPost.TabIndex = 0;
            this.btnPost.Text = "🚀 ترحيل";
            this.btnPost.UseVisualStyleBackColor = false;
            this.btnPost.Click += new System.EventHandler(this.BtnPost_Click);

            // btnClose
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(149, 165, 166);
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(130, 10);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 34);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "✖ إغلاق";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // panTop
            this.panTop.Controls.Add(this.dgvPending);
            this.panTop.Controls.Add(this.btnSubmitApproval);
            this.panTop.Controls.Add(this.btnApprove);
            this.panTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panTop.Location = new System.Drawing.Point(3, 3);
            this.panTop.Name = "panTop";
            this.panTop.Padding = new System.Windows.Forms.Padding(10);
            this.panTop.Size = new System.Drawing.Size(986, 305);
            this.panTop.TabIndex = 0;

            // panBottom
            this.panBottom.Controls.Add(this.dgvApproved);
            this.panBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panBottom.Location = new System.Drawing.Point(3, 308);
            this.panBottom.Name = "panBottom";
            this.panBottom.Padding = new System.Windows.Forms.Padding(10);
            this.panBottom.Size = new System.Drawing.Size(986, 310);
            this.panBottom.TabIndex = 1;

            // panBtns
            this.panBtns.Controls.Add(this.btnPost);
            this.panBtns.Controls.Add(this.btnClose);
            this.panBtns.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panBtns.Location = new System.Drawing.Point(3, 618);
            this.panBtns.Name = "panBtns";
            this.panBtns.Padding = new System.Windows.Forms.Padding(10);
            this.panBtns.Size = new System.Drawing.Size(986, 55);
            this.panBtns.TabIndex = 2;

            // SupplierRebateForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Controls.Add(this.tabs);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(900, 650);
            this.Name = "SupplierRebateForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "واجهة البونصة (خصم الشركة)";

            this.tabs.ResumeLayout(false);
            this.tabCreate.ResumeLayout(false);
            this.tabCreate.PerformLayout();
            this.tabWorkflow.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudRebatePerUnit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrices)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPending)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvApproved)).EndInit();
            this.panTop.ResumeLayout(false);
            this.panBottom.ResumeLayout(false);
            this.panBtns.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
