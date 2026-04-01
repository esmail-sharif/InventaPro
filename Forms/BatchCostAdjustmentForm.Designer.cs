using System;
using System.Drawing;
using System.Windows.Forms;

namespace InventaPro.Forms
{
    partial class BatchCostAdjustmentForm
    {
        private System.ComponentModel.IContainer components = null;
        private TabControl tabControl;
        private TabPage tabDraft;
        private TabPage tabApproval;
        private TabPage tabPost;
        private ComboBox cmbProduct;
        private DataGridView dgvLayers;
        private NumericUpDown nudNewCost;
        private ComboBox cmbSalePriceScope;
        private CheckBox chkUpdateAllPrices;
        private Panel pnlAllPrices;
        private NumericUpDown nudWholesaleOfWholesale;
        private NumericUpDown nudWholesale;
        private NumericUpDown nudRetail;
        private Label lblOldCost;
        private NumericUpDown nudOldCost;
        private Label lblRemainingQty;
        private NumericUpDown nudRemainingQty;
        private NumericUpDown nudOldWholesaleOfWholesale;
        private NumericUpDown nudOldWholesale;
        private NumericUpDown nudOldRetail;
        private Label lblWholesaleOfWholesale;
        private Label lblWholesale;
        private Label lblRetail;
        private Label lblImpactInv;
        private Label lblImpactCogs;
        private Label lblLayerInfo;
        private Label lblVoucher;
        private TextBox txtVoucherNumber;
        private Button btnSaveDraft;
        private Button btnSubmitApproval;
        private DataGridView dgvPending;
        private DataGridView dgvApproved;
        private DataGridView dgvPosted;
        private Button btnApprove;
        private Button btnReject;
        private Button btnPost;
        private Button btnReverse;
        private Button btnClose;
        private Panel panelTop;
        private Label lblTitle;
        private Panel panApproval;
        private Panel panPost;
        private Label lblSupplier;
        private ComboBox cmbSupplier;
        private Label lblProduct;
        private Label lblLayer;
        private Label lblNewCost;
        private Label lblScope;
        private Label lblInv;
        private Label lblCogs;
        private Label lblPosted;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabDraft = new System.Windows.Forms.TabPage();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.cmbSupplier = new System.Windows.Forms.ComboBox();
            this.lblProduct = new System.Windows.Forms.Label();
            this.cmbProduct = new System.Windows.Forms.ComboBox();
            this.lblLayer = new System.Windows.Forms.Label();
            this.dgvLayers = new System.Windows.Forms.DataGridView();
            this.lblLayerInfo = new System.Windows.Forms.Label();
            this.lblRemainingQty = new System.Windows.Forms.Label();
            this.nudRemainingQty = new System.Windows.Forms.NumericUpDown();
            this.lblOldCost = new System.Windows.Forms.Label();
            this.nudOldCost = new System.Windows.Forms.NumericUpDown();
            this.lblNewCost = new System.Windows.Forms.Label();
            this.nudNewCost = new System.Windows.Forms.NumericUpDown();
            this.lblScope = new System.Windows.Forms.Label();
            this.cmbSalePriceScope = new System.Windows.Forms.ComboBox();
            this.chkUpdateAllPrices = new System.Windows.Forms.CheckBox();
            this.pnlAllPrices = new System.Windows.Forms.Panel();
            this.lblRetail = new System.Windows.Forms.Label();
            this.nudOldRetail = new System.Windows.Forms.NumericUpDown();
            this.nudRetail = new System.Windows.Forms.NumericUpDown();
            this.lblWholesale = new System.Windows.Forms.Label();
            this.nudOldWholesale = new System.Windows.Forms.NumericUpDown();
            this.nudWholesale = new System.Windows.Forms.NumericUpDown();
            this.lblWholesaleOfWholesale = new System.Windows.Forms.Label();
            this.nudOldWholesaleOfWholesale = new System.Windows.Forms.NumericUpDown();
            this.nudWholesaleOfWholesale = new System.Windows.Forms.NumericUpDown();
            this.lblInv = new System.Windows.Forms.Label();
            this.lblImpactInv = new System.Windows.Forms.Label();
            this.lblCogs = new System.Windows.Forms.Label();
            this.lblImpactCogs = new System.Windows.Forms.Label();
            this.lblVoucher = new System.Windows.Forms.Label();
            this.txtVoucherNumber = new System.Windows.Forms.TextBox();
            this.btnSaveDraft = new System.Windows.Forms.Button();
            this.tabApproval = new System.Windows.Forms.TabPage();
            this.panApproval = new System.Windows.Forms.Panel();
            this.btnReject = new System.Windows.Forms.Button();
            this.btnApprove = new System.Windows.Forms.Button();
            this.btnSubmitApproval = new System.Windows.Forms.Button();
            this.dgvPending = new System.Windows.Forms.DataGridView();
            this.tabPost = new System.Windows.Forms.TabPage();
            this.panPost = new System.Windows.Forms.Panel();
            this.btnReverse = new System.Windows.Forms.Button();
            this.dgvPosted = new System.Windows.Forms.DataGridView();
            this.lblPosted = new System.Windows.Forms.Label();
            this.btnPost = new System.Windows.Forms.Button();
            this.dgvApproved = new System.Windows.Forms.DataGridView();
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tabControl.SuspendLayout();
            this.tabDraft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLayers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRemainingQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudOldCost)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNewCost)).BeginInit();
            this.pnlAllPrices.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudOldRetail)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRetail)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudOldWholesale)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudWholesale)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudOldWholesaleOfWholesale)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudWholesaleOfWholesale)).BeginInit();
            this.tabApproval.SuspendLayout();
            this.panApproval.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPending)).BeginInit();
            this.tabPost.SuspendLayout();
            this.panPost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPosted)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvApproved)).BeginInit();
            this.panelTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabDraft);
            this.tabControl.Controls.Add(this.tabApproval);
            this.tabControl.Controls.Add(this.tabPost);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tabControl.Location = new System.Drawing.Point(0, 50);
            this.tabControl.Name = "tabControl";
            this.tabControl.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.tabControl.RightToLeftLayout = true;
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(913, 719);
            this.tabControl.TabIndex = 0;
            // 
            // tabDraft
            // 
            this.tabDraft.AutoScroll = true;
            this.tabDraft.Controls.Add(this.btnClose);
            this.tabDraft.Controls.Add(this.lblSupplier);
            this.tabDraft.Controls.Add(this.cmbSupplier);
            this.tabDraft.Controls.Add(this.lblProduct);
            this.tabDraft.Controls.Add(this.cmbProduct);
            this.tabDraft.Controls.Add(this.lblLayer);
            this.tabDraft.Controls.Add(this.dgvLayers);
            this.tabDraft.Controls.Add(this.lblLayerInfo);
            this.tabDraft.Controls.Add(this.lblRemainingQty);
            this.tabDraft.Controls.Add(this.nudRemainingQty);
            this.tabDraft.Controls.Add(this.lblOldCost);
            this.tabDraft.Controls.Add(this.nudOldCost);
            this.tabDraft.Controls.Add(this.lblNewCost);
            this.tabDraft.Controls.Add(this.nudNewCost);
            this.tabDraft.Controls.Add(this.lblScope);
            this.tabDraft.Controls.Add(this.cmbSalePriceScope);
            this.tabDraft.Controls.Add(this.chkUpdateAllPrices);
            this.tabDraft.Controls.Add(this.pnlAllPrices);
            this.tabDraft.Controls.Add(this.lblInv);
            this.tabDraft.Controls.Add(this.lblImpactInv);
            this.tabDraft.Controls.Add(this.lblCogs);
            this.tabDraft.Controls.Add(this.lblImpactCogs);
            this.tabDraft.Controls.Add(this.lblVoucher);
            this.tabDraft.Controls.Add(this.txtVoucherNumber);
            this.tabDraft.Controls.Add(this.btnSaveDraft);
            this.tabDraft.Location = new System.Drawing.Point(4, 26);
            this.tabDraft.Name = "tabDraft";
            this.tabDraft.Size = new System.Drawing.Size(905, 689);
            this.tabDraft.TabIndex = 0;
            this.tabDraft.Text = "إنشاء مسودة";
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Location = new System.Drawing.Point(62, 650);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(120, 36);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "إغلاق";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblSupplier
            // 
            this.lblSupplier.AutoSize = true;
            this.lblSupplier.Location = new System.Drawing.Point(750, 20);
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.Size = new System.Drawing.Size(51, 19);
            this.lblSupplier.TabIndex = 0;
            this.lblSupplier.Text = "الشركة:";
            // 
            // cmbSupplier
            // 
            this.cmbSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSupplier.Location = new System.Drawing.Point(380, 18);
            this.cmbSupplier.Name = "cmbSupplier";
            this.cmbSupplier.Size = new System.Drawing.Size(350, 25);
            this.cmbSupplier.TabIndex = 0;
            // 
            // lblProduct
            // 
            this.lblProduct.AutoSize = true;
            this.lblProduct.Location = new System.Drawing.Point(750, 52);
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.Size = new System.Drawing.Size(120, 19);
            this.lblProduct.TabIndex = 1;
            this.lblProduct.Text = "المنتج (من المخزن):";
            // 
            // cmbProduct
            // 
            this.cmbProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProduct.Location = new System.Drawing.Point(380, 50);
            this.cmbProduct.Name = "cmbProduct";
            this.cmbProduct.Size = new System.Drawing.Size(350, 25);
            this.cmbProduct.TabIndex = 1;
            // 
            // lblLayer
            // 
            this.lblLayer.AutoSize = true;
            this.lblLayer.Location = new System.Drawing.Point(750, 84);
            this.lblLayer.Name = "lblLayer";
            this.lblLayer.Size = new System.Drawing.Size(125, 19);
            this.lblLayer.TabIndex = 2;
            this.lblLayer.Text = "اختر الدفعة للتعديل:";
            // 
            // dgvLayers
            // 
            this.dgvLayers.AllowUserToAddRows = false;
            this.dgvLayers.AllowUserToDeleteRows = false;
            this.dgvLayers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLayers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLayers.Location = new System.Drawing.Point(20, 110);
            this.dgvLayers.MultiSelect = false;
            this.dgvLayers.Name = "dgvLayers";
            this.dgvLayers.ReadOnly = true;
            this.dgvLayers.RowHeadersVisible = false;
            this.dgvLayers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLayers.Size = new System.Drawing.Size(850, 150);
            this.dgvLayers.TabIndex = 2;
            // 
            // lblLayerInfo
            // 
            this.lblLayerInfo.ForeColor = System.Drawing.Color.Gray;
            this.lblLayerInfo.Location = new System.Drawing.Point(20, 265);
            this.lblLayerInfo.Name = "lblLayerInfo";
            this.lblLayerInfo.Size = new System.Drawing.Size(850, 22);
            this.lblLayerInfo.TabIndex = 3;
            this.lblLayerInfo.Text = "اختر طبقة من الجدول لعرض التفاصيل";
            // 
            // lblRemainingQty
            // 
            this.lblRemainingQty.AutoSize = true;
            this.lblRemainingQty.Location = new System.Drawing.Point(750, 295);
            this.lblRemainingQty.Name = "lblRemainingQty";
            this.lblRemainingQty.Size = new System.Drawing.Size(98, 19);
            this.lblRemainingQty.TabIndex = 4;
            this.lblRemainingQty.Text = "الكمية المتبقية:";
            // 
            // nudRemainingQty
            // 
            this.nudRemainingQty.Enabled = false;
            this.nudRemainingQty.Location = new System.Drawing.Point(580, 293);
            this.nudRemainingQty.Maximum = new decimal(new int[] {
            9999999,
            0,
            0,
            0});
            this.nudRemainingQty.Name = "nudRemainingQty";
            this.nudRemainingQty.Size = new System.Drawing.Size(150, 25);
            this.nudRemainingQty.TabIndex = 3;
            // 
            // lblOldCost
            // 
            this.lblOldCost.AutoSize = true;
            this.lblOldCost.Location = new System.Drawing.Point(750, 327);
            this.lblOldCost.Name = "lblOldCost";
            this.lblOldCost.Size = new System.Drawing.Size(94, 19);
            this.lblOldCost.TabIndex = 5;
            this.lblOldCost.Text = "التكلفة الحالية:";
            // 
            // nudOldCost
            // 
            this.nudOldCost.DecimalPlaces = 2;
            this.nudOldCost.Enabled = false;
            this.nudOldCost.Location = new System.Drawing.Point(580, 325);
            this.nudOldCost.Maximum = new decimal(new int[] {
            999999999,
            0,
            0,
            0});
            this.nudOldCost.Name = "nudOldCost";
            this.nudOldCost.Size = new System.Drawing.Size(150, 25);
            this.nudOldCost.TabIndex = 4;
            // 
            // lblNewCost
            // 
            this.lblNewCost.AutoSize = true;
            this.lblNewCost.Location = new System.Drawing.Point(450, 327);
            this.lblNewCost.Name = "lblNewCost";
            this.lblNewCost.Size = new System.Drawing.Size(99, 19);
            this.lblNewCost.TabIndex = 6;
            this.lblNewCost.Text = "التكلفة الجديدة:";
            // 
            // nudNewCost
            // 
            this.nudNewCost.DecimalPlaces = 2;
            this.nudNewCost.Location = new System.Drawing.Point(280, 325);
            this.nudNewCost.Maximum = new decimal(new int[] {
            999999999,
            0,
            0,
            0});
            this.nudNewCost.Name = "nudNewCost";
            this.nudNewCost.Size = new System.Drawing.Size(150, 25);
            this.nudNewCost.TabIndex = 5;
            // 
            // lblScope
            // 
            this.lblScope.AutoSize = true;
            this.lblScope.Location = new System.Drawing.Point(750, 359);
            this.lblScope.Name = "lblScope";
            this.lblScope.Size = new System.Drawing.Size(140, 19);
            this.lblScope.TabIndex = 9;
            this.lblScope.Text = "تطبيق سعر البيع على:";
            this.lblScope.Visible = false;
            // 
            // cmbSalePriceScope
            // 
            this.cmbSalePriceScope.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSalePriceScope.Items.AddRange(new object[] {
            "الدفعة المحددة فقط",
            "كل الدفعات (جميع وحدات المنتج)"});
            this.cmbSalePriceScope.Location = new System.Drawing.Point(480, 357);
            this.cmbSalePriceScope.Name = "cmbSalePriceScope";
            this.cmbSalePriceScope.Size = new System.Drawing.Size(250, 25);
            this.cmbSalePriceScope.TabIndex = 8;
            this.cmbSalePriceScope.Visible = false;
            // 
            // chkUpdateAllPrices
            // 
            this.chkUpdateAllPrices.AutoSize = true;
            this.chkUpdateAllPrices.Location = new System.Drawing.Point(530, 439);
            this.chkUpdateAllPrices.Name = "chkUpdateAllPrices";
            this.chkUpdateAllPrices.Size = new System.Drawing.Size(216, 23);
            this.chkUpdateAllPrices.TabIndex = 9;
            this.chkUpdateAllPrices.Text = "تعديل جميع فئات الأسعار الأخرى";
            this.chkUpdateAllPrices.UseVisualStyleBackColor = true;
            this.chkUpdateAllPrices.CheckedChanged += new System.EventHandler(this.chkUpdateAllPrices_CheckedChanged);
            // 
            // pnlAllPrices
            // 
            this.pnlAllPrices.Controls.Add(this.lblRetail);
            this.pnlAllPrices.Controls.Add(this.nudOldRetail);
            this.pnlAllPrices.Controls.Add(this.nudRetail);
            this.pnlAllPrices.Controls.Add(this.lblWholesale);
            this.pnlAllPrices.Controls.Add(this.nudOldWholesale);
            this.pnlAllPrices.Controls.Add(this.nudWholesale);
            this.pnlAllPrices.Controls.Add(this.lblWholesaleOfWholesale);
            this.pnlAllPrices.Controls.Add(this.nudOldWholesaleOfWholesale);
            this.pnlAllPrices.Controls.Add(this.nudWholesaleOfWholesale);
            this.pnlAllPrices.Location = new System.Drawing.Point(280, 486);
            this.pnlAllPrices.Name = "pnlAllPrices";
            this.pnlAllPrices.Size = new System.Drawing.Size(500, 100);
            this.pnlAllPrices.TabIndex = 10;
            this.pnlAllPrices.Visible = false;
            // 
            // lblRetail
            // 
            this.lblRetail.AutoSize = true;
            this.lblRetail.Location = new System.Drawing.Point(360, 69);
            this.lblRetail.Name = "lblRetail";
            this.lblRetail.Size = new System.Drawing.Size(42, 19);
            this.lblRetail.TabIndex = 0;
            this.lblRetail.Text = "تجزئة:";
            // 
            // nudOldRetail
            // 
            this.nudOldRetail.DecimalPlaces = 2;
            this.nudOldRetail.Enabled = false;
            this.nudOldRetail.Location = new System.Drawing.Point(200, 67);
            this.nudOldRetail.Maximum = new decimal(new int[] {
            999999999,
            0,
            0,
            0});
            this.nudOldRetail.Name = "nudOldRetail";
            this.nudOldRetail.Size = new System.Drawing.Size(150, 25);
            this.nudOldRetail.TabIndex = 4;
            // 
            // nudRetail
            // 
            this.nudRetail.DecimalPlaces = 2;
            this.nudRetail.Location = new System.Drawing.Point(40, 67);
            this.nudRetail.Maximum = new decimal(new int[] {
            999999999,
            0,
            0,
            0});
            this.nudRetail.Name = "nudRetail";
            this.nudRetail.Size = new System.Drawing.Size(150, 25);
            this.nudRetail.TabIndex = 5;
            // 
            // lblWholesale
            // 
            this.lblWholesale.AutoSize = true;
            this.lblWholesale.Location = new System.Drawing.Point(360, 37);
            this.lblWholesale.Name = "lblWholesale";
            this.lblWholesale.Size = new System.Drawing.Size(40, 19);
            this.lblWholesale.TabIndex = 6;
            this.lblWholesale.Text = "جملة:";
            // 
            // nudOldWholesale
            // 
            this.nudOldWholesale.DecimalPlaces = 2;
            this.nudOldWholesale.Enabled = false;
            this.nudOldWholesale.Location = new System.Drawing.Point(200, 35);
            this.nudOldWholesale.Maximum = new decimal(new int[] {
            999999999,
            0,
            0,
            0});
            this.nudOldWholesale.Name = "nudOldWholesale";
            this.nudOldWholesale.Size = new System.Drawing.Size(150, 25);
            this.nudOldWholesale.TabIndex = 2;
            // 
            // nudWholesale
            // 
            this.nudWholesale.DecimalPlaces = 2;
            this.nudWholesale.Location = new System.Drawing.Point(40, 35);
            this.nudWholesale.Maximum = new decimal(new int[] {
            999999999,
            0,
            0,
            0});
            this.nudWholesale.Name = "nudWholesale";
            this.nudWholesale.Size = new System.Drawing.Size(150, 25);
            this.nudWholesale.TabIndex = 3;
            // 
            // lblWholesaleOfWholesale
            // 
            this.lblWholesaleOfWholesale.AutoSize = true;
            this.lblWholesaleOfWholesale.Location = new System.Drawing.Point(360, 5);
            this.lblWholesaleOfWholesale.Name = "lblWholesaleOfWholesale";
            this.lblWholesaleOfWholesale.Size = new System.Drawing.Size(81, 19);
            this.lblWholesaleOfWholesale.TabIndex = 7;
            this.lblWholesaleOfWholesale.Text = "جملة الجملة:";
            // 
            // nudOldWholesaleOfWholesale
            // 
            this.nudOldWholesaleOfWholesale.DecimalPlaces = 2;
            this.nudOldWholesaleOfWholesale.Enabled = false;
            this.nudOldWholesaleOfWholesale.Location = new System.Drawing.Point(200, 3);
            this.nudOldWholesaleOfWholesale.Maximum = new decimal(new int[] {
            999999999,
            0,
            0,
            0});
            this.nudOldWholesaleOfWholesale.Name = "nudOldWholesaleOfWholesale";
            this.nudOldWholesaleOfWholesale.Size = new System.Drawing.Size(150, 25);
            this.nudOldWholesaleOfWholesale.TabIndex = 0;
            // 
            // nudWholesaleOfWholesale
            // 
            this.nudWholesaleOfWholesale.DecimalPlaces = 2;
            this.nudWholesaleOfWholesale.Location = new System.Drawing.Point(40, 3);
            this.nudWholesaleOfWholesale.Maximum = new decimal(new int[] {
            999999999,
            0,
            0,
            0});
            this.nudWholesaleOfWholesale.Name = "nudWholesaleOfWholesale";
            this.nudWholesaleOfWholesale.Size = new System.Drawing.Size(150, 25);
            this.nudWholesaleOfWholesale.TabIndex = 1;
            // 
            // lblInv
            // 
            this.lblInv.AutoSize = true;
            this.lblInv.Location = new System.Drawing.Point(691, 602);
            this.lblInv.Name = "lblInv";
            this.lblInv.Size = new System.Drawing.Size(87, 19);
            this.lblInv.TabIndex = 11;
            this.lblInv.Text = "تأثير المخزون:";
            // 
            // lblImpactInv
            // 
            this.lblImpactInv.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblImpactInv.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblImpactInv.Location = new System.Drawing.Point(521, 602);
            this.lblImpactInv.Name = "lblImpactInv";
            this.lblImpactInv.Size = new System.Drawing.Size(150, 22);
            this.lblImpactInv.TabIndex = 12;
            this.lblImpactInv.Text = "0.00";
            this.lblImpactInv.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCogs
            // 
            this.lblCogs.AutoSize = true;
            this.lblCogs.Location = new System.Drawing.Point(310, 599);
            this.lblCogs.Name = "lblCogs";
            this.lblCogs.Size = new System.Drawing.Size(128, 19);
            this.lblCogs.TabIndex = 13;
            this.lblCogs.Text = "تأثير تكلفة المبيعات:";
            // 
            // lblImpactCogs
            // 
            this.lblImpactCogs.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblImpactCogs.ForeColor = System.Drawing.Color.DarkRed;
            this.lblImpactCogs.Location = new System.Drawing.Point(140, 599);
            this.lblImpactCogs.Name = "lblImpactCogs";
            this.lblImpactCogs.Size = new System.Drawing.Size(150, 22);
            this.lblImpactCogs.TabIndex = 14;
            this.lblImpactCogs.Text = "0.00";
            this.lblImpactCogs.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblVoucher
            // 
            this.lblVoucher.AutoSize = true;
            this.lblVoucher.Location = new System.Drawing.Point(750, 392);
            this.lblVoucher.Name = "lblVoucher";
            this.lblVoucher.Size = new System.Drawing.Size(137, 19);
            this.lblVoucher.TabIndex = 15;
            this.lblVoucher.Text = "رقم سند خصم الشركة:";
            // 
            // txtVoucherNumber
            // 
            this.txtVoucherNumber.Location = new System.Drawing.Point(530, 390);
            this.txtVoucherNumber.Name = "txtVoucherNumber";
            this.txtVoucherNumber.Size = new System.Drawing.Size(200, 25);
            this.txtVoucherNumber.TabIndex = 8;
            // 
            // btnSaveDraft
            // 
            this.btnSaveDraft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnSaveDraft.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveDraft.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSaveDraft.ForeColor = System.Drawing.Color.White;
            this.btnSaveDraft.Location = new System.Drawing.Point(615, 652);
            this.btnSaveDraft.Name = "btnSaveDraft";
            this.btnSaveDraft.Size = new System.Drawing.Size(203, 34);
            this.btnSaveDraft.TabIndex = 11;
            this.btnSaveDraft.Text = "حفظ مسودة";
            this.btnSaveDraft.UseVisualStyleBackColor = false;
            this.btnSaveDraft.Click += new System.EventHandler(this.BtnSaveDraft_Click);
            // 
            // tabApproval
            // 
            this.tabApproval.Controls.Add(this.panApproval);
            this.tabApproval.Location = new System.Drawing.Point(4, 26);
            this.tabApproval.Name = "tabApproval";
            this.tabApproval.Size = new System.Drawing.Size(905, 689);
            this.tabApproval.TabIndex = 1;
            this.tabApproval.Text = "الموافقات";
            // 
            // panApproval
            // 
            this.panApproval.Controls.Add(this.btnReject);
            this.panApproval.Controls.Add(this.btnApprove);
            this.panApproval.Controls.Add(this.btnSubmitApproval);
            this.panApproval.Controls.Add(this.dgvPending);
            this.panApproval.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panApproval.Location = new System.Drawing.Point(0, 0);
            this.panApproval.Name = "panApproval";
            this.panApproval.Padding = new System.Windows.Forms.Padding(10);
            this.panApproval.Size = new System.Drawing.Size(905, 689);
            this.panApproval.TabIndex = 0;
            // 
            // btnReject
            // 
            this.btnReject.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReject.Location = new System.Drawing.Point(260, 290);
            this.btnReject.Name = "btnReject";
            this.btnReject.Size = new System.Drawing.Size(100, 32);
            this.btnReject.TabIndex = 3;
            this.btnReject.Text = "رفض";
            this.btnReject.Click += new System.EventHandler(this.BtnReject_Click);
            // 
            // btnApprove
            // 
            this.btnApprove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApprove.Location = new System.Drawing.Point(150, 290);
            this.btnApprove.Name = "btnApprove";
            this.btnApprove.Size = new System.Drawing.Size(100, 32);
            this.btnApprove.TabIndex = 2;
            this.btnApprove.Text = "موافقة";
            this.btnApprove.Click += new System.EventHandler(this.BtnApprove_Click);
            // 
            // btnSubmitApproval
            // 
            this.btnSubmitApproval.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmitApproval.Location = new System.Drawing.Point(20, 290);
            this.btnSubmitApproval.Name = "btnSubmitApproval";
            this.btnSubmitApproval.Size = new System.Drawing.Size(120, 32);
            this.btnSubmitApproval.TabIndex = 1;
            this.btnSubmitApproval.Text = "إرسال للموافقة";
            this.btnSubmitApproval.Click += new System.EventHandler(this.BtnSubmitApproval_Click);
            // 
            // dgvPending
            // 
            this.dgvPending.AllowUserToAddRows = false;
            this.dgvPending.AllowUserToDeleteRows = false;
            this.dgvPending.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPending.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvPending.Location = new System.Drawing.Point(10, 10);
            this.dgvPending.Name = "dgvPending";
            this.dgvPending.ReadOnly = true;
            this.dgvPending.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPending.Size = new System.Drawing.Size(885, 280);
            this.dgvPending.TabIndex = 4;
            // 
            // tabPost
            // 
            this.tabPost.Controls.Add(this.panPost);
            this.tabPost.Location = new System.Drawing.Point(4, 26);
            this.tabPost.Name = "tabPost";
            this.tabPost.Size = new System.Drawing.Size(905, 689);
            this.tabPost.TabIndex = 2;
            this.tabPost.Text = "الترحيل";
            // 
            // panPost
            // 
            this.panPost.Controls.Add(this.btnReverse);
            this.panPost.Controls.Add(this.dgvPosted);
            this.panPost.Controls.Add(this.lblPosted);
            this.panPost.Controls.Add(this.btnPost);
            this.panPost.Controls.Add(this.dgvApproved);
            this.panPost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panPost.Location = new System.Drawing.Point(0, 0);
            this.panPost.Name = "panPost";
            this.panPost.Padding = new System.Windows.Forms.Padding(10);
            this.panPost.Size = new System.Drawing.Size(905, 689);
            this.panPost.TabIndex = 0;
            // 
            // btnReverse
            // 
            this.btnReverse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReverse.Location = new System.Drawing.Point(10, 395);
            this.btnReverse.Name = "btnReverse";
            this.btnReverse.Size = new System.Drawing.Size(120, 32);
            this.btnReverse.TabIndex = 4;
            this.btnReverse.Text = "عكس التعديل";
            this.btnReverse.Click += new System.EventHandler(this.BtnReverse_Click);
            // 
            // dgvPosted
            // 
            this.dgvPosted.AllowUserToAddRows = false;
            this.dgvPosted.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPosted.Location = new System.Drawing.Point(10, 235);
            this.dgvPosted.Name = "dgvPosted";
            this.dgvPosted.ReadOnly = true;
            this.dgvPosted.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPosted.Size = new System.Drawing.Size(872, 150);
            this.dgvPosted.TabIndex = 3;
            // 
            // lblPosted
            // 
            this.lblPosted.AutoSize = true;
            this.lblPosted.Location = new System.Drawing.Point(20, 220);
            this.lblPosted.Name = "lblPosted";
            this.lblPosted.Size = new System.Drawing.Size(115, 19);
            this.lblPosted.TabIndex = 5;
            this.lblPosted.Text = "التعديلات المُرحّلة:";
            // 
            // btnPost
            // 
            this.btnPost.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPost.Location = new System.Drawing.Point(10, 165);
            this.btnPost.Name = "btnPost";
            this.btnPost.Size = new System.Drawing.Size(120, 32);
            this.btnPost.TabIndex = 1;
            this.btnPost.Text = "ترحيل التعديل";
            this.btnPost.Click += new System.EventHandler(this.BtnPost_Click);
            // 
            // dgvApproved
            // 
            this.dgvApproved.AllowUserToAddRows = false;
            this.dgvApproved.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvApproved.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvApproved.Location = new System.Drawing.Point(10, 10);
            this.dgvApproved.Name = "dgvApproved";
            this.dgvApproved.ReadOnly = true;
            this.dgvApproved.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvApproved.Size = new System.Drawing.Size(885, 150);
            this.dgvApproved.TabIndex = 6;
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(913, 50);
            this.panelTop.TabIndex = 2;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(913, 50);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "تعديل تكلفة الدفعات (Batch Cost Adjustment)";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // BatchCostAdjustmentForm
            // 
            this.ClientSize = new System.Drawing.Size(913, 769);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "BatchCostAdjustmentForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "تعديل تكلفة الدفعات";
            this.Load += new System.EventHandler(this.BatchCostAdjustmentForm_Load);
            this.tabControl.ResumeLayout(false);
            this.tabDraft.ResumeLayout(false);
            this.tabDraft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLayers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRemainingQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudOldCost)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNewCost)).EndInit();
            this.pnlAllPrices.ResumeLayout(false);
            this.pnlAllPrices.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudOldRetail)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRetail)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudOldWholesale)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudWholesale)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudOldWholesaleOfWholesale)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudWholesaleOfWholesale)).EndInit();
            this.tabApproval.ResumeLayout(false);
            this.panApproval.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPending)).EndInit();
            this.tabPost.ResumeLayout(false);
            this.panPost.ResumeLayout(false);
            this.panPost.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPosted)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvApproved)).EndInit();
            this.panelTop.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}
