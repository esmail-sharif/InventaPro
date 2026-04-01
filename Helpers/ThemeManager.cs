using System;
using System.Drawing;
using System.Windows.Forms;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.DAL;

namespace InventaPro.Helpers
{
    public static class ThemeManager
    {
        // ألوان الوضع الفاتح
        public static class LightTheme
        {
            public static Color BackColor = Color.White;
            public static Color ForeColor = Color.Black;
            public static Color PanelBackColor = Color.FromArgb(240, 240, 240);
            public static Color ButtonBackColor = Color.FromArgb(0, 122, 204);
            public static Color ButtonForeColor = Color.White;
            public static Color GridBackColor = Color.White;
            public static Color GridForeColor = Color.Black;
            public static Color GridHeaderBackColor = Color.FromArgb(0, 122, 204);
            public static Color GridHeaderForeColor = Color.White;
            public static Color GridAlternatingBackColor = Color.FromArgb(245, 245, 245);
            public static Color MenuBackColor = Color.FromArgb(45, 45, 48);
            public static Color MenuForeColor = Color.White;
            public static Color StatusBarBackColor = Color.FromArgb(0, 122, 204);
            public static Color StatusBarForeColor = Color.White;
        }
        
        // ألوان الوضع المظلم
        public static class DarkTheme
        {
            public static Color BackColor = Color.FromArgb(30, 30, 30);
            public static Color ForeColor = Color.FromArgb(220, 220, 220);
            public static Color PanelBackColor = Color.FromArgb(45, 45, 48);
            public static Color ButtonBackColor = Color.FromArgb(0, 122, 204);
            public static Color ButtonForeColor = Color.White;
            public static Color GridBackColor = Color.FromArgb(37, 37, 38);
            public static Color GridForeColor = Color.FromArgb(220, 220, 220);
            public static Color GridHeaderBackColor = Color.FromArgb(62, 62, 66);
            public static Color GridHeaderForeColor = Color.White;
            public static Color GridAlternatingBackColor = Color.FromArgb(45, 45, 48);
            public static Color MenuBackColor = Color.FromArgb(45, 45, 48);
            public static Color MenuForeColor = Color.White;
            public static Color StatusBarBackColor = Color.FromArgb(0, 122, 204);
            public static Color StatusBarForeColor = Color.White;
        }
        
        private static bool _isDarkMode = false;
        
        public static bool IsDarkMode
        {
            get { return _isDarkMode; }
            set
            {
                _isDarkMode = value;
                SaveThemePreference(value);
            }
        }
        
        /// <summary>
        /// تحميل تفضيلات الثيم من قاعدة البيانات
        /// </summary>
        public static void LoadThemePreference()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT SettingValue FROM SystemSettings WHERE SettingKey = 'DarkModeEnabled'";
                    var cmd = new FbCommand(query, conn);
                    object result = cmd.ExecuteScalar();
                    
                    if (result != null)
                    {
                        _isDarkMode = result.ToString() == "1";
                    }
                }
            }
            catch
            {
                _isDarkMode = false;
            }
        }
        
        /// <summary>
        /// حفظ تفضيلات الثيم في قاعدة البيانات
        /// </summary>
        private static void SaveThemePreference(bool isDark)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        UPDATE SystemSettings 
                        SET SettingValue = @Value, UpdatedAt = CURRENT_TIMESTAMP
                        WHERE SettingKey = 'DarkModeEnabled'";
                    
                    var cmd = new FbCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Value", isDark ? "1" : "0");
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في حفظ تفضيلات الثيم: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        
        /// <summary>
        /// تطبيق الثيم على النموذج
        /// </summary>
        public static void ApplyTheme(Form form)
        {
            // التأكد من الحفاظ على إعدادات RTL
            form.RightToLeft = RightToLeft.Yes;
            form.RightToLeftLayout = true;
            
            if (_isDarkMode)
            {
                ApplyDarkTheme(form);
            }
            else
            {
                ApplyLightTheme(form);
            }
        }
        
        private static void ApplyLightTheme(Control control)
        {
            control.BackColor = LightTheme.BackColor;
            control.ForeColor = LightTheme.ForeColor;
            
            if (control is Form form)
            {
                form.BackColor = LightTheme.BackColor;
            }
            else if (control is Panel || control is GroupBox)
            {
                control.BackColor = LightTheme.PanelBackColor;
            }
            else if (control is Button btn)
            {
                btn.BackColor = LightTheme.ButtonBackColor;
                btn.ForeColor = LightTheme.ButtonForeColor;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
            }
            else if (control is DataGridView dgv)
            {
                dgv.BackgroundColor = LightTheme.GridBackColor;
                dgv.ForeColor = LightTheme.GridForeColor;
                dgv.ColumnHeadersDefaultCellStyle.BackColor = LightTheme.GridHeaderBackColor;
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = LightTheme.GridHeaderForeColor;
                dgv.AlternatingRowsDefaultCellStyle.BackColor = LightTheme.GridAlternatingBackColor;
                dgv.EnableHeadersVisualStyles = false;
            }
            else if (control is MenuStrip menu)
            {
                menu.BackColor = LightTheme.MenuBackColor;
                menu.ForeColor = LightTheme.MenuForeColor;
                foreach (ToolStripMenuItem item in menu.Items)
                {
                    ApplyMenuItemTheme(item, false);
                }
            }
            else if (control is StatusStrip status)
            {
                status.BackColor = LightTheme.StatusBarBackColor;
                status.ForeColor = LightTheme.StatusBarForeColor;
            }
            else if (control is TextBox || control is ComboBox || control is NumericUpDown)
            {
                control.BackColor = Color.White;
                control.ForeColor = Color.Black;
            }
            
            // تطبيق على العناصر الفرعية
            foreach (Control child in control.Controls)
            {
                ApplyLightTheme(child);
            }
        }
        
        private static void ApplyDarkTheme(Control control)
        {
            control.BackColor = DarkTheme.BackColor;
            control.ForeColor = DarkTheme.ForeColor;
            
            if (control is Form form)
            {
                form.BackColor = DarkTheme.BackColor;
            }
            else if (control is Panel || control is GroupBox)
            {
                control.BackColor = DarkTheme.PanelBackColor;
            }
            else if (control is Button btn)
            {
                btn.BackColor = DarkTheme.ButtonBackColor;
                btn.ForeColor = DarkTheme.ButtonForeColor;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
            }
            else if (control is DataGridView dgv)
            {
                dgv.BackgroundColor = DarkTheme.GridBackColor;
                dgv.ForeColor = DarkTheme.GridForeColor;
                dgv.DefaultCellStyle.BackColor = DarkTheme.GridBackColor;
                dgv.DefaultCellStyle.ForeColor = DarkTheme.GridForeColor;
                dgv.ColumnHeadersDefaultCellStyle.BackColor = DarkTheme.GridHeaderBackColor;
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = DarkTheme.GridHeaderForeColor;
                dgv.AlternatingRowsDefaultCellStyle.BackColor = DarkTheme.GridAlternatingBackColor;
                dgv.EnableHeadersVisualStyles = false;
                dgv.GridColor = Color.FromArgb(62, 62, 66);
            }
            else if (control is MenuStrip menu)
            {
                menu.BackColor = DarkTheme.MenuBackColor;
                menu.ForeColor = DarkTheme.MenuForeColor;
                foreach (ToolStripMenuItem item in menu.Items)
                {
                    ApplyMenuItemTheme(item, true);
                }
            }
            else if (control is StatusStrip status)
            {
                status.BackColor = DarkTheme.StatusBarBackColor;
                status.ForeColor = DarkTheme.StatusBarForeColor;
            }
            else if (control is TextBox txt)
            {
                txt.BackColor = Color.FromArgb(45, 45, 48);
                txt.ForeColor = Color.FromArgb(220, 220, 220);
                txt.BorderStyle = BorderStyle.FixedSingle;
            }
            else if (control is ComboBox cmb)
            {
                cmb.BackColor = Color.FromArgb(45, 45, 48);
                cmb.ForeColor = Color.FromArgb(220, 220, 220);
                cmb.FlatStyle = FlatStyle.Flat;
            }
            else if (control is NumericUpDown nud)
            {
                nud.BackColor = Color.FromArgb(45, 45, 48);
                nud.ForeColor = Color.FromArgb(220, 220, 220);
            }
            else if (control is Label lbl)
            {
                lbl.ForeColor = DarkTheme.ForeColor;
            }
            
            // تطبيق على العناصر الفرعية
            foreach (Control child in control.Controls)
            {
                ApplyDarkTheme(child);
            }
        }
        
        private static void ApplyMenuItemTheme(ToolStripMenuItem item, bool isDark)
        {
            if (isDark)
            {
                item.BackColor = DarkTheme.MenuBackColor;
                item.ForeColor = DarkTheme.MenuForeColor;
            }
            else
            {
                item.BackColor = LightTheme.MenuBackColor;
                item.ForeColor = LightTheme.MenuForeColor;
            }
            
            foreach (ToolStripItem subItem in item.DropDownItems)
            {
                if (subItem is ToolStripMenuItem menuItem)
                {
                    ApplyMenuItemTheme(menuItem, isDark);
                }
            }
        }
        
        /// <summary>
        /// التبديل بين الوضع الفاتح والمظلم
        /// </summary>
        public static void ToggleTheme()
        {
            IsDarkMode = !IsDarkMode;
        }
    }
}
