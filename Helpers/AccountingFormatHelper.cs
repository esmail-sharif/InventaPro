using System;
using System.Globalization;
using System.Windows.Forms;

namespace InventaPro.Helpers
{
    /// <summary>
    /// تنسيق موحد للواجهات المحاسبية:
    /// - أرقام إنجليزية دائماً
    /// - تاريخ ميلادي
    /// - مبالغ: بدون منازل عشرية إذا كانت صحيحة، منزلتان فقط إذا كان هناك كسر
    /// </summary>
    public static class AccountingFormatHelper
    {
        /// <summary>
        /// صيغة المبلغ الذكية: بدون منازل عشرية إذا كانت القيمة صحيحة،
        /// منزلتان فقط إذا كان هناك كسر.
        /// مثال: 100 → "100"، 100.5 → "100.50"، 100.55 → "100.55"
        /// </summary>
        public const string SmartFormat = "#,##0.##";

        /// <summary>صيغة المبلغ الثابتة: منزلتان عشريتان دائماً.</summary>
        public const string AmountFormat = "N2";

        /// <summary>صيغة المبلغ بدون عشرات.</summary>
        public const string AmountFormatNoDecimals = "N0";

        /// <summary>صيغة التاريخ القصيرة: yyyy/MM/dd</summary>
        public const string DateFormatShort = "yyyy/MM/dd";

        /// <summary>صيغة التاريخ مع الوقت.</summary>
        public const string DateTimeFormat = "yyyy/MM/dd HH:mm";

        /// <summary>Culture ثابت يستخدم أرقاماً إنجليزية.</summary>
        public static readonly CultureInfo DisplayCulture = BuildDisplayCulture();

        private static CultureInfo BuildDisplayCulture()
        {
            var c = new CultureInfo("en-US");
            c.NumberFormat.NumberDecimalSeparator = ".";
            c.NumberFormat.NumberGroupSeparator   = ",";
            c.DateTimeFormat.ShortDatePattern     = "yyyy/MM/dd";
            c.DateTimeFormat.LongDatePattern      = "yyyy/MM/dd";
            c.DateTimeFormat.DateSeparator        = "/";
            return c;
        }

        // للتوافق مع الكود القديم
        private static readonly CultureInfo DefaultCulture = DisplayCulture;

        /// <summary>
        /// تنسيق مبلغ: بدون منازل عشرية إذا كانت القيمة صحيحة، منزلتان إذا كان هناك كسر.
        /// </summary>
        public static string FormatAmount(decimal amount, bool smart = true)
        {
            if (!smart) return amount.ToString(AmountFormat, DisplayCulture);
            // إذا كانت القيمة صحيحة → بدون منازل عشرية
            if (amount == Math.Floor(amount))
                return amount.ToString("#,##0", DisplayCulture);
            // إذا كان هناك كسر → منزلتان فقط
            return amount.ToString("#,##0.##", DisplayCulture);
        }

        /// <summary>تنسيق تاريخ للعرض.</summary>
        public static string FormatDate(DateTime date, bool shortOnly = true)
        {
            return date.ToString(shortOnly ? DateFormatShort : DateTimeFormat, DisplayCulture);
        }

        /// <summary>تطبيق تنسيق محاسبي على عمود مبالغ في DataGridView.</summary>
        public static void ApplyAmountColumnStyle(DataGridViewColumn column, string headerText = null, int minimumWidth = 90)
        {
            if (column == null) return;
            if (!string.IsNullOrEmpty(headerText))
                column.HeaderText = headerText;
            column.DefaultCellStyle.Format = SmartFormat;
            column.DefaultCellStyle.FormatProvider = DisplayCulture;
            column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            column.DefaultCellStyle.NullValue = "0";
            if (minimumWidth > 0 && column.Width < minimumWidth)
                column.MinimumWidth = minimumWidth;
        }

        /// <summary>تطبيق تنسيق عمود تاريخ.</summary>
        public static void ApplyDateColumnStyle(DataGridViewColumn column, string headerText = null)
        {
            if (column == null) return;
            if (!string.IsNullOrEmpty(headerText))
                column.HeaderText = headerText;
            column.DefaultCellStyle.Format = DateFormatShort;
            column.DefaultCellStyle.FormatProvider = DisplayCulture;
            column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        /// <summary>تطبيق تنسيق محاسبي على شبكة.</summary>
        public static void ApplyAccountingGridStyle(DataGridView dgv, bool alternatingRows = true)
        {
            if (dgv == null) return;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(53, 73, 94);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font(dgv.Font.FontFamily, dgv.Font.Size, System.Drawing.FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersHeight = 28;
            dgv.RowHeadersVisible = true;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            if (alternatingRows)
            {
                dgv.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(248, 248, 248);
                dgv.RowsDefaultCellStyle.BackColor = System.Drawing.Color.White;
            }
        }

        /// <summary>تطبيق تنسيق أعمدة المبالغ في الشبكة.</summary>
        public static void ApplyAmountFormatToColumns(DataGridView dgv, params string[] amountColumnNames)
        {
            if (dgv?.Columns == null || amountColumnNames == null) return;
            foreach (var name in amountColumnNames)
            {
                var col = dgv.Columns[name];
                if (col != null)
                    ApplyAmountColumnStyle(col, null, 100);
            }
        }
    }
}
