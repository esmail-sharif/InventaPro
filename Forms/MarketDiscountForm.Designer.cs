namespace InventaPro.Forms
{
    partial class MarketDiscountForm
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
            this.pnlMain = new System.Windows.Forms.Panel();
            this.lblAvailQtyInfo = new System.Windows.Forms.Label();
            this.cmbProduct = new System.Windows.Forms.ComboBox();
            this.lblUnit = new System.Windows.Forms.Label();
            this.cmbUnit = new System.Windows.Forms.ComboBox();
            this.dgvInvoiceItems = new System.Windows.Forms.DataGridView();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.lblAmount = new System.Windows.Forms.Label();
            this.nudAmount = new System.Windows.Forms.NumericUpDown();
            this.lblCust = new System.Windows.Forms.Label();
            this.lblCustDiff = new System.Windows.Forms.Label();
            this.lblSupp = new System.Windows.Forms.Label();
            this.lblSuppDiff = new System.Windows.Forms.Label();
            this.lblNewSale = new System.Windows.Forms.Label();
            this.nudNewSalePrice = new System.Windows.Forms.NumericUpDown();
            this.lblOldSale = new System.Windows.Forms.Label();
            this.nudOldSalePrice = new System.Windows.Forms.NumericUpDown();
            this.lblNewPur = new System.Windows.Forms.Label();
            this.nudNewPurPrice = new System.Windows.Forms.NumericUpDown();
            this.lblOldPur = new System.Windows.Forms.Label();
            this.nudOldPurPrice = new System.Windows.Forms.NumericUpDown();
            this.lblQty = new System.Windows.Forms.Label();
            this.nudQty = new System.Windows.Forms.NumericUpDown();
            this.lblSelectedUnit = new System.Windows.Forms.Label();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.cmbSupplier = new System.Windows.Forms.ComboBox();
            this.lblInvoice = new System.Windows.Forms.Label();
            this.cmbInvoice = new System.Windows.Forms.ComboBox();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.cmbCustomer = new System.Windows.Forms.ComboBox();
            this.pnlButtons = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInvoiceItems)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAmount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNewSalePrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudOldSalePrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNewPurPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudOldPurPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQty)).BeginInit();
            this.pnlButtons.SuspendLayout();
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
            this.lblTitle.Size = new System.Drawing.Size(1071, 50);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "خصم على البضاعة في السوق";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlMain
            // 
            this.pnlMain.AutoScroll = true;
            this.pnlMain.Controls.Add(this.lblAvailQtyInfo);
            this.pnlMain.Controls.Add(this.cmbProduct);
            this.pnlMain.Controls.Add(this.lblUnit);
            this.pnlMain.Controls.Add(this.cmbUnit);
            this.pnlMain.Controls.Add(this.dgvInvoiceItems);
            this.pnlMain.Controls.Add(this.lblNotes);
            this.pnlMain.Controls.Add(this.txtNotes);
            this.pnlMain.Controls.Add(this.lblAmount);
            this.pnlMain.Controls.Add(this.nudAmount);
            this.pnlMain.Controls.Add(this.lblCust);
            this.pnlMain.Controls.Add(this.lblCustDiff);
            this.pnlMain.Controls.Add(this.lblSupp);
            this.pnlMain.Controls.Add(this.lblSuppDiff);
            this.pnlMain.Controls.Add(this.lblNewSale);
            this.pnlMain.Controls.Add(this.nudNewSalePrice);
            this.pnlMain.Controls.Add(this.lblOldSale);
            this.pnlMain.Controls.Add(this.nudOldSalePrice);
            this.pnlMain.Controls.Add(this.lblNewPur);
            this.pnlMain.Controls.Add(this.nudNewPurPrice);
            this.pnlMain.Controls.Add(this.lblOldPur);
            this.pnlMain.Controls.Add(this.nudOldPurPrice);
            this.pnlMain.Controls.Add(this.lblQty);
            this.pnlMain.Controls.Add(this.nudQty);
            this.pnlMain.Controls.Add(this.lblSelectedUnit);
            this.pnlMain.Controls.Add(this.lblSupplier);
            this.pnlMain.Controls.Add(this.cmbSupplier);
            this.pnlMain.Controls.Add(this.lblInvoice);
            this.pnlMain.Controls.Add(this.cmbInvoice);
            this.pnlMain.Controls.Add(this.lblCustomer);
            this.pnlMain.Controls.Add(this.cmbCustomer);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 50);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(1071, 600);
            this.pnlMain.TabIndex = 1;
            // 
            // lblAvailQtyInfo
            // 
            this.lblAvailQtyInfo.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblAvailQtyInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAvailQtyInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.lblAvailQtyInfo.Location = new System.Drawing.Point(696, 362);
            this.lblAvailQtyInfo.Name = "lblAvailQtyInfo";
            this.lblAvailQtyInfo.Size = new System.Drawing.Size(305, 26);
            this.lblAvailQtyInfo.TabIndex = 33;
            this.lblAvailQtyInfo.Text = "الكمية المتاحة: 0";
            // 
            // cmbProduct
            // 
            this.cmbProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProduct.Location = new System.Drawing.Point(102, 190);
            this.cmbProduct.Name = "cmbProduct";
            this.cmbProduct.Size = new System.Drawing.Size(580, 25);
            this.cmbProduct.TabIndex = 31;
            this.cmbProduct.Visible = false;
            // 
            // lblUnit
            // 
            this.lblUnit.AutoSize = true;
            this.lblUnit.Location = new System.Drawing.Point(599, 389);
            this.lblUnit.Name = "lblUnit";
            this.lblUnit.Size = new System.Drawing.Size(50, 19);
            this.lblUnit.TabIndex = 34;
            this.lblUnit.Text = "الوحدة:";
            // 
            // cmbUnit
            // 
            this.cmbUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUnit.Location = new System.Drawing.Point(429, 387);
            this.cmbUnit.Name = "cmbUnit";
            this.cmbUnit.Size = new System.Drawing.Size(150, 25);
            this.cmbUnit.TabIndex = 32;
            this.cmbUnit.SelectedIndexChanged += new System.EventHandler(this.cmbUnit_SelectedIndexChanged);
            // 
            // dgvInvoiceItems
            // 
            this.dgvInvoiceItems.AllowUserToAddRows = false;
            this.dgvInvoiceItems.AllowUserToDeleteRows = false;
            this.dgvInvoiceItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvInvoiceItems.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            this.dgvInvoiceItems.BackgroundColor = System.Drawing.Color.White;
            this.dgvInvoiceItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInvoiceItems.Location = new System.Drawing.Point(12, 142);
            this.dgvInvoiceItems.MultiSelect = false;
            this.dgvInvoiceItems.Name = "dgvInvoiceItems";
            this.dgvInvoiceItems.ReadOnly = true;
            this.dgvInvoiceItems.RowHeadersVisible = false;
            this.dgvInvoiceItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvInvoiceItems.Size = new System.Drawing.Size(1047, 202);
            this.dgvInvoiceItems.TabIndex = 7;
            this.dgvInvoiceItems.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvInvoiceItems_CellClick);
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Location = new System.Drawing.Point(965, 537);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(66, 19);
            this.lblNotes.TabIndex = 25;
            this.lblNotes.Text = "ملاحظات:";
            // 
            // txtNotes
            // 
            this.txtNotes.Location = new System.Drawing.Point(374, 537);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(580, 60);
            this.txtNotes.TabIndex = 26;
            // 
            // lblAmount
            // 
            this.lblAmount.AutoSize = true;
            this.lblAmount.Location = new System.Drawing.Point(510, 507);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(118, 19);
            this.lblAmount.TabIndex = 23;
            this.lblAmount.Text = "مبلغ الخصم (ريال):";
            // 
            // nudAmount
            // 
            this.nudAmount.DecimalPlaces = 2;
            this.nudAmount.Enabled = false;
            this.nudAmount.Location = new System.Drawing.Point(340, 505);
            this.nudAmount.Maximum = new decimal(new int[] {
            999999999,
            0,
            0,
            0});
            this.nudAmount.Name = "nudAmount";
            this.nudAmount.Size = new System.Drawing.Size(150, 25);
            this.nudAmount.TabIndex = 24;
            // 
            // lblCust
            // 
            this.lblCust.AutoSize = true;
            this.lblCust.Location = new System.Drawing.Point(680, 504);
            this.lblCust.Name = "lblCust";
            this.lblCust.Size = new System.Drawing.Size(143, 19);
            this.lblCust.TabIndex = 21;
            this.lblCust.Text = "خصم العميل (فرق بيع):";
            // 
            // lblCustDiff
            // 
            this.lblCustDiff.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCustDiff.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblCustDiff.Location = new System.Drawing.Point(510, 504);
            this.lblCustDiff.Name = "lblCustDiff";
            this.lblCustDiff.Size = new System.Drawing.Size(150, 22);
            this.lblCustDiff.TabIndex = 22;
            this.lblCustDiff.Text = "0";
            this.lblCustDiff.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSupp
            // 
            this.lblSupp.AutoSize = true;
            this.lblSupp.Location = new System.Drawing.Point(880, 504);
            this.lblSupp.Name = "lblSupp";
            this.lblSupp.Size = new System.Drawing.Size(151, 19);
            this.lblSupp.TabIndex = 19;
            this.lblSupp.Text = "خصم الشركة (فرق شراء):";
            // 
            // lblSuppDiff
            // 
            this.lblSuppDiff.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSuppDiff.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblSuppDiff.Location = new System.Drawing.Point(710, 504);
            this.lblSuppDiff.Name = "lblSuppDiff";
            this.lblSuppDiff.Size = new System.Drawing.Size(150, 22);
            this.lblSuppDiff.TabIndex = 20;
            this.lblSuppDiff.Text = "0";
            this.lblSuppDiff.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblNewSale
            // 
            this.lblNewSale.AutoSize = true;
            this.lblNewSale.Location = new System.Drawing.Point(599, 464);
            this.lblNewSale.Name = "lblNewSale";
            this.lblNewSale.Size = new System.Drawing.Size(109, 19);
            this.lblNewSale.TabIndex = 17;
            this.lblNewSale.Text = "سعر البيع الجديد:";
            // 
            // nudNewSalePrice
            // 
            this.nudNewSalePrice.DecimalPlaces = 2;
            this.nudNewSalePrice.Location = new System.Drawing.Point(429, 462);
            this.nudNewSalePrice.Maximum = new decimal(new int[] {
            999999999,
            0,
            0,
            0});
            this.nudNewSalePrice.Name = "nudNewSalePrice";
            this.nudNewSalePrice.Size = new System.Drawing.Size(150, 25);
            this.nudNewSalePrice.TabIndex = 18;
            this.nudNewSalePrice.ValueChanged += new System.EventHandler(this.RecalcDiffs_Handler);
            // 
            // lblOldSale
            // 
            this.lblOldSale.AutoSize = true;
            this.lblOldSale.Location = new System.Drawing.Point(892, 464);
            this.lblOldSale.Name = "lblOldSale";
            this.lblOldSale.Size = new System.Drawing.Size(109, 19);
            this.lblOldSale.TabIndex = 15;
            this.lblOldSale.Text = "سعر البيع القديم:";
            // 
            // nudOldSalePrice
            // 
            this.nudOldSalePrice.DecimalPlaces = 2;
            this.nudOldSalePrice.Enabled = false;
            this.nudOldSalePrice.Location = new System.Drawing.Point(722, 462);
            this.nudOldSalePrice.Maximum = new decimal(new int[] {
            999999999,
            0,
            0,
            0});
            this.nudOldSalePrice.Name = "nudOldSalePrice";
            this.nudOldSalePrice.Size = new System.Drawing.Size(150, 25);
            this.nudOldSalePrice.TabIndex = 16;
            this.nudOldSalePrice.ValueChanged += new System.EventHandler(this.RecalcDiffs_Handler);
            // 
            // lblNewPur
            // 
            this.lblNewPur.AutoSize = true;
            this.lblNewPur.Location = new System.Drawing.Point(598, 429);
            this.lblNewPur.Name = "lblNewPur";
            this.lblNewPur.Size = new System.Drawing.Size(117, 19);
            this.lblNewPur.TabIndex = 13;
            this.lblNewPur.Text = "سعر الشراء الجديد:";
            // 
            // nudNewPurPrice
            // 
            this.nudNewPurPrice.DecimalPlaces = 2;
            this.nudNewPurPrice.Location = new System.Drawing.Point(429, 427);
            this.nudNewPurPrice.Maximum = new decimal(new int[] {
            999999999,
            0,
            0,
            0});
            this.nudNewPurPrice.Name = "nudNewPurPrice";
            this.nudNewPurPrice.Size = new System.Drawing.Size(150, 25);
            this.nudNewPurPrice.TabIndex = 14;
            this.nudNewPurPrice.ValueChanged += new System.EventHandler(this.RecalcDiffs_Handler);
            // 
            // lblOldPur
            // 
            this.lblOldPur.AutoSize = true;
            this.lblOldPur.Location = new System.Drawing.Point(892, 429);
            this.lblOldPur.Name = "lblOldPur";
            this.lblOldPur.Size = new System.Drawing.Size(117, 19);
            this.lblOldPur.TabIndex = 11;
            this.lblOldPur.Text = "سعر الشراء القديم:";
            // 
            // nudOldPurPrice
            // 
            this.nudOldPurPrice.DecimalPlaces = 2;
            this.nudOldPurPrice.Enabled = false;
            this.nudOldPurPrice.Location = new System.Drawing.Point(721, 427);
            this.nudOldPurPrice.Maximum = new decimal(new int[] {
            999999999,
            0,
            0,
            0});
            this.nudOldPurPrice.Name = "nudOldPurPrice";
            this.nudOldPurPrice.Size = new System.Drawing.Size(150, 25);
            this.nudOldPurPrice.TabIndex = 12;
            this.nudOldPurPrice.ValueChanged += new System.EventHandler(this.RecalcDiffs_Handler);
            // 
            // lblQty
            // 
            this.lblQty.AutoSize = true;
            this.lblQty.Location = new System.Drawing.Point(892, 389);
            this.lblQty.Name = "lblQty";
            this.lblQty.Size = new System.Drawing.Size(48, 19);
            this.lblQty.TabIndex = 9;
            this.lblQty.Text = "الكمية:";
            // 
            // nudQty
            // 
            this.nudQty.Location = new System.Drawing.Point(722, 387);
            this.nudQty.Maximum = new decimal(new int[] {
            9999999,
            0,
            0,
            0});
            this.nudQty.Name = "nudQty";
            this.nudQty.Size = new System.Drawing.Size(150, 25);
            this.nudQty.TabIndex = 10;
            this.nudQty.ValueChanged += new System.EventHandler(this.RecalcDiffs_Handler);
            // 
            // lblSelectedUnit
            // 
            this.lblSelectedUnit.AutoSize = true;
            this.lblSelectedUnit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSelectedUnit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.lblSelectedUnit.Location = new System.Drawing.Point(694, 347);
            this.lblSelectedUnit.Name = "lblSelectedUnit";
            this.lblSelectedUnit.Size = new System.Drawing.Size(0, 15);
            this.lblSelectedUnit.TabIndex = 30;
            // 
            // lblSupplier
            // 
            this.lblSupplier.AutoSize = true;
            this.lblSupplier.Location = new System.Drawing.Point(892, 65);
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.Size = new System.Drawing.Size(51, 19);
            this.lblSupplier.TabIndex = 5;
            this.lblSupplier.Text = "الشركة:";
            // 
            // cmbSupplier
            // 
            this.cmbSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSupplier.Location = new System.Drawing.Point(416, 63);
            this.cmbSupplier.Name = "cmbSupplier";
            this.cmbSupplier.Size = new System.Drawing.Size(456, 25);
            this.cmbSupplier.TabIndex = 4;
            this.cmbSupplier.SelectedIndexChanged += new System.EventHandler(this.cmbSupplier_SelectedIndexChanged);
            // 
            // lblInvoice
            // 
            this.lblInvoice.AutoSize = true;
            this.lblInvoice.Location = new System.Drawing.Point(892, 106);
            this.lblInvoice.Name = "lblInvoice";
            this.lblInvoice.Size = new System.Drawing.Size(78, 19);
            this.lblInvoice.TabIndex = 3;
            this.lblInvoice.Text = "فاتورة البيع:";
            // 
            // cmbInvoice
            // 
            this.cmbInvoice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInvoice.Location = new System.Drawing.Point(416, 104);
            this.cmbInvoice.Name = "cmbInvoice";
            this.cmbInvoice.Size = new System.Drawing.Size(456, 25);
            this.cmbInvoice.TabIndex = 6;
            this.cmbInvoice.SelectedIndexChanged += new System.EventHandler(this.cmbInvoice_SelectedIndexChanged);
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Location = new System.Drawing.Point(892, 23);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(51, 19);
            this.lblCustomer.TabIndex = 1;
            this.lblCustomer.Text = "العميل:";
            // 
            // cmbCustomer
            // 
            this.cmbCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCustomer.Location = new System.Drawing.Point(416, 21);
            this.cmbCustomer.Name = "cmbCustomer";
            this.cmbCustomer.Size = new System.Drawing.Size(456, 25);
            this.cmbCustomer.TabIndex = 2;
            this.cmbCustomer.SelectedIndexChanged += new System.EventHandler(this.cmbCustomer_SelectedIndexChanged);
            // 
            // pnlButtons
            // 
            this.pnlButtons.Controls.Add(this.btnSave);
            this.pnlButtons.Controls.Add(this.btnClose);
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlButtons.Location = new System.Drawing.Point(0, 650);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Size = new System.Drawing.Size(1071, 60);
            this.pnlButtons.TabIndex = 2;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(120, 12);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(180, 35);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "حفظ وترحيل القيد";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Gray;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(20, 12);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 35);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "إغلاق";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // MarketDiscountForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1071, 710);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlButtons);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "MarketDiscountForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "خصم على البضاعة في السوق";
            this.Load += new System.EventHandler(this.MarketDiscountForm_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInvoiceItems)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAmount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNewSalePrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudOldSalePrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNewPurPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudOldPurPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQty)).EndInit();
            this.pnlButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlButtons;
        private System.Windows.Forms.ComboBox cmbCustomer;
        private System.Windows.Forms.ComboBox cmbSupplier;
        private System.Windows.Forms.ComboBox cmbInvoice;
        private System.Windows.Forms.DataGridView dgvInvoiceItems;
        private System.Windows.Forms.NumericUpDown nudQty;
        private System.Windows.Forms.NumericUpDown nudOldPurPrice;
        private System.Windows.Forms.NumericUpDown nudNewPurPrice;
        private System.Windows.Forms.NumericUpDown nudOldSalePrice;
        private System.Windows.Forms.NumericUpDown nudNewSalePrice;
        private System.Windows.Forms.Label lblSuppDiff;
        private System.Windows.Forms.Label lblCustDiff;
        private System.Windows.Forms.NumericUpDown nudAmount;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.Label lblInvoice;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.Label lblOldPur;
        private System.Windows.Forms.Label lblNewPur;
        private System.Windows.Forms.Label lblOldSale;
        private System.Windows.Forms.Label lblNewSale;
        private System.Windows.Forms.Label lblSelectedUnit;
        private System.Windows.Forms.Label lblSupp;
        private System.Windows.Forms.Label lblCust;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.Label lblUnit;
        private System.Windows.Forms.ComboBox cmbUnit;
        private System.Windows.Forms.ComboBox cmbProduct;
        private System.Windows.Forms.Label lblAvailQtyInfo;
    }
}
