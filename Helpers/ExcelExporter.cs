using System;
using System.Data;
using System.IO;
using System.Windows.Forms;

namespace InventaPro.Helpers
{
    /// <summary>
    /// مُصدّر Excel
    /// يصدر البيانات إلى ملفات Excel مع تنسيق احترافي
    /// </summary>
    public static class ExcelExporter
    {
        /// <summary>
        /// تصدير DataTable إلى Excel (CSV بسيط)
        /// </summary>
        public static bool ExportToCSV(DataTable dataTable, string filePath)
        {
            try
            {
                if (dataTable == null || dataTable.Rows.Count == 0)
                {
                    MessageBox.Show("لا توجد بيانات للتصدير", "تنبيه", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                using (StreamWriter writer = new StreamWriter(filePath, false, System.Text.Encoding.UTF8))
                {
                    // كتابة العناوين
                    for (int i = 0; i < dataTable.Columns.Count; i++)
                    {
                        writer.Write(dataTable.Columns[i].ColumnName);
                        if (i < dataTable.Columns.Count - 1)
                            writer.Write(",");
                    }
                    writer.WriteLine();

                    // كتابة البيانات
                    foreach (DataRow row in dataTable.Rows)
                    {
                        for (int i = 0; i < dataTable.Columns.Count; i++)
                        {
                            string value = row[i].ToString().Replace(",", ";"); // استبدال الفواصل
                            writer.Write(value);
                            if (i < dataTable.Columns.Count - 1)
                                writer.Write(",");
                        }
                        writer.WriteLine();
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في التصدير إلى CSV:\n{ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// تصدير DataGridView إلى Excel (CSV)
        /// </summary>
        public static bool ExportDataGridViewToCSV(DataGridView dgv, string filePath)
        {
            try
            {
                if (dgv.Rows.Count == 0)
                {
                    MessageBox.Show("لا توجد بيانات للتصدير", "تنبيه",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                using (StreamWriter writer = new StreamWriter(filePath, false, System.Text.Encoding.UTF8))
                {
                    // كتابة العناوين
                    for (int i = 0; i < dgv.Columns.Count; i++)
                    {
                        if (dgv.Columns[i].Visible)
                        {
                            writer.Write(dgv.Columns[i].HeaderText);
                            if (i < dgv.Columns.Count - 1)
                                writer.Write(",");
                        }
                    }
                    writer.WriteLine();

                    // كتابة البيانات
                    foreach (DataGridViewRow row in dgv.Rows)
                    {
                        if (row.IsNewRow) continue;

                        for (int i = 0; i < dgv.Columns.Count; i++)
                        {
                            if (dgv.Columns[i].Visible)
                            {
                                string value = row.Cells[i].Value?.ToString() ?? "";
                                value = value.Replace(",", ";"); // استبدال الفواصل
                                writer.Write(value);
                                if (i < dgv.Columns.Count - 1)
                                    writer.Write(",");
                            }
                        }
                        writer.WriteLine();
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في التصدير:\n{ex.Message}", "خطأ",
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
                    Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*",
                    FileName = $"{defaultFileName}_{DateTime.Now:yyyyMMdd_HHmmss}.csv",
                    Title = "تصدير إلى Excel"
                };

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    if (ExportToCSV(dataTable, saveDialog.FileName))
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
                    Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*",
                    FileName = $"{defaultFileName}_{DateTime.Now:yyyyMMdd_HHmmss}.csv",
                    Title = "تصدير إلى Excel"
                };

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    if (ExportDataGridViewToCSV(dgv, saveDialog.FileName))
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
        /// تصدير سريع إلى سطح المكتب
        /// </summary>
        public static bool QuickExportToDesktop(DataTable dataTable, string fileName = "تقرير")
        {
            try
            {
                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string filePath = Path.Combine(desktopPath, $"{fileName}_{DateTime.Now:yyyyMMdd_HHmmss}.csv");

                if (ExportToCSV(dataTable, filePath))
                {
                    MessageBox.Show(
                        $"تم التصدير بنجاح إلى:\n{filePath}",
                        "نجاح",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في التصدير:\n{ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
