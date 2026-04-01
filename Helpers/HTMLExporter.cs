using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace InventaPro.Helpers
{
    /// <summary>
    /// مُصدّر HTML
    /// يصدر البيانات إلى ملفات HTML مع تنسيق احترافي
    /// </summary>
    public static class HTMLExporter
    {
        /// <summary>
        /// تصدير DataTable إلى HTML
        /// </summary>
        public static bool ExportToHTML(DataTable dataTable, string filePath, string title = "تقرير")
        {
            try
            {
                if (dataTable == null || dataTable.Rows.Count == 0)
                {
                    MessageBox.Show("لا توجد بيانات للتصدير", "تنبيه",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                StringBuilder html = new StringBuilder();

                // HTML Header
                html.AppendLine("<!DOCTYPE html>");
                html.AppendLine("<html dir='rtl' lang='ar'>");
                html.AppendLine("<head>");
                html.AppendLine("    <meta charset='UTF-8'>");
                html.AppendLine($"    <title>{title}</title>");
                html.AppendLine("    <style>");
                html.AppendLine("        body { font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; margin: 20px; background-color: #f5f5f5; }");
                html.AppendLine("        .container { max-width: 1200px; margin: 0 auto; background-color: white; padding: 20px; box-shadow: 0 0 10px rgba(0,0,0,0.1); }");
                html.AppendLine("        h1 { color: #2c3e50; text-align: center; border-bottom: 3px solid #3498db; padding-bottom: 10px; }");
                html.AppendLine("        .info { text-align: center; color: #7f8c8d; margin-bottom: 20px; }");
                html.AppendLine("        table { width: 100%; border-collapse: collapse; margin-top: 20px; }");
                html.AppendLine("        th { background-color: #34495e; color: white; padding: 12px; text-align: right; font-weight: bold; }");
                html.AppendLine("        td { padding: 10px; text-align: right; border-bottom: 1px solid #ecf0f1; }");
                html.AppendLine("        tr:nth-child(even) { background-color: #f8f9fa; }");
                html.AppendLine("        tr:hover { background-color: #e8f4f8; }");
                html.AppendLine("        .footer { text-align: center; margin-top: 30px; padding-top: 20px; border-top: 1px solid #ecf0f1; color: #95a5a6; }");
                html.AppendLine("        @media print { body { background-color: white; } .container { box-shadow: none; } }");
                html.AppendLine("    </style>");
                html.AppendLine("</head>");
                html.AppendLine("<body>");
                html.AppendLine("    <div class='container'>");
                
                // Title
                html.AppendLine($"        <h1>{title}</h1>");
                html.AppendLine($"        <div class='info'>تاريخ الإنشاء: {DateTime.Now:yyyy-MM-dd HH:mm:ss} | عدد السجلات: {dataTable.Rows.Count}</div>");
                
                // Table
                html.AppendLine("        <table>");
                html.AppendLine("            <thead>");
                html.AppendLine("                <tr>");
                
                // Headers
                foreach (DataColumn column in dataTable.Columns)
                {
                    html.AppendLine($"                    <th>{column.ColumnName}</th>");
                }
                
                html.AppendLine("                </tr>");
                html.AppendLine("            </thead>");
                html.AppendLine("            <tbody>");
                
                // Rows
                foreach (DataRow row in dataTable.Rows)
                {
                    html.AppendLine("                <tr>");
                    foreach (DataColumn column in dataTable.Columns)
                    {
                        string value = row[column].ToString();
                        html.AppendLine($"                    <td>{value}</td>");
                    }
                    html.AppendLine("                </tr>");
                }
                
                html.AppendLine("            </tbody>");
                html.AppendLine("        </table>");
                
                // Footer
                html.AppendLine("        <div class='footer'>");
                html.AppendLine("            <p>تم الإنشاء بواسطة InventaPro - نظام إدارة المخزون</p>");
                html.AppendLine("        </div>");
                
                html.AppendLine("    </div>");
                html.AppendLine("</body>");
                html.AppendLine("</html>");

                // Write to file
                File.WriteAllText(filePath, html.ToString(), Encoding.UTF8);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في التصدير إلى HTML:\n{ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// تصدير DataGridView إلى HTML
        /// </summary>
        public static bool ExportDataGridViewToHTML(DataGridView dgv, string filePath, string title = "تقرير")
        {
            try
            {
                if (dgv.Rows.Count == 0)
                {
                    MessageBox.Show("لا توجد بيانات للتصدير", "تنبيه",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                StringBuilder html = new StringBuilder();

                // HTML Header
                html.AppendLine("<!DOCTYPE html>");
                html.AppendLine("<html dir='rtl' lang='ar'>");
                html.AppendLine("<head>");
                html.AppendLine("    <meta charset='UTF-8'>");
                html.AppendLine($"    <title>{title}</title>");
                html.AppendLine("    <style>");
                html.AppendLine("        body { font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; margin: 20px; background-color: #f5f5f5; }");
                html.AppendLine("        .container { max-width: 1200px; margin: 0 auto; background-color: white; padding: 20px; box-shadow: 0 0 10px rgba(0,0,0,0.1); }");
                html.AppendLine("        h1 { color: #2c3e50; text-align: center; border-bottom: 3px solid #3498db; padding-bottom: 10px; }");
                html.AppendLine("        .info { text-align: center; color: #7f8c8d; margin-bottom: 20px; }");
                html.AppendLine("        table { width: 100%; border-collapse: collapse; margin-top: 20px; }");
                html.AppendLine("        th { background-color: #34495e; color: white; padding: 12px; text-align: right; font-weight: bold; }");
                html.AppendLine("        td { padding: 10px; text-align: right; border-bottom: 1px solid #ecf0f1; }");
                html.AppendLine("        tr:nth-child(even) { background-color: #f8f9fa; }");
                html.AppendLine("        tr:hover { background-color: #e8f4f8; }");
                html.AppendLine("        .footer { text-align: center; margin-top: 30px; padding-top: 20px; border-top: 1px solid #ecf0f1; color: #95a5a6; }");
                html.AppendLine("        @media print { body { background-color: white; } .container { box-shadow: none; } }");
                html.AppendLine("    </style>");
                html.AppendLine("</head>");
                html.AppendLine("<body>");
                html.AppendLine("    <div class='container'>");
                
                // Title
                html.AppendLine($"        <h1>{title}</h1>");
                html.AppendLine($"        <div class='info'>تاريخ الإنشاء: {DateTime.Now:yyyy-MM-dd HH:mm:ss} | عدد السجلات: {dgv.Rows.Count - 1}</div>");
                
                // Table
                html.AppendLine("        <table>");
                html.AppendLine("            <thead>");
                html.AppendLine("                <tr>");
                
                // Headers
                foreach (DataGridViewColumn column in dgv.Columns)
                {
                    if (column.Visible)
                    {
                        html.AppendLine($"                    <th>{column.HeaderText}</th>");
                    }
                }
                
                html.AppendLine("                </tr>");
                html.AppendLine("            </thead>");
                html.AppendLine("            <tbody>");
                
                // Rows
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (row.IsNewRow) continue;

                    html.AppendLine("                <tr>");
                    foreach (DataGridViewColumn column in dgv.Columns)
                    {
                        if (column.Visible)
                        {
                            string value = row.Cells[column.Index].Value?.ToString() ?? "";
                            html.AppendLine($"                    <td>{value}</td>");
                        }
                    }
                    html.AppendLine("                </tr>");
                }
                
                html.AppendLine("            </tbody>");
                html.AppendLine("        </table>");
                
                // Footer
                html.AppendLine("        <div class='footer'>");
                html.AppendLine("            <p>تم الإنشاء بواسطة InventaPro - نظام إدارة المخزون</p>");
                html.AppendLine("        </div>");
                
                html.AppendLine("    </div>");
                html.AppendLine("</body>");
                html.AppendLine("</html>");

                // Write to file
                File.WriteAllText(filePath, html.ToString(), Encoding.UTF8);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في التصدير إلى HTML:\n{ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// فتح حوار حفظ الملف وتصدير
        /// </summary>
        public static void ExportWithDialog(DataTable dataTable, string defaultFileName = "تقرير")
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog
                {
                    Filter = "HTML Files (*.html)|*.html|All Files (*.*)|*.*",
                    FileName = $"{defaultFileName}_{DateTime.Now:yyyyMMdd_HHmmss}.html",
                    Title = "تصدير إلى HTML"
                };

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    if (ExportToHTML(dataTable, saveDialog.FileName, defaultFileName))
                    {
                        var result = MessageBox.Show(
                            "تم التصدير بنجاح!\n\nهل تريد فتح الملف؟",
                            "نجاح",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Information);

                        if (result == DialogResult.Yes)
                        {
                            System.Diagnostics.Process.Start(saveDialog.FileName);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في التصدير:\n{ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// فتح حوار حفظ الملف وتصدير DataGridView
        /// </summary>
        public static void ExportDataGridViewWithDialog(DataGridView dgv, string defaultFileName = "تقرير")
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog
                {
                    Filter = "HTML Files (*.html)|*.html|All Files (*.*)|*.*",
                    FileName = $"{defaultFileName}_{DateTime.Now:yyyyMMdd_HHmmss}.html",
                    Title = "تصدير إلى HTML"
                };

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    if (ExportDataGridViewToHTML(dgv, saveDialog.FileName, defaultFileName))
                    {
                        var result = MessageBox.Show(
                            "تم التصدير بنجاح!\n\nهل تريد فتح الملف؟",
                            "نجاح",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Information);

                        if (result == DialogResult.Yes)
                        {
                            System.Diagnostics.Process.Start(saveDialog.FileName);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في التصدير:\n{ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
