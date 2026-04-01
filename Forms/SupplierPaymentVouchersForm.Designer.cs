namespace InventaPro.Forms
{
    partial class SupplierPaymentVouchersForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtVoucherNumber;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpVoucherDate;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbSupplier;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nudAmount;
        private System.Windows.Forms.Label lblProfitPercentage;
        private System.Windows.Forms.NumericUpDown nudProfitPercentage;
        private System.Windows.Forms.Label lblProfitAmount;
        private System.Windows.Forms.Label lblProfitAmountValue;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbPaymentMethod;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Label lblSupplierBalance;
        private System.Windows.Forms.Label lblTotalReturns;
        private System.Windows.Forms.Label lblTotalDiscounts;
        private System.Windows.Forms.Label lblSupplierReceiptNo;
        private System.Windows.Forms.TextBox txtSupplierReceiptNo;
        private System.Windows.Forms.Label lblTotalSupplierProfit;
        private System.Windows.Forms.ComboBox cmbFilterSupplier;
        private System.Windows.Forms.DateTimePicker dtpFilterFrom;
        private System.Windows.Forms.DateTimePicker dtpFilterTo;
        private System.Windows.Forms.Label lblFilterSupplier;
        private System.Windows.Forms.Label lblFilterFromDate;
        private System.Windows.Forms.Label lblFilterToDate;
        private System.Windows.Forms.DataGridView dgvVouchers;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabPayments;
        private System.Windows.Forms.TabPage tabDiscounts;
        private System.Windows.Forms.DataGridView dgvDiscountVouchers;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnClose;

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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtVoucherNumber = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpVoucherDate = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbSupplier = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.nudAmount = new System.Windows.Forms.NumericUpDown();
            this.lblProfitPercentage = new System.Windows.Forms.Label();
            this.nudProfitPercentage = new System.Windows.Forms.NumericUpDown();
            this.lblProfitAmount = new System.Windows.Forms.Label();
            this.lblProfitAmountValue = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbPaymentMethod = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.lblSupplierBalance = new System.Windows.Forms.Label();
            this.lblTotalReturns = new System.Windows.Forms.Label();
            this.lblTotalDiscounts = new System.Windows.Forms.Label();
            this.lblSupplierReceiptNo = new System.Windows.Forms.Label();
            this.txtSupplierReceiptNo = new System.Windows.Forms.TextBox();
            this.lblTotalSupplierProfit = new System.Windows.Forms.Label();
            this.cmbFilterSupplier = new System.Windows.Forms.ComboBox();
            this.dtpFilterFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpFilterTo = new System.Windows.Forms.DateTimePicker();
            this.lblFilterSupplier = new System.Windows.Forms.Label();
            this.lblFilterFromDate = new System.Windows.Forms.Label();
            this.lblFilterToDate = new System.Windows.Forms.Label();
            this.dgvVouchers = new System.Windows.Forms.DataGridView();
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabPayments = new System.Windows.Forms.TabPage();
            this.tabDiscounts = new System.Windows.Forms.TabPage();
            this.dgvDiscountVouchers = new System.Windows.Forms.DataGridView();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.panelTop.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAmount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudProfitPercentage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVouchers)).BeginInit();
            this.tabMain.SuspendLayout();
            this.tabPayments.SuspendLayout();
            this.tabDiscounts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiscountVouchers)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1230, 52);
            this.panelTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1230, 52);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "سندات الدفع للشركات";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtVoucherNumber);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.dtpVoucherDate);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.cmbSupplier);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.nudAmount);
            this.groupBox1.Controls.Add(this.lblProfitPercentage);
            this.groupBox1.Controls.Add(this.nudProfitPercentage);
            this.groupBox1.Controls.Add(this.lblProfitAmount);
            this.groupBox1.Controls.Add(this.lblProfitAmountValue);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.cmbPaymentMethod);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.txtNotes);
            this.groupBox1.Controls.Add(this.lblSupplierBalance);
            this.groupBox1.Controls.Add(this.lblTotalReturns);
            this.groupBox1.Controls.Add(this.lblTotalDiscounts);
            this.groupBox1.Controls.Add(this.lblSupplierReceiptNo);
            this.groupBox1.Controls.Add(this.txtSupplierReceiptNo);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.groupBox1.Location = new System.Drawing.Point(14, 14);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1195, 215);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "بيانات السند";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(1100, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 19);
            this.label1.TabIndex = 0;
            this.label1.Text = "رقم السند:";
            // 
            // txtVoucherNumber
            // 
            this.txtVoucherNumber.Location = new System.Drawing.Point(930, 22);
            this.txtVoucherNumber.Name = "txtVoucherNumber";
            this.txtVoucherNumber.ReadOnly = true;
            this.txtVoucherNumber.Size = new System.Drawing.Size(155, 25);
            this.txtVoucherNumber.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(850, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 19);
            this.label2.TabIndex = 2;
            this.label2.Text = "التاريخ:";
            // 
            // dtpVoucherDate
            // 
            this.dtpVoucherDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpVoucherDate.Location = new System.Drawing.Point(680, 22);
            this.dtpVoucherDate.Name = "dtpVoucherDate";
            this.dtpVoucherDate.RightToLeftLayout = true;
            this.dtpVoucherDate.Size = new System.Drawing.Size(155, 25);
            this.dtpVoucherDate.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(1100, 60);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 19);
            this.label3.TabIndex = 4;
            this.label3.Text = "الشركة:";
            // 
            // cmbSupplier
            // 
            this.cmbSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSupplier.FormattingEnabled = true;
            this.cmbSupplier.Location = new System.Drawing.Point(680, 57);
            this.cmbSupplier.Name = "cmbSupplier";
            this.cmbSupplier.Size = new System.Drawing.Size(405, 25);
            this.cmbSupplier.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(1100, 95);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(47, 19);
            this.label4.TabIndex = 6;
            this.label4.Text = "المبلغ:";
            // 
            // nudAmount
            // 
            this.nudAmount.Location = new System.Drawing.Point(930, 92);
            this.nudAmount.Maximum = new decimal(new int[] {
            999999999,
            0,
            0,
            0});
            this.nudAmount.Name = "nudAmount";
            this.nudAmount.Size = new System.Drawing.Size(155, 25);
            this.nudAmount.TabIndex = 7;
            this.nudAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nudAmount.ThousandsSeparator = true;
            this.nudAmount.ValueChanged += new System.EventHandler(this.nudAmount_ValueChanged);
            // 
            // lblProfitPercentage
            // 
            this.lblProfitPercentage.AutoSize = true;
            this.lblProfitPercentage.Location = new System.Drawing.Point(1100, 130);
            this.lblProfitPercentage.Name = "lblProfitPercentage";
            this.lblProfitPercentage.Size = new System.Drawing.Size(88, 19);
            this.lblProfitPercentage.TabIndex = 12;
            this.lblProfitPercentage.Text = "نسبة الربح %:";
            // 
            // nudProfitPercentage
            // 
            this.nudProfitPercentage.DecimalPlaces = 2;
            this.nudProfitPercentage.Location = new System.Drawing.Point(930, 127);
            this.nudProfitPercentage.Name = "nudProfitPercentage";
            this.nudProfitPercentage.Size = new System.Drawing.Size(155, 25);
            this.nudProfitPercentage.TabIndex = 13;
            this.nudProfitPercentage.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nudProfitPercentage.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
            this.nudProfitPercentage.ValueChanged += new System.EventHandler(this.nudProfitPercentage_ValueChanged);
            // 
            // lblProfitAmount
            // 
            this.lblProfitAmount.AutoSize = true;
            this.lblProfitAmount.Location = new System.Drawing.Point(850, 130);
            this.lblProfitAmount.Name = "lblProfitAmount";
            this.lblProfitAmount.Size = new System.Drawing.Size(70, 19);
            this.lblProfitAmount.TabIndex = 14;
            this.lblProfitAmount.Text = "مبلغ الربح:";
            // 
            // lblProfitAmountValue
            // 
            this.lblProfitAmountValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblProfitAmountValue.ForeColor = System.Drawing.Color.Green;
            this.lblProfitAmountValue.Location = new System.Drawing.Point(680, 127);
            this.lblProfitAmountValue.Name = "lblProfitAmountValue";
            this.lblProfitAmountValue.Size = new System.Drawing.Size(155, 22);
            this.lblProfitAmountValue.TabIndex = 15;
            this.lblProfitAmountValue.Text = "0.00 ريال";
            this.lblProfitAmountValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(850, 95);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(85, 19);
            this.label5.TabIndex = 8;
            this.label5.Text = "طريقة الدفع:";
            // 
            // cmbPaymentMethod
            // 
            this.cmbPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaymentMethod.FormattingEnabled = true;
            this.cmbPaymentMethod.Items.AddRange(new object[] {
            "نقدي",
            "شيك",
            "تحويل بنكي",
            "بطاقة ائتمان"});
            this.cmbPaymentMethod.Location = new System.Drawing.Point(680, 92);
            this.cmbPaymentMethod.Name = "cmbPaymentMethod";
            this.cmbPaymentMethod.Size = new System.Drawing.Size(155, 25);
            this.cmbPaymentMethod.TabIndex = 9;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(303, 85);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(66, 19);
            this.label6.TabIndex = 10;
            this.label6.Text = "ملاحظات:";
            // 
            // txtNotes
            // 
            this.txtNotes.Location = new System.Drawing.Point(18, 110);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(350, 100);
            this.txtNotes.TabIndex = 11;
            // 
            // lblSupplierBalance
            // 
            this.lblSupplierBalance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSupplierBalance.ForeColor = System.Drawing.Color.DarkRed;
            this.lblSupplierBalance.Location = new System.Drawing.Point(396, 60);
            this.lblSupplierBalance.Name = "lblSupplierBalance";
            this.lblSupplierBalance.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblSupplierBalance.Size = new System.Drawing.Size(269, 19);
            this.lblSupplierBalance.TabIndex = 16;
            this.lblSupplierBalance.Text = "المبلغ الآجل للشركة: -";
            // 
            // lblTotalReturns
            // 
            this.lblTotalReturns.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalReturns.ForeColor = System.Drawing.Color.OrangeRed;
            this.lblTotalReturns.Location = new System.Drawing.Point(396, 92);
            this.lblTotalReturns.Name = "lblTotalReturns";
            this.lblTotalReturns.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblTotalReturns.Size = new System.Drawing.Size(269, 19);
            this.lblTotalReturns.TabIndex = 17;
            this.lblTotalReturns.Text = "إجمالي المرتجعات: -";
            // 
            // lblTotalDiscounts
            // 
            this.lblTotalDiscounts.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalDiscounts.ForeColor = System.Drawing.Color.Blue;
            this.lblTotalDiscounts.Location = new System.Drawing.Point(392, 127);
            this.lblTotalDiscounts.Name = "lblTotalDiscounts";
            this.lblTotalDiscounts.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblTotalDiscounts.Size = new System.Drawing.Size(270, 19);
            this.lblTotalDiscounts.TabIndex = 18;
            this.lblTotalDiscounts.Text = "إجمالي الخصومات: -";
            this.lblTotalDiscounts.Click += new System.EventHandler(this.lblTotalDiscounts_Click);
            // 
            // lblSupplierReceiptNo
            // 
            this.lblSupplierReceiptNo.AutoSize = true;
            this.lblSupplierReceiptNo.Location = new System.Drawing.Point(491, 28);
            this.lblSupplierReceiptNo.Name = "lblSupplierReceiptNo";
            this.lblSupplierReceiptNo.Size = new System.Drawing.Size(168, 19);
            this.lblSupplierReceiptNo.TabIndex = 19;
            this.lblSupplierReceiptNo.Text = "رقم سند القبض من الشركة:";
            // 
            // txtSupplierReceiptNo
            // 
            this.txtSupplierReceiptNo.Location = new System.Drawing.Point(331, 25);
            this.txtSupplierReceiptNo.Name = "txtSupplierReceiptNo";
            this.txtSupplierReceiptNo.Size = new System.Drawing.Size(155, 25);
            this.txtSupplierReceiptNo.TabIndex = 20;
            // 
            // lblTotalSupplierProfit
            // 
            this.lblTotalSupplierProfit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotalSupplierProfit.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblTotalSupplierProfit.Location = new System.Drawing.Point(182, 241);
            this.lblTotalSupplierProfit.Name = "lblTotalSupplierProfit";
            this.lblTotalSupplierProfit.Size = new System.Drawing.Size(259, 15);
            this.lblTotalSupplierProfit.TabIndex = 21;
            this.lblTotalSupplierProfit.Text = "إجمالي الأرباح من هذه الشركة: -";
            // 
            // cmbFilterSupplier
            // 
            this.cmbFilterSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterSupplier.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.cmbFilterSupplier.Location = new System.Drawing.Point(930, 232);
            this.cmbFilterSupplier.Name = "cmbFilterSupplier";
            this.cmbFilterSupplier.Size = new System.Drawing.Size(200, 23);
            this.cmbFilterSupplier.TabIndex = 23;
            // 
            // dtpFilterFrom
            // 
            this.dtpFilterFrom.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.dtpFilterFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFilterFrom.Location = new System.Drawing.Point(720, 232);
            this.dtpFilterFrom.Name = "dtpFilterFrom";
            this.dtpFilterFrom.RightToLeftLayout = true;
            this.dtpFilterFrom.Size = new System.Drawing.Size(110, 24);
            this.dtpFilterFrom.TabIndex = 25;
            // 
            // dtpFilterTo
            // 
            this.dtpFilterTo.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.dtpFilterTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFilterTo.Location = new System.Drawing.Point(500, 232);
            this.dtpFilterTo.Name = "dtpFilterTo";
            this.dtpFilterTo.RightToLeftLayout = true;
            this.dtpFilterTo.Size = new System.Drawing.Size(110, 24);
            this.dtpFilterTo.TabIndex = 27;
            // 
            // lblFilterSupplier
            // 
            this.lblFilterSupplier.AutoSize = true;
            this.lblFilterSupplier.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            this.lblFilterSupplier.Location = new System.Drawing.Point(1135, 235);
            this.lblFilterSupplier.Name = "lblFilterSupplier";
            this.lblFilterSupplier.Size = new System.Drawing.Size(47, 17);
            this.lblFilterSupplier.TabIndex = 22;
            this.lblFilterSupplier.Text = "الشركة:";
            // 
            // lblFilterFromDate
            // 
            this.lblFilterFromDate.AutoSize = true;
            this.lblFilterFromDate.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            this.lblFilterFromDate.Location = new System.Drawing.Point(830, 235);
            this.lblFilterFromDate.Name = "lblFilterFromDate";
            this.lblFilterFromDate.Size = new System.Drawing.Size(58, 17);
            this.lblFilterFromDate.TabIndex = 24;
            this.lblFilterFromDate.Text = "من تاريخ:";
            // 
            // lblFilterToDate
            // 
            this.lblFilterToDate.AutoSize = true;
            this.lblFilterToDate.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            this.lblFilterToDate.Location = new System.Drawing.Point(610, 235);
            this.lblFilterToDate.Name = "lblFilterToDate";
            this.lblFilterToDate.Size = new System.Drawing.Size(59, 17);
            this.lblFilterToDate.TabIndex = 26;
            this.lblFilterToDate.Text = "إلى تاريخ:";
            // 
            // dgvVouchers
            // 
            this.dgvVouchers.AllowUserToAddRows = false;
            this.dgvVouchers.AllowUserToDeleteRows = false;
            this.dgvVouchers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVouchers.BackgroundColor = System.Drawing.Color.White;
            this.dgvVouchers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVouchers.Location = new System.Drawing.Point(14, 270);
            this.dgvVouchers.MultiSelect = false;
            this.dgvVouchers.Name = "dgvVouchers";
            this.dgvVouchers.ReadOnly = true;
            this.dgvVouchers.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvVouchers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvVouchers.Size = new System.Drawing.Size(1195, 260);
            this.dgvVouchers.TabIndex = 2;
            this.dgvVouchers.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvVouchers_CellDoubleClick);
            // 
            // tabMain
            // 
            this.tabMain.Controls.Add(this.tabPayments);
            this.tabMain.Controls.Add(this.tabDiscounts);
            this.tabMain.Location = new System.Drawing.Point(0, 52);
            this.tabMain.Name = "tabMain";
            this.tabMain.RightToLeftLayout = true;
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(1230, 565);
            this.tabMain.TabIndex = 8;
            this.tabMain.SelectedIndexChanged += new System.EventHandler(this.tabMain_SelectedIndexChanged);
            // 
            // tabPayments
            // 
            this.tabPayments.Controls.Add(this.groupBox1);
            this.tabPayments.Controls.Add(this.dgvVouchers);
            this.tabPayments.Controls.Add(this.lblFilterSupplier);
            this.tabPayments.Controls.Add(this.cmbFilterSupplier);
            this.tabPayments.Controls.Add(this.lblFilterFromDate);
            this.tabPayments.Controls.Add(this.dtpFilterFrom);
            this.tabPayments.Controls.Add(this.lblFilterToDate);
            this.tabPayments.Controls.Add(this.dtpFilterTo);
            this.tabPayments.Controls.Add(this.lblTotalSupplierProfit);
            this.tabPayments.Location = new System.Drawing.Point(4, 22);
            this.tabPayments.Name = "tabPayments";
            this.tabPayments.Padding = new System.Windows.Forms.Padding(3);
            this.tabPayments.Size = new System.Drawing.Size(1222, 539);
            this.tabPayments.TabIndex = 0;
            this.tabPayments.Text = "سندات الدفع";
            this.tabPayments.UseVisualStyleBackColor = true;
            // 
            // tabDiscounts
            // 
            this.tabDiscounts.Controls.Add(this.dgvDiscountVouchers);
            this.tabDiscounts.Location = new System.Drawing.Point(4, 22);
            this.tabDiscounts.Name = "tabDiscounts";
            this.tabDiscounts.Padding = new System.Windows.Forms.Padding(3);
            this.tabDiscounts.Size = new System.Drawing.Size(1222, 539);
            this.tabDiscounts.TabIndex = 1;
            this.tabDiscounts.Text = "سندات الخصم";
            this.tabDiscounts.UseVisualStyleBackColor = true;
            // 
            // dgvDiscountVouchers
            // 
            this.dgvDiscountVouchers.AllowUserToAddRows = false;
            this.dgvDiscountVouchers.AllowUserToDeleteRows = false;
            this.dgvDiscountVouchers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDiscountVouchers.BackgroundColor = System.Drawing.Color.White;
            this.dgvDiscountVouchers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDiscountVouchers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDiscountVouchers.Location = new System.Drawing.Point(3, 3);
            this.dgvDiscountVouchers.MultiSelect = false;
            this.dgvDiscountVouchers.Name = "dgvDiscountVouchers";
            this.dgvDiscountVouchers.ReadOnly = true;
            this.dgvDiscountVouchers.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvDiscountVouchers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDiscountVouchers.Size = new System.Drawing.Size(1216, 533);
            this.dgvDiscountVouchers.TabIndex = 0;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(259, 619);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(111, 35);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "حفظ";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnNew
            // 
            this.btnNew.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNew.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnNew.ForeColor = System.Drawing.Color.White;
            this.btnNew.Location = new System.Drawing.Point(142, 619);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(111, 35);
            this.btnNew.TabIndex = 4;
            this.btnNew.Text = "جديد";
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrint.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnPrint.ForeColor = System.Drawing.Color.White;
            this.btnPrint.Location = new System.Drawing.Point(17, 619);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(111, 35);
            this.btnPrint.TabIndex = 6;
            this.btnPrint.Text = "طباعة";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Gray;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(1107, 619);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(111, 35);
            this.btnClose.TabIndex = 7;
            this.btnClose.Text = "إغلاق";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // SupplierPaymentVouchersForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1230, 677);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.btnNew);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.panelTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "SupplierPaymentVouchersForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "سندات الدفع للشركات";
            this.Load += new System.EventHandler(this.SupplierPaymentVouchersForm_Load);
            this.panelTop.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAmount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudProfitPercentage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVouchers)).EndInit();
            this.tabMain.ResumeLayout(false);
            this.tabPayments.ResumeLayout(false);
            this.tabPayments.PerformLayout();
            this.tabDiscounts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiscountVouchers)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
