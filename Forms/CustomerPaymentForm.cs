using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using InventaPro.BLL;
using InventaPro.DAL;
using InventaPro.Helpers;
using InventaPro.Models;

namespace InventaPro.Forms
{
    public partial class CustomerPaymentForm : Form
    {
        private int? selectedCustomerID = null;
        private int? selectedSupplierID = null;
        private DataTable pendingInvoicesTable;
        private int? preselectedCustomerId;
        private int? preselectedSaleInvoiceId;

        public CustomerPaymentForm()
        {
            InitializeComponent();
            LoadCustomers();
            LoadSuppliersFilter();
        }

        /// <summary>فتح النموذج مع تحديد عميل و/أو فاتورة مسبقاً (مثلاً عند الفتح من بحث الفواتير).</summary>
        public CustomerPaymentForm(int? customerId, int? saleInvoiceId = null)
        {
            InitializeComponent();
            preselectedCustomerId = customerId;
            preselectedSaleInvoiceId = saleInvoiceId;
        }

        private void CustomerPaymentForm_Load(object sender, EventArgs e)
        {
            FormSmartHelper.SetAcceptCancelButtons(this, btnSave, btnClose);
            LoadSuppliersFilter();
            LoadCustomers();
            LoadPaymentMethods();
            dtpPaymentDate.Value = DateTime.Now;
            FormSmartHelper.SetTabOrderRightToLeft(this);
            if (preselectedCustomerId.HasValue && preselectedCustomerId.Value > 0)
            {
                SelectCustomerAndInvoice();
            }
        }

        private void SelectCustomerAndInvoice()
        {
            if (!preselectedCustomerId.HasValue || cmbCustomer.DataSource == null) return;
            cmbCustomer.SelectedIndexChanged -= cmbCustomer_SelectedIndexChanged;
            try
            {
                cmbCustomer.SelectedValue = preselectedCustomerId.Value;
                selectedCustomerID = preselectedCustomerId;
                if (selectedCustomerID.HasValue)
                {
                    LoadPendingInvoices(selectedCustomerID.Value);
                    LoadCustomerBalances(selectedCustomerID.Value);
                    UpdateTotalRemaining();
                    if (preselectedSaleInvoiceId.HasValue && pendingInvoicesTable != null)
                    {
                        SelectOnlyThisInvoiceAndSetAmount();
                    }
                    UpdateDistribution();
                }
            }
            finally
            {
                cmbCustomer.SelectedIndexChanged += cmbCustomer_SelectedIndexChanged;
            }
        }

        private void SelectOnlyThisInvoiceAndSetAmount()
        {
            if (pendingInvoicesTable == null || !preselectedSaleInvoiceId.HasValue || preselectedSaleInvoiceId.Value <= 0) return;
            string saleIdCol = GetTableColumnName(pendingInvoicesTable, "SaleID");
            string remainingCol = GetTableColumnName(pendingInvoicesTable, "RemainingAmount");
            if (saleIdCol == null) return;
            foreach (DataRow row in pendingInvoicesTable.Rows)
            {
                int saleId = row[saleIdCol] != DBNull.Value ? Convert.ToInt32(row[saleIdCol]) : 0;
                row["Selected"] = (saleId == preselectedSaleInvoiceId.Value);
            }
            var rowForInvoice = pendingInvoicesTable.AsEnumerable()
                .FirstOrDefault(r => r[saleIdCol] != DBNull.Value && Convert.ToInt32(r[saleIdCol]) == preselectedSaleInvoiceId.Value);
            if (rowForInvoice != null && remainingCol != null && rowForInvoice[remainingCol] != DBNull.Value)
            {
                decimal remaining = Convert.ToDecimal(rowForInvoice[remainingCol]);
                if (remaining > 0 && nudPaidAmount != null)
                    nudPaidAmount.Value = Math.Min(nudPaidAmount.Maximum, remaining);
            }
            if (dgvPendingInvoices.DataSource != null)
                dgvPendingInvoices.Refresh();
        }

        private void LoadCustomers()
        {
            try
            {
                SaleBLL saleBLL = new SaleBLL();
                var customers = saleBLL.GetAllCustomers();
                
                // إيقاف الأحداث مؤقتاً أثناء التحميل
                cmbCustomer.SelectedIndexChanged -= cmbCustomer_SelectedIndexChanged;
                
                cmbCustomer.DataSource = customers;
                cmbCustomer.DisplayMember = "CustomerName";
                cmbCustomer.ValueMember = "CustomerID";
                cmbCustomer.SelectedIndex = -1;
                
                // إعادة تفعيل الأحداث
                cmbCustomer.SelectedIndexChanged += cmbCustomer_SelectedIndexChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل العملاء: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPaymentMethods()
        {
            cmbPaymentMethod.Items.Clear();
            cmbPaymentMethod.Items.Add("نقدي");
            cmbPaymentMethod.Items.Add("شيك");
            cmbPaymentMethod.Items.Add("تحويل بنكي");
            cmbPaymentMethod.Items.Add("بطاقة");
            cmbPaymentMethod.SelectedIndex = 0;
        }

        private void cmbCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCustomer.SelectedIndex >= 0 && cmbCustomer.SelectedValue != null)
            {
                // التحقق من أن القيمة رقم صحيح
                if (int.TryParse(cmbCustomer.SelectedValue.ToString(), out int customerId))
                {
                    selectedCustomerID = customerId;
                    LoadPendingInvoices(selectedCustomerID.Value);
                    LoadCustomerBalances(selectedCustomerID.Value);
                    UpdateTotalRemaining();
                }
            }
        }

        private void LoadCustomerBalances(int customerID)
        {
            try
            {
                BalanceDAL balanceDAL = new BalanceDAL();
                decimal totalBalance = balanceDAL.GetTotalAvailableCustomerBalance(customerID);
                
                if (totalBalance > 0)
                {
                    lblTotalRemaining.Text += $" | رصيد متاح: {totalBalance:N0}";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"خطأ في تحميل الأرصدة: {ex.Message}");
            }
        }

        private void LoadPendingInvoices(int customerID)
        {
            try
            {
                InventaPro.DAL.PaymentDAL paymentDAL = new InventaPro.DAL.PaymentDAL();
                pendingInvoicesTable = paymentDAL.GetPendingSaleInvoices(customerID, selectedSupplierID);
                
                // إضافة عمود للتحديد
                if (!pendingInvoicesTable.Columns.Contains("Selected"))
                {
                    pendingInvoicesTable.Columns.Add("Selected", typeof(bool));
                    // تحديد جميع الفواتير افتراضياً
                    foreach (DataRow row in pendingInvoicesTable.Rows)
                    {
                        row["Selected"] = true;
                    }
                }
                
                dgvPendingInvoices.DataSource = pendingInvoicesTable;
                
                if (dgvPendingInvoices.Columns.Count > 0)
                {
                    SetColumnHeader(dgvPendingInvoices, "SaleID", "المعرف", visible: false);
                    SetColumnHeader(dgvPendingInvoices, "Selected", "تحديد");
                    var selCol = GetGridColumnName(dgvPendingInvoices, "Selected");
                    if (selCol != null) { dgvPendingInvoices.Columns[selCol].DisplayIndex = 0; dgvPendingInvoices.Columns[selCol].Width = 50; }
                    SetColumnHeader(dgvPendingInvoices, "InvoiceNumber", "رقم الفاتورة");
                    SetColumnHeader(dgvPendingInvoices, "SupplierInvoiceNumber", "رقم فاتورة الشركة");
                    SetColumnHeader(dgvPendingInvoices, "InvoiceDate", "التاريخ");
                    SetColumnHeader(dgvPendingInvoices, "SupplierName", "الشركة");
                    SetColumnHeader(dgvPendingInvoices, "TotalAmount", "الإجمالي");
                    SetColumnHeader(dgvPendingInvoices, "DiscountAmount", "الخصم");
                    SetColumnHeader(dgvPendingInvoices, "ReturnAmount", "المرتجع");
                    SetColumnHeader(dgvPendingInvoices, "NetAmount", "الصافي");
                    SetColumnHeader(dgvPendingInvoices, "PaidAmount", "المدفوع");
                    SetColumnHeader(dgvPendingInvoices, "RemainingAmount", "المتبقي");
                    // تنسيق المبالغ
                    foreach (string col in new[] { "TotalAmount", "DiscountAmount", "ReturnAmount", "NetAmount", "PaidAmount", "RemainingAmount" })
                    {
                        string n = GetGridColumnName(dgvPendingInvoices, col);
                        if (n != null) dgvPendingInvoices.Columns[n].DefaultCellStyle.Format = "N0";
                    }
                    string selColName = GetGridColumnName(dgvPendingInvoices, "Selected");
                    foreach (DataGridViewColumn c in dgvPendingInvoices.Columns)
                        c.ReadOnly = (selColName != null && c.Name == selColName) ? false : true;
                }
                
                // إضافة حدث لتحديث التوزيع عند تغيير التحديد
                dgvPendingInvoices.CellValueChanged += DgvPendingInvoices_CellValueChanged;
                dgvPendingInvoices.CurrentCellDirtyStateChanged += DgvPendingInvoices_CurrentCellDirtyStateChanged;

                UpdateTotalRemaining();
                UpdateDistribution();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل الفواتير المعلقة: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void DgvPendingInvoices_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvPendingInvoices.IsCurrentCellDirty)
            {
                dgvPendingInvoices.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }
        
        private void DgvPendingInvoices_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            string selCol = GetGridColumnName(dgvPendingInvoices, "Selected");
            if (e.ColumnIndex >= 0 && selCol != null && dgvPendingInvoices.Columns[e.ColumnIndex].Name == selCol)
            {
                UpdateTotalRemaining();
                UpdateDistribution();
            }
        }

        private static string GetGridColumnName(DataGridView dgv, string preferredName)
        {
            if (dgv.Columns.Contains(preferredName)) return preferredName;
            foreach (DataGridViewColumn c in dgv.Columns)
                if (string.Equals(c.Name, preferredName, StringComparison.OrdinalIgnoreCase)) return c.Name;
            return null;
        }

        private static void SetColumnHeader(DataGridView dgv, string preferredName, string headerText, bool visible = true)
        {
            string name = GetGridColumnName(dgv, preferredName);
            if (name == null) return;
            dgv.Columns[name].HeaderText = headerText;
            dgv.Columns[name].Visible = visible;
        }

        private static string GetTableColumnName(DataTable dt, string preferredName)
        {
            if (dt.Columns.Contains(preferredName)) return preferredName;
            foreach (DataColumn c in dt.Columns)
                if (string.Equals(c.ColumnName, preferredName, StringComparison.OrdinalIgnoreCase)) return c.ColumnName;
            return null;
        }

        private void UpdateTotalRemaining()
        {
            if (pendingInvoicesTable == null || pendingInvoicesTable.Rows.Count == 0)
            {
                lblTotalRemaining.Text = "إجمالي المتبقي: 0";
                if (nudPaidAmount != null) nudPaidAmount.Maximum = 999999999;
                return;
            }

            string colRemaining = GetTableColumnName(pendingInvoicesTable, "RemainingAmount");
            decimal totalRemaining = 0;
            foreach (DataRow row in pendingInvoicesTable.Rows)
            {
                bool isSelected = row["Selected"] != DBNull.Value && Convert.ToBoolean(row["Selected"]);
                if (isSelected && colRemaining != null && row[colRemaining] != DBNull.Value)
                    totalRemaining += Convert.ToDecimal(row[colRemaining]);
            }

            lblTotalRemaining.Text = $"إجمالي المتبقي: {totalRemaining:N0}";
            // حد أقصى للمبلغ المدفوع = إجمالي المديونية المتبقية
            nudPaidAmount.Maximum = totalRemaining > 0 ? totalRemaining : 0;
            if (nudPaidAmount.Value > nudPaidAmount.Maximum)
                nudPaidAmount.Value = nudPaidAmount.Maximum;
        }

        private void nudPaidAmount_ValueChanged(object sender, EventArgs e)
        {
            UpdateDistribution();
        }

        private void UpdateDistribution()
        {
            if (pendingInvoicesTable == null || pendingInvoicesTable.Rows.Count == 0)
            {
                lblDistribution.Text = "التوزيع: لا توجد فواتير";
                return;
            }

            decimal remainingPayment = nudPaidAmount.Value;
            string distribution = "التوزيع:\n";
            int invoiceCount = 0;
            string colRem = GetTableColumnName(pendingInvoicesTable, "RemainingAmount");
            string colInvNum = GetTableColumnName(pendingInvoicesTable, "InvoiceNumber");

            foreach (DataRow row in pendingInvoicesTable.Rows)
            {
                if (remainingPayment <= 0) break;

                bool isSelected = row["Selected"] != DBNull.Value && Convert.ToBoolean(row["Selected"]);
                if (!isSelected) continue;
                if (colRem == null || colInvNum == null) continue;

                decimal invoiceRemaining = row[colRem] != DBNull.Value ? Convert.ToDecimal(row[colRem]) : 0;
                decimal paymentForThisInvoice = Math.Min(remainingPayment, invoiceRemaining);

                if (paymentForThisInvoice > 0)
                {
                    distribution += $"• {row[colInvNum]}: {paymentForThisInvoice:N0}\n";
                    remainingPayment -= paymentForThisInvoice;
                    invoiceCount++;
                }
            }

            if (invoiceCount == 0)
            {
                distribution += "لا يوجد توزيع";
            }
            else if (remainingPayment > 0)
            {
                distribution += $"\nالمتبقي من الدفعة: {remainingPayment:N0}";
            }

            lblDistribution.Text = distribution;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!FormSmartHelper.ValidateRequired(cmbCustomer, "العميل", out string err))
            {
                UIHelper.ShowWarning(err, "تنبيه");
                return;
            }
            if (pendingInvoicesTable == null || pendingInvoicesTable.Rows.Count == 0)
            {
                UIHelper.ShowWarning("لا توجد فواتير معلقة لهذا العميل", "تنبيه");
                return;
            }
            if (nudPaidAmount.Value <= 0)
            {
                UIHelper.ShowWarning("الرجاء إدخال المبلغ المدفوع", "تنبيه");
                nudPaidAmount.Focus();
                return;
            }

            // شرط: المبلغ المدخل لا يتجاوز إجمالي المديونية (المتبقي من الفواتير المحددة)
            string colRemainingForTotal = GetTableColumnName(pendingInvoicesTable, "RemainingAmount");
            decimal totalRemainingForSelected = 0;
            foreach (DataRow row in pendingInvoicesTable.Rows)
            {
                bool isSelected = row["Selected"] != DBNull.Value && Convert.ToBoolean(row["Selected"]);
                if (isSelected && colRemainingForTotal != null && row[colRemainingForTotal] != DBNull.Value)
                    totalRemainingForSelected += Convert.ToDecimal(row[colRemainingForTotal]);
            }
            if (nudPaidAmount.Value > totalRemainingForSelected)
            {
                MessageBox.Show($"المبلغ المدخل ({nudPaidAmount.Value:N2} ريال) لا يمكن أن يكون أكبر من إجمالي المديونية المتبقية ({totalRemainingForSelected:N2} ريال).", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudPaidAmount.Focus();
                return;
            }

            if (selectedSupplierID == null || selectedSupplierID.Value <= 0)
            {
                UIHelper.ShowWarning("الرجاء اختيار الشركة لتوليد تسلسل السند الخاص بها", "تنبيه");
                cmbSupplierFilter?.Focus();
                return;
            }

            try
            {
                InventaPro.DAL.PaymentDAL paymentDAL = new InventaPro.DAL.PaymentDAL();

                // إنشاء سند القبض
                InventaPro.Models.PaymentVoucher voucher = new InventaPro.Models.PaymentVoucher
                {
                    VoucherNumber = paymentDAL.GenerateVoucherNumber("قبض", selectedSupplierID),
                    VoucherType = "قبض",
                    VoucherDate = dtpPaymentDate.Value,
                    CustomerID = selectedCustomerID.Value,
                    SupplierID = selectedSupplierID,
                    PartyName = cmbCustomer.Text,
                    TotalAmount = nudPaidAmount.Value,
                    PaymentMethod = cmbPaymentMethod.Text,
                    Notes = txtNotes.Text.Trim(),
                    Status = "Active",
                    CreatedBy = SessionManager.CurrentUser.UserID
                };

                // توزيع المبلغ على الفواتير المحددة فقط
                List<InventaPro.Models.PaymentVoucherDetail> details = new List<InventaPro.Models.PaymentVoucherDetail>();
                decimal remainingPayment = nudPaidAmount.Value;

                string colSaleID = GetTableColumnName(pendingInvoicesTable, "SaleID");
                string colInvoiceNumber = GetTableColumnName(pendingInvoicesTable, "InvoiceNumber");
                string colNetAmount = GetTableColumnName(pendingInvoicesTable, "NetAmount");
                string colPaidAmount = GetTableColumnName(pendingInvoicesTable, "PaidAmount");
                string colRemainingAmount = GetTableColumnName(pendingInvoicesTable, "RemainingAmount");
                foreach (DataRow row in pendingInvoicesTable.Rows)
                {
                    if (remainingPayment <= 0) break;

                    bool isSelected = row["Selected"] != DBNull.Value && Convert.ToBoolean(row["Selected"]);
                    if (!isSelected) continue;
                    if (colSaleID == null || colInvoiceNumber == null || colNetAmount == null || colPaidAmount == null || colRemainingAmount == null) continue;

                    int saleID = Convert.ToInt32(row[colSaleID]);
                    string invoiceNumber = row[colInvoiceNumber].ToString();
                    decimal netAmount = row[colNetAmount] != DBNull.Value ? Convert.ToDecimal(row[colNetAmount]) : 0;
                    decimal previousPaid = row[colPaidAmount] != DBNull.Value ? Convert.ToDecimal(row[colPaidAmount]) : 0;
                    decimal invoiceRemaining = row[colRemainingAmount] != DBNull.Value ? Convert.ToDecimal(row[colRemainingAmount]) : 0;
                    decimal paymentForThisInvoice = Math.Min(remainingPayment, invoiceRemaining);

                    if (paymentForThisInvoice > 0)
                    {
                        details.Add(new InventaPro.Models.PaymentVoucherDetail
                        {
                            SaleInvoiceID = saleID,
                            InvoiceNumber = invoiceNumber,
                            InvoiceTotalAmount = netAmount,
                            PreviousPaidAmount = previousPaid,
                            PaidAmount = paymentForThisInvoice,
                            RemainingAmount = invoiceRemaining - paymentForThisInvoice
                        });

                        remainingPayment -= paymentForThisInvoice;
                    }
                }
                
                if (details.Count == 0)
                {
                    MessageBox.Show("الرجاء تحديد فاتورة واحدة على الأقل", "تنبيه",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // حفظ السند
                int voucherID = paymentDAL.CreatePaymentVoucher(voucher, details);

                // إنشاء قيد محاسبي للدفعة
                try
                {
                    AccountingBLL accountingBLL = new AccountingBLL();
                    accountingBLL.PostCustomerPaymentTransaction(
                        voucherID,
                        voucher.VoucherNumber,
                        voucher.TotalAmount,
                        voucher.PaymentMethod ?? "نقدي",
                        transactionDate: voucher.VoucherDate
                    );
                }
                catch (Exception accEx)
                {
                    // لا نوقف العملية إذا فشل القيد المحاسبي
                    System.Diagnostics.Debug.WriteLine($"فشل إنشاء القيد المحاسبي: {accEx.Message}");
                }

                MessageBox.Show(
                    $"تم حفظ سند القبض بنجاح\n\n" +
                    $"رقم السند: {voucher.VoucherNumber}\n" +
                    $"المبلغ: {voucher.TotalAmount:N0}\n" +
                    $"عدد الفواتير المسددة: {details.Count}",
                    "نجح",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // عرض خيار الطباعة
                DialogResult printResult = MessageBox.Show("هل تريد طباعة سند القبض؟", "طباعة",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (printResult == DialogResult.Yes)
                {
                    InventaPro.Helpers.VoucherPrinter printer = new InventaPro.Helpers.VoucherPrinter();
                    printer.PrintReceiptVoucher(voucherID);
                }

                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في حفظ سند القبض: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearForm()
        {
            cmbCustomer.SelectedIndex = -1;
            if (cmbSupplierFilter != null) cmbSupplierFilter.SelectedIndex = 0;
            selectedSupplierID = null;
            selectedCustomerID = null;
            pendingInvoicesTable = null;
            dgvPendingInvoices.DataSource = null;
            nudPaidAmount.Value = 0;
            txtNotes.Clear();
            lblTotalRemaining.Text = "إجمالي المتبقي: 0";
            lblDistribution.Text = "التوزيع: -";
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Enter:
                    // Enter ينتقل للحقل التالي
                    SelectNextControl(ActiveControl, true, true, true, true);
                    return true;
                case Keys.F9:
                    btnSave_Click(null, null);
                    return true;
                case Keys.Escape:
                    this.Close();
                    return true;
                case Keys.Control | Keys.S:
                    btnSave_Click(null, null);
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void cmbSupplierFilter_SelectedIndexChanged(object sender, EventArgs e)
        { 
            selectedSupplierID = null;
            if (cmbSupplierFilter?.SelectedValue != null &&
                int.TryParse(cmbSupplierFilter.SelectedValue.ToString(), out int sid) && sid > 0)
                selectedSupplierID = sid;
            if (selectedCustomerID.HasValue)
                LoadPendingInvoices(selectedCustomerID.Value);
        }

        private void LoadSuppliersFilter()
        {
            try
            {
                if (cmbSupplierFilter == null) return;
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    var adapter = new FirebirdSql.Data.FirebirdClient.FbDataAdapter(
                        "SELECT SUPPLIERID, SUPPLIERNAME FROM SUPPLIERS WHERE ISACTIVE = 1 ORDER BY SUPPLIERNAME", conn);
                    var dt = new DataTable();
                    adapter.Fill(dt);
                    var all = dt.NewRow();
                    all["SUPPLIERID"] = 0;
                    all["SUPPLIERNAME"] = "-- فلترة بالشركة --";
                    dt.Rows.InsertAt(all, 0);
                    cmbSupplierFilter.DataSource = dt;
                    cmbSupplierFilter.DisplayMember = "SUPPLIERNAME";
                    cmbSupplierFilter.ValueMember = "SUPPLIERID";
                    cmbSupplierFilter.SelectedIndex = 0;
                }
            }
            catch { }
        }
    }
}
