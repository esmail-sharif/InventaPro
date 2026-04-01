using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace InventaPro.Helpers
{
    /// <summary>
    /// تحسينات تجربة الاستخدام: تلميحات، اختصارات لوحة المفاتيح، مظهر البطاقات، وحالات فارغة.
    /// يطبق أفضل ممارسات برامج المحاسبة من حيث الوضوح وسهولة الاستخدام.
    /// </summary>
    public static class FormUXHelper
    {
        private static ToolTip _sharedToolTip;
        private const string ShortcutAppendedMarker = "[HK]";

        /// <summary>الحصول على أداة تلميحات مشتركة (تُنشأ مرة واحدة)</summary>
        public static ToolTip GetSharedToolTip(Form form)
        {
            if (_sharedToolTip == null)
            {
                _sharedToolTip = new ToolTip
                {
                    AutoPopDelay = 6000,
                    InitialDelay = 500,
                    ReshowDelay = 200,
                    ShowAlways = true
                };
                form.FormClosed += (s, e) => { _sharedToolTip?.Dispose(); _sharedToolTip = null; };
            }
            return _sharedToolTip;
        }

        /// <summary>إرجاع نص تلميح مع اختصار لوحة المفاتيح إن وُجد</summary>
        public static string GetShortcutHint(string actionKey)
        {
            switch (actionKey)
            {
                case "بحث":
                case "تحديث":
                    return " (F5)";
                case "حفظ":
                    return " (Ctrl+S)";
                case "إغلاق":
                case "إلغاء":
                    return " (Esc)";
                case "جديد":
                    return " (Ctrl+N)";
                case "طباعة":
                    return " (Ctrl+P)";
                default:
                    return "";
            }
        }

        /// <summary>إضافة تلميح لزر مع ذكر الاختصار إن وُجد</summary>
        public static void SetButtonTooltip(Button button, string description, string actionKey = null, ToolTip toolTip = null)
        {
            var tt = toolTip ?? (button.FindForm() != null ? GetSharedToolTip(button.FindForm()) : null);
            if (tt == null) return;
            string shortcut = string.IsNullOrEmpty(actionKey) ? "" : GetShortcutHint(actionKey);
            tt.SetToolTip(button, description + shortcut);
        }

        /// <summary>تطبيق تلميحات افتراضية على أزرار شائعة في النموذج</summary>
        public static void ApplyStandardButtonTooltips(Form form)
        {
            var tt = GetSharedToolTip(form);
            foreach (Control c in GetAllControls(form))
            {
                if (c is Button btn)
                {
                    string t = (btn.Text ?? "").Trim();
                    if (t.Contains("بحث") || t.Contains("تحديث")) SetButtonTooltip(btn, "تنفيذ البحث أو تحديث القائمة", "بحث", tt);
                    else if (t.Contains("حفظ")) SetButtonTooltip(btn, "حفظ التعديلات", "حفظ", tt);
                    else if (t.Contains("إغلاق")) SetButtonTooltip(btn, "إغلاق النافذة", "إغلاق", tt);
                    else if (t.Contains("إلغاء") || t.Contains("الغاء")) SetButtonTooltip(btn, "إلغاء والإغلاق", "إلغاء", tt);
                    else if (t.Contains("طباعة")) SetButtonTooltip(btn, "معاينة وطباعة", "طباعة", tt);
                    else if (t.Contains("جديد")) SetButtonTooltip(btn, "بدء سجل جديد", "جديد", tt);
                    else if (t.Contains("تصدير")) tt.SetToolTip(btn, "تصدير البيانات إلى ملف");
                    else if (t.Contains("تفاصيل") || t.Contains("التفاصيل")) tt.SetToolTip(btn, "عرض تفاصيل السجل المحدد");
                }
            }
        }

        public static void ApplyShortcutTexts(Form form)
        {
            foreach (Control c in GetAllControls(form))
            {
                if (c is Button btn && !string.IsNullOrEmpty(btn.Text))
                {
                    string t = btn.Text.Trim();
                    if (t.Contains(ShortcutAppendedMarker)) continue;

                    string hint = null;
                    if (ContainsAny(t, "حفظ", "تسجيل", "موافق")) hint = " (Ctrl+S)";
                    else if (ContainsAny(t, "جديد")) hint = " (Ctrl+N)";
                    else if (ContainsAny(t, "بحث", "تحديث")) hint = " (F5)";
                    else if (ContainsAny(t, "طباعة")) hint = " (Ctrl+P)";
                    else if (ContainsAny(t, "إغلاق", "إلغاء", "الغاء")) hint = " (Esc)";
                    else if (ContainsAny(t, "تصدير")) hint = " (Ctrl+E)";
                    else if (ContainsAny(t, "حذف")) hint = " (Del)";

                    if (!string.IsNullOrEmpty(hint) && !t.Contains(hint))
                    {
                        btn.Text = $"{t}{hint} {ShortcutAppendedMarker}";
                    }
                }
            }
        }

        public static void ApplyStandardKeyboardShortcuts(Form form)
        {
            if (form == null) return;
            form.KeyPreview = true;
            form.KeyDown -= Form_KeyDownStandard;
            form.KeyDown += Form_KeyDownStandard;
        }

        private static void Form_KeyDownStandard(object sender, KeyEventArgs e)
        {
            var form = sender as Form;
            if (form == null) return;

            if (e.Control && e.KeyCode == Keys.S)
            {
                var btn = FindButtonByKeywords(form, "حفظ", "تسجيل", "موافق");
                if (btn != null) { e.SuppressKeyPress = true; btn.PerformClick(); return; }
            }
            if (e.Control && e.KeyCode == Keys.N)
            {
                var btn = FindButtonByKeywords(form, "جديد");
                if (btn != null) { e.SuppressKeyPress = true; btn.PerformClick(); return; }
            }
            if (e.KeyCode == Keys.F5)
            {
                var btn = FindButtonByKeywords(form, "بحث", "تحديث");
                if (btn != null) { e.SuppressKeyPress = true; btn.PerformClick(); return; }
            }
            if (e.Control && e.KeyCode == Keys.P)
            {
                var btn = FindButtonByKeywords(form, "طباعة");
                if (btn != null) { e.SuppressKeyPress = true; btn.PerformClick(); return; }
            }
            if (e.Control && e.KeyCode == Keys.E)
            {
                var btn = FindButtonByKeywords(form, "تصدير");
                if (btn != null) { e.SuppressKeyPress = true; btn.PerformClick(); return; }
            }
            if (e.KeyCode == Keys.Delete)
            {
                var btn = FindButtonByKeywords(form, "حذف");
                if (btn != null) { e.SuppressKeyPress = true; btn.PerformClick(); return; }
            }
            if (e.KeyCode == Keys.Escape)
            {
                var btn = FindButtonByKeywords(form, "إغلاق", "إلغاء", "الغاء");
                if (btn != null) { e.SuppressKeyPress = true; btn.PerformClick(); return; }
            }
        }

        public static void EnableSelectAllOnFocus(Form form)
        {
            if (form == null) return;
            WireSelectAll(form);
        }

        private static void WireSelectAll(Control root)
        {
            foreach (Control c in root.Controls)
            {
                c.Enter -= SelectAllOnEnter;
                c.Enter += SelectAllOnEnter;
                if (c.HasChildren) WireSelectAll(c);
            }
        }

        private static void SelectAllOnEnter(object sender, EventArgs e)
        {
            if (sender is TextBoxBase tb)
            {
                tb.BeginInvoke(new Action(tb.SelectAll));
            }
            else if (sender is MaskedTextBox mtb)
            {
                mtb.BeginInvoke(new Action(mtb.SelectAll));
            }
            else if (sender is ComboBox cb)
            {
                if (cb.DropDownStyle == ComboBoxStyle.DropDown)
                {
                    cb.BeginInvoke(new Action(() => SendKeys.SendWait("^{A}")));
                }
                else
                {
                    cb.DroppedDown = true;
                }
            }
            else if (sender is NumericUpDown nud)
            {
                try { nud.Select(0, nud.Text?.Length ?? 0); } catch { }
            }
        }

        private static Button FindButtonByKeywords(Form form, params string[] keywords)
        {
            foreach (Control c in GetAllControls(form))
            {
                if (c is Button b && b.Visible && b.Enabled)
                {
                    string t = (b.Text ?? "").Trim();
                    if (ContainsAny(t, keywords)) return b;
                }
            }
            return null;
        }

        private static bool ContainsAny(string text, params string[] keywords)
        {
            if (string.IsNullOrEmpty(text) || keywords == null) return false;
            return keywords.Any(k => text.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0);
        }

        /// <summary>تطبيق مظهر "بطاقة" على GroupBox: خلفية بيضاء، حد واضح، خط عنوان، تناسق مع التصميم</summary>
        public static void ApplyCardStyle(GroupBox groupBox)
        {
            if (groupBox == null) return;
            groupBox.BackColor = FormDesignSpec.ContentPanelBackColor;
            groupBox.ForeColor = FormDesignSpec.LabelForeColor;
            groupBox.Font = FormDesignSpec.SectionTitleFont;
            groupBox.Paint += GroupBox_CardPaint;
        }

        private static void GroupBox_CardPaint(object sender, PaintEventArgs e)
        {
            var g = sender as GroupBox;
            if (g == null) return;
            int y = g.Font.Height / 2;
            int h = g.Height - y - 1;
            int w = g.Width - 1;
            using (var pen = new Pen(FormDesignSpec.ContentPanelBorderColor, FormDesignSpec.CardBorderWidth))
            {
                e.Graphics.DrawRectangle(pen, 0, y, w, h);
            }
        }

        /// <summary>تطبيق مظهر بطاقة على Panel (حدود وخلفية)</summary>
        public static void ApplyCardStyle(Panel panel)
        {
            if (panel == null) return;
            panel.BackColor = FormDesignSpec.ContentPanelBackColor;
            panel.BorderStyle = BorderStyle.FixedSingle;
        }

        /// <summary>تعيين رسالة تظهر عند عدم وجود بيانات في الشبكة (خيار: عبر تسمية فوقية أو نص في الخلفية)</summary>
        public static void SetEmptyStateMessage(DataGridView dgv, string message)
        {
            if (dgv == null) return;
            dgv.Paint += (s, e) =>
            {
                if (dgv.Rows.Count == 0 && dgv.Visible)
                {
                    using (var f = new Font(FormDesignSpec.FontFamily, 11f))
                    using (var br = new SolidBrush(FormDesignSpec.MutedTextColor))
                    {
                        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                        var rect = new Rectangle(0, dgv.ColumnHeadersHeight, dgv.Width, Math.Max(120, dgv.Height - dgv.ColumnHeadersHeight));
                        e.Graphics.DrawString(message, f, br, rect, sf);
                    }
                }
            };
        }

        /// <summary>إظهار تلميح لحقل إدخال (مثلاً شرط التعبئة)</summary>
        public static void SetFieldTooltip(Control control, string description, bool required = false, ToolTip toolTip = null)
        {
            var form = control.FindForm();
            var tt = toolTip ?? (form != null ? GetSharedToolTip(form) : null);
            if (tt == null) return;
            string text = description;
            if (required) text += " (حقل مطلوب)";
            tt.SetToolTip(control, text);
        }

        private static System.Collections.Generic.IEnumerable<Control> GetAllControls(Control container)
        {
            foreach (Control c in container.Controls)
            {
                yield return c;
                foreach (var child in GetAllControls(c))
                    yield return child;
            }
        }
    }
}
