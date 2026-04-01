namespace InventaPro.Forms
{
    partial class SalesForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelInvoice;
        private System.Windows.Forms.TableLayoutPanel tableInvoiceInfo;
        private System.Windows.Forms.Label lblInvoiceNumber;
        private System.Windows.Forms.TextBox txtInvoiceNumber;
        private System.Windows.Forms.Label lblInvoiceDate;
        private System.Windows.Forms.DateTimePicker dtpInvoiceDate;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.ComboBox cmbSupplier;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.ComboBox cmbCustomer;
        private System.Windows.Forms.Panel panelItems;
        private System.Windows.Forms.TableLayoutPanel tableItemInput;
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.ComboBox cmbProduct;
        private System.Windows.Forms.Label lblUnit;
        private System.Windows.Forms.ComboBox cmbUnit;
        private System.Windows.Forms.Label lblPriceCategory;
        private System.Windows.Forms.ComboBox cmbPriceCategory;
        private System.Windows.Forms.Label lblUnitPrice;
        private System.Windows.Forms.NumericUpDown nudUnitPrice;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.NumericUpDown nudQuantity;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.Button btnRemoveItem;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.Label lab;
        private System.Windows.Forms.DataGridView dgvItems;
        private System.Windows.Forms.Panel panelTotals;
        private System.Windows.Forms.TableLayoutPanel tableTotals;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.NumericUpDown nudTotal;
        private System.Windows.Forms.Label lblDiscount;
        private System.Windows.Forms.NumericUpDown nudDiscount;
        private System.Windows.Forms.Label lblNet;
        private System.Windows.Forms.NumericUpDown nudNet;
        private System.Windows.Forms.Label lblPaid;
        private System.Windows.Forms.NumericUpDown nudPaid;
        private System.Windows.Forms.Label lblChange;
        private System.Windows.Forms.Label lblPaymentType;
        private System.Windows.Forms.ComboBox cmbPaymentType;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Label lblCustomerBalance;
        private System.Windows.Forms.Label lblConsumeSource;
        private System.Windows.Forms.ComboBox cmbConsumeSource;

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
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelInvoice = new System.Windows.Forms.Panel();
            this.tableInvoiceInfo = new System.Windows.Forms.TableLayoutPanel();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.cmbSupplier = new System.Windows.Forms.ComboBox();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.cmbCustomer = new System.Windows.Forms.ComboBox();
            this.lblCustomerBalance = new System.Windows.Forms.Label();
            this.lblInvoiceDate = new System.Windows.Forms.Label();
            this.dtpInvoiceDate = new System.Windows.Forms.DateTimePicker();
            this.lblInvoiceNumber = new System.Windows.Forms.Label();
            this.txtInvoiceNumber = new System.Windows.Forms.TextBox();
            this.tableItemInput = new System.Windows.Forms.TableLayoutPanel();
            this.lblProduct = new System.Windows.Forms.Label();
            this.lblPriceCategory = new System.Windows.Forms.Label();
            this.lblUnit = new System.Windows.Forms.Label();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.lblUnitPrice = new System.Windows.Forms.Label();
            this.cmbProduct = new System.Windows.Forms.ComboBox();
            this.cmbPriceCategory = new System.Windows.Forms.ComboBox();
            this.cmbUnit = new System.Windows.Forms.ComboBox();
            this.nudQuantity = new System.Windows.Forms.NumericUpDown();
            this.nudUnitPrice = new System.Windows.Forms.NumericUpDown();
            this.btnAddItem = new System.Windows.Forms.Button();
            this.btnRemoveItem = new System.Windows.Forms.Button();
            this.lblStock = new System.Windows.Forms.Label();
            this.lblConsumeSource = new System.Windows.Forms.Label();
            this.cmbConsumeSource = new System.Windows.Forms.ComboBox();
            this.tableTotals = new System.Windows.Forms.TableLayoutPanel();
            this.lblTotal = new System.Windows.Forms.Label();
            this.nudTotal = new System.Windows.Forms.NumericUpDown();
            this.lblPaid = new System.Windows.Forms.Label();
            this.nudPaid = new System.Windows.Forms.NumericUpDown();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.lblNet = new System.Windows.Forms.Label();
            this.nudNet = new System.Windows.Forms.NumericUpDown();
            this.lblChange = new System.Windows.Forms.Label();
            this.lblPaymentType = new System.Windows.Forms.Label();
            this.cmbPaymentType = new System.Windows.Forms.ComboBox();
            this.panelItems = new System.Windows.Forms.Panel();
            this.dgvItems = new System.Windows.Forms.DataGridView();
            this.lab = new System.Windows.Forms.Label();
            this.panelTotals = new System.Windows.Forms.Panel();
            this.nudDiscount = new System.Windows.Forms.NumericUpDown();
            this.lblDiscount = new System.Windows.Forms.Label();
            this.panelTop.SuspendLayout();
            this.panelInvoice.SuspendLayout();
            this.tableInvoiceInfo.SuspendLayout();
            this.tableItemInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUnitPrice)).BeginInit();
            this.tableTotals.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTotal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPaid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNet)).BeginInit();
            this.panelItems.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).BeginInit();
            this.panelTotals.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDiscount)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1321, 60);
            this.panelTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1321, 60);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "🛒 نقطة البيع - POS";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelInvoice
            // 
            this.panelInvoice.BackColor = System.Drawing.Color.White;
            this.panelInvoice.Controls.Add(this.tableInvoiceInfo);
            this.panelInvoice.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelInvoice.Location = new System.Drawing.Point(0, 60);
            this.panelInvoice.Name = "panelInvoice";
            this.panelInvoice.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);
            this.panelInvoice.Size = new System.Drawing.Size(1321, 80);
            this.panelInvoice.TabIndex = 1;
            // 
            // tableInvoiceInfo
            // 
            this.tableInvoiceInfo.ColumnCount = 8;
            this.tableInvoiceInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8F));
            this.tableInvoiceInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17F));
            this.tableInvoiceInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8F));
            this.tableInvoiceInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17F));
            this.tableInvoiceInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8F));
            this.tableInvoiceInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17F));
            this.tableInvoiceInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8F));
            this.tableInvoiceInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17F));
            this.tableInvoiceInfo.Controls.Add(this.lblSupplier, 0, 0);
            this.tableInvoiceInfo.Controls.Add(this.cmbSupplier, 1, 0);
            this.tableInvoiceInfo.Controls.Add(this.lblCustomer, 2, 0);
            this.tableInvoiceInfo.Controls.Add(this.cmbCustomer, 3, 0);
            this.tableInvoiceInfo.Controls.Add(this.lblCustomerBalance, 3, 1);
            this.tableInvoiceInfo.Controls.Add(this.lblInvoiceDate, 4, 0);
            this.tableInvoiceInfo.Controls.Add(this.dtpInvoiceDate, 5, 0);
            this.tableInvoiceInfo.Controls.Add(this.lblInvoiceNumber, 6, 0);
            this.tableInvoiceInfo.Controls.Add(this.txtInvoiceNumber, 7, 0);
            this.tableInvoiceInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableInvoiceInfo.Location = new System.Drawing.Point(20, 10);
            this.tableInvoiceInfo.Name = "tableInvoiceInfo";
            this.tableInvoiceInfo.RowCount = 2;
            this.tableInvoiceInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.tableInvoiceInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableInvoiceInfo.Size = new System.Drawing.Size(1281, 60);
            this.tableInvoiceInfo.TabIndex = 0;
            // 
            // lblSupplier
            // 
            this.lblSupplier.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSupplier.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSupplier.Location = new System.Drawing.Point(1182, 0);
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.Size = new System.Drawing.Size(96, 42);
            this.lblSupplier.TabIndex = 0;
            this.lblSupplier.Text = "🏢 الشركة:";
            this.lblSupplier.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbSupplier
            // 
            this.cmbSupplier.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbSupplier.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbSupplier.Location = new System.Drawing.Point(965, 15);
            this.cmbSupplier.Margin = new System.Windows.Forms.Padding(3, 15, 3, 3);
            this.cmbSupplier.Name = "cmbSupplier";
            this.cmbSupplier.Size = new System.Drawing.Size(211, 28);
            this.cmbSupplier.TabIndex = 1;
            this.cmbSupplier.SelectedIndexChanged += new System.EventHandler(this.cmbSupplier_SelectedIndexChanged);
            // 
            // lblCustomer
            // 
            this.lblCustomer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCustomer.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCustomer.Location = new System.Drawing.Point(863, 0);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(96, 42);
            this.lblCustomer.TabIndex = 2;
            this.lblCustomer.Text = "👤 العميل:";
            this.lblCustomer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbCustomer
            // 
            this.cmbCustomer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbCustomer.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbCustomer.Location = new System.Drawing.Point(646, 15);
            this.cmbCustomer.Margin = new System.Windows.Forms.Padding(3, 15, 3, 3);
            this.cmbCustomer.Name = "cmbCustomer";
            this.cmbCustomer.Size = new System.Drawing.Size(211, 28);
            this.cmbCustomer.TabIndex = 2;
            this.cmbCustomer.SelectedIndexChanged += new System.EventHandler(this.cmbCustomer_SelectedIndexChanged);
            // 
            // lblCustomerBalance
            // 
            this.lblCustomerBalance.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCustomerBalance.ForeColor = System.Drawing.Color.Red;
            this.lblCustomerBalance.Location = new System.Drawing.Point(646, 42);
            this.lblCustomerBalance.Name = "lblCustomerBalance";
            this.lblCustomerBalance.Size = new System.Drawing.Size(211, 18);
            this.lblCustomerBalance.TabIndex = 8;
            this.lblCustomerBalance.Text = "الرصيد: -";
            this.lblCustomerBalance.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblInvoiceDate
            // 
            this.lblInvoiceDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInvoiceDate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblInvoiceDate.Location = new System.Drawing.Point(544, 0);
            this.lblInvoiceDate.Name = "lblInvoiceDate";
            this.lblInvoiceDate.Size = new System.Drawing.Size(96, 42);
            this.lblInvoiceDate.TabIndex = 4;
            this.lblInvoiceDate.Text = "📅 التاريخ:";
            this.lblInvoiceDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpInvoiceDate
            // 
            this.dtpInvoiceDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpInvoiceDate.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dtpInvoiceDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpInvoiceDate.Location = new System.Drawing.Point(327, 15);
            this.dtpInvoiceDate.Margin = new System.Windows.Forms.Padding(3, 15, 3, 3);
            this.dtpInvoiceDate.Name = "dtpInvoiceDate";
            this.dtpInvoiceDate.Size = new System.Drawing.Size(211, 27);
            this.dtpInvoiceDate.TabIndex = 3;
            // 
            // lblInvoiceNumber
            // 
            this.lblInvoiceNumber.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInvoiceNumber.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblInvoiceNumber.Location = new System.Drawing.Point(225, 0);
            this.lblInvoiceNumber.Name = "lblInvoiceNumber";
            this.lblInvoiceNumber.Size = new System.Drawing.Size(96, 42);
            this.lblInvoiceNumber.TabIndex = 6;
            this.lblInvoiceNumber.Text = "🔢 الفاتورة:";
            this.lblInvoiceNumber.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtInvoiceNumber
            // 
            this.txtInvoiceNumber.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtInvoiceNumber.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtInvoiceNumber.Location = new System.Drawing.Point(3, 15);
            this.txtInvoiceNumber.Margin = new System.Windows.Forms.Padding(3, 15, 3, 3);
            this.txtInvoiceNumber.Name = "txtInvoiceNumber";
            this.txtInvoiceNumber.ReadOnly = true;
            this.txtInvoiceNumber.Size = new System.Drawing.Size(216, 27);
            this.txtInvoiceNumber.TabIndex = 12;
            this.txtInvoiceNumber.TabStop = false;
            // 
            // tableItemInput
            // 
            this.tableItemInput.BackColor = System.Drawing.Color.White;
            this.tableItemInput.ColumnCount = 7;
            this.tableItemInput.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableItemInput.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tableItemInput.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableItemInput.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableItemInput.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableItemInput.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tableItemInput.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tableItemInput.Controls.Add(this.lblProduct, 0, 0);
            this.tableItemInput.Controls.Add(this.lblPriceCategory, 1, 0);
            this.tableItemInput.Controls.Add(this.lblUnit, 2, 0);
            this.tableItemInput.Controls.Add(this.lblQuantity, 3, 0);
            this.tableItemInput.Controls.Add(this.lblUnitPrice, 4, 0);
            this.tableItemInput.Controls.Add(this.cmbProduct, 0, 1);
            this.tableItemInput.Controls.Add(this.cmbPriceCategory, 1, 1);
            this.tableItemInput.Controls.Add(this.cmbUnit, 2, 1);
            this.tableItemInput.Controls.Add(this.nudQuantity, 3, 1);
            this.tableItemInput.Controls.Add(this.nudUnitPrice, 4, 1);
            this.tableItemInput.Controls.Add(this.btnAddItem, 5, 1);
            this.tableItemInput.Controls.Add(this.btnRemoveItem, 6, 1);
            this.tableItemInput.Controls.Add(this.lblStock, 0, 2);
            this.tableItemInput.Controls.Add(this.lblConsumeSource, 4, 2);
            this.tableItemInput.Controls.Add(this.cmbConsumeSource, 5, 2);
            this.tableItemInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableItemInput.Location = new System.Drawing.Point(20, 20);
            this.tableItemInput.Name = "tableItemInput";
            this.tableItemInput.RowCount = 3;
            this.tableItemInput.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableItemInput.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableItemInput.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableItemInput.Size = new System.Drawing.Size(1281, 93);
            this.tableItemInput.TabIndex = 0;
            // 
            // lblProduct
            // 
            this.lblProduct.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblProduct.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblProduct.Location = new System.Drawing.Point(964, 0);
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.Size = new System.Drawing.Size(314, 25);
            this.lblProduct.TabIndex = 0;
            this.lblProduct.Text = "📦 المنتج:";
            this.lblProduct.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPriceCategory
            // 
            this.lblPriceCategory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPriceCategory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPriceCategory.Location = new System.Drawing.Point(772, 0);
            this.lblPriceCategory.Name = "lblPriceCategory";
            this.lblPriceCategory.Size = new System.Drawing.Size(186, 25);
            this.lblPriceCategory.TabIndex = 2;
            this.lblPriceCategory.Text = "🏷️ فئة السعر:";
            this.lblPriceCategory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblUnit
            // 
            this.lblUnit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblUnit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUnit.Location = new System.Drawing.Point(644, 0);
            this.lblUnit.Name = "lblUnit";
            this.lblUnit.Size = new System.Drawing.Size(122, 25);
            this.lblUnit.TabIndex = 4;
            this.lblUnit.Text = "⚖️ الوحدة:";
            this.lblUnit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblQuantity
            // 
            this.lblQuantity.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblQuantity.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblQuantity.Location = new System.Drawing.Point(516, 0);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(122, 25);
            this.lblQuantity.TabIndex = 6;
            this.lblQuantity.Text = "🔢 الكمية:";
            this.lblQuantity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblUnitPrice
            // 
            this.lblUnitPrice.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblUnitPrice.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUnitPrice.Location = new System.Drawing.Point(388, 0);
            this.lblUnitPrice.Name = "lblUnitPrice";
            this.lblUnitPrice.Size = new System.Drawing.Size(122, 25);
            this.lblUnitPrice.TabIndex = 8;
            this.lblUnitPrice.Text = "💰 السعر:";
            this.lblUnitPrice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbProduct
            // 
            this.cmbProduct.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbProduct.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbProduct.Location = new System.Drawing.Point(964, 28);
            this.cmbProduct.Name = "cmbProduct";
            this.cmbProduct.Size = new System.Drawing.Size(314, 28);
            this.cmbProduct.TabIndex = 1;
            this.cmbProduct.SelectedIndexChanged += new System.EventHandler(this.cmbProduct_SelectedIndexChanged);
            // 
            // cmbPriceCategory
            // 
            this.cmbPriceCategory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbPriceCategory.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbPriceCategory.Location = new System.Drawing.Point(772, 28);
            this.cmbPriceCategory.Name = "cmbPriceCategory";
            this.cmbPriceCategory.Size = new System.Drawing.Size(186, 28);
            this.cmbPriceCategory.TabIndex = 2;
            this.cmbPriceCategory.SelectedIndexChanged += new System.EventHandler(this.cmbPriceCategory_SelectedIndexChanged);
            // 
            // cmbUnit
            // 
            this.cmbUnit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbUnit.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbUnit.Location = new System.Drawing.Point(644, 28);
            this.cmbUnit.Name = "cmbUnit";
            this.cmbUnit.Size = new System.Drawing.Size(122, 28);
            this.cmbUnit.TabIndex = 3;
            this.cmbUnit.SelectedIndexChanged += new System.EventHandler(this.cmbUnit_SelectedIndexChanged);
            // 
            // nudQuantity
            // 
            this.nudQuantity.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudQuantity.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.nudQuantity.Location = new System.Drawing.Point(516, 28);
            this.nudQuantity.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudQuantity.Name = "nudQuantity";
            this.nudQuantity.Size = new System.Drawing.Size(122, 27);
            this.nudQuantity.TabIndex = 4;
            this.nudQuantity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudQuantity.ValueChanged += new System.EventHandler(this.nudQuantity_ValueChanged);
            // 
            // nudUnitPrice
            // 
            this.nudUnitPrice.DecimalPlaces = 2;
            this.nudUnitPrice.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudUnitPrice.Enabled = false;
            this.nudUnitPrice.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.nudUnitPrice.Location = new System.Drawing.Point(388, 28);
            this.nudUnitPrice.Maximum = new decimal(new int[] {
            999999999,
            0,
            0,
            0});
            this.nudUnitPrice.Name = "nudUnitPrice";
            this.nudUnitPrice.Size = new System.Drawing.Size(122, 27);
            this.nudUnitPrice.TabIndex = 9;
            this.nudUnitPrice.TabStop = false;
            // 
            // btnAddItem
            // 
            this.btnAddItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnAddItem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAddItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddItem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAddItem.ForeColor = System.Drawing.Color.White;
            this.btnAddItem.Location = new System.Drawing.Point(196, 28);
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.Size = new System.Drawing.Size(186, 34);
            this.btnAddItem.TabIndex = 10;
            this.btnAddItem.Text = "➕ إضافة (F3)";
            this.btnAddItem.UseVisualStyleBackColor = false;
            this.btnAddItem.Click += new System.EventHandler(this.btnAddItem_Click);
            // 
            // btnRemoveItem
            // 
            this.btnRemoveItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnRemoveItem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRemoveItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveItem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRemoveItem.ForeColor = System.Drawing.Color.White;
            this.btnRemoveItem.Location = new System.Drawing.Point(3, 28);
            this.btnRemoveItem.Name = "btnRemoveItem";
            this.btnRemoveItem.Size = new System.Drawing.Size(187, 34);
            this.btnRemoveItem.TabIndex = 11;
            this.btnRemoveItem.Text = "🗑️ حذف (Del)";
            this.btnRemoveItem.UseVisualStyleBackColor = false;
            this.btnRemoveItem.Click += new System.EventHandler(this.btnRemoveItem_Click);
            // 
            // lblStock
            // 
            this.lblStock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStock.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStock.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblStock.Location = new System.Drawing.Point(964, 65);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(314, 28);
            this.lblStock.TabIndex = 12;
            this.lblStock.Text = "المخزون: -";
            this.lblStock.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblConsumeSource
            // 
            this.lblConsumeSource.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblConsumeSource.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblConsumeSource.Location = new System.Drawing.Point(388, 65);
            this.lblConsumeSource.Name = "lblConsumeSource";
            this.lblConsumeSource.Size = new System.Drawing.Size(122, 28);
            this.lblConsumeSource.TabIndex = 8;
            this.lblConsumeSource.Text = "مصدر الكمية:";
            this.lblConsumeSource.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbConsumeSource
            // 
            this.cmbConsumeSource.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbConsumeSource.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbConsumeSource.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbConsumeSource.Location = new System.Drawing.Point(196, 68);
            this.cmbConsumeSource.Name = "cmbConsumeSource";
            this.cmbConsumeSource.Size = new System.Drawing.Size(186, 23);
            this.cmbConsumeSource.TabIndex = 7;
            // 
            // tableTotals
            // 
            this.tableTotals.ColumnCount = 6;
            this.tableTotals.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tableTotals.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableTotals.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tableTotals.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableTotals.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tableTotals.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tableTotals.Controls.Add(this.lblTotal, 0, 0);
            this.tableTotals.Controls.Add(this.nudTotal, 1, 0);
            this.tableTotals.Controls.Add(this.lblPaid, 2, 0);
            this.tableTotals.Controls.Add(this.nudPaid, 3, 0);
            this.tableTotals.Controls.Add(this.btnNew, 4, 0);
            this.tableTotals.Controls.Add(this.btnSave, 5, 0);
            this.tableTotals.Controls.Add(this.lblNet, 0, 1);
            this.tableTotals.Controls.Add(this.nudNet, 1, 1);
            this.tableTotals.Controls.Add(this.lblChange, 3, 1);
            this.tableTotals.Controls.Add(this.lblPaymentType, 0, 2);
            this.tableTotals.Controls.Add(this.cmbPaymentType, 1, 2);
            this.tableTotals.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableTotals.Location = new System.Drawing.Point(20, 10);
            this.tableTotals.Name = "tableTotals";
            this.tableTotals.RowCount = 3;
            this.tableTotals.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tableTotals.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tableTotals.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.tableTotals.Size = new System.Drawing.Size(1281, 130);
            this.tableTotals.TabIndex = 0;
            // 
            // lblTotal
            // 
            this.lblTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(1092, 0);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(186, 43);
            this.lblTotal.TabIndex = 0;
            this.lblTotal.Text = "الإجمالي:";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudTotal
            // 
            this.nudTotal.DecimalPlaces = 2;
            this.nudTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudTotal.Enabled = false;
            this.nudTotal.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.nudTotal.Location = new System.Drawing.Point(836, 3);
            this.nudTotal.Maximum = new decimal(new int[] {
            999999999,
            0,
            0,
            0});
            this.nudTotal.Name = "nudTotal";
            this.nudTotal.Size = new System.Drawing.Size(250, 32);
            this.nudTotal.TabIndex = 1;
            // 
            // lblPaid
            // 
            this.lblPaid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPaid.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPaid.Location = new System.Drawing.Point(644, 0);
            this.lblPaid.Name = "lblPaid";
            this.lblPaid.Size = new System.Drawing.Size(186, 43);
            this.lblPaid.TabIndex = 2;
            this.lblPaid.Text = "المدفوع:";
            this.lblPaid.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudPaid
            // 
            this.nudPaid.DecimalPlaces = 2;
            this.nudPaid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudPaid.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.nudPaid.Location = new System.Drawing.Point(388, 3);
            this.nudPaid.Maximum = new decimal(new int[] {
            999999999,
            0,
            0,
            0});
            this.nudPaid.Name = "nudPaid";
            this.nudPaid.Size = new System.Drawing.Size(250, 32);
            this.nudPaid.TabIndex = 3;
            // 
            // btnNew
            // 
            this.btnNew.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnNew.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNew.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnNew.ForeColor = System.Drawing.Color.White;
            this.btnNew.Location = new System.Drawing.Point(196, 3);
            this.btnNew.Name = "btnNew";
            this.tableTotals.SetRowSpan(this.btnNew, 2);
            this.btnNew.Size = new System.Drawing.Size(186, 80);
            this.btnNew.TabIndex = 4;
            this.btnNew.Text = "➕ جديد (F10)";
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnSave.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(3, 3);
            this.btnSave.Name = "btnSave";
            this.tableTotals.SetRowSpan(this.btnSave, 2);
            this.btnSave.Size = new System.Drawing.Size(187, 80);
            this.btnSave.TabIndex = 5;
            this.btnSave.Text = "💾 حفظ (F9)";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lblNet
            // 
            this.lblNet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNet.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblNet.Location = new System.Drawing.Point(1092, 43);
            this.lblNet.Name = "lblNet";
            this.lblNet.Size = new System.Drawing.Size(186, 43);
            this.lblNet.TabIndex = 6;
            this.lblNet.Text = "الصافي:";
            this.lblNet.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudNet
            // 
            this.nudNet.DecimalPlaces = 2;
            this.nudNet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudNet.Enabled = false;
            this.nudNet.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.nudNet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.nudNet.Location = new System.Drawing.Point(836, 46);
            this.nudNet.Maximum = new decimal(new int[] {
            999999999,
            0,
            0,
            0});
            this.nudNet.Name = "nudNet";
            this.nudNet.Size = new System.Drawing.Size(250, 32);
            this.nudNet.TabIndex = 7;
            // 
            // lblChange
            // 
            this.lblChange.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblChange.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblChange.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.lblChange.Location = new System.Drawing.Point(388, 43);
            this.lblChange.Name = "lblChange";
            this.lblChange.Size = new System.Drawing.Size(250, 43);
            this.lblChange.TabIndex = 8;
            this.lblChange.Text = "الباقي: 0.00";
            this.lblChange.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPaymentType
            // 
            this.lblPaymentType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPaymentType.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPaymentType.Location = new System.Drawing.Point(1092, 86);
            this.lblPaymentType.Name = "lblPaymentType";
            this.lblPaymentType.Size = new System.Drawing.Size(186, 44);
            this.lblPaymentType.TabIndex = 9;
            this.lblPaymentType.Text = "طريقة الدفع:";
            this.lblPaymentType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbPaymentType
            // 
            this.cmbPaymentType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbPaymentType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaymentType.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cmbPaymentType.FormattingEnabled = true;
            this.cmbPaymentType.Items.AddRange(new object[] {
            "نقدي",
            "آجل",
            "جزئي"});
            this.cmbPaymentType.Location = new System.Drawing.Point(836, 89);
            this.cmbPaymentType.Name = "cmbPaymentType";
            this.cmbPaymentType.Size = new System.Drawing.Size(250, 29);
            this.cmbPaymentType.TabIndex = 10;
            // 
            // panelItems
            // 
            this.panelItems.BackColor = System.Drawing.Color.White;
            this.panelItems.Controls.Add(this.dgvItems);
            this.panelItems.Controls.Add(this.tableItemInput);
            this.panelItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelItems.Location = new System.Drawing.Point(0, 140);
            this.panelItems.Name = "panelItems";
            this.panelItems.Padding = new System.Windows.Forms.Padding(20);
            this.panelItems.Size = new System.Drawing.Size(1321, 402);
            this.panelItems.TabIndex = 2;
            this.panelItems.Paint += new System.Windows.Forms.PaintEventHandler(this.panelItems_Paint);
            // 
            // dgvItems
            // 
            this.dgvItems.BackgroundColor = System.Drawing.Color.White;
            this.dgvItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvItems.Location = new System.Drawing.Point(20, 113);
            this.dgvItems.Name = "dgvItems";
            this.dgvItems.ReadOnly = true;
            this.dgvItems.RowHeadersWidth = 51;
            this.dgvItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvItems.Size = new System.Drawing.Size(1281, 269);
            this.dgvItems.TabIndex = 9;
            // 
            // lab
            // 
            this.lab.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lab.Location = new System.Drawing.Point(0, 0);
            this.lab.Name = "lab";
            this.lab.Size = new System.Drawing.Size(10, 10);
            this.lab.TabIndex = 13;
            this.lab.Visible = false;
            // 
            // panelTotals
            // 
            this.panelTotals.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.panelTotals.Controls.Add(this.tableTotals);
            this.panelTotals.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelTotals.Location = new System.Drawing.Point(0, 542);
            this.panelTotals.Name = "panelTotals";
            this.panelTotals.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);
            this.panelTotals.Size = new System.Drawing.Size(1321, 150);
            this.panelTotals.TabIndex = 3;
            // 
            // nudDiscount
            // 
            this.nudDiscount.Location = new System.Drawing.Point(0, 0);
            this.nudDiscount.Name = "nudDiscount";
            this.nudDiscount.Size = new System.Drawing.Size(120, 20);
            this.nudDiscount.TabIndex = 0;
            // 
            // lblDiscount
            // 
            this.lblDiscount.Location = new System.Drawing.Point(0, 0);
            this.lblDiscount.Name = "lblDiscount";
            this.lblDiscount.Size = new System.Drawing.Size(100, 23);
            this.lblDiscount.TabIndex = 0;
            // 
            // SalesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1321, 692);
            this.Controls.Add(this.panelItems);
            this.Controls.Add(this.panelTotals);
            this.Controls.Add(this.panelInvoice);
            this.Controls.Add(this.panelTop);
            this.KeyPreview = true;
            this.Name = "SalesForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "نقطة البيع - InventaPro";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.SalesForm_Load);
            this.panelTop.ResumeLayout(false);
            this.panelInvoice.ResumeLayout(false);
            this.tableInvoiceInfo.ResumeLayout(false);
            this.tableInvoiceInfo.PerformLayout();
            this.tableItemInput.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUnitPrice)).EndInit();
            this.tableTotals.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudTotal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPaid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNet)).EndInit();
            this.panelItems.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
            this.panelTotals.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudDiscount)).EndInit();
            this.ResumeLayout(false);

        }

    }
}
