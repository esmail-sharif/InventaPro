using System;
using System.Linq;
using System.Windows.Forms;

namespace InventaPro.Helpers
{
    public static class GlobalFormBehavior
    {
        public static void Attach(Form form)
        {
            if (form == null) return;
            try
            {
                form.KeyPreview = true;
                WireSelectAllOnEnter(form);
                WireHotkeys(form);
                UpdateButtonTextsWithHotkeys(form);
            }
            catch { /* لا نرمي أي استثناء هنا */ }
        }

        private static void WireSelectAllOnEnter(Control root)
        {
            foreach (Control c in root.Controls)
            {
                c.Enter -= SelectAllOnEnter;
                c.Enter += SelectAllOnEnter;
                if (c.HasChildren) WireSelectAllOnEnter(c);
            }
        }

        private static void SelectAllOnEnter(object sender, EventArgs e)
        {
            try
            {
                if (sender is TextBoxBase tb)
                {
                    tb.SelectAll();
                    return;
                }
                if (sender is ComboBox cb)
                {
                    if (cb.DropDownStyle == ComboBoxStyle.DropDown)
                    {
                        cb.SelectAll();
                    }
                    else
                    {
                        // افتح القائمة لتسريع الاختيار
                        cb.DroppedDown = true;
                    }
                    return;
                }
                if (sender is NumericUpDown nud)
                {
                    nud.Select(0, nud.Text.Length);
                    return;
                }
                if (sender is MaskedTextBox mtb)
                {
                    mtb.SelectAll();
                    return;
                }
            }
            catch { }
        }

        private static void WireHotkeys(Form form)
        {
            form.KeyDown -= OnFormKeyDown;
            form.KeyDown += OnFormKeyDown;
        }

        private static void OnFormKeyDown(object sender, KeyEventArgs e)
        {
            if (!(sender is Form form)) return;
            try
            {
                if (e.KeyCode == Keys.Escape)
                {
                    ClickButtonByTextOrName(form, new[] { "إغلاق", "اغلاق", "Close", "Exit" }, "btnClose");
                    e.Handled = true;
                    return;
                }
                if (e.KeyCode == Keys.F2)
                {
                    ClickButtonByTextOrName(form, new[] { "جديد", "New" }, "btnNew");
                    e.Handled = true;
                    return;
                }
                if (e.KeyCode == Keys.F9)
                {
                    ClickButtonByTextOrName(form, new[] { "حفظ", "Save" }, "btnSave");
                    e.Handled = true;
                    return;
                }
                if (e.KeyCode == Keys.Delete)
                {
                    ClickButtonByTextOrName(form, new[] { "حذف", "Delete" }, "btnDelete");
                    e.Handled = true;
                    return;
                }
                if (e.KeyCode == Keys.F5)
                {
                    ClickButtonByTextOrName(form, new[] { "تحديث", "تجديد", "Refresh" }, "btnRefresh");
                    e.Handled = true;
                    return;
                }
                if (e.KeyCode == Keys.F7)
                {
                    ClickButtonByTextOrName(form, new[] { "بحث", "Search" }, "btnSearch");
                    e.Handled = true;
                    return;
                }
                if (e.KeyCode == Keys.F8)
                {
                    ClickButtonByTextOrName(form, new[] { "اعتماد", "اعتماد التعديل", "اعتماد الطلب", "Approve", "موافقة" }, "btnApprove");
                    e.Handled = true;
                    return;
                }
                if (e.KeyCode == Keys.F10)
                {
                    ClickButtonByTextOrName(form, new[] { "ترحيل", "Post" }, "btnPost");
                    e.Handled = true;
                    return;
                }
            }
            catch { }
        }

        private static void ClickButtonByTextOrName(Control root, string[] texts, string nameFallback)
        {
            // البحث باسم أولاً
            var byName = FindControlRecursive(root, nameFallback) as Button;
            if (byName != null && byName.Enabled && byName.Visible) { byName.PerformClick(); return; }
            // البحث بالنص
            var btn = root.Controls.OfType<Button>()
                .FirstOrDefault(b => texts.Any(t => (b.Text ?? "").Contains(t, StringComparison.OrdinalIgnoreCase)));
            if (btn != null && btn.Enabled && btn.Visible) btn.PerformClick();
        }

        private static Control FindControlRecursive(Control root, string name)
        {
            if (root.Name == name) return root;
            foreach (Control c in root.Controls)
            {
                var found = FindControlRecursive(c, name);
                if (found != null) return found;
            }
            return null;
        }

        private static void UpdateButtonTextsWithHotkeys(Control root)
        {
            foreach (Control c in root.Controls)
            {
                if (c is Button b)
                {
                    string t = b.Text ?? "";
                    if (t.Contains("حفظ") || t.Contains("Save")) EnsureSuffix(b, "(F9)");
                    else if (t.Contains("جديد") || t.Contains("New")) EnsureSuffix(b, "(F2)");
                    else if (t.Contains("إغلاق") || t.Contains("Close") || t.Contains("Exit")) EnsureSuffix(b, "(Esc)");
                    else if (t.Contains("حذف") || t.Contains("Delete")) EnsureSuffix(b, "(Del)");
                    else if (t.Contains("تحديث") || t.Contains("Refresh")) EnsureSuffix(b, "(F5)");
                    else if (t.Contains("بحث") || t.Contains("Search")) EnsureSuffix(b, "(F7)");
                    else if (t.Contains("موافقة") || t.Contains("اعتماد") || t.Contains("Approve")) EnsureSuffix(b, "(F8)");
                    else if (t.Contains("ترحيل") || t.Contains("Post")) EnsureSuffix(b, "(F10)");
                }
                if (c.HasChildren) UpdateButtonTextsWithHotkeys(c);
            }
        }

        private static void EnsureSuffix(Button b, string suffix)
        {
            if (b == null) return;
            var t = b.Text ?? "";
            if (!t.Contains(suffix)) b.Text = t + " " + suffix;
        }
    }
}
