namespace InventaPro.Forms
{
    partial class SimpleProductForm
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
            this.lblCode = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.cmbSupplier = new System.Windows.Forms.ComboBox();
            this.lblMinStock = new System.Windows.Forms.Label();
            this.nudMinStock = new System.Windows.Forms.NumericUpDown();
            this.chkActive = new System.Windows.Forms.CheckBox();
            this.grpUnits = new System.Windows.Forms.GroupBox();
            this.lblPiecesPerPack = new System.Windows.Forms.Label();
            this.nudPiecesPerPack = new System.Windows.Forms.NumericUpDown();
            this.lblPacksPerCarton = new System.Windows.Forms.Label();
            this.nudPacksPerCarton = new System.Windows.Forms.NumericUpDown();
            this.chkPiece = new System.Windows.Forms.CheckBox();
            this.chkPack = new System.Windows.Forms.CheckBox();
            this.chkCarton = new System.Windows.Forms.CheckBox();
            this.grpPrices = new System.Windows.Forms.GroupBox();
            this.pnlCartonPrices = new System.Windows.Forms.Panel();
            this.lblCartonTitle = new System.Windows.Forms.Label();
            this.lblCartonWholesale = new System.Windows.Forms.Label();
            this.lblCartonWholesalePurchase = new System.Windows.Forms.Label();
            this.nudCartonWholesalePurchase = new System.Windows.Forms.NumericUpDown();
            this.lblCartonRetail = new System.Windows.Forms.Label();
            this.nudCartonWholesaleSale = new System.Windows.Forms.NumericUpDown();
            this.lblCartonDistributor = new System.Windows.Forms.Label();
            this.nudCartonRetailSale = new System.Windows.Forms.NumericUpDown();
            this.nudCartonDistributorSale = new System.Windows.Forms.NumericUpDown();
            this.pnlPackPrices = new System.Windows.Forms.Panel();
            this.lblPackTitle = new System.Windows.Forms.Label();
            this.lblPackWholesale = new System.Windows.Forms.Label();
            this.lblPackWholesalePurchase = new System.Windows.Forms.Label();
            this.nudPackWholesalePurchase = new System.Windows.Forms.NumericUpDown();
            this.nudPackWholesaleSale = new System.Windows.Forms.NumericUpDown();
            this.lblPackRetail = new System.Windows.Forms.Label();
            this.nudPackRetailSale = new System.Windows.Forms.NumericUpDown();
            this.lblPackDistributor = new System.Windows.Forms.Label();
            this.nudPackDistributorSale = new System.Windows.Forms.NumericUpDown();
            this.pnlPiecePrices = new System.Windows.Forms.Panel();
            this.lblPieceTitle = new System.Windows.Forms.Label();
            this.lblPieceWholesale = new System.Windows.Forms.Label();
            this.lblPieceWholesalePurchase = new System.Windows.Forms.Label();
            this.nudPieceWholesalePurchase = new System.Windows.Forms.NumericUpDown();
            this.nudPieceWholesaleSale = new System.Windows.Forms.NumericUpDown();
            this.lblPieceRetail = new System.Windows.Forms.Label();
            this.nudPieceRetailSale = new System.Windows.Forms.NumericUpDown();
            this.lblPieceDistributor = new System.Windows.Forms.Label();
            this.nudPieceDistributorSale = new System.Windows.Forms.NumericUpDown();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinStock)).BeginInit();
            this.grpUnits.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPiecesPerPack)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPacksPerCarton)).BeginInit();
            this.grpPrices.SuspendLayout();
            this.pnlCartonPrices.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCartonWholesalePurchase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCartonWholesaleSale)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCartonRetailSale)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCartonDistributorSale)).BeginInit();
            this.pnlPackPrices.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPackWholesalePurchase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPackWholesaleSale)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPackRetailSale)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPackDistributorSale)).BeginInit();
            this.pnlPiecePrices.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPieceWholesalePurchase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPieceWholesaleSale)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPieceRetailSale)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPieceDistributorSale)).BeginInit();
            this.SuspendLayout();
            // 
            // lblCode
            // 
            this.lblCode.AutoSize = true;
            this.lblCode.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblCode.Location = new System.Drawing.Point(38, 17);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(73, 17);
            this.lblCode.TabIndex = 0;
            this.lblCode.Text = "كود المنتج:";
            // 
            // txtCode
            // 
            this.txtCode.Font = new System.Drawing.Font("Tahoma", 10F);
            this.txtCode.Location = new System.Drawing.Point(122, 17);
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(140, 24);
            this.txtCode.TabIndex = 1;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblName.Location = new System.Drawing.Point(342, 17);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(80, 17);
            this.lblName.TabIndex = 2;
            this.lblName.Text = "اسم المنتج:";
            // 
            // txtName
            // 
            this.txtName.Font = new System.Drawing.Font("Tahoma", 10F);
            this.txtName.Location = new System.Drawing.Point(438, 17);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(266, 24);
            this.txtName.TabIndex = 3;
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblCategory.Location = new System.Drawing.Point(38, 58);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(40, 17);
            this.lblCategory.TabIndex = 4;
            this.lblCategory.Text = "الفئة:";
            // 
            // cmbCategory
            // 
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Font = new System.Drawing.Font("Tahoma", 10F);
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Location = new System.Drawing.Point(122, 58);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(200, 24);
            this.cmbCategory.TabIndex = 5;
            // 
            // lblSupplier
            // 
            this.lblSupplier.AutoSize = true;
            this.lblSupplier.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblSupplier.Location = new System.Drawing.Point(361, 63);
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.Size = new System.Drawing.Size(56, 17);
            this.lblSupplier.TabIndex = 100;
            this.lblSupplier.Text = "الشركة:";
            // 
            // cmbSupplier
            // 
            this.cmbSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSupplier.Font = new System.Drawing.Font("Tahoma", 10F);
            this.cmbSupplier.FormattingEnabled = true;
            this.cmbSupplier.Location = new System.Drawing.Point(421, 60);
            this.cmbSupplier.Name = "cmbSupplier";
            this.cmbSupplier.Size = new System.Drawing.Size(200, 24);
            this.cmbSupplier.TabIndex = 6;
            // 
            // lblMinStock
            // 
            this.lblMinStock.AutoSize = true;
            this.lblMinStock.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblMinStock.Location = new System.Drawing.Point(91, 90);
            this.lblMinStock.Name = "lblMinStock";
            this.lblMinStock.Size = new System.Drawing.Size(79, 17);
            this.lblMinStock.TabIndex = 6;
            this.lblMinStock.Text = "الحد الأدنى:";
            // 
            // nudMinStock
            // 
            this.nudMinStock.Font = new System.Drawing.Font("Tahoma", 10F);
            this.nudMinStock.Location = new System.Drawing.Point(184, 91);
            this.nudMinStock.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.nudMinStock.Name = "nudMinStock";
            this.nudMinStock.Size = new System.Drawing.Size(140, 24);
            this.nudMinStock.TabIndex = 7;
            // 
            // chkActive
            // 
            this.chkActive.AutoSize = true;
            this.chkActive.Checked = true;
            this.chkActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActive.Font = new System.Drawing.Font("Tahoma", 10F);
            this.chkActive.Location = new System.Drawing.Point(737, 62);
            this.chkActive.Name = "chkActive";
            this.chkActive.Size = new System.Drawing.Size(56, 21);
            this.chkActive.TabIndex = 8;
            this.chkActive.Text = "نشط";
            this.chkActive.UseVisualStyleBackColor = true;
            // 
            // grpUnits
            // 
            this.grpUnits.Controls.Add(this.lblPiecesPerPack);
            this.grpUnits.Controls.Add(this.nudPiecesPerPack);
            this.grpUnits.Controls.Add(this.lblPacksPerCarton);
            this.grpUnits.Controls.Add(this.nudPacksPerCarton);
            this.grpUnits.Controls.Add(this.chkPiece);
            this.grpUnits.Controls.Add(this.chkPack);
            this.grpUnits.Controls.Add(this.chkCarton);
            this.grpUnits.Font = new System.Drawing.Font("Tahoma", 10F);
            this.grpUnits.Location = new System.Drawing.Point(20, 121);
            this.grpUnits.Name = "grpUnits";
            this.grpUnits.Size = new System.Drawing.Size(830, 89);
            this.grpUnits.TabIndex = 9;
            this.grpUnits.TabStop = false;
            this.grpUnits.Text = "الوحدات ومعاملات التحويل";
            this.grpUnits.Enter += new System.EventHandler(this.grpUnits_Enter);
            // 
            // lblPiecesPerPack
            // 
            this.lblPiecesPerPack.AutoSize = true;
            this.lblPiecesPerPack.Location = new System.Drawing.Point(400, 60);
            this.lblPiecesPerPack.Name = "lblPiecesPerPack";
            this.lblPiecesPerPack.Size = new System.Drawing.Size(77, 17);
            this.lblPiecesPerPack.TabIndex = 6;
            this.lblPiecesPerPack.Text = "قطعة/باكت:";
            this.lblPiecesPerPack.Visible = false;
            // 
            // nudPiecesPerPack
            // 
            this.nudPiecesPerPack.Location = new System.Drawing.Point(320, 57);
            this.nudPiecesPerPack.Maximum = new decimal(new int[] {
            999,
            0,
            0,
            0});
            this.nudPiecesPerPack.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudPiecesPerPack.Name = "nudPiecesPerPack";
            this.nudPiecesPerPack.Size = new System.Drawing.Size(70, 24);
            this.nudPiecesPerPack.TabIndex = 5;
            this.nudPiecesPerPack.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudPiecesPerPack.Visible = false;
            this.nudPiecesPerPack.ValueChanged += new System.EventHandler(this.nudPiecesPerPack_ValueChanged);
            // 
            // lblPacksPerCarton
            // 
            this.lblPacksPerCarton.AutoSize = true;
            this.lblPacksPerCarton.Location = new System.Drawing.Point(400, 30);
            this.lblPacksPerCarton.Name = "lblPacksPerCarton";
            this.lblPacksPerCarton.Size = new System.Drawing.Size(78, 17);
            this.lblPacksPerCarton.TabIndex = 4;
            this.lblPacksPerCarton.Text = "باكت/كرتون:";
            this.lblPacksPerCarton.Visible = false;
            // 
            // nudPacksPerCarton
            // 
            this.nudPacksPerCarton.Location = new System.Drawing.Point(320, 27);
            this.nudPacksPerCarton.Maximum = new decimal(new int[] {
            999,
            0,
            0,
            0});
            this.nudPacksPerCarton.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudPacksPerCarton.Name = "nudPacksPerCarton";
            this.nudPacksPerCarton.Size = new System.Drawing.Size(70, 24);
            this.nudPacksPerCarton.TabIndex = 3;
            this.nudPacksPerCarton.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudPacksPerCarton.Visible = false;
            // 
            // chkPiece
            // 
            this.chkPiece.AutoSize = true;
            this.chkPiece.Location = new System.Drawing.Point(550, 30);
            this.chkPiece.Name = "chkPiece";
            this.chkPiece.Size = new System.Drawing.Size(58, 21);
            this.chkPiece.TabIndex = 2;
            this.chkPiece.Text = "قطعة";
            this.chkPiece.UseVisualStyleBackColor = true;
            this.chkPiece.CheckedChanged += new System.EventHandler(this.UnitsChanged);
            // 
            // chkPack
            // 
            this.chkPack.AutoSize = true;
            this.chkPack.Location = new System.Drawing.Point(650, 30);
            this.chkPack.Name = "chkPack";
            this.chkPack.Size = new System.Drawing.Size(55, 21);
            this.chkPack.TabIndex = 1;
            this.chkPack.Text = "باكت";
            this.chkPack.UseVisualStyleBackColor = true;
            this.chkPack.CheckedChanged += new System.EventHandler(this.UnitsChanged);
            // 
            // chkCarton
            // 
            this.chkCarton.AutoSize = true;
            this.chkCarton.Location = new System.Drawing.Point(750, 30);
            this.chkCarton.Name = "chkCarton";
            this.chkCarton.Size = new System.Drawing.Size(59, 21);
            this.chkCarton.TabIndex = 0;
            this.chkCarton.Text = "كرتون";
            this.chkCarton.UseVisualStyleBackColor = true;
            this.chkCarton.CheckedChanged += new System.EventHandler(this.UnitsChanged);
            // 
            // grpPrices
            // 
            this.grpPrices.Controls.Add(this.pnlCartonPrices);
            this.grpPrices.Controls.Add(this.pnlPackPrices);
            this.grpPrices.Controls.Add(this.pnlPiecePrices);
            this.grpPrices.Font = new System.Drawing.Font("Tahoma", 10F);
            this.grpPrices.Location = new System.Drawing.Point(20, 216);
            this.grpPrices.Name = "grpPrices";
            this.grpPrices.Size = new System.Drawing.Size(850, 245);
            this.grpPrices.TabIndex = 10;
            this.grpPrices.TabStop = false;
            this.grpPrices.Text = "الأسعار";
            // 
            // pnlCartonPrices
            // 
            this.pnlCartonPrices.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCartonPrices.Controls.Add(this.lblCartonTitle);
            this.pnlCartonPrices.Controls.Add(this.lblCartonWholesale);
            this.pnlCartonPrices.Controls.Add(this.lblCartonWholesalePurchase);
            this.pnlCartonPrices.Controls.Add(this.nudCartonWholesalePurchase);
            this.pnlCartonPrices.Controls.Add(this.lblCartonRetail);
            this.pnlCartonPrices.Controls.Add(this.nudCartonWholesaleSale);
            this.pnlCartonPrices.Controls.Add(this.lblCartonDistributor);
            this.pnlCartonPrices.Controls.Add(this.nudCartonRetailSale);
            this.pnlCartonPrices.Controls.Add(this.nudCartonDistributorSale);
            this.pnlCartonPrices.Location = new System.Drawing.Point(570, 30);
            this.pnlCartonPrices.Name = "pnlCartonPrices";
            this.pnlCartonPrices.Size = new System.Drawing.Size(260, 200);
            this.pnlCartonPrices.TabIndex = 0;
            this.pnlCartonPrices.Visible = false;
            // 
            // lblCartonTitle
            // 
            this.lblCartonTitle.AutoSize = true;
            this.lblCartonTitle.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblCartonTitle.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblCartonTitle.Location = new System.Drawing.Point(90, 10);
            this.lblCartonTitle.Name = "lblCartonTitle";
            this.lblCartonTitle.Size = new System.Drawing.Size(86, 14);
            this.lblCartonTitle.TabIndex = 0;
            this.lblCartonTitle.Text = "أسعار الكرتون";
            // 
            // lblCartonWholesale
            // 
            this.lblCartonWholesale.AutoSize = true;
            this.lblCartonWholesale.Location = new System.Drawing.Point(167, 83);
            this.lblCartonWholesale.Name = "lblCartonWholesale";
            this.lblCartonWholesale.Size = new System.Drawing.Size(87, 17);
            this.lblCartonWholesale.TabIndex = 1;
            this.lblCartonWholesale.Text = "جملة الجملة:";
            // 
            // lblCartonWholesalePurchase
            // 
            this.lblCartonWholesalePurchase.AutoSize = true;
            this.lblCartonWholesalePurchase.Location = new System.Drawing.Point(167, 40);
            this.lblCartonWholesalePurchase.Name = "lblCartonWholesalePurchase";
            this.lblCartonWholesalePurchase.Size = new System.Drawing.Size(41, 17);
            this.lblCartonWholesalePurchase.TabIndex = 2;
            this.lblCartonWholesalePurchase.Text = "شراء:";
            // 
            // nudCartonWholesalePurchase
            // 
            this.nudCartonWholesalePurchase.DecimalPlaces = 2;
            this.nudCartonWholesalePurchase.Location = new System.Drawing.Point(79, 38);
            this.nudCartonWholesalePurchase.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.nudCartonWholesalePurchase.Name = "nudCartonWholesalePurchase";
            this.nudCartonWholesalePurchase.Size = new System.Drawing.Size(75, 24);
            this.nudCartonWholesalePurchase.TabIndex = 3;
            // 
            // lblCartonRetail
            // 
            this.lblCartonRetail.AutoSize = true;
            this.lblCartonRetail.Location = new System.Drawing.Point(167, 117);
            this.lblCartonRetail.Name = "lblCartonRetail";
            this.lblCartonRetail.Size = new System.Drawing.Size(44, 17);
            this.lblCartonRetail.TabIndex = 6;
            this.lblCartonRetail.Text = "جملة:";
            // 
            // nudCartonWholesaleSale
            // 
            this.nudCartonWholesaleSale.DecimalPlaces = 2;
            this.nudCartonWholesaleSale.Location = new System.Drawing.Point(79, 85);
            this.nudCartonWholesaleSale.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.nudCartonWholesaleSale.Name = "nudCartonWholesaleSale";
            this.nudCartonWholesaleSale.Size = new System.Drawing.Size(75, 24);
            this.nudCartonWholesaleSale.TabIndex = 5;
            // 
            // lblCartonDistributor
            // 
            this.lblCartonDistributor.AutoSize = true;
            this.lblCartonDistributor.Location = new System.Drawing.Point(167, 152);
            this.lblCartonDistributor.Name = "lblCartonDistributor";
            this.lblCartonDistributor.Size = new System.Drawing.Size(45, 17);
            this.lblCartonDistributor.TabIndex = 11;
            this.lblCartonDistributor.Text = "تجزئة:";
            // 
            // nudCartonRetailSale
            // 
            this.nudCartonRetailSale.DecimalPlaces = 2;
            this.nudCartonRetailSale.Location = new System.Drawing.Point(79, 117);
            this.nudCartonRetailSale.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.nudCartonRetailSale.Name = "nudCartonRetailSale";
            this.nudCartonRetailSale.Size = new System.Drawing.Size(75, 24);
            this.nudCartonRetailSale.TabIndex = 10;
            // 
            // nudCartonDistributorSale
            // 
            this.nudCartonDistributorSale.DecimalPlaces = 2;
            this.nudCartonDistributorSale.Location = new System.Drawing.Point(79, 150);
            this.nudCartonDistributorSale.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.nudCartonDistributorSale.Name = "nudCartonDistributorSale";
            this.nudCartonDistributorSale.Size = new System.Drawing.Size(75, 24);
            this.nudCartonDistributorSale.TabIndex = 15;
            // 
            // pnlPackPrices
            // 
            this.pnlPackPrices.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPackPrices.Controls.Add(this.lblPackTitle);
            this.pnlPackPrices.Controls.Add(this.lblPackWholesale);
            this.pnlPackPrices.Controls.Add(this.lblPackWholesalePurchase);
            this.pnlPackPrices.Controls.Add(this.nudPackWholesalePurchase);
            this.pnlPackPrices.Controls.Add(this.nudPackWholesaleSale);
            this.pnlPackPrices.Controls.Add(this.lblPackRetail);
            this.pnlPackPrices.Controls.Add(this.nudPackRetailSale);
            this.pnlPackPrices.Controls.Add(this.lblPackDistributor);
            this.pnlPackPrices.Controls.Add(this.nudPackDistributorSale);
            this.pnlPackPrices.Location = new System.Drawing.Point(295, 30);
            this.pnlPackPrices.Name = "pnlPackPrices";
            this.pnlPackPrices.Size = new System.Drawing.Size(260, 200);
            this.pnlPackPrices.TabIndex = 1;
            this.pnlPackPrices.Visible = false;
            // 
            // lblPackTitle
            // 
            this.lblPackTitle.AutoSize = true;
            this.lblPackTitle.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblPackTitle.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblPackTitle.Location = new System.Drawing.Point(90, 10);
            this.lblPackTitle.Name = "lblPackTitle";
            this.lblPackTitle.Size = new System.Drawing.Size(81, 14);
            this.lblPackTitle.TabIndex = 0;
            this.lblPackTitle.Text = "أسعار الباكت";
            // 
            // lblPackWholesale
            // 
            this.lblPackWholesale.AutoSize = true;
            this.lblPackWholesale.Location = new System.Drawing.Point(168, 83);
            this.lblPackWholesale.Name = "lblPackWholesale";
            this.lblPackWholesale.Size = new System.Drawing.Size(87, 17);
            this.lblPackWholesale.TabIndex = 1;
            this.lblPackWholesale.Text = "جملة الجملة:";
            this.lblPackWholesale.Click += new System.EventHandler(this.lblPackWholesale_Click);
            // 
            // lblPackWholesalePurchase
            // 
            this.lblPackWholesalePurchase.AutoSize = true;
            this.lblPackWholesalePurchase.Location = new System.Drawing.Point(191, 40);
            this.lblPackWholesalePurchase.Name = "lblPackWholesalePurchase";
            this.lblPackWholesalePurchase.Size = new System.Drawing.Size(41, 17);
            this.lblPackWholesalePurchase.TabIndex = 2;
            this.lblPackWholesalePurchase.Text = "شراء:";
            // 
            // nudPackWholesalePurchase
            // 
            this.nudPackWholesalePurchase.DecimalPlaces = 2;
            this.nudPackWholesalePurchase.Location = new System.Drawing.Point(87, 40);
            this.nudPackWholesalePurchase.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.nudPackWholesalePurchase.Name = "nudPackWholesalePurchase";
            this.nudPackWholesalePurchase.Size = new System.Drawing.Size(75, 24);
            this.nudPackWholesalePurchase.TabIndex = 3;
            // 
            // nudPackWholesaleSale
            // 
            this.nudPackWholesaleSale.DecimalPlaces = 2;
            this.nudPackWholesaleSale.Location = new System.Drawing.Point(87, 81);
            this.nudPackWholesaleSale.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.nudPackWholesaleSale.Name = "nudPackWholesaleSale";
            this.nudPackWholesaleSale.Size = new System.Drawing.Size(75, 24);
            this.nudPackWholesaleSale.TabIndex = 5;
            // 
            // lblPackRetail
            // 
            this.lblPackRetail.AutoSize = true;
            this.lblPackRetail.Location = new System.Drawing.Point(168, 117);
            this.lblPackRetail.Name = "lblPackRetail";
            this.lblPackRetail.Size = new System.Drawing.Size(44, 17);
            this.lblPackRetail.TabIndex = 6;
            this.lblPackRetail.Text = "جملة:";
            // 
            // nudPackRetailSale
            // 
            this.nudPackRetailSale.DecimalPlaces = 2;
            this.nudPackRetailSale.Location = new System.Drawing.Point(87, 117);
            this.nudPackRetailSale.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.nudPackRetailSale.Name = "nudPackRetailSale";
            this.nudPackRetailSale.Size = new System.Drawing.Size(75, 24);
            this.nudPackRetailSale.TabIndex = 10;
            // 
            // lblPackDistributor
            // 
            this.lblPackDistributor.AutoSize = true;
            this.lblPackDistributor.Location = new System.Drawing.Point(168, 152);
            this.lblPackDistributor.Name = "lblPackDistributor";
            this.lblPackDistributor.Size = new System.Drawing.Size(45, 17);
            this.lblPackDistributor.TabIndex = 11;
            this.lblPackDistributor.Text = "تجزئة:";
            this.lblPackDistributor.Click += new System.EventHandler(this.lblPackDistributor_Click);
            // 
            // nudPackDistributorSale
            // 
            this.nudPackDistributorSale.DecimalPlaces = 2;
            this.nudPackDistributorSale.Location = new System.Drawing.Point(87, 152);
            this.nudPackDistributorSale.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.nudPackDistributorSale.Name = "nudPackDistributorSale";
            this.nudPackDistributorSale.Size = new System.Drawing.Size(75, 24);
            this.nudPackDistributorSale.TabIndex = 15;
            // 
            // pnlPiecePrices
            // 
            this.pnlPiecePrices.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPiecePrices.Controls.Add(this.lblPieceTitle);
            this.pnlPiecePrices.Controls.Add(this.lblPieceWholesale);
            this.pnlPiecePrices.Controls.Add(this.lblPieceWholesalePurchase);
            this.pnlPiecePrices.Controls.Add(this.nudPieceWholesalePurchase);
            this.pnlPiecePrices.Controls.Add(this.nudPieceWholesaleSale);
            this.pnlPiecePrices.Controls.Add(this.lblPieceRetail);
            this.pnlPiecePrices.Controls.Add(this.nudPieceRetailSale);
            this.pnlPiecePrices.Controls.Add(this.lblPieceDistributor);
            this.pnlPiecePrices.Controls.Add(this.nudPieceDistributorSale);
            this.pnlPiecePrices.Location = new System.Drawing.Point(20, 30);
            this.pnlPiecePrices.Name = "pnlPiecePrices";
            this.pnlPiecePrices.Size = new System.Drawing.Size(260, 200);
            this.pnlPiecePrices.TabIndex = 2;
            this.pnlPiecePrices.Visible = false;
            // 
            // lblPieceTitle
            // 
            this.lblPieceTitle.AutoSize = true;
            this.lblPieceTitle.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblPieceTitle.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblPieceTitle.Location = new System.Drawing.Point(90, 10);
            this.lblPieceTitle.Name = "lblPieceTitle";
            this.lblPieceTitle.Size = new System.Drawing.Size(85, 14);
            this.lblPieceTitle.TabIndex = 0;
            this.lblPieceTitle.Text = "أسعار القطعة";
            // 
            // lblPieceWholesale
            // 
            this.lblPieceWholesale.AutoSize = true;
            this.lblPieceWholesale.Location = new System.Drawing.Point(164, 83);
            this.lblPieceWholesale.Name = "lblPieceWholesale";
            this.lblPieceWholesale.Size = new System.Drawing.Size(87, 17);
            this.lblPieceWholesale.TabIndex = 1;
            this.lblPieceWholesale.Text = "جملة الجملة:";
            // 
            // lblPieceWholesalePurchase
            // 
            this.lblPieceWholesalePurchase.AutoSize = true;
            this.lblPieceWholesalePurchase.Location = new System.Drawing.Point(184, 40);
            this.lblPieceWholesalePurchase.Name = "lblPieceWholesalePurchase";
            this.lblPieceWholesalePurchase.Size = new System.Drawing.Size(41, 17);
            this.lblPieceWholesalePurchase.TabIndex = 2;
            this.lblPieceWholesalePurchase.Text = "شراء:";
            // 
            // nudPieceWholesalePurchase
            // 
            this.nudPieceWholesalePurchase.DecimalPlaces = 2;
            this.nudPieceWholesalePurchase.Location = new System.Drawing.Point(65, 40);
            this.nudPieceWholesalePurchase.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.nudPieceWholesalePurchase.Name = "nudPieceWholesalePurchase";
            this.nudPieceWholesalePurchase.Size = new System.Drawing.Size(75, 24);
            this.nudPieceWholesalePurchase.TabIndex = 3;
            // 
            // nudPieceWholesaleSale
            // 
            this.nudPieceWholesaleSale.DecimalPlaces = 2;
            this.nudPieceWholesaleSale.Location = new System.Drawing.Point(65, 83);
            this.nudPieceWholesaleSale.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.nudPieceWholesaleSale.Name = "nudPieceWholesaleSale";
            this.nudPieceWholesaleSale.Size = new System.Drawing.Size(75, 24);
            this.nudPieceWholesaleSale.TabIndex = 5;
            // 
            // lblPieceRetail
            // 
            this.lblPieceRetail.AutoSize = true;
            this.lblPieceRetail.Location = new System.Drawing.Point(164, 117);
            this.lblPieceRetail.Name = "lblPieceRetail";
            this.lblPieceRetail.Size = new System.Drawing.Size(44, 17);
            this.lblPieceRetail.TabIndex = 6;
            this.lblPieceRetail.Text = "جملة:";
            // 
            // nudPieceRetailSale
            // 
            this.nudPieceRetailSale.DecimalPlaces = 2;
            this.nudPieceRetailSale.Location = new System.Drawing.Point(65, 122);
            this.nudPieceRetailSale.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.nudPieceRetailSale.Name = "nudPieceRetailSale";
            this.nudPieceRetailSale.Size = new System.Drawing.Size(75, 24);
            this.nudPieceRetailSale.TabIndex = 10;
            // 
            // lblPieceDistributor
            // 
            this.lblPieceDistributor.AutoSize = true;
            this.lblPieceDistributor.Location = new System.Drawing.Point(164, 150);
            this.lblPieceDistributor.Name = "lblPieceDistributor";
            this.lblPieceDistributor.Size = new System.Drawing.Size(45, 17);
            this.lblPieceDistributor.TabIndex = 11;
            this.lblPieceDistributor.Text = "تجزئة:";
            // 
            // nudPieceDistributorSale
            // 
            this.nudPieceDistributorSale.DecimalPlaces = 2;
            this.nudPieceDistributorSale.Location = new System.Drawing.Point(65, 152);
            this.nudPieceDistributorSale.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.nudPieceDistributorSale.Name = "nudPieceDistributorSale";
            this.nudPieceDistributorSale.Size = new System.Drawing.Size(75, 24);
            this.nudPieceDistributorSale.TabIndex = 15;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.Green;
            this.btnSave.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(57, 503);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(80, 35);
            this.btnSave.TabIndex = 11;
            this.btnSave.Text = "حفظ";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Gray;
            this.btnCancel.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(790, 503);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(80, 35);
            this.btnCancel.TabIndex = 12;
            this.btnCancel.Text = "إلغاء";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.BtnCancel_Click);
            // 
            // SimpleProductForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(900, 562);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.grpPrices);
            this.Controls.Add(this.grpUnits);
            this.Controls.Add(this.chkActive);
            this.Controls.Add(this.nudMinStock);
            this.Controls.Add(this.lblMinStock);
            this.Controls.Add(this.cmbCategory);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.cmbSupplier);
            this.Controls.Add(this.lblSupplier);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtCode);
            this.Controls.Add(this.lblCode);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SimpleProductForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "إدارة المنتجات - نموذج مبسط";
            this.Load += new System.EventHandler(this.SimpleProductForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudMinStock)).EndInit();
            this.grpUnits.ResumeLayout(false);
            this.grpUnits.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPiecesPerPack)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPacksPerCarton)).EndInit();
            this.grpPrices.ResumeLayout(false);
            this.pnlCartonPrices.ResumeLayout(false);
            this.pnlCartonPrices.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCartonWholesalePurchase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCartonWholesaleSale)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCartonRetailSale)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCartonDistributorSale)).EndInit();
            this.pnlPackPrices.ResumeLayout(false);
            this.pnlPackPrices.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPackWholesalePurchase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPackWholesaleSale)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPackRetailSale)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPackDistributorSale)).EndInit();
            this.pnlPiecePrices.ResumeLayout(false);
            this.pnlPiecePrices.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPieceWholesalePurchase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPieceWholesaleSale)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPieceRetailSale)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPieceDistributorSale)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.ComboBox cmbSupplier;
        private System.Windows.Forms.Label lblMinStock;
        private System.Windows.Forms.NumericUpDown nudMinStock;
        private System.Windows.Forms.CheckBox chkActive;
        private System.Windows.Forms.GroupBox grpUnits;
        private System.Windows.Forms.CheckBox chkCarton;
        private System.Windows.Forms.CheckBox chkPack;
        private System.Windows.Forms.CheckBox chkPiece;
        private System.Windows.Forms.Label lblPacksPerCarton;
        private System.Windows.Forms.NumericUpDown nudPacksPerCarton;
        private System.Windows.Forms.Label lblPiecesPerPack;
        private System.Windows.Forms.NumericUpDown nudPiecesPerPack;
        private System.Windows.Forms.GroupBox grpPrices;
        
        // لوحات الأسعار
        private System.Windows.Forms.Panel pnlCartonPrices;
        private System.Windows.Forms.Panel pnlPackPrices;
        private System.Windows.Forms.Panel pnlPiecePrices;
        
        // حقول أسعار الكرتون
        private System.Windows.Forms.Label lblCartonTitle;
        private System.Windows.Forms.Label lblCartonWholesale;
        private System.Windows.Forms.Label lblCartonWholesalePurchase;
        private System.Windows.Forms.NumericUpDown nudCartonWholesalePurchase;
        private System.Windows.Forms.NumericUpDown nudCartonWholesaleSale;
        private System.Windows.Forms.Label lblCartonRetail;
        private System.Windows.Forms.NumericUpDown nudCartonRetailSale;
        private System.Windows.Forms.Label lblCartonDistributor;
        private System.Windows.Forms.NumericUpDown nudCartonDistributorSale;
        
        // حقول أسعار الباكت
        private System.Windows.Forms.Label lblPackTitle;
        private System.Windows.Forms.Label lblPackWholesale;
        private System.Windows.Forms.Label lblPackWholesalePurchase;
        private System.Windows.Forms.NumericUpDown nudPackWholesalePurchase;
        private System.Windows.Forms.NumericUpDown nudPackWholesaleSale;
        private System.Windows.Forms.Label lblPackRetail;
        private System.Windows.Forms.NumericUpDown nudPackRetailSale;
        private System.Windows.Forms.Label lblPackDistributor;
        private System.Windows.Forms.NumericUpDown nudPackDistributorSale;
        
        // حقول أسعار القطعة
        private System.Windows.Forms.Label lblPieceTitle;
        private System.Windows.Forms.Label lblPieceWholesale;
        private System.Windows.Forms.Label lblPieceWholesalePurchase;
        private System.Windows.Forms.NumericUpDown nudPieceWholesalePurchase;
        private System.Windows.Forms.NumericUpDown nudPieceWholesaleSale;
        private System.Windows.Forms.Label lblPieceRetail;
        private System.Windows.Forms.NumericUpDown nudPieceRetailSale;
        private System.Windows.Forms.Label lblPieceDistributor;
        private System.Windows.Forms.NumericUpDown nudPieceDistributorSale;
        
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
