using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace InventaPro.Helpers
{
    /// <summary>
    /// مدير اختصارات لوحة المفاتيح
    /// يوفر نظام موحد لإدارة الاختصارات في جميع النماذج
    /// </summary>
    public class KeyboardShortcutManager
    {
        private Form form;
        private Dictionary<Keys, Action> shortcuts;
        private Dictionary<Keys, string> shortcutDescriptions;

        public KeyboardShortcutManager(Form form)
        {
            this.form = form;
            this.shortcuts = new Dictionary<Keys, Action>();
            this.shortcutDescriptions = new Dictionary<Keys, string>();
        }

        /// <summary>
        /// تسجيل اختصار جديد
        /// </summary>
        public void RegisterShortcut(Keys key, Action action, string description = "")
        {
            shortcuts[key] = action;
            if (!string.IsNullOrEmpty(description))
            {
                shortcutDescriptions[key] = description;
            }
        }

        /// <summary>
        /// تفعيل نظام الاختصارات للنموذج
        /// </summary>
        public void Enable()
        {
            form.KeyPreview = true;
            form.KeyDown += Form_KeyDown;
        }

        /// <summary>
        /// تعطيل نظام الاختصارات
        /// </summary>
        public void Disable()
        {
            form.KeyDown -= Form_KeyDown;
        }

        private void Form_KeyDown(object sender, KeyEventArgs e)
        {
            // التحقق من وجود الاختصار
            if (shortcuts.ContainsKey(e.KeyData))
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                
                try
                {
                    shortcuts[e.KeyData]?.Invoke();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"خطأ في تنفيذ الاختصار: {ex.Message}", "خطأ",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// الحصول على قائمة الاختصارات المسجلة
        /// </summary>
        public string GetShortcutsList()
        {
            if (shortcutDescriptions.Count == 0)
                return "لا توجد اختصارات مسجلة";

            var list = new System.Text.StringBuilder();
            list.AppendLine("الاختصارات المتاحة:\n");

            foreach (var shortcut in shortcutDescriptions)
            {
                string keyName = GetKeyDisplayName(shortcut.Key);
                list.AppendLine($"{keyName}: {shortcut.Value}");
            }

            return list.ToString();
        }

        /// <summary>
        /// الحصول على اسم المفتاح للعرض
        /// </summary>
        private string GetKeyDisplayName(Keys key)
        {
            // معالجة المفاتيح المركبة
            if ((key & Keys.Control) == Keys.Control)
            {
                Keys baseKey = key & ~Keys.Control;
                return $"Ctrl+{baseKey}";
            }
            else if ((key & Keys.Alt) == Keys.Alt)
            {
                Keys baseKey = key & ~Keys.Alt;
                return $"Alt+{baseKey}";
            }
            else if ((key & Keys.Shift) == Keys.Shift)
            {
                Keys baseKey = key & ~Keys.Shift;
                return $"Shift+{baseKey}";
            }

            return key.ToString();
        }

        /// <summary>
        /// تسجيل الاختصارات الشائعة تلقائياً
        /// </summary>
        public static void RegisterCommonShortcuts(Form form, 
            Action saveAction = null,
            Action newAction = null,
            Action searchAction = null,
            Action printAction = null,
            Action editAction = null,
            Action deleteAction = null,
            Action refreshAction = null,
            Action closeAction = null)
        {
            var manager = new KeyboardShortcutManager(form);

            // Ctrl+S: حفظ
            if (saveAction != null)
                manager.RegisterShortcut(Keys.Control | Keys.S, saveAction, "حفظ");

            // Ctrl+N: جديد
            if (newAction != null)
                manager.RegisterShortcut(Keys.Control | Keys.N, newAction, "جديد");

            // Ctrl+F: بحث
            if (searchAction != null)
                manager.RegisterShortcut(Keys.Control | Keys.F, searchAction, "بحث");

            // Ctrl+P: طباعة
            if (printAction != null)
                manager.RegisterShortcut(Keys.Control | Keys.P, printAction, "طباعة");

            // Ctrl+E: تعديل
            if (editAction != null)
                manager.RegisterShortcut(Keys.Control | Keys.E, editAction, "تعديل");

            // Ctrl+D: حذف
            if (deleteAction != null)
                manager.RegisterShortcut(Keys.Control | Keys.D, deleteAction, "حذف");

            // F5 أو Ctrl+R: تحديث
            if (refreshAction != null)
            {
                manager.RegisterShortcut(Keys.F5, refreshAction, "تحديث");
                manager.RegisterShortcut(Keys.Control | Keys.R, refreshAction, "تحديث");
            }

            // Esc: إغلاق
            if (closeAction != null)
                manager.RegisterShortcut(Keys.Escape, closeAction, "إغلاق");

            // F1: مساعدة
            manager.RegisterShortcut(Keys.F1, () => ShowHelp(form), "مساعدة");

            manager.Enable();

            // حفظ المدير في Tag للوصول إليه لاحقاً
            form.Tag = manager;
        }

        /// <summary>
        /// عرض نافذة المساعدة
        /// </summary>
        private static void ShowHelp(Form form)
        {
            var manager = form.Tag as KeyboardShortcutManager;
            if (manager != null)
            {
                string shortcuts = manager.GetShortcutsList();
                MessageBox.Show(shortcuts, "المساعدة - الاختصارات",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(
                    "الاختصارات الشائعة:\n\n" +
                    "Ctrl+S: حفظ\n" +
                    "Ctrl+N: جديد\n" +
                    "Ctrl+F: بحث\n" +
                    "Ctrl+P: طباعة\n" +
                    "Ctrl+E: تعديل\n" +
                    "Ctrl+D: حذف\n" +
                    "F5: تحديث\n" +
                    "Esc: إغلاق\n" +
                    "F1: مساعدة",
                    "المساعدة - الاختصارات",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        /// <summary>
        /// الحصول على المدير من النموذج
        /// </summary>
        public static KeyboardShortcutManager GetManager(Form form)
        {
            return form.Tag as KeyboardShortcutManager;
        }
    }
}
