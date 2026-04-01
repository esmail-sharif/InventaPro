using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.DAL;

namespace InventaPro.Helpers
{
    /// <summary>
    /// مساعد موحّد لتنسيق DataGridView: أسماء عربية، عرض الأعمدة، ارتفاع الصفوف، تنسيق المبالغ الذكي.
    /// المبالغ: بدون منازل عشرية إلا إذا وجدت قيمة كسرية (#,##0.####).
    /// </summary>
    public static class GridHelper
    {
        // ── ثوابت التنسيق ────────────────────────────────────────────────────
        /// <summary>بدون منازل عشرية إذا كانت القيمة صحيحة، منزلتان إذا كان هناك كسر.</summary>
        public const string SmartAmountFormat = "#,##0.##";
        public const string DateFormat        = "yyyy/MM/dd";
        public const int    DefaultRowHeight  = 28;

        private static readonly Color HeaderBack  = Color.FromArgb(44, 62, 80);
        private static readonly Color HeaderFore  = Color.White;
        private static readonly Color AltRowBack  = Color.FromArgb(245, 248, 252);
        private static readonly Font  HeaderFont  = new Font("Segoe UI", 9f, FontStyle.Bold);

        // ── تطبيق الستايل العام على أي DataGridView ──────────────────────────
        public static void ApplyStyle(DataGridView dgv, int rowHeight = DefaultRowHeight)
        {
            if (dgv == null) return;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = HeaderBack;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = HeaderFore;
            dgv.ColumnHeadersDefaultCellStyle.Font      = HeaderFont;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersHeight = 32;
            dgv.RowTemplate.Height  = rowHeight;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = AltRowBack;
            dgv.GridColor           = Color.FromArgb(220, 220, 220);
            dgv.BorderStyle         = BorderStyle.None;
            dgv.CellBorderStyle     = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9f);
        }

        // ── تطبيق تنسيق موحد تلقائي بعد تعيين DataSource ───────────────────
        public static void AutoFormat(DataGridView dgv)
        {
            if (dgv == null || dgv.Columns.Count == 0) return;
            ApplyStyle(dgv);
            var culture = AccountingFormatHelper.DisplayCulture;
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                string n = col.Name.ToUpperInvariant();
                if (n.Contains("AMOUNT") || n.Contains("PRICE") || n.Contains("COST") ||
                    n.Contains("PROFIT") || n.Contains("TOTAL") || n.Contains("PAID") ||
                    n.Contains("REMAIN") || n.Contains("DISCOUNT") || n.Contains("BALANCE") ||
                    n.Contains("IMPACT") || (n.Contains("QTY") && !n.Contains("DISPLAY")) ||
                    (n.Contains("QUANTITY") && !n.Contains("DISPLAY")))
                {
                    col.DefaultCellStyle.Format         = SmartAmountFormat;
                    col.DefaultCellStyle.FormatProvider = culture;
                    col.DefaultCellStyle.Alignment      = DataGridViewContentAlignment.MiddleCenter;
                    col.DefaultCellStyle.NullValue       = "0";
                    if (col.Width < 90) col.MinimumWidth = 90;
                }
                else if (n.Contains("DATE") || n == "LASTLOGIN" || n == "CREATEDAT" || n == "CLOSEDAT")
                {
                    col.DefaultCellStyle.Format         = DateFormat;
                    col.DefaultCellStyle.FormatProvider = culture;
                    col.DefaultCellStyle.Alignment      = DataGridViewContentAlignment.MiddleCenter;
                    if (col.Width < 100) col.MinimumWidth = 100;
                }
                else
                {
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }
        }

        /// <summary>
        /// تنسيق شامل: ستايل + نصوص وسط + مبالغ ذكية + تواريخ + عرض تلقائي.
        /// يُستدعى بعد DataSource مباشرة.
        /// </summary>
        public static void FullFormat(DataGridView dgv, int rowHeight = DefaultRowHeight)
        {
            if (dgv == null || dgv.Columns.Count == 0) return;

            ApplyStyle(dgv, rowHeight);

            // عرض الأعمدة تلقائي حسب المحتوى
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            var culture = AccountingFormatHelper.DisplayCulture;

            foreach (DataGridViewColumn col in dgv.Columns)
            {
                string n = col.Name.ToUpperInvariant();
                string h = (col.HeaderText ?? "").ToUpperInvariant();

                bool isAmount = n.Contains("AMOUNT") || n.Contains("PRICE") || n.Contains("COST") ||
                                n.Contains("PROFIT") || n.Contains("TOTAL") || n.Contains("PAID") ||
                                n.Contains("REMAIN") || n.Contains("DISCOUNT") || n.Contains("BALANCE") ||
                                n.Contains("IMPACT") || h.Contains("مبلغ") || h.Contains("سعر") ||
                                h.Contains("تكلفة") || h.Contains("ربح") || h.Contains("إجمالي") ||
                                h.Contains("خصم") || h.Contains("مدفوع") || h.Contains("متبقي");

                bool isQty  = (n.Contains("QTY") || n.Contains("QUANTITY") || h.Contains("كمية"))
                              && !n.Contains("DISPLAY");

                bool isDate = n.Contains("DATE") || n == "LASTLOGIN" || n == "CREATEDAT" ||
                              n == "CLOSEDAT" || h.Contains("تاريخ");

                bool isLongText = n.Contains("NAME") || n.Contains("NOTES") || n.Contains("REASON") ||
                                  n.Contains("DESCRIPTION") || h.Contains("اسم") || h.Contains("ملاحظات");

                if (isAmount || isQty)
                {
                    col.DefaultCellStyle.Format         = SmartAmountFormat;
                    col.DefaultCellStyle.FormatProvider = culture;
                    col.DefaultCellStyle.Alignment      = DataGridViewContentAlignment.MiddleCenter;
                    col.DefaultCellStyle.NullValue       = "0";
                }
                else if (isDate)
                {
                    col.DefaultCellStyle.Format         = DateFormat;
                    col.DefaultCellStyle.FormatProvider = culture;
                    col.DefaultCellStyle.Alignment      = DataGridViewContentAlignment.MiddleCenter;
                }
                else if (isLongText)
                {
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                else
                {
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }

            // بعد AutoSize نسمح بالتمدد لملء المساحة
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // نعيد تطبيق الحد الأدنى لكل عمود
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                if (!col.Visible) continue;
                string n = col.Name.ToUpperInvariant();
                if (n.Contains("NAME") || n.Contains("NOTES"))
                    col.MinimumWidth = 150;
                else if (n.Contains("DATE"))
                    col.MinimumWidth = 100;
                else if (n.Contains("AMOUNT") || n.Contains("PRICE") || n.Contains("TOTAL"))
                    col.MinimumWidth = 90;
                else
                    col.MinimumWidth = 70;
            }
        }

        public static void ApplySmartFormat(DataGridView dgv, params string[] colNames)
        {
            var culture = AccountingFormatHelper.DisplayCulture;
            foreach (var name in colNames)
            {
                if (!dgv.Columns.Contains(name)) continue;
                dgv.Columns[name].DefaultCellStyle.Format         = SmartAmountFormat;
                dgv.Columns[name].DefaultCellStyle.FormatProvider = culture;
                dgv.Columns[name].DefaultCellStyle.Alignment      = DataGridViewContentAlignment.MiddleRight;
                dgv.Columns[name].DefaultCellStyle.NullValue       = "0";
            }
        }

        public static void ApplyDateFormat(DataGridView dgv, params string[] colNames)
        {
            var culture = AccountingFormatHelper.DisplayCulture;
            foreach (var name in colNames)
            {
                if (!dgv.Columns.Contains(name)) continue;
                dgv.Columns[name].DefaultCellStyle.Format         = DateFormat;
                dgv.Columns[name].DefaultCellStyle.FormatProvider = culture;
                dgv.Columns[name].DefaultCellStyle.Alignment      = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        public static void SetColumn(DataGridView dgv, string name, string header,
            int width = 0, bool visible = true,
            DataGridViewContentAlignment align = DataGridViewContentAlignment.MiddleRight)
        {
            if (!dgv.Columns.Contains(name)) return;
            var col = dgv.Columns[name];
            col.HeaderText = header;
            col.Visible    = visible;
            if (width > 0 && visible)
            {
                try { col.Width = width; }
                catch { col.MinimumWidth = width; }
            }
            col.DefaultCellStyle.Alignment = align;
        }

        // ── تنسيق عمود مبلغ ──────────────────────────────────────────────────
        public static void FormatAmount(DataGridView dgv, string colName, string header = null, int width = 100)
        {
            if (!dgv.Columns.Contains(colName)) return;
            var col = dgv.Columns[colName];
            if (header != null) col.HeaderText = header;
            col.DefaultCellStyle.Format         = SmartAmountFormat;
            col.DefaultCellStyle.FormatProvider = AccountingFormatHelper.DisplayCulture;
            col.DefaultCellStyle.Alignment      = DataGridViewContentAlignment.MiddleRight;
            col.DefaultCellStyle.NullValue       = "0";
            col.Width = width;
        }

        // ── تنسيق عمود تاريخ ─────────────────────────────────────────────────
        public static void FormatDate(DataGridView dgv, string colName, string header = null, int width = 100)
        {
            if (!dgv.Columns.Contains(colName)) return;
            var col = dgv.Columns[colName];
            if (header != null) col.HeaderText = header;
            col.DefaultCellStyle.Format         = DateFormat;
            col.DefaultCellStyle.FormatProvider = AccountingFormatHelper.DisplayCulture;
            col.DefaultCellStyle.Alignment      = DataGridViewContentAlignment.MiddleCenter;
            col.Width = width;
        }

        // ── تنسيق عمود نص ────────────────────────────────────────────────────
        public static void FormatText(DataGridView dgv, string colName, string header, int width,
            DataGridViewContentAlignment align = DataGridViewContentAlignment.MiddleRight)
        {
            if (!dgv.Columns.Contains(colName)) return;
            var col = dgv.Columns[colName];
            col.HeaderText = header;
            col.Width      = width;
            col.DefaultCellStyle.Alignment = align;
        }

        // ── إخفاء عمود ───────────────────────────────────────────────────────
        public static void Hide(DataGridView dgv, params string[] colNames)
        {
            foreach (var name in colNames)
                if (dgv.Columns.Contains(name))
                    dgv.Columns[name].Visible = false;
        }

        // ── إضافة زر ▼ للتوسع ────────────────────────────────────────────────
        public static void AddExpandButton(DataGridView dgv)
        {
            if (dgv.Columns.Contains("colExpand")) return;
            var col = new DataGridViewButtonColumn
            {
                Name     = "colExpand",
                HeaderText = "",
                Text     = "▼",
                UseColumnTextForButtonValue = true,
                Width    = 36,
                FlatStyle = FlatStyle.Flat,
                DefaultCellStyle =
                {
                    BackColor = Color.FromArgb(52, 152, 219),
                    ForeColor = Color.White,
                    Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            };
            dgv.Columns.Insert(0, col);
        }

        // ── بناء panel التفاصيل المنسدل ──────────────────────────────────────
        public static (Panel panel, DataGridView detailsDgv, Label header)
            BuildDetailsPanel(Form owner, Control aboveControl, Action onClose)
        {
            var lbl = new Label
            {
                Dock      = DockStyle.Top,
                Height    = 26,
                BackColor = Color.FromArgb(41, 128, 185),
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleRight,
                Padding   = new Padding(0, 0, 8, 0),
                Text      = "التفاصيل"
            };
            var btnX = new Button
            {
                Text = "✕", Size = new Size(24, 24),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White, Cursor = Cursors.Hand
            };
            btnX.FlatAppearance.BorderSize = 0;
            btnX.Click += (s, e) => onClose?.Invoke();
            lbl.Controls.Add(btnX);
            lbl.Resize += (s, e) =>
                btnX.Location = new Point(4, (lbl.Height - btnX.Height) / 2);

            var dgv = new DataGridView
            {
                Dock = DockStyle.Fill, AllowUserToAddRows = false,
                AllowUserToDeleteRows = false, ReadOnly = true,
                RowHeadersVisible = false, BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new Font("Segoe UI", 8.5f)
            };
            ApplyStyle(dgv, 24);

            var panel = new Panel
            {
                Visible = false, Height = 180, Dock = DockStyle.Bottom,
                BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle
            };
            panel.Controls.Add(dgv);
            panel.Controls.Add(lbl);
            owner.Controls.Add(panel);
            aboveControl?.BringToFront();

            return (panel, dgv, lbl);
        }

        // ── تحديث أيقونة أزرار التوسع ────────────────────────────────────────
        public static void UpdateExpandIcons(DataGridView dgv, int expandedRow)
        {
            if (!dgv.Columns.Contains("colExpand")) return;
            foreach (DataGridViewRow row in dgv.Rows)
                row.Cells["colExpand"].Value = row.Index == expandedRow ? "▲" : "▼";
        }

        public static void ResetExpandIcons(DataGridView dgv)
        {
            if (!dgv.Columns.Contains("colExpand")) return;
            foreach (DataGridViewRow row in dgv.Rows)
                row.Cells["colExpand"].Value = "▼";
        }

        // ── عرض الكمية الذكي ─────────────────────────────────────────────────
        /// <summary>
        /// يجلب وحدات المنتج من قاعدة البيانات ويبني عرضاً ذكياً للكمية.
        /// مثال: 25 قطعة (كرتون=10، باكت=5) → "2 كرتون + 1 باكت"
        /// </summary>
        public static string GetSmartQtyDisplay(int productId, decimal qtyInBase)
        {
            if (qtyInBase <= 0) return "0";
            try
            {
                var units = GetProductUnits(productId);
                return BuildSmartQty(qtyInBase, units);
            }
            catch { return AccountingFormatHelper.FormatAmount(qtyInBase); }
        }

        /// <summary>يبني العرض الذكي من قائمة وحدات جاهزة.</summary>
        public static string BuildSmartQty(decimal qtyInBase,
            System.Collections.Generic.List<(string Name, decimal Factor)> units)
        {
            if (qtyInBase <= 0) return "0";
            if (units == null || units.Count == 0)
                return AccountingFormatHelper.FormatAmount(qtyInBase);

            // ترتيب تنازلي حسب معامل التحويل (الأكبر أولاً)
            var sorted = units
                .Where(u => u.Factor > 0)
                .OrderByDescending(u => u.Factor)
                .ToList();

            var parts = new System.Collections.Generic.List<string>();
            decimal remaining = qtyInBase;

            foreach (var u in sorted)
            {
                if (remaining < u.Factor) continue;
                decimal count = Math.Floor(remaining / u.Factor);
                if (count > 0)
                {
                    parts.Add($"{AccountingFormatHelper.FormatAmount(count)} {u.Name}");
                    remaining -= count * u.Factor;
                }
            }

            // الكسر المتبقي بالوحدة الأساسية
            if (remaining > 0.001m)
            {
                string baseName = sorted.Count > 0 ? sorted.Last().Name : "";
                parts.Add($"{AccountingFormatHelper.FormatAmount(remaining)} {baseName}".Trim());
            }

            return parts.Count > 0 ? string.Join(" + ", parts)
                                   : AccountingFormatHelper.FormatAmount(qtyInBase);
        }

        /// <summary>جلب وحدات منتج من قاعدة البيانات.</summary>
        public static System.Collections.Generic.List<(string Name, decimal Factor)>
            GetProductUnits(int productId)
        {
            var result = new System.Collections.Generic.List<(string, decimal)>();
            const string sql = @"
                SELECT UNITNAME, COALESCE(CONVERSIONFACTOR,1)
                FROM PRODUCTUNITS
                WHERE PRODUCTID = @PID AND ISACTIVE = 1
                ORDER BY CONVERSIONFACTOR DESC";
            using (var conn = DAL.DatabaseConnection.GetConnection())
            {
                conn.Open();
                var cmd = new FirebirdSql.Data.FirebirdClient.FbCommand(sql, conn);
                cmd.Parameters.AddWithValue("@PID", productId);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        result.Add((r.GetString(0), r.GetDecimal(1)));
            }
            return result;
        }

        /// <summary>
        /// يُطبَّق على DataGridView بعد تحميل البيانات — يحوّل عمود الكمية
        /// لعرض ذكي بناءً على وحدات المنتج.
        /// </summary>
        public static void ApplySmartQtyDisplay(DataGridView dgv,
            string qtyCol, string productIdCol, string unitCol = null)
        {
            if (!dgv.Columns.Contains(qtyCol)) return;
            if (dgv.Columns.Contains(unitCol)) dgv.Columns[unitCol].Visible = false;
            dgv.Columns[qtyCol].HeaderText = "الكمية";
            dgv.Columns[qtyCol].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // cache وحدات المنتجات لتجنب استعلامات متكررة
            var cache = new System.Collections.Generic.Dictionary<int,
                System.Collections.Generic.List<(string, decimal)>>();

            foreach (DataGridViewRow row in dgv.Rows)
            {
                try
                {
                    if (row.Cells[qtyCol].Value == null || row.Cells[qtyCol].Value == DBNull.Value) continue;
                    decimal qty = Convert.ToDecimal(row.Cells[qtyCol].Value);

                    int pid = 0;
                    if (dgv.Columns.Contains(productIdCol) &&
                        row.Cells[productIdCol].Value != null &&
                        row.Cells[productIdCol].Value != DBNull.Value)
                        pid = Convert.ToInt32(row.Cells[productIdCol].Value);

                    if (pid > 0)
                    {
                        if (!cache.ContainsKey(pid))
                            cache[pid] = GetProductUnits(pid);
                        row.Cells[qtyCol].Value = BuildSmartQty(qty, cache[pid]);
                    }
                    else if (dgv.Columns.Contains(unitCol) && row.Cells[unitCol].Value != null)
                    {
                        string unit = row.Cells[unitCol].Value.ToString();
                        row.Cells[qtyCol].Value = $"{AccountingFormatHelper.FormatAmount(qty)} {unit}".Trim();
                    }
                }
                catch { }
            }
        }
        /// <summary>
        /// يدمج عمودي الكمية والوحدة في عمود واحد "الكمية" بعرض ذكي.
        /// مثال: 25 قطعة (كرتون=10، باكت=5) → "2 كرتون + 1 باكت"
        /// </summary>
        public static void MergeQtyUnitColumns(DataGridView dgv,
            string qtyCol, string unitCol, string mergedHeader = "الكمية",
            decimal packFactor = 0, string packName = "",
            decimal cartonFactor = 0, string cartonName = "")
        {
            if (!dgv.Columns.Contains(qtyCol)) return;

            // إخفاء عمود الوحدة
            if (dgv.Columns.Contains(unitCol))
                dgv.Columns[unitCol].Visible = false;

            // تسمية عمود الكمية
            dgv.Columns[qtyCol].HeaderText = mergedHeader;
            dgv.Columns[qtyCol].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // إذا لم تُعطَ معاملات تحويل، نعرض الكمية مع اسم الوحدة فقط
            if (cartonFactor <= 0 && packFactor <= 0) return;

            // تنسيق خلايا الكمية بشكل ذكي
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.Cells[qtyCol].Value == null || row.Cells[qtyCol].Value == DBNull.Value) continue;
                decimal qty = Convert.ToDecimal(row.Cells[qtyCol].Value);
                string unit = dgv.Columns.Contains(unitCol) && row.Cells[unitCol].Value != null
                    ? row.Cells[unitCol].Value.ToString() : "";
                row.Cells[qtyCol].Value = FormatQtyWithUnit(qty, unit, packFactor, packName, cartonFactor, cartonName);
            }
        }

        /// <summary>يحوّل كمية بالوحدة الأساسية إلى نص ذكي.</summary>
        public static string FormatQtyWithUnit(decimal qty, string unitName,
            decimal packFactor = 0, string packName = "",
            decimal cartonFactor = 0, string cartonName = "")
        {
            if (qty <= 0) return "0";

            // إذا لا توجد معاملات تحويل → عرض مع اسم الوحدة
            if (cartonFactor <= 0 && packFactor <= 0)
                return $"{AccountingFormatHelper.FormatAmount(qty)} {unitName}".Trim();

            var parts = new System.Collections.Generic.List<string>();
            decimal remaining = qty;

            // كرتون
            if (cartonFactor > 0 && remaining >= cartonFactor)
            {
                decimal cartons = Math.Floor(remaining / cartonFactor);
                parts.Add($"{AccountingFormatHelper.FormatAmount(cartons)} {cartonName}");
                remaining -= cartons * cartonFactor;
            }
            // باكت
            if (packFactor > 0 && remaining >= packFactor)
            {
                decimal packs = Math.Floor(remaining / packFactor);
                parts.Add($"{AccountingFormatHelper.FormatAmount(packs)} {packName}");
                remaining -= packs * packFactor;
            }
            // قطعة
            if (remaining > 0.001m)
                parts.Add($"{AccountingFormatHelper.FormatAmount(remaining)} {unitName}".Trim());

            return parts.Count > 0 ? string.Join(" + ", parts) : $"{AccountingFormatHelper.FormatAmount(qty)} {unitName}".Trim();
        }
        public static System.Data.DataTable LoadSaleDetails(int saleId)
        {
            const string sql = @"
                SELECT p.PRODUCTNAME                                    AS ""المنتج"",
                       COALESCE(pu.UNITNAME,'')                         AS ""الوحدة"",
                       sd.QUANTITY                                      AS ""الكمية"",
                       sd.UNITPRICE                                     AS ""سعر الوحدة"",
                       sd.TOTALPRICE                                    AS ""الإجمالي"",
                       COALESCE(sd.UNITCOST,0)                         AS ""التكلفة"",
                       (sd.UNITPRICE - COALESCE(sd.UNITCOST,0))        AS ""الربح/وحدة"",
                       COALESCE(sd.BATCHNUMBER,'')                                          AS ""رقم الدفعة"",
                       COALESCE(CAST(sd.EXPIRYDATE AS VARCHAR(12)),'')                      AS ""تاريخ الانتهاء""
                FROM SALEDETAILS sd
                INNER JOIN PRODUCTS p  ON sd.PRODUCTID = p.PRODUCTID
                LEFT  JOIN PRODUCTUNITS pu ON sd.UNITID = pu.UNITID
                WHERE sd.SALEID = @ID ORDER BY sd.SALEDETAILID";
            return FillDetails(sql, saleId);
        }

        // ── تحميل تفاصيل مرتجع مبيعات ───────────────────────────────────────
        public static System.Data.DataTable LoadSaleReturnDetails(int returnId)
        {
            const string sql = @"
                SELECT p.PRODUCTNAME                                    AS ""المنتج"",
                       COALESCE(pu.UNITNAME,'')                         AS ""الوحدة"",
                       sri.RETURNQUANTITY                               AS ""الكمية المرتجعة"",
                       sri.UNITPRICE                                    AS ""سعر الوحدة"",
                       sri.TOTALPRICE                                   AS ""الإجمالي"",
                       COALESCE(sri.UNITCOST,0)                        AS ""التكلفة"",
                       COALESCE(CAST(CAST(sr.RETURNDATE AS DATE) AS VARCHAR(12)),'') AS ""تاريخ الإرجاع""
                FROM SALERETURNITEMS sri
                INNER JOIN SALERETURNS sr ON sri.RETURNID = sr.RETURNID
                INNER JOIN PRODUCTS p  ON sri.PRODUCTID = p.PRODUCTID
                LEFT  JOIN PRODUCTUNITS pu ON sri.UNITID = pu.UNITID
                WHERE sri.RETURNID = @ID ORDER BY sri.RETURNITEMID";
            return FillDetails(sql, returnId);
        }

        // ── تحميل دفعات منتج (للمخزون وإدارة المنتجات) ──────────────────────
        /// <param name="adjCount">0=عادي، 1=مخفض، 2=مخفض 1، -1=الكل</param>
        public static System.Data.DataTable LoadProductBatches(int productId, int adjCount = -1)
        {
            string adjFilter = adjCount < 0
                ? ""                                          // الكل
                : adjCount == 0
                    ? "AND COALESCE(f.ADJ_COUNT,0) = 0 AND COALESCE(f.SALEPRICE_OVERRIDE,0) = 0"
                    : $"AND f.ADJ_COUNT = {adjCount}";

            string sql = $@"
                SELECT f.BATCHNUMBER                                              AS ""رقم الدفعة"",
                       f.REMAININGQTY                                             AS ""الكمية المتبقية"",
                       f.QUANTITY                                                 AS ""الكمية الأصلية"",
                       f.UNITCOST                                                 AS ""تكلفة الوحدة"",
                       COALESCE(CAST(CAST(f.LAYERDATE AS DATE) AS VARCHAR(12)),'')  AS ""تاريخ الشراء"",
                       COALESCE(CAST(f.EXPIRYDATE AS VARCHAR(12)),'')            AS ""تاريخ الانتهاء"",
                       CASE WHEN COALESCE(f.SALEPRICE_OVERRIDE,0)>0 THEN 'مخفض' ELSE 'عادي' END AS ""النوع"",
                       CASE WHEN COALESCE(f.ISARCHIVED,0)=1 THEN 'منتهية' ELSE 'نشطة' END AS ""الحالة""
                FROM INVENTORYFIFOLAYERS f
                WHERE f.PRODUCTID = @ID
                  AND COALESCE(f.REMAININGQTY,0) > 0
                  {adjFilter}
                ORDER BY f.LAYERDATE";
            return FillDetails(sql, productId);
        }

        private static System.Data.DataTable FillDetails(string sql, int id)
        {
            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                var cmd = new FbCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ID", id);
                var dt = new System.Data.DataTable();
                new FbDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }

        // ── تنسيق جدول التفاصيل المنسدل ─────────────────────────────────────
        public static void FormatDetailsGrid(DataGridView dgv)
        {
            if (dgv == null || dgv.Columns.Count == 0) return;
            ApplyStyle(dgv, 24);
            var culture = AccountingFormatHelper.DisplayCulture;
            var amountCols = new[] { "الكمية","الكمية المرتجعة","الكمية المتبقية","الكمية الأصلية",
                                     "سعر الوحدة","الإجمالي","التكلفة","الربح/وحدة","تكلفة الوحدة" };
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                if (Array.IndexOf(amountCols, col.HeaderText) >= 0)
                {
                    col.DefaultCellStyle.Format         = SmartAmountFormat;
                    col.DefaultCellStyle.FormatProvider = culture;
                }
            }
            // تلوين عمود الربح
            if (dgv.Columns.Contains("الربح/وحدة"))
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    var cell = row.Cells["الربح/وحدة"];
                    if (cell.Value == null || cell.Value == DBNull.Value) continue;
                    decimal v = Convert.ToDecimal(cell.Value);
                    cell.Style.ForeColor = v >= 0 ? Color.FromArgb(39, 174, 96) : Color.FromArgb(231, 76, 60);
                }
        }
    }
}
