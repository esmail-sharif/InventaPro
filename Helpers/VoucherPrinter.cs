using System;
using System.Data;
using FirebirdSql.Data.FirebirdClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using InventaPro.DAL;
using InventaPro.BLL;

namespace InventaPro.Helpers
{
    public class VoucherPrinter
    {
        private PrintDocument printDocument;
        private DataTable voucherData;
        private DataTable voucherDetails;
        private DataTable discountData;
        private string voucherType;

        public VoucherPrinter()
        {
            printDocument = new PrintDocument();
            printDocument.PrintPage += PrintDocument_PrintPage;
        }

        /// <summary>
        /// طباعة سند خصم (سوق)
        /// </summary>
        public void PrintDiscountVoucher(int marketDiscountID)
        {
            try
            {
                voucherType = "خصم";
                var dal = new MarketDiscountDAL();
                discountData = dal.GetMarketDiscountById(marketDiscountID);
                
                if (discountData == null || discountData.Rows.Count == 0)
                {
                    MessageBox.Show("لم يتم العثور على بيانات الخصم", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                PrintPreviewDialog previewDialog = new PrintPreviewDialog();
                previewDialog.Document = printDocument;
                previewDialog.Width = 800;
                previewDialog.Height = 600;
                previewDialog.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في طباعة سند الخصم: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// طباعة سند قبض
        /// </summary>
        public void PrintReceiptVoucher(int voucherID)
        {
            try
            {
                voucherType = "قبض";
                LoadVoucherData(voucherID);
                
                PrintPreviewDialog previewDialog = new PrintPreviewDialog();
                previewDialog.Document = printDocument;
                previewDialog.Width = 800;
                previewDialog.Height = 600;
                previewDialog.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في طباعة سند القبض: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// طباعة سند صرف
        /// </summary>
        public void PrintPaymentVoucher(int voucherID)
        {
            try
            {
                voucherType = "صرف";
                LoadVoucherData(voucherID);
                
                PrintPreviewDialog previewDialog = new PrintPreviewDialog();
                previewDialog.Document = printDocument;
                previewDialog.Width = 800;
                previewDialog.Height = 600;
                previewDialog.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في طباعة سند الصرف: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// طباعة سند حسب رقم السند
        /// </summary>
        public void PrintVoucherByNumber(string voucherNumber)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT VoucherID, VoucherType FROM PaymentVouchers WHERE VoucherNumber = @VoucherNumber";
                    using (var cmd = new FbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@VoucherNumber", voucherNumber);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int voucherID = Convert.ToInt32(reader["VoucherID"]);
                                string type = reader["VoucherType"].ToString();
                                
                                if (type == "قبض")
                                    PrintReceiptVoucher(voucherID);
                                else
                                    PrintPaymentVoucher(voucherID);
                            }
                            else
                            {
                                MessageBox.Show("لم يتم العثور على السند", "تنبيه",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadVoucherData(int voucherID)
        {
            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                
                // تحميل بيانات السند
                string voucherQuery = @"
                    SELECT 
                        pv.VoucherID,
                        pv.VoucherNumber,
                        pv.VoucherType,
                        pv.VoucherDate,
                        pv.PartyName,
                        pv.TotalAmount,
                        pv.PaymentMethod,
                        pv.CheckNumber,
                        pv.CheckDate,
                        pv.BankName,
                        pv.TransferReference,
                        pv.Notes,
                        c.CustomerName,
                        c.Phone AS CustomerPhone,
                        s.SupplierName,
                        s.Phone AS SupplierPhone,
                        s.Address AS SupplierAddress
                    FROM PaymentVouchers pv
                    LEFT JOIN Customers c ON pv.CustomerID = c.CustomerID
                    LEFT JOIN Suppliers s ON pv.SupplierID = s.SupplierID
                    WHERE pv.VoucherID = @VoucherID";
                
                var voucherAdapter = new FbDataAdapter(voucherQuery, conn);
                voucherAdapter.SelectCommand.Parameters.AddWithValue("@VoucherID", voucherID);
                voucherData = new DataTable();
                voucherAdapter.Fill(voucherData);
                
                // تحميل تفاصيل السند
                string detailsQuery = @"
                    SELECT 
                        pvd.InvoiceNumber,
                        pvd.InvoiceTotalAmount,
                        pvd.PreviousPaidAmount,
                        pvd.PaidAmount,
                        pvd.RemainingAmount
                    FROM PaymentVoucherDetails pvd
                    WHERE pvd.VoucherID = @VoucherID
                    ORDER BY pvd.DetailID";
                
                var detailsAdapter = new FbDataAdapter(detailsQuery, conn);
                detailsAdapter.SelectCommand.Parameters.AddWithValue("@VoucherID", voucherID);
                voucherDetails = new DataTable();
                detailsAdapter.Fill(voucherDetails);
            }
        }

        private void PrintDiscountPage(Graphics g, PrintPageEventArgs e)
        {
            if (discountData == null || discountData.Rows.Count == 0) return;
            DataRow dr = discountData.Rows[0];

            Font titleFont = new Font("Arial", 18, FontStyle.Bold);
            Font headerFont = new Font("Arial", 12, FontStyle.Bold);
            Font normalFont = new Font("Arial", 10);
            Font smallFont = new Font("Arial", 9);
            Brush blackBrush = Brushes.Black;
            Brush grayBrush = Brushes.Gray;

            float yPos = 50;
            float leftMargin = 50;
            float rightMargin = e.PageBounds.Width - 50;

            // عرض بيانات الشركة في الجزء الأيمن العلوي
            if (dr["SUPPLIERID"] != DBNull.Value)
            {
                string supplierHeader = $"الشركة: {dr["SUPPLIERNAME"]}\nهاتف: {dr["SUPPLIERPHONE"]}\nالعنوان: {dr["SUPPLIERADDRESS"]}";
                g.DrawString(supplierHeader, new Font("Arial", 10, FontStyle.Bold), Brushes.DarkBlue, rightMargin, 50, new StringFormat { Alignment = StringAlignment.Far });
            }

            // العنوان
            string title = "سند خصم بضاعة (سوق)";
            SizeF titleSize = g.MeasureString(title, titleFont);
            g.DrawString(title, titleFont, blackBrush, (e.PageBounds.Width - titleSize.Width) / 2, yPos);
            yPos += 50;

            g.DrawLine(Pens.Black, leftMargin, yPos, rightMargin, yPos);
            yPos += 20;

            // البيانات الأساسية
            g.DrawString($"رقم السند: {dr["VOUCHERNUMBER"] ?? dr["MARKETDISCOUNTID"]}", headerFont, blackBrush, leftMargin, yPos);
            g.DrawString($"رقم فاتورة البيع: {dr["SALEINVOICENUMBER"] ?? "N/A"}", normalFont, blackBrush, leftMargin + 250, yPos);
            g.DrawString($"التاريخ: {Convert.ToDateTime(dr["CREATEDAT"]):yyyy-MM-dd HH:mm}", normalFont, blackBrush, rightMargin - 180, yPos);
            yPos += 35;

            g.DrawString($"اسم العميل: {dr["CUSTOMERNAME"]}", headerFont, blackBrush, leftMargin, yPos);
            yPos += 30;

            g.DrawLine(Pens.LightGray, leftMargin, yPos, rightMargin, yPos);
            yPos += 20;

            // تفاصيل المنتج والخصم
            g.DrawString("تفاصيل الخصم:", headerFont, blackBrush, leftMargin, yPos);
            yPos += 30;

            float col1 = leftMargin + 20;
            float col2 = leftMargin + 250;

            g.DrawString("المنتج:", normalFont, blackBrush, col1, yPos);
            g.DrawString(dr["PRODUCTNAME"]?.ToString() ?? "غير محدد", headerFont, blackBrush, col2, yPos);
            yPos += 25;

            g.DrawString("الكمية (العدد):", normalFont, blackBrush, col1, yPos);
            g.DrawString($"{Convert.ToDecimal(dr["QTY"]):N2}", normalFont, blackBrush, col2, yPos);
            yPos += 25;

            decimal oldPrice = Convert.ToDecimal(dr["OLD_SALE_PRICE"] != DBNull.Value ? dr["OLD_SALE_PRICE"] : 0);
            decimal newPrice = Convert.ToDecimal(dr["NEW_SALE_PRICE"] != DBNull.Value ? dr["NEW_SALE_PRICE"] : 0);
            decimal diff = oldPrice - newPrice;
            decimal percent = oldPrice > 0 ? (diff / oldPrice) * 100 : 0;

            g.DrawString("السعر السابق:", normalFont, blackBrush, col1, yPos);
            g.DrawString($"{oldPrice:N2}", normalFont, blackBrush, col2, yPos);
            yPos += 25;

            g.DrawString("السعر الجديد:", normalFont, blackBrush, col1, yPos);
            g.DrawString($"{newPrice:N2}", normalFont, blackBrush, col2, yPos);
            yPos += 25;

            g.DrawString("نسبة الخصم:", headerFont, Brushes.DarkRed, col1, yPos);
            g.DrawString($"% {percent:N2}", headerFont, Brushes.DarkRed, col2, yPos);
            yPos += 40;

            g.DrawString("إجمالي قيمة الخصم:", headerFont, blackBrush, col1, yPos);
            decimal totalDisc = Convert.ToDecimal(dr["CUSTOMER_DISCOUNT"] != DBNull.Value ? dr["CUSTOMER_DISCOUNT"] : 0);
            g.DrawString($"{totalDisc:N2} ريال", headerFont, blackBrush, col2, yPos);
            yPos += 40;

            // ملاحظات
            if (dr["NOTES"] != DBNull.Value && !string.IsNullOrWhiteSpace(dr["NOTES"].ToString()))
            {
                g.DrawString($"ملاحظات: {dr["NOTES"]}", normalFont, blackBrush, leftMargin, yPos);
                yPos += 40;
            }

            g.DrawLine(Pens.Black, leftMargin, yPos, rightMargin, yPos);
            yPos += 30;

            // التوقيعات
            float sigY = yPos;
            g.DrawString("توقيع المستلم:", smallFont, blackBrush, leftMargin, sigY);
            g.DrawString("_________________", smallFont, blackBrush, leftMargin, sigY + 15);

            g.DrawString("المحاسب:", smallFont, blackBrush, (e.PageBounds.Width / 2) - 40, sigY);
            g.DrawString("_________________", smallFont, blackBrush, (e.PageBounds.Width / 2) - 40, sigY + 15);

            g.DrawString("الختم:", smallFont, blackBrush, rightMargin - 100, sigY);
            g.DrawString("_________________", smallFont, blackBrush, rightMargin - 100, sigY + 15);

            // تذييل
            yPos = e.PageBounds.Height - 60;
            g.DrawString($"طبع بواسطة: {SessionManager.CurrentUser?.FullName ?? "النظام"} | تاريخ: {DateTime.Now:yyyy-MM-dd HH:mm}", 
                smallFont, grayBrush, leftMargin, yPos);
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            try
            {
                Graphics g = e.Graphics;
                Font titleFont = new Font("Arial", 18, FontStyle.Bold);
                Font headerFont = new Font("Arial", 12, FontStyle.Bold);
                Font normalFont = new Font("Arial", 10);
                Font smallFont = new Font("Arial", 9);
                
                Brush blackBrush = Brushes.Black;
                Brush grayBrush = Brushes.Gray;
                
                float yPos = 50;
                float leftMargin = 50;
                float rightMargin = e.PageBounds.Width - 50;
                
                if (voucherType == "خصم")
                {
                    PrintDiscountPage(g, e);
                    return;
                }
                
                if (voucherData == null || voucherData.Rows.Count == 0)
                    return;
                
                DataRow voucher = voucherData.Rows[0];
                
                // عرض بيانات الشركة في الجزء الأيمن العلوي لسندات القبض
                if (voucherType == "قبض" && voucher["SupplierName"] != DBNull.Value)
                {
                    string supplierHeader = $"الشركة: {voucher["SupplierName"]}\nهاتف: {voucher["SupplierPhone"]}\nالعنوان: {voucher["SupplierAddress"]}";
                    g.DrawString(supplierHeader, new Font("Arial", 10, FontStyle.Bold), Brushes.DarkBlue, rightMargin, 50, new StringFormat { Alignment = StringAlignment.Far });
                }

                // العنوان
                string title = voucherType == "قبض" ? "سند قبض عميل" : "سند صرف شركة";
                SizeF titleSize = g.MeasureString(title, titleFont);
                g.DrawString(title, titleFont, blackBrush, 
                    (e.PageBounds.Width - titleSize.Width) / 2, yPos);
                yPos += 50;
                
                // خط فاصل
                g.DrawLine(Pens.Black, leftMargin, yPos, rightMargin, yPos);
                yPos += 20;
                
                // معلومات السند
                g.DrawString($"رقم السند: {voucher["VoucherNumber"]}", headerFont, blackBrush, leftMargin, yPos);
                g.DrawString($"التاريخ: {Convert.ToDateTime(voucher["VoucherDate"]):yyyy-MM-dd}", normalFont, blackBrush, rightMargin - 150, yPos);
                yPos += 30;
                
                string partyLabel = voucherType == "قبض" ? "اسم العميل" : "اسم الشركة";
                string partyName = voucher["CustomerName"]?.ToString() ?? 
                                  voucher["SupplierName"]?.ToString() ?? "نقدي";
                g.DrawString($"{partyLabel}: {partyName}", headerFont, blackBrush, leftMargin, yPos);
                yPos += 30;
                
                g.DrawString($"طريقة الدفع: {voucher["PaymentMethod"]}", normalFont, blackBrush, leftMargin, yPos);
                yPos += 25;
                
                // معلومات إضافية حسب طريقة الدفع
                if (voucher["PaymentMethod"]?.ToString() == "شيك" && voucher["CheckNumber"] != DBNull.Value)
                {
                    g.DrawString($"رقم الشيك: {voucher["CheckNumber"]}", normalFont, blackBrush, leftMargin + 20, yPos);
                    yPos += 20;
                    if (voucher["CheckDate"] != DBNull.Value)
                    {
                        g.DrawString($"تاريخ الشيك: {Convert.ToDateTime(voucher["CheckDate"]):yyyy-MM-dd}", 
                            normalFont, blackBrush, leftMargin + 20, yPos);
                        yPos += 20;
                    }
                    if (voucher["BankName"] != DBNull.Value)
                    {
                        g.DrawString($"البنك: {voucher["BankName"]}", normalFont, blackBrush, leftMargin + 20, yPos);
                        yPos += 20;
                    }
                }
                else if (voucher["PaymentMethod"]?.ToString() == "تحويل بنكي" && voucher["TransferReference"] != DBNull.Value)
                {
                    g.DrawString($"رقم التحويل: {voucher["TransferReference"]}", normalFont, blackBrush, leftMargin + 20, yPos);
                    yPos += 20;
                    if (voucher["BankName"] != DBNull.Value)
                    {
                        g.DrawString($"البنك: {voucher["BankName"]}", normalFont, blackBrush, leftMargin + 20, yPos);
                        yPos += 20;
                    }
                }
                
                yPos += 10;
                
                // خط فاصل
                g.DrawLine(Pens.Black, leftMargin, yPos, rightMargin, yPos);
                yPos += 20;
                
                // عنوان الفواتير
                g.DrawString("الفواتير المسددة:", headerFont, blackBrush, leftMargin, yPos);
                yPos += 30;
                
                // رأس جدول الفواتير
                float col1 = leftMargin;
                float col2 = leftMargin + 120;
                float col3 = leftMargin + 240;
                float col4 = leftMargin + 360;
                float col5 = leftMargin + 480;
                
                g.DrawString("رقم الفاتورة", smallFont, blackBrush, col1, yPos);
                g.DrawString("الإجمالي", smallFont, blackBrush, col2, yPos);
                g.DrawString("المدفوع سابقاً", smallFont, blackBrush, col3, yPos);
                g.DrawString("المدفوع الآن", smallFont, blackBrush, col4, yPos);
                g.DrawString("المتبقي", smallFont, blackBrush, col5, yPos);
                yPos += 20;
                
                g.DrawLine(Pens.Gray, leftMargin, yPos, rightMargin, yPos);
                yPos += 10;
                
                // تفاصيل الفواتير
                if (voucherDetails != null && voucherDetails.Rows.Count > 0)
                {
                    foreach (DataRow detail in voucherDetails.Rows)
                    {
                        g.DrawString(detail["InvoiceNumber"].ToString(), smallFont, blackBrush, col1, yPos);
                        g.DrawString($"{Convert.ToDecimal(detail["InvoiceTotalAmount"]):N0}", smallFont, blackBrush, col2, yPos);
                        g.DrawString($"{Convert.ToDecimal(detail["PreviousPaidAmount"]):N0}", smallFont, blackBrush, col3, yPos);
                        g.DrawString($"{Convert.ToDecimal(detail["PaidAmount"]):N0}", smallFont, blackBrush, col4, yPos);
                        g.DrawString($"{Convert.ToDecimal(detail["RemainingAmount"]):N0}", smallFont, blackBrush, col5, yPos);
                        yPos += 20;
                    }
                }
                
                yPos += 10;
                g.DrawLine(Pens.Black, leftMargin, yPos, rightMargin, yPos);
                yPos += 20;
                
                // حساب المجاميع من التفاصيل
                decimal sumInvoicesTotal = 0;
                decimal sumPaidNow = 0;
                decimal sumRemaining = 0;
                if (voucherDetails != null)
                {
                    foreach (DataRow row in voucherDetails.Rows)
                    {
                        sumInvoicesTotal += Convert.ToDecimal(row["InvoiceTotalAmount"]);
                        sumPaidNow += Convert.ToDecimal(row["PaidAmount"]);
                        sumRemaining += Convert.ToDecimal(row["RemainingAmount"]);
                    }
                }

                // ملخص المبالغ
                g.DrawString($"إجمالي مبالغ الفواتير: {sumInvoicesTotal:N0}", normalFont, blackBrush, leftMargin, yPos);
                g.DrawString($"إجمالي المبلغ المدفوع: {sumPaidNow:N0}", headerFont, Brushes.DarkGreen, leftMargin + 250, yPos);
                g.DrawString($"إجمالي المتبقي: {sumRemaining:N0}", headerFont, Brushes.DarkRed, rightMargin - 150, yPos, new StringFormat { Alignment = StringAlignment.Far });
                yPos += 35;
                
                // المبلغ بالحروف
                string amountInWords = NumberToArabicWords(sumPaidNow);
                g.DrawString($"المبلغ بالحروف: {amountInWords}", normalFont, grayBrush, leftMargin, yPos);
                yPos += 30;
                
                // ملاحظات
                if (voucher["Notes"] != DBNull.Value && !string.IsNullOrWhiteSpace(voucher["Notes"].ToString()))
                {
                    g.DrawString($"ملاحظات: {voucher["Notes"]}", smallFont, grayBrush, leftMargin, yPos);
                    yPos += 30;
                }
                
                // خط فاصل
                yPos += 20;
                g.DrawLine(Pens.Gray, leftMargin, yPos, rightMargin, yPos);
                yPos += 30;
                
                // التوقيعات
                float signatureY = yPos;
                g.DrawString("المستلم:", normalFont, blackBrush, leftMargin, signatureY);
                g.DrawString("_________________", normalFont, blackBrush, leftMargin, signatureY + 20);
                
                g.DrawString("المحاسب:", normalFont, blackBrush, leftMargin + 250, signatureY);
                g.DrawString("_________________", normalFont, blackBrush, leftMargin + 250, signatureY + 20);
                
                g.DrawString("المدير:", normalFont, blackBrush, leftMargin + 500, signatureY);
                g.DrawString("_________________", normalFont, blackBrush, leftMargin + 500, signatureY + 20);
                
                // تذييل
                yPos = e.PageBounds.Height - 80;
                g.DrawLine(Pens.Gray, leftMargin, yPos, rightMargin, yPos);
                yPos += 10;
                g.DrawString($"تاريخ الطباعة: {DateTime.Now:yyyy-MM-dd HH:mm}", smallFont, grayBrush, 
                    leftMargin, yPos);
                g.DrawString("نظام إدارة المخزون - InventaPro", smallFont, grayBrush, 
                    rightMargin - 200, yPos);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في الطباعة: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// تحويل الرقم إلى كلمات عربية (مبسط)
        /// </summary>
        private string NumberToArabicWords(decimal number)
        {
            try
            {
                int intPart = (int)number;
                string result = "";
                
                if (intPart == 0)
                    return "صفر ريال";
                
                string[] ones = { "", "واحد", "اثنان", "ثلاثة", "أربعة", "خمسة", "ستة", "سبعة", "ثمانية", "تسعة" };
                string[] tens = { "", "عشرة", "عشرون", "ثلاثون", "أربعون", "خمسون", "ستون", "سبعون", "ثمانون", "تسعون" };
                string[] hundreds = { "", "مائة", "مائتان", "ثلاثمائة", "أربعمائة", "خمسمائة", "ستمائة", "سبعمائة", "ثمانمائة", "تسعمائة" };
                
                // الآلاف
                int thousands = intPart / 1000;
                if (thousands > 0)
                {
                    if (thousands == 1)
                        result += "ألف ";
                    else if (thousands == 2)
                        result += "ألفان ";
                    else if (thousands <= 10)
                        result += ones[thousands] + " آلاف ";
                    else
                        result += thousands + " ألف ";
                }
                
                // المئات
                int remainder = intPart % 1000;
                int hundredsDigit = remainder / 100;
                if (hundredsDigit > 0)
                    result += hundreds[hundredsDigit] + " ";
                
                // العشرات والآحاد
                remainder = remainder % 100;
                int tensDigit = remainder / 10;
                int onesDigit = remainder % 10;
                
                if (remainder >= 11 && remainder <= 19)
                {
                    string[] teens = { "", "أحد عشر", "اثنا عشر", "ثلاثة عشر", "أربعة عشر", "خمسة عشر", 
                        "ستة عشر", "سبعة عشر", "ثمانية عشر", "تسعة عشر" };
                    result += teens[remainder - 10] + " ";
                }
                else
                {
                    if (tensDigit > 0)
                        result += tens[tensDigit] + " ";
                    if (onesDigit > 0)
                        result += ones[onesDigit] + " ";
                }
                
                result += "ريال";
                return result.Trim();
            }
            catch
            {
                return $"{number:N0} ريال";
            }
        }
    }
}
