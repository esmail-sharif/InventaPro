using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;

namespace InventaPro.Helpers
{
    public class PDFExporter
    {
        private PrintDocument printDoc;
        private DataGridView dataGrid;
        private string reportTitle;
        private string reportSubtitle;
        private int currentRow = 0;
        
        public PDFExporter()
        {
            printDoc = new PrintDocument();
            printDoc.PrintPage += PrintDoc_PrintPage;
        }
        
        /// <summary>
        /// تصدير DataGridView إلى PDF
        /// </summary>
        public bool ExportDataGridToPDF(DataGridView dgv, string title, string subtitle = "")
        {
            try
            {
                dataGrid = dgv;
                reportTitle = title;
                reportSubtitle = subtitle;
                currentRow = 0;
                
                // عرض معاينة الطباعة
                PrintPreviewDialog preview = new PrintPreviewDialog();
                preview.Document = printDoc;
                preview.RightToLeft = RightToLeft.Yes;
                preview.RightToLeftLayout = true;
                preview.WindowState = FormWindowState.Maximized;
                
                if (preview.ShowDialog() == DialogResult.OK)
                {
                    printDoc.Print();
                    return true;
                }
                
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في التصدير: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        
        /// <summary>
        /// حفظ التقرير كملف PDF
        /// </summary>
        public bool SaveAsPDF(DataGridView dgv, string title, string filePath, string subtitle = "")
        {
            try
            {
                dataGrid = dgv;
                reportTitle = title;
                reportSubtitle = subtitle;
                currentRow = 0;
                
                // تعيين الطابعة إلى Microsoft Print to PDF
                printDoc.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                printDoc.PrinterSettings.PrintToFile = true;
                printDoc.PrinterSettings.PrintFileName = filePath;
                
                printDoc.Print();
                
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في الحفظ: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        
        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            try
            {
                Graphics g = e.Graphics;
                Font titleFont = new Font("Arial", 18, FontStyle.Bold);
                Font subtitleFont = new Font("Arial", 12, FontStyle.Regular);
                Font headerFont = new Font("Arial", 10, FontStyle.Bold);
                Font cellFont = new Font("Arial", 9, FontStyle.Regular);
                
                float yPos = 50;
                float leftMargin = 50;
                float rightMargin = e.PageBounds.Width - 50;
                
                // رسم العنوان
                SizeF titleSize = g.MeasureString(reportTitle, titleFont);
                g.DrawString(reportTitle, titleFont, Brushes.Black, 
                    (e.PageBounds.Width - titleSize.Width) / 2, yPos);
                yPos += titleSize.Height + 10;
                
                // رسم العنوان الفرعي
                if (!string.IsNullOrEmpty(reportSubtitle))
                {
                    SizeF subtitleSize = g.MeasureString(reportSubtitle, subtitleFont);
                    g.DrawString(reportSubtitle, subtitleFont, Brushes.Gray,
                        (e.PageBounds.Width - subtitleSize.Width) / 2, yPos);
                    yPos += subtitleSize.Height + 10;
                }
                
                // رسم التاريخ
                string dateStr = $"التاريخ: {DateTime.Now:yyyy-MM-dd HH:mm}";
                g.DrawString(dateStr, cellFont, Brushes.Gray, rightMargin - 150, yPos);
                yPos += 30;
                
                // رسم خط فاصل
                g.DrawLine(Pens.Black, leftMargin, yPos, rightMargin, yPos);
                yPos += 10;
                
                // حساب عرض الأعمدة
                int visibleColumns = 0;
                foreach (DataGridViewColumn col in dataGrid.Columns)
                {
                    if (col.Visible) visibleColumns++;
                }
                
                float columnWidth = (rightMargin - leftMargin) / visibleColumns;
                
                // رسم رؤوس الأعمدة
                float xPos = leftMargin;
                foreach (DataGridViewColumn col in dataGrid.Columns)
                {
                    if (!col.Visible) continue;
                    
                    g.FillRectangle(Brushes.LightGray, xPos, yPos, columnWidth, 25);
                    g.DrawRectangle(Pens.Black, xPos, yPos, columnWidth, 25);
                    
                    StringFormat sf = new StringFormat();
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;
                    
                    g.DrawString(col.HeaderText, headerFont, Brushes.Black,
                        new RectangleF(xPos, yPos, columnWidth, 25), sf);
                    
                    xPos += columnWidth;
                }
                yPos += 25;
                
                // رسم الصفوف
                while (currentRow < dataGrid.Rows.Count)
                {
                    if (yPos + 25 > e.PageBounds.Height - 100)
                    {
                        e.HasMorePages = true;
                        return;
                    }
                    
                    DataGridViewRow row = dataGrid.Rows[currentRow];
                    xPos = leftMargin;
                    
                    foreach (DataGridViewColumn col in dataGrid.Columns)
                    {
                        if (!col.Visible) continue;
                        
                        g.DrawRectangle(Pens.Gray, xPos, yPos, columnWidth, 25);
                        
                        string cellValue = row.Cells[col.Index].Value?.ToString() ?? "";
                        
                        StringFormat sf = new StringFormat();
                        sf.Alignment = StringAlignment.Center;
                        sf.LineAlignment = StringAlignment.Center;
                        sf.Trimming = StringTrimming.EllipsisCharacter;
                        
                        g.DrawString(cellValue, cellFont, Brushes.Black,
                            new RectangleF(xPos + 2, yPos, columnWidth - 4, 25), sf);
                        
                        xPos += columnWidth;
                    }
                    
                    yPos += 25;
                    currentRow++;
                }
                
                // رسم تذييل الصفحة
                string footer = $"صفحة {e.PageSettings.PrinterSettings.FromPage}";
                SizeF footerSize = g.MeasureString(footer, cellFont);
                g.DrawString(footer, cellFont, Brushes.Gray,
                    (e.PageBounds.Width - footerSize.Width) / 2,
                    e.PageBounds.Height - 50);
                
                e.HasMorePages = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في الطباعة: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                e.HasMorePages = false;
            }
        }
    }
}
