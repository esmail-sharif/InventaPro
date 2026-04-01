using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using FirebirdSql.Data.FirebirdClient;
using System.Windows.Forms;
using InventaPro.DAL;
using InventaPro.BLL;
using InventaPro.Helpers;

namespace InventaPro.Forms
{
    public partial class PurchaseReturnsForm : Form
    {
        private int? selectedSupplierID = null;
        private int? linkedPurchaseID = null;
        private DataTable returnItemsTable;
        private DataTable batchesTable;
        private ProductBLL productBLL = new ProductBLL();

        public PurchaseReturnsForm(int? purchaseId = null)
        {
            InitializeComponent();
            InitializeReturnItemsTable();
            InitializeBatchesGrid();
            this.linkedPurchaseID = purchaseId;
            
            // ربط event للكمية
            nudQuantity.TextChanged += NudQuantity_ValueChanged;
        }

        private void InitializeBatchesGrid()
        {
            dgvBatches.AutoGenerateColumns = false;
            dgvBatches.Columns.Clear();
            dgvBatches.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "BATCHNUMBER", HeaderText = "رقم الدفعة", Width = 120 });
            dgvBatches.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PURCHASEDATE", HeaderText = "تاريخ الشراء", Width = 100, DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd" } });
            dgvBatches.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "EXPIRYDATE", HeaderText = "تاريخ الانتهاء", Width = 100, DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd" } });
            dgvBatches.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "COST_DISPLAY", HeaderText = "التكلفة", Width = 120 });
            dgvBatches.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "STOCK_DISPLAY", HeaderText = "المخزون", Width = 150 });
            dgvBatches.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ADJ_COUNT_DESC", HeaderText = "النوع", Width = 100 });
            dgvBatches.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "LAYERID", Visible = false });
        }

        private void DgvBatches_SelectionChanged(object sender, EventArgs e)
        {
            UpdateBatchInfo();
        }

        private void UpdateBatchInfo()
        {
            UpdateBatchesDisplayColumns();
            if (dgvBatches.SelectedRows.Count > 0)
            {
                DataRowView row = dgvBatches.SelectedRows[0].DataBoundItem as DataRowView;
                if (row != null)
                {
                    decimal baseCost = Convert.ToDecimal(row["UNITCOST"]);
                    LoadUnitPriceFromBatch(baseCost);
                    ShowAvailableStockForBatch();
                }
            }
        }

        private void LoadUnitPriceFromBatch(decimal baseCost)
        {
            try
            {
                if (cmbUnit.SelectedValue == null) return;
                int unitId = Convert.ToInt32(cmbUnit.SelectedValue);
                int productId = GetSelectedProductId();

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    decimal factor = 1;
                    using (var cmd = new FbCommand("SELECT COALESCE(CONVERSIONFACTOR,1) FROM PRODUCTUNITS WHERE UNITID=@U AND PRODUCTID=@P", conn))
                    {
                        cmd.Parameters.AddWithValue("@U", unitId);
                        cmd.Parameters.AddWithValue("@P", productId);
                        object r = cmd.ExecuteScalar();
                        if (r != null && r != DBNull.Value) factor = Convert.ToDecimal(r);
                    }
                    txtUnitPrice.Text = (baseCost * factor).ToString("N4");
                    CalculateTotalPrice();
                }
            }
            catch { }
        }

        private void ShowAvailableStockForBatch()
        {
            if (dgvBatches.SelectedRows.Count > 0 && cmbUnit.SelectedValue != null)
            {
                DataRowView row = dgvBatches.SelectedRows[0].DataBoundItem as DataRowView;
                decimal remainingBase = Convert.ToDecimal(row["REMAININGQTY"]);
                int unitId = Convert.ToInt32(cmbUnit.SelectedValue);
                int productId = GetSelectedProductId();

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    decimal factor = 1;
                    using (var cmd = new FbCommand("SELECT COALESCE(CONVERSIONFACTOR,1) FROM PRODUCTUNITS WHERE UNITID=@U AND PRODUCTID=@P", conn))
                    {
                        cmd.Parameters.AddWithValue("@U", unitId);
                        cmd.Parameters.AddWithValue("@P", productId);
                        object r = cmd.ExecuteScalar();
                        if (r != null && r != DBNull.Value) factor = Convert.ToDecimal(r);
                    }
                    decimal avail = remainingBase / factor;
                    lblAvailableStock.Text = $"📦 المخزون المتاح في الدفعة: {avail:N2} {cmbUnit.Text}";
                    lblAvailableStock.ForeColor = System.Drawing.Color.Green;
                }
            }
        }

        private int GetSelectedProductId()
        {
            if (cmbProduct.SelectedValue == null) return 0;
            string key = cmbProduct.SelectedValue.ToString();
            return int.Parse(key.Split('_')[0]);
        }

        private void LoadBatches(int productId, string stockType)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            f.LAYERID, f.BATCHNUMBER, f.EXPIRYDATE, f.LAYERDATE AS PURCHASEDATE, f.UNITCOST, f.REMAININGQTY, f.ADJ_COUNT,
                            CASE 
                                WHEN COALESCE(f.SALEPRICE_OVERRIDE, 0) = 0 THEN 'عادي'
                                WHEN COALESCE(f.ADJ_COUNT, 0) <= 1 THEN 'مخفض'
                                ELSE 'مخفض ' || (f.ADJ_COUNT - 1)
                            END AS ADJ_COUNT_DESC
                        FROM INVENTORYFIFOLAYERS f
                        WHERE f.PRODUCTID = @ProductID AND f.REMAININGQTY > 0 AND COALESCE(f.ISARCHIVED, 0) = 0";

                    if (stockType == "Regular") query += " AND COALESCE(f.SALEPRICE_OVERRIDE, 0) = 0";
                    else if (stockType == "Discounted") query += " AND COALESCE(f.SALEPRICE_OVERRIDE, 0) > 0";

                    if (selectedSupplierID.HasValue)
                    {
                        query += @" AND (
                            (f.REFERENCETYPE = 'Purchase' AND EXISTS (SELECT 1 FROM PURCHASEINVOICES pi WHERE pi.PURCHASEID = f.REFERENCEID AND pi.SUPPLIERID = @SupplierID))
                            OR (f.REFERENCETYPE = 'SaleReturn' AND f.SUPPLIERID = @SupplierID)
                        )";
                    }
                    query += " ORDER BY f.LAYERDATE, f.LAYERID";

                    var cmd = new FbCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ProductID", productId);
                    if (selectedSupplierID.HasValue)
                        cmd.Parameters.AddWithValue("@SupplierID", selectedSupplierID.Value);

                    var adapter = new FbDataAdapter(cmd);
                    batchesTable = new DataTable();
                    adapter.Fill(batchesTable);

                    // إضافة أعمدة العرض
                    batchesTable.Columns.Add("COST_DISPLAY", typeof(string));
                    batchesTable.Columns.Add("STOCK_DISPLAY", typeof(string));

                    UpdateBatchesDisplayColumns();

                    dgvBatches.DataSource = batchesTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل الدفعات: {ex.Message}");
            }
        }

        private void UpdateBatchesDisplayColumns()
        {
            if (batchesTable == null || batchesTable.Rows.Count == 0) return;

            try
            {
                int productId = GetSelectedProductId();
                if (productId <= 0) return;

                // تحميل الوحدات للمنتج
                var units = new List<UnitInfo>();
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string q = "SELECT UNITID, UNITNAME, COALESCE(CONVERSIONFACTOR,1) AS FACTOR FROM PRODUCTUNITS WHERE PRODUCTID = @P AND ISACTIVE = 1 ORDER BY DISPLAYORDER";
                    using (var cmd = new FbCommand(q, conn))
                    {
                        cmd.Parameters.AddWithValue("@P", productId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                units.Add(new UnitInfo
                                {
                                    UnitID = Convert.ToInt32(reader["UNITID"]),
                                    UnitName = reader["UNITNAME"].ToString(),
                                    Factor = Convert.ToDecimal(reader["FACTOR"])
                                });
                            }
                        }
                    }
                }

                // الوحدة المختارة حالياً
                decimal currentFactor = 1;
                string currentUnitName = "";
                if (cmbUnit.SelectedValue != null)
                {
                    var selectedUnit = units.FirstOrDefault(u => u.UnitID == Convert.ToInt32(cmbUnit.SelectedValue));
                    if (selectedUnit != null)
                    {
                        currentFactor = selectedUnit.Factor;
                        currentUnitName = selectedUnit.UnitName;
                    }
                }

                foreach (DataRow row in batchesTable.Rows)
                {
                    decimal baseCost = Convert.ToDecimal(row["UNITCOST"]);
                    decimal remBase = Convert.ToDecimal(row["REMAININGQTY"]);

                    // التكلفة حسب الوحدة
                    decimal unitCost = baseCost * currentFactor;
                    row["COST_DISPLAY"] = $"{unitCost:N2} ل{currentUnitName}";

                    // المخزون بشكل ذكي
                    row["STOCK_DISPLAY"] = BuildSmartQtyDisplay(remBase, units);
                }
            }
            catch { }
        }

        private void InitializeReturnItemsTable()
        {
            returnItemsTable = new DataTable();
            returnItemsTable.Columns.Add("ProductID", typeof(int));
            returnItemsTable.Columns.Add("ProductName", typeof(string));
            returnItemsTable.Columns.Add("UnitID", typeof(int));
            returnItemsTable.Columns.Add("UnitName", typeof(string));
            returnItemsTable.Columns.Add("StockType", typeof(string));
            returnItemsTable.Columns.Add("Quantity", typeof(decimal));
            returnItemsTable.Columns.Add("UnitPrice", typeof(decimal));
            returnItemsTable.Columns.Add("TotalPrice", typeof(decimal));
            returnItemsTable.Columns.Add("LayerID", typeof(int)); // الدفعة المحددة
            returnItemsTable.Columns.Add("ExpiryDate", typeof(DateTime));
            returnItemsTable.Columns.Add("BatchNumber", typeof(string));
            returnItemsTable.Columns.Add("PurchaseDate", typeof(DateTime));
            
            dgvPurchaseItems.DataSource = returnItemsTable;
            
            if (dgvPurchaseItems.Columns.Count > 0)
            {
                GridHelper.ApplyStyle(dgvPurchaseItems);
                GridHelper.SetColumn(dgvPurchaseItems, "ProductID",   "", visible: false);
                GridHelper.SetColumn(dgvPurchaseItems, "UnitID",      "", visible: false);
                GridHelper.SetColumn(dgvPurchaseItems, "LayerID",     "", visible: false);
                GridHelper.SetColumn(dgvPurchaseItems, "ProductName", "المنتج",          200);
                GridHelper.SetColumn(dgvPurchaseItems, "UnitName",    "الوحدة",           90);
                GridHelper.SetColumn(dgvPurchaseItems, "StockType",   "النوع",            80, align: DataGridViewContentAlignment.MiddleCenter);
                GridHelper.SetColumn(dgvPurchaseItems, "Quantity",    "الكمية",           90, align: DataGridViewContentAlignment.MiddleCenter);
                GridHelper.SetColumn(dgvPurchaseItems, "UnitPrice",   "السعر",           110);
                GridHelper.SetColumn(dgvPurchaseItems, "TotalPrice",  "المبلغ",          120);
                GridHelper.SetColumn(dgvPurchaseItems, "BatchNumber", "رقم الدفعة",      110);
                GridHelper.SetColumn(dgvPurchaseItems, "ExpiryDate",  "تاريخ الانتهاء", 110, align: DataGridViewContentAlignment.MiddleCenter);
                GridHelper.SetColumn(dgvPurchaseItems, "PurchaseDate","تاريخ الشراء",   110, align: DataGridViewContentAlignment.MiddleCenter);
                GridHelper.ApplySmartFormat(dgvPurchaseItems, "Quantity", "UnitPrice", "TotalPrice");
                GridHelper.ApplyDateFormat(dgvPurchaseItems, "ExpiryDate", "PurchaseDate");
            }
        }
        
        private void PurchaseReturnsForm_Load(object sender, EventArgs e)
        {
            LoadSuppliers();
            LoadReturnReasons();
            dtpReturnDate.Value = DateTime.Now;

            if (cmbStockType != null)
            {
                cmbStockType.Items.Clear();
                cmbStockType.Items.Add(new ComboBoxItem { Text = "الكل", Value = "All" });
                cmbStockType.Items.Add(new ComboBoxItem { Text = "عادي", Value = "Regular" });
                cmbStockType.Items.Add(new ComboBoxItem { Text = "مخفض", Value = "Discounted" });
                cmbStockType.SelectedIndex = 0;
            }

            if (linkedPurchaseID.HasValue)
            {
                LoadInvoiceDetails(linkedPurchaseID.Value);
            }

            cmbSupplier.KeyDown += (s, ev) => { if (ev.KeyCode == Keys.Enter) { ev.SuppressKeyPress = true; cmbProduct.Focus(); } };
            cmbProduct.KeyDown += (s, ev) => { if (ev.KeyCode == Keys.Enter) { ev.SuppressKeyPress = true; cmbUnit.Focus(); } };
            cmbUnit.KeyDown += (s, ev) => { if (ev.KeyCode == Keys.Enter) { ev.SuppressKeyPress = true; nudQuantity.Focus(); } };
            nudQuantity.KeyDown += (s, ev) => { if (ev.KeyCode == Keys.Enter) { ev.SuppressKeyPress = true;  btnAddItem.PerformClick(); } };
            
            InventaPro.Helpers.FormSmartHelper.SetTabOrderRightToLeft(this);
        }

        private void LoadInvoiceDetails(int purchaseId)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT SUPPLIERID, SUPPLIERRECEIPTNO FROM PURCHASEINVOICES WHERE PURCHASEID = @PurchaseID";
                    using (var cmd = new FbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@PurchaseID", purchaseId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int supplierId = Convert.ToInt32(reader["SUPPLIERID"]);
                                cmbSupplier.SelectedValue = supplierId;
                                selectedSupplierID = supplierId;
                                if (reader["SUPPLIERRECEIPTNO"] != DBNull.Value) txtSupplierReceipt.Text = reader["SUPPLIERRECEIPTNO"].ToString();
                                cmbSupplier.Enabled = false;
                                LoadProducts();
                                LoadSupplierBalance();
                                this.Text = $"مرتجع مشتريات - فاتورة توريد #{purchaseId}";
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"خطأ في تحميل تفاصيل الفاتورة: {ex.Message}"); }
        }
        
        private void CmbSupplier_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSupplier.SelectedValue != null && int.TryParse(cmbSupplier.SelectedValue.ToString(), out int supplierId))
            {
                selectedSupplierID = supplierId;
                LoadSupplierBalance();
                LoadProducts();
                cmbProduct.SelectedIndex = -1;
                cmbUnit.DataSource = null;
                nudQuantity.Text = "1";
                txtUnitPrice.Text = "0";
            }
            else
            {
                selectedSupplierID = null;
                cmbProduct.DataSource = null;
                cmbUnit.DataSource = null;
                lblSupplierBalance.Text = "رصيد الشركة: 0";
                lblSupplierBalance.ForeColor = System.Drawing.Color.Blue;
            }
        }
        
        private void CmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedValue != null)
            {
                LoadProductUnits();
                string key = cmbProduct.SelectedValue.ToString();
                int productId = int.Parse(key.Split('_')[0]);
                string stockType = "All";
                if (cmbStockType.SelectedItem is ComboBoxItem item) stockType = item.Value;
                LoadBatches(productId, stockType);
            }
            else { lblAvailableStock.Text = ""; if (batchesTable != null) batchesTable.Clear(); }
        }
        
        private void CmbUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateBatchInfo();
        }

        private void CmbStockType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedValue != null)
            {
                string key = cmbProduct.SelectedValue.ToString();
                int productId = int.Parse(key.Split('_')[0]);
                string stockType = "All";
                if (cmbStockType.SelectedItem is ComboBoxItem item) stockType = item.Value;
                LoadBatches(productId, stockType);
            }
        }

        private void NudQuantity_ValueChanged(object sender, EventArgs e)
        {
            CalculateTotalPrice();
        }
        
        private void CalculateTotalPrice()
        {
            try
            {
                decimal quantity = 0;
                decimal unitPrice = 0;
                if (decimal.TryParse(nudQuantity.Text, out quantity) && decimal.TryParse(txtUnitPrice.Text, out unitPrice))
                {
                    lblTotalPriceValue.Text = (quantity * unitPrice).ToString("N2") + " ريال";
                }
                else lblTotalPriceValue.Text = "0.00 ريال";
            }
            catch { lblTotalPriceValue.Text = "0.00 ريال"; }
        }
        
        private void LoadSuppliers()
        {
            try
            {
                cmbSupplier.SelectedIndexChanged -= CmbSupplier_SelectedIndexChanged;
                using (var conn = DatabaseConnection.GetConnection())
                {
                    var adapter = new FbDataAdapter("SELECT SupplierID, SupplierName FROM Suppliers WHERE IsActive = 1 ORDER BY SupplierName", conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    cmbSupplier.DataSource    = dt;
                    cmbSupplier.DisplayMember = "SupplierName";
                    cmbSupplier.ValueMember   = "SupplierID";
                    cmbSupplier.SelectedIndex = -1;
                }
                // AutoComplete
                cmbSupplier.AutoCompleteMode   = AutoCompleteMode.None;
                cmbSupplier.DropDownStyle       = ComboBoxStyle.DropDown;
                cmbSupplier.AutoCompleteMode   = AutoCompleteMode.SuggestAppend;
                cmbSupplier.AutoCompleteSource = AutoCompleteSource.ListItems;
                cmbSupplier.SelectedIndexChanged += CmbSupplier_SelectedIndexChanged;
            }
            catch (Exception ex) { MessageBox.Show($"خطأ في تحميل الشركات: {ex.Message}"); }
        }
        
        private void LoadSupplierBalance()
        {
            try
            {
                if (selectedSupplierID.HasValue)
                {
                    decimal balance = new SupplierBalanceBLL().GetSupplierBalance(selectedSupplierID.Value);
                    lblSupplierBalance.Text = $"رصيد الشركة: {balance:N0} ريال";
                    lblSupplierBalance.ForeColor = balance > 0 ? System.Drawing.Color.Red : (balance < 0 ? System.Drawing.Color.Green : System.Drawing.Color.Blue);
                }
            }
            catch { }
        }
        
        private void LoadProducts()
        {
            try
            {
                cmbProduct.SelectedIndexChanged -= CmbProduct_SelectedIndexChanged;
                using (var conn = DatabaseConnection.GetConnection())
                {
                    string q = selectedSupplierID.HasValue 
                        ? @"SELECT p.PRODUCTID, (p.PRODUCTNAME || CASE WHEN COALESCE(f.SALEPRICE_OVERRIDE, 0) > 0 THEN ' (مخفض)' ELSE '' END) AS DISPLAYNAME, (p.PRODUCTID || '_' || (CASE WHEN COALESCE(f.SALEPRICE_OVERRIDE, 0) > 0 THEN 1 ELSE 0 END)) AS UNIQUEKEY
                            FROM PRODUCTS p INNER JOIN INVENTORYFIFOLAYERS f ON p.PRODUCTID = f.PRODUCTID
                            WHERE p.ISACTIVE = 1 AND f.REMAININGQTY > 0 AND ((f.REFERENCETYPE = 'Purchase' AND EXISTS (SELECT 1 FROM PURCHASEINVOICES pi WHERE pi.PURCHASEID = f.REFERENCEID AND pi.SUPPLIERID = @SID)) OR (f.REFERENCETYPE = 'SaleReturn' AND f.SUPPLIERID = @SID))
                            GROUP BY 1, 2, 3 ORDER BY 2"
                        : @"SELECT p.PRODUCTID, p.PRODUCTNAME AS DISPLAYNAME, (p.PRODUCTID || '_0') AS UNIQUEKEY FROM PRODUCTS p WHERE p.ISACTIVE = 1 ORDER BY 2";
                    var cmd = new FbCommand(q, conn);
                    if (selectedSupplierID.HasValue) cmd.Parameters.AddWithValue("@SID", selectedSupplierID.Value);
                    var adapter = new FbDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    cmbProduct.DataSource = dt;
                    cmbProduct.DisplayMember = "DISPLAYNAME";
                    cmbProduct.ValueMember = "UNIQUEKEY";
                    cmbProduct.SelectedIndex = -1;
                }
                cmbProduct.SelectedIndexChanged += CmbProduct_SelectedIndexChanged;
            }
            catch { }
        }
        
        private void LoadProductUnits()
        {
            try
            {
                if (cmbProduct.SelectedValue == null) return;
                cmbUnit.SelectedIndexChanged -= CmbUnit_SelectedIndexChanged;
                int productId = GetSelectedProductId();
                using (var conn = DatabaseConnection.GetConnection())
                {
                    var adapter = new FbDataAdapter("SELECT UnitID, UnitName FROM ProductUnits WHERE ProductID = @P AND IsActive = 1 ORDER BY DisplayOrder", conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@P", productId);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    cmbUnit.DataSource = dt;
                    cmbUnit.DisplayMember = "UnitName";
                    cmbUnit.ValueMember = "UnitID";
                    cmbUnit.SelectedIndex = dt.Rows.Count > 0 ? 0 : -1;
                }
                cmbUnit.SelectedIndexChanged += CmbUnit_SelectedIndexChanged;
                UpdateBatchInfo();
            }
            catch { }
        }

        private void BtnAddItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (!selectedSupplierID.HasValue || cmbProduct.SelectedValue == null || dgvBatches.SelectedRows.Count == 0 || cmbUnit.SelectedValue == null)
                {
                    MessageBox.Show("تأكد من اختيار الشركة والمنتج والدفعة والوحدة", "تنبيه");
                    return;
                }
                decimal qty = 0;
                if (!decimal.TryParse(nudQuantity.Text, out qty) || qty <= 0) { MessageBox.Show("أدخل كمية صحيحة"); return; }
                
                DataRowView batchRow = dgvBatches.SelectedRows[0].DataBoundItem as DataRowView;
                int layerId = Convert.ToInt32(batchRow["LAYERID"]);
                decimal remainingBase = Convert.ToDecimal(batchRow["REMAININGQTY"]);
                DateTime? expiry = batchRow["EXPIRYDATE"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(batchRow["EXPIRYDATE"]) : null;
                string stockTypeDesc = batchRow["ADJ_COUNT_DESC"].ToString();
                int productId = GetSelectedProductId();
                int unitId = Convert.ToInt32(cmbUnit.SelectedValue);
                decimal unitPrice = decimal.Parse(txtUnitPrice.Text);

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    decimal factor = 1;
                    using (var cmd = new FbCommand("SELECT COALESCE(CONVERSIONFACTOR,1) FROM PRODUCTUNITS WHERE UNITID=@U AND PRODUCTID=@P", conn))
                    {
                        cmd.Parameters.AddWithValue("@U", unitId);
                        cmd.Parameters.AddWithValue("@P", productId);
                        object r = cmd.ExecuteScalar();
                        if (r != null && r != DBNull.Value) factor = Convert.ToDecimal(r);
                    }
                    decimal reqBase = qty * factor;
                    decimal alreadyInGridBase = 0;
                    foreach (DataRow dr in returnItemsTable.Rows)
                    {
                        if (Convert.ToInt32(dr["LayerID"]) == layerId)
                        {
                            decimal rowFactor = 1;
                            using (var cmd2 = new FbCommand("SELECT COALESCE(CONVERSIONFACTOR,1) FROM PRODUCTUNITS WHERE UNITID=@U AND PRODUCTID=@P", conn))
                            {
                                cmd2.Parameters.AddWithValue("@U", Convert.ToInt32(dr["UnitID"]));
                                cmd2.Parameters.AddWithValue("@P", productId);
                                object r2 = cmd2.ExecuteScalar();
                                if (r2 != null && r2 != DBNull.Value) rowFactor = Convert.ToDecimal(r2);
                            }
                            alreadyInGridBase += Convert.ToDecimal(dr["Quantity"]) * rowFactor;
                        }
                    }
                    if (reqBase + alreadyInGridBase > remainingBase + 0.0001m) { MessageBox.Show("الكمية تتجاوز المتاح في الدفعة"); return; }
                }

                DataRow nr = returnItemsTable.NewRow();
                nr["ProductID"] = productId; nr["ProductName"] = cmbProduct.Text; nr["UnitID"] = unitId; nr["UnitName"] = cmbUnit.Text;
                nr["StockType"] = stockTypeDesc; nr["Quantity"] = qty; nr["UnitPrice"] = unitPrice; nr["TotalPrice"] = qty * unitPrice;
                nr["LayerID"] = layerId; 
                if (expiry.HasValue) nr["ExpiryDate"] = expiry.Value; else nr["ExpiryDate"] = DBNull.Value;
                nr["BatchNumber"] = batchRow["BATCHNUMBER"];
                nr["PurchaseDate"] = batchRow["PURCHASEDATE"];
                returnItemsTable.Rows.Add(nr);
                nudQuantity.Text = "1";
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void LoadReturnReasons()
        {
            cmbReturnReason.Items.Clear();
            cmbReturnReason.Items.AddRange(new object[] { "منتج تالف", "منتج منتهي الصلاحية", "خطأ في الطلب", "أخرى" });
            cmbReturnReason.SelectedIndex = 0;
        }

        private void btnSave_Click(object sender, EventArgs e) { SavePurchaseReturn(); }

        private void SavePurchaseReturn()
        {
            if (selectedSupplierID == null || returnItemsTable.Rows.Count == 0) { MessageBox.Show("أضف بيانات المرتجع"); return; }
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    var trans = conn.BeginTransaction();
                    try
                    {
                        decimal totalReturn = 0;
                        foreach (DataRow row in returnItemsTable.Rows) totalReturn += Convert.ToDecimal(row["TotalPrice"]);
                        string returnNo = "";
                        string prefix = $"RET-{selectedSupplierID}-";
                        using (var cmdSeq = new FbCommand(@"SELECT COALESCE(MAX(CAST(SUBSTRING(RETURNNUMBER FROM " + (prefix.Length + 1) + @") AS INTEGER)), 0) + 1 
                                                            FROM PURCHASERETURNS 
                                                            WHERE SUPPLIERID = @SID AND RETURNNUMBER LIKE @Prefix", conn, trans))
                        {
                            cmdSeq.Parameters.AddWithValue("@SID", selectedSupplierID);
                            cmdSeq.Parameters.AddWithValue("@Prefix", prefix + "%");
                            returnNo = $"{prefix}{Convert.ToInt32(cmdSeq.ExecuteScalar())}";
                        }
                        var cmd = new FbCommand(@"INSERT INTO PurchaseReturns (ReturnNumber, PurchaseID, SupplierID, ReturnDate, TotalReturnAmount, ReturnReason, Notes, CreatedBy, SUPPLIERRECEIPTNO) VALUES (@RN, @PID, @SID, @RD, @TA, @RR, @N, @CB, @SR) RETURNING ReturnID", conn, trans);
                        cmd.Parameters.AddWithValue("@RN", returnNo); cmd.Parameters.AddWithValue("@PID", (object)linkedPurchaseID ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@SID", selectedSupplierID); cmd.Parameters.AddWithValue("@RD", dtpReturnDate.Value);
                        cmd.Parameters.AddWithValue("@TA", totalReturn); cmd.Parameters.AddWithValue("@RR", cmbReturnReason.Text);
                        cmd.Parameters.AddWithValue("@N", txtNotes.Text); cmd.Parameters.AddWithValue("@CB", SessionManager.CurrentUser.UserID);
                        cmd.Parameters.AddWithValue("@SR", txtSupplierReceipt.Text);
                        int returnID = Convert.ToInt32(cmd.ExecuteScalar());

                        foreach (DataRow row in returnItemsTable.Rows)
                        {
                            int pid = Convert.ToInt32(row["ProductID"]), uid = Convert.ToInt32(row["UnitID"]), lid = Convert.ToInt32(row["LayerID"]);
                            decimal qty = Convert.ToDecimal(row["Quantity"]), up = Convert.ToDecimal(row["UnitPrice"]), tp = Convert.ToDecimal(row["TotalPrice"]), factor = 1;
                            string stockType = row["StockType"].ToString();
                            DateTime? expiry = row["ExpiryDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["ExpiryDate"]) : null;
                            string batchNo = row["BatchNumber"].ToString();
                            DateTime? purchDate = row["PurchaseDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["PurchaseDate"]) : null;

                            using (var c = new FbCommand("SELECT COALESCE(CONVERSIONFACTOR,1) FROM PRODUCTUNITS WHERE UNITID=@U AND PRODUCTID=@P", conn, trans))
                            {
                                c.Parameters.AddWithValue("@U", uid); c.Parameters.AddWithValue("@P", pid);
                                object r = c.ExecuteScalar(); if (r != null && r != DBNull.Value) factor = Convert.ToDecimal(r);
                            }
                            decimal qb = qty * factor, cb = factor > 0 ? up / factor : up;
                            
                            var itmCmd = new FbCommand(@"INSERT INTO PurchaseReturnItems 
                                (ReturnID, ProductID, ReturnQuantity, UnitPrice, TotalPrice, UNITID, LAYERID, STOCKTYPE, EXPIRYDATE, BATCHNUMBER, PURCHASEDATE) 
                                VALUES (@RID, @PID, @RQ, @UP, @TP, @UID, @LID, @ST, @EXP, @BN, @PD)", conn, trans);
                            itmCmd.Parameters.AddWithValue("@RID", returnID); 
                            itmCmd.Parameters.AddWithValue("@PID", pid);
                            itmCmd.Parameters.AddWithValue("@RQ", qty); 
                            itmCmd.Parameters.AddWithValue("@UP", up); 
                            itmCmd.Parameters.AddWithValue("@TP", tp);
                            itmCmd.Parameters.AddWithValue("@UID", uid);
                            itmCmd.Parameters.AddWithValue("@LID", lid);
                            itmCmd.Parameters.AddWithValue("@ST", stockType);
                            itmCmd.Parameters.AddWithValue("@EXP", (object)expiry ?? DBNull.Value);
                            itmCmd.Parameters.AddWithValue("@BN", batchNo);
                            itmCmd.Parameters.AddWithValue("@PD", (object)purchDate ?? DBNull.Value);
                            itmCmd.ExecuteNonQuery();

                            using (var sCmd = new FbCommand("INSERT INTO StockTransactions (ProductID, TRANSACTIONTYPE, QUANTITY, REFERENCEID, REFERENCETYPE, TRANSACTIONDATE) VALUES (@P, 'خروج', @Q, @R, 'PurchaseReturn', CURRENT_TIMESTAMP)", conn, trans))
                            {
                                sCmd.Parameters.AddWithValue("@P", pid); sCmd.Parameters.AddWithValue("@Q", -qb); sCmd.Parameters.AddWithValue("@R", returnID);
                                sCmd.ExecuteNonQuery();
                            }
                            using (var lCmd = new FbCommand("INSERT INTO INVENTORYLEDGER (PRODUCTID, TRANSACTIONDATE, REFERENCETYPE, REFERENCEID, QTYIN, QTYOUT, UNITCOST, TOTALCOST) VALUES (@P, CURRENT_DATE, 'PurchaseReturn', @R, 0, @Q, @C, @T)", conn, trans))
                            {
                                lCmd.Parameters.AddWithValue("@P", pid); lCmd.Parameters.AddWithValue("@R", returnID); lCmd.Parameters.AddWithValue("@Q", qb);
                                lCmd.Parameters.AddWithValue("@C", cb); lCmd.Parameters.AddWithValue("@T", tp);
                                lCmd.ExecuteNonQuery();
                            }
                            using (var fCmd = new FbCommand("UPDATE INVENTORYFIFOLAYERS SET REMAININGQTY = REMAININGQTY - @Q WHERE LAYERID = @L", conn, trans))
                            {
                                fCmd.Parameters.AddWithValue("@Q", qb); fCmd.Parameters.AddWithValue("@L", lid);
                                fCmd.ExecuteNonQuery();
                            }
                        }
                        new SupplierBalanceBLL().DeductReturnFromSupplierBalance(selectedSupplierID.Value, totalReturn, conn, trans);
                        new AccountingBLL().PostPurchaseReturnTransaction(returnID, returnNo, totalReturn, selectedSupplierID, chkCashRefund.Checked ? "نقدي" : "آجل");
                        trans.Commit();
                        MessageBox.Show($"تم حفظ المرتجع بنجاح\nرقم السند: {returnNo}");
                        ClearForm();
                    }
                    catch { trans.Rollback(); throw; }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnClose_Click(object sender, EventArgs e) { this.Close(); }

        private void ClearForm()
        {
            selectedSupplierID = null; returnItemsTable.Clear(); if (batchesTable != null) batchesTable.Clear();
            txtNotes.Text = ""; txtSupplierReceipt.Text = ""; cmbReturnReason.SelectedIndex = 0; dtpReturnDate.Value = DateTime.Now;
            cmbSupplier.SelectedIndex = -1; cmbProduct.SelectedIndex = -1; lblSupplierBalance.Text = "رصيد الشركة: 0";
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter && !(ActiveControl is DataGridView) && !(ActiveControl is NumericUpDown))
            {
                SelectNextControl(ActiveControl, true, true, true, true);
                return true;
            }
            if (keyData == Keys.F2) { BtnAddItem_Click(null, null); return true; }
            if (keyData == Keys.F9) { btnSave_Click(null, null); return true; }
            if (keyData == Keys.Escape) { this.Close(); return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private class ComboBoxItem { public string Text { get; set; } public string Value { get; set; } public override string ToString() => Text; }

        private string BuildSmartQtyDisplay(decimal qtyInBase, List<UnitInfo> units)
        {
            if (qtyInBase <= 0) return "-";
            if (units == null || units.Count == 0) return $"{qtyInBase:N0}";
            var parts = new List<string>();
            decimal remaining = qtyInBase;
            foreach (var u in units)
            {
                if (u.Factor <= 0 || remaining < u.Factor) continue;
                int count = (int)(remaining / u.Factor);
                if (count > 0) { parts.Add($"{count} {u.UnitName}"); remaining -= count * u.Factor; }
            }
            if (remaining > 0.001m) parts.Add($"{remaining:N3}");
            return parts.Count > 0 ? string.Join(" + ", parts) : $"{qtyInBase:N3}";
        }

        private class UnitInfo
        {
            public int UnitID { get; set; }
            public string UnitName { get; set; }
            public decimal Factor { get; set; }
        }
    }
}
