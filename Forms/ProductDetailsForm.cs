using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using InventaPro.Helpers;
using InventaPro.Models;

namespace InventaPro.Forms
{
    public partial class ProductDetailsForm : Form
    {
        public ProductDetailsForm(Product product, List<ProductUnitDetails> units, List<ProductPriceDetails> prices)
        {
            InitializeComponent();
            PopulateData(product, units, prices);
        }

        private void PopulateData(Product product, List<ProductUnitDetails> units, List<ProductPriceDetails> prices)
        {
            this.Text = $"تفاصيل المنتج: {product.ProductName}";

            // نوع البند
            string typeLabel = product.AdjCount == 0 ? "عادي"
                : product.AdjCount == 1 ? "مخفض"
                : $"مخفض {product.AdjCount - 1}";
            this.Text += $"  [{typeLabel}]";

            // ── المعلومات الأساسية ────────────────────────────────────────────
            valCode.Text     = product.InternalCode ?? "-";
            valName.Text     = product.ProductName  ?? "-";
            valCategory.Text = product.CategoryName ?? "غير محدد";
            valSupplier.Text = string.IsNullOrWhiteSpace(product.SupplierName) ? "غير محدد" : product.SupplierName;
            valMinStock.Text = AccountingFormatHelper.FormatAmount(product.MinimumStock);

            // عرض الكمية الذكي: 2 كرتون + 3 باكت + 5 قطعة
            string smartStock = BuildSmartQtyDisplay(product.CurrentStock, units);
            valStock.Text = smartStock;

            if (product.CurrentStock <= product.MinimumStock)
            {
                valStock.BackColor = Color.FromArgb(255, 220, 220);
                valStock.ForeColor = Color.DarkRed;
            }
            else
            {
                valStock.BackColor = Color.FromArgb(220, 255, 220);
                valStock.ForeColor = Color.DarkGreen;
            }

            // ── جدول الوحدات ─────────────────────────────────────────────────
            GridHelper.ApplyStyle(dgvUnits);
            dgvUnits.Rows.Clear();
            foreach (var unit in units)
            {
                int idx = dgvUnits.Rows.Add();
                var row = dgvUnits.Rows[idx];
                row.Cells["UnitName"].Value         = unit.UnitName;
                row.Cells["ConversionFactor"].Value = unit.ConversionFactor;
                // عرض الكمية بالوحدة الحالية بشكل ذكي
                row.Cells["StockInUnit"].Value      = unit.ConversionFactor > 0
                    ? AccountingFormatHelper.FormatAmount(Math.Floor(product.CurrentStock / unit.ConversionFactor))
                    : "-";
                row.Cells["PricesCount"].Value      = unit.PricesCount;
                row.Cells["IsBaseUnit"].Value       = unit.IsBaseUnit ? "✓" : "";

                if (unit.IsBaseUnit)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(235, 255, 235);
                    row.DefaultCellStyle.ForeColor = Color.DarkGreen;
                    row.DefaultCellStyle.Font      = new Font(dgvUnits.Font, FontStyle.Bold);
                }
                if (!unit.HasCompletePrices)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 235);
                    row.DefaultCellStyle.ForeColor = Color.DarkRed;
                }
            }

            // ── جدول الأسعار ─────────────────────────────────────────────────
            GridHelper.ApplyStyle(dgvPrices);
            dgvPrices.Rows.Clear();
            foreach (var price in prices)
            {
                int idx = dgvPrices.Rows.Add();
                var row = dgvPrices.Rows[idx];
                row.Cells["PriceUnitName"].Value     = price.UnitName;
                row.Cells["PriceCategoryName"].Value = price.CategoryName;
                row.Cells["PurchasePrice"].Value     = price.PurchasePrice;
                row.Cells["SalePrice"].Value         = price.SalePrice;
                row.Cells["ProfitAmount"].Value      = price.ProfitAmount;
                row.Cells["ProfitPercentage"].Value  = price.ProfitPercentage;

                if (price.IsProfitable)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(235, 255, 235);
                    row.DefaultCellStyle.ForeColor = Color.DarkGreen;
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 235);
                    row.DefaultCellStyle.ForeColor = Color.DarkRed;
                }
            }

            // تنسيق أعمدة المبالغ
            GridHelper.ApplySmartFormat(dgvPrices, "PurchasePrice", "SalePrice", "ProfitAmount");
            foreach (DataGridViewColumn col in dgvPrices.Columns)
                if (col.Name == "ProfitPercentage")
                {
                    col.DefaultCellStyle.Format = "#,##0.##";
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
        }

        /// <summary>
        /// يحوّل الكمية الإجمالية (بالوحدة الأساسية) إلى نص ذكي:
        /// مثال: 25 قطعة → "2 كرتون + 1 باكت + 5 قطعة" (إذا كرتون=10، باكت=5)
        /// </summary>
        private string BuildSmartQtyDisplay(decimal totalBase, List<ProductUnitDetails> units)
        {
            if (units == null || units.Count == 0)
                return AccountingFormatHelper.FormatAmount(totalBase);

            // ترتيب تنازلي حسب معامل التحويل (الأكبر أولاً)
            var sorted = units
                .Where(u => u.ConversionFactor > 0)
                .OrderByDescending(u => u.ConversionFactor)
                .ToList();

            if (sorted.Count == 0)
                return AccountingFormatHelper.FormatAmount(totalBase);

            var parts = new List<string>();
            decimal remaining = totalBase;

            foreach (var u in sorted)
            {
                if (remaining <= 0) break;
                decimal count = Math.Floor(remaining / u.ConversionFactor);
                if (count > 0)
                {
                    parts.Add($"{AccountingFormatHelper.FormatAmount(count)} {u.UnitName}");
                    remaining -= count * u.ConversionFactor;
                }
            }

            // إذا بقي كسر
            if (remaining > 0.001m)
                parts.Add(AccountingFormatHelper.FormatAmount(remaining));

            return parts.Count > 0 ? string.Join(" + ", parts) : AccountingFormatHelper.FormatAmount(totalBase);
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();
    }
}
