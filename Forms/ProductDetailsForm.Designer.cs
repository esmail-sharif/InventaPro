namespace InventaPro.Forms
{
    partial class ProductDetailsForm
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
            this.tabControl = new System.Windows.Forms.TabControl();
            this.basicTab = new System.Windows.Forms.TabPage();
            this.panelBasic = new System.Windows.Forms.Panel();
            this.lblCode = new System.Windows.Forms.Label();
            this.valCode = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.valName = new System.Windows.Forms.Label();
            this.lblCategory = new System.Windows.Forms.Label();
            this.valCategory = new System.Windows.Forms.Label();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.valSupplier = new System.Windows.Forms.Label();
            this.lblStock = new System.Windows.Forms.Label();
            this.valStock = new System.Windows.Forms.Label();
            this.lblMinStock = new System.Windows.Forms.Label();
            this.valMinStock = new System.Windows.Forms.Label();
            this.unitsTab = new System.Windows.Forms.TabPage();
            this.dgvUnits = new System.Windows.Forms.DataGridView();
            this.UnitName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ConversionFactor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StockInUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PricesCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IsBaseUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pricesTab = new System.Windows.Forms.TabPage();
            this.dgvPrices = new System.Windows.Forms.DataGridView();
            this.PriceUnitName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PriceCategoryName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PurchasePrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SalePrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProfitAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProfitPercentage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnClose = new System.Windows.Forms.Button();
            this.tabControl.SuspendLayout();
            this.basicTab.SuspendLayout();
            this.panelBasic.SuspendLayout();
            this.unitsTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUnits)).BeginInit();
            this.pricesTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrices)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.basicTab);
            this.tabControl.Controls.Add(this.unitsTab);
            this.tabControl.Controls.Add(this.pricesTab);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.tabControl.Font = new System.Drawing.Font("Tahoma", 10F);
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.RightToLeftLayout = true;
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(784, 500);
            this.tabControl.TabIndex = 0;
            // 
            // basicTab
            // 
            this.basicTab.Controls.Add(this.panelBasic);
            this.basicTab.Location = new System.Drawing.Point(4, 25);
            this.basicTab.Name = "basicTab";
            this.basicTab.Padding = new System.Windows.Forms.Padding(3);
            this.basicTab.Size = new System.Drawing.Size(776, 471);
            this.basicTab.TabIndex = 0;
            this.basicTab.Text = "المعلومات الأساسية";
            this.basicTab.UseVisualStyleBackColor = true;
            // 
            // panelBasic
            // 
            this.panelBasic.Controls.Add(this.lblCode);
            this.panelBasic.Controls.Add(this.valCode);
            this.panelBasic.Controls.Add(this.lblName);
            this.panelBasic.Controls.Add(this.valName);
            this.panelBasic.Controls.Add(this.lblCategory);
            this.panelBasic.Controls.Add(this.valCategory);
            this.panelBasic.Controls.Add(this.lblSupplier);
            this.panelBasic.Controls.Add(this.valSupplier);
            this.panelBasic.Controls.Add(this.lblStock);
            this.panelBasic.Controls.Add(this.valStock);
            this.panelBasic.Controls.Add(this.lblMinStock);
            this.panelBasic.Controls.Add(this.valMinStock);
            this.panelBasic.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBasic.Location = new System.Drawing.Point(3, 3);
            this.panelBasic.Name = "panelBasic";
            this.panelBasic.Padding = new System.Windows.Forms.Padding(20);
            this.panelBasic.Size = new System.Drawing.Size(770, 465);
            this.panelBasic.TabIndex = 0;
            // 
            // lblCode
            // 
            this.lblCode.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblCode.Location = new System.Drawing.Point(500, 20);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(120, 25);
            this.lblCode.TabIndex = 0;
            this.lblCode.Text = "الكود الداخلي:";
            // 
            // valCode
            // 
            this.valCode.BackColor = System.Drawing.Color.LightGray;
            this.valCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.valCode.Font = new System.Drawing.Font("Tahoma", 10F);
            this.valCode.Location = new System.Drawing.Point(280, 20);
            this.valCode.Name = "valCode";
            this.valCode.Size = new System.Drawing.Size(200, 25);
            this.valCode.TabIndex = 1;
            // 
            // lblName
            // 
            this.lblName.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblName.Location = new System.Drawing.Point(500, 55);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(120, 25);
            this.lblName.TabIndex = 2;
            this.lblName.Text = "اسم المنتج:";
            // 
            // valName
            // 
            this.valName.BackColor = System.Drawing.Color.LightGray;
            this.valName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.valName.Font = new System.Drawing.Font("Tahoma", 10F);
            this.valName.Location = new System.Drawing.Point(280, 55);
            this.valName.Name = "valName";
            this.valName.Size = new System.Drawing.Size(200, 25);
            this.valName.TabIndex = 3;
            // 
            // lblCategory
            // 
            this.lblCategory.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblCategory.Location = new System.Drawing.Point(500, 90);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(120, 25);
            this.lblCategory.TabIndex = 4;
            this.lblCategory.Text = "الفئة:";
            // 
            // valCategory
            // 
            this.valCategory.BackColor = System.Drawing.Color.LightGray;
            this.valCategory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.valCategory.Font = new System.Drawing.Font("Tahoma", 10F);
            this.valCategory.Location = new System.Drawing.Point(280, 90);
            this.valCategory.Name = "valCategory";
            this.valCategory.Size = new System.Drawing.Size(200, 25);
            this.valCategory.TabIndex = 5;
            // 
            // lblSupplier
            // 
            this.lblSupplier.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblSupplier.Location = new System.Drawing.Point(500, 125);
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.Size = new System.Drawing.Size(120, 25);
            this.lblSupplier.TabIndex = 6;
            this.lblSupplier.Text = "الشركة:";
            // 
            // valSupplier
            // 
            this.valSupplier.BackColor = System.Drawing.Color.LightGray;
            this.valSupplier.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.valSupplier.Font = new System.Drawing.Font("Tahoma", 10F);
            this.valSupplier.Location = new System.Drawing.Point(280, 125);
            this.valSupplier.Name = "valSupplier";
            this.valSupplier.Size = new System.Drawing.Size(200, 25);
            this.valSupplier.TabIndex = 7;
            // 
            // lblStock
            // 
            this.lblStock.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblStock.Location = new System.Drawing.Point(500, 160);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(120, 25);
            this.lblStock.TabIndex = 8;
            this.lblStock.Text = "المخزون الحالي:";
            // valStock
            this.valStock.BackColor = System.Drawing.Color.LightGray;
            this.valStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.valStock.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.valStock.Location = new System.Drawing.Point(100, 160);
            this.valStock.Name = "valStock";
            this.valStock.Size = new System.Drawing.Size(370, 28);
            this.valStock.TabIndex = 9;
            this.valStock.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblMinStock
            // 
            this.lblMinStock.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblMinStock.Location = new System.Drawing.Point(500, 195);
            this.lblMinStock.Name = "lblMinStock";
            this.lblMinStock.Size = new System.Drawing.Size(120, 25);
            this.lblMinStock.TabIndex = 10;
            this.lblMinStock.Text = "الحد الأدنى:";
            // 
            // valMinStock
            // 
            this.valMinStock.BackColor = System.Drawing.Color.LightGray;
            this.valMinStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.valMinStock.Font = new System.Drawing.Font("Tahoma", 10F);
            this.valMinStock.Location = new System.Drawing.Point(280, 195);
            this.valMinStock.Name = "valMinStock";
            this.valMinStock.Size = new System.Drawing.Size(200, 25);
            this.valMinStock.TabIndex = 11;
            // 
            // unitsTab
            // 
            this.unitsTab.Controls.Add(this.dgvUnits);
            this.unitsTab.Location = new System.Drawing.Point(4, 25);
            this.unitsTab.Name = "unitsTab";
            this.unitsTab.Padding = new System.Windows.Forms.Padding(3);
            this.unitsTab.Size = new System.Drawing.Size(776, 471);
            this.unitsTab.TabIndex = 1;
            this.unitsTab.Text = "الوحدات";
            this.unitsTab.UseVisualStyleBackColor = true;
            // 
            // dgvUnits
            // 
            this.dgvUnits.AllowUserToAddRows = false;
            this.dgvUnits.AllowUserToDeleteRows = false;
            this.dgvUnits.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUnits.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUnits.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.UnitName,
            this.ConversionFactor,
            this.StockInUnit,
            this.PricesCount,
            this.IsBaseUnit});
            this.dgvUnits.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUnits.Location = new System.Drawing.Point(3, 3);
            this.dgvUnits.Name = "dgvUnits";
            this.dgvUnits.ReadOnly = true;
            this.dgvUnits.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUnits.Size = new System.Drawing.Size(770, 465);
            this.dgvUnits.TabIndex = 0;
            // 
            // UnitName
            // 
            this.UnitName.HeaderText = "الوحدة";
            this.UnitName.Name = "UnitName";
            this.UnitName.ReadOnly = true;
            // 
            // ConversionFactor
            // 
            this.ConversionFactor.HeaderText = "معامل التحويل";
            this.ConversionFactor.Name = "ConversionFactor";
            this.ConversionFactor.ReadOnly = true;
            // 
            // StockInUnit
            // 
            this.StockInUnit.HeaderText = "المخزون بالوحدة";
            this.StockInUnit.Name = "StockInUnit";
            this.StockInUnit.ReadOnly = true;
            // 
            // PricesCount
            // 
            this.PricesCount.HeaderText = "عدد الأسعار";
            this.PricesCount.Name = "PricesCount";
            this.PricesCount.ReadOnly = true;
            // 
            // IsBaseUnit
            // 
            this.IsBaseUnit.HeaderText = "وحدة أساسية";
            this.IsBaseUnit.Name = "IsBaseUnit";
            this.IsBaseUnit.ReadOnly = true;
            // 
            // pricesTab
            // 
            this.pricesTab.Controls.Add(this.dgvPrices);
            this.pricesTab.Location = new System.Drawing.Point(4, 25);
            this.pricesTab.Name = "pricesTab";
            this.pricesTab.Padding = new System.Windows.Forms.Padding(3);
            this.pricesTab.Size = new System.Drawing.Size(776, 471);
            this.pricesTab.TabIndex = 2;
            this.pricesTab.Text = "الأسعار";
            this.pricesTab.UseVisualStyleBackColor = true;
            // 
            // dgvPrices
            // 
            this.dgvPrices.AllowUserToAddRows = false;
            this.dgvPrices.AllowUserToDeleteRows = false;
            this.dgvPrices.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPrices.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPrices.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.PriceUnitName,
            this.PriceCategoryName,
            this.PurchasePrice,
            this.SalePrice,
            this.ProfitAmount,
            this.ProfitPercentage});
            this.dgvPrices.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPrices.Location = new System.Drawing.Point(3, 3);
            this.dgvPrices.Name = "dgvPrices";
            this.dgvPrices.ReadOnly = true;
            this.dgvPrices.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPrices.Size = new System.Drawing.Size(770, 465);
            this.dgvPrices.TabIndex = 0;
            // 
            // PriceUnitName
            // 
            this.PriceUnitName.HeaderText = "الوحدة";
            this.PriceUnitName.Name = "PriceUnitName";
            this.PriceUnitName.ReadOnly = true;
            // 
            // PriceCategoryName
            // 
            this.PriceCategoryName.HeaderText = "فئة السعر";
            this.PriceCategoryName.Name = "PriceCategoryName";
            this.PriceCategoryName.ReadOnly = true;
            // 
            // PurchasePrice
            // 
            this.PurchasePrice.HeaderText = "سعر الشراء";
            this.PurchasePrice.Name = "PurchasePrice";
            this.PurchasePrice.ReadOnly = true;
            // 
            // SalePrice
            // 
            this.SalePrice.HeaderText = "سعر البيع";
            this.SalePrice.Name = "SalePrice";
            this.SalePrice.ReadOnly = true;
            // 
            // ProfitAmount
            // 
            this.ProfitAmount.HeaderText = "الربح";
            this.ProfitAmount.Name = "ProfitAmount";
            this.ProfitAmount.ReadOnly = true;
            // 
            // ProfitPercentage
            // 
            this.ProfitPercentage.HeaderText = "نسبة الربح %";
            this.ProfitPercentage.Name = "ProfitPercentage";
            this.ProfitPercentage.ReadOnly = true;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Gray;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(350, 510);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 35);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "إغلاق";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // ProductDetailsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(784, 561);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.tabControl);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ProductDetailsForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "تفاصيل المنتج";
            this.tabControl.ResumeLayout(false);
            this.basicTab.ResumeLayout(false);
            this.panelBasic.ResumeLayout(false);
            this.unitsTab.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUnits)).EndInit();
            this.pricesTab.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrices)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage basicTab;
        private System.Windows.Forms.TabPage unitsTab;
        private System.Windows.Forms.TabPage pricesTab;
        private System.Windows.Forms.Panel panelBasic;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.Label valCode;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label valName;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Label valCategory;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.Label valSupplier;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.Label valStock;
        private System.Windows.Forms.Label lblMinStock;
        private System.Windows.Forms.Label valMinStock;
        private System.Windows.Forms.DataGridView dgvUnits;
        private System.Windows.Forms.DataGridViewTextBoxColumn UnitName;
        private System.Windows.Forms.DataGridViewTextBoxColumn ConversionFactor;
        private System.Windows.Forms.DataGridViewTextBoxColumn StockInUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn PricesCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn IsBaseUnit;
        private System.Windows.Forms.DataGridView dgvPrices;
        private System.Windows.Forms.DataGridViewTextBoxColumn PriceUnitName;
        private System.Windows.Forms.DataGridViewTextBoxColumn PriceCategoryName;
        private System.Windows.Forms.DataGridViewTextBoxColumn PurchasePrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn SalePrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProfitAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProfitPercentage;
        private System.Windows.Forms.Button btnClose;
    }
}
