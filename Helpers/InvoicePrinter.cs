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
    public class InvoicePrinter
    {
        private PrintDocument printDocument;
        private DataSet invoiceData;
        private string invoiceType;
        private string receiptText;

        public InvoicePrinter()
        {
            printDocument = new PrintDocument();
            printDocument.PrintPage += PrintDocument_PrintPage;
        }

        public static void PrintReceipt(string text)
        {
            try
            {
                InvoicePrinter printer = new InvoicePrinter();
                printer.receiptText = text;
                printer.invoiceType = "Receipt";
                
                PrintPreviewDialog previewDialog = new PrintPreviewDialog();
                previewDialog.Document = printer.printDocument;
                previewDialog.Width = 600;
                previewDialog.Height = 800;
                previewDialog.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في طباعة الإيصال: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void PrintSaleInvoice(int saleID)
        {
            try
            {
                invoiceType = "Sale";
                LoadSaleInvoiceData(saleID);
                
                PrintPreviewDialog previewDialog = new PrintPreviewDialog();
                previewDialog.Document = printDocument;
                previewDialog.Width = 800;
                previewDialog.Height = 600;
                previewDialog.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في طباعة الفاتورة: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void PrintPurchaseInvoice(int purchaseID)
        {
            try
            {
                invoiceType = "Purchase";
                LoadPurchaseInvoiceData(purchaseID);
                
                PrintPreviewDialog previewDialog = new PrintPreviewDialog();
                previewDialog.Document = printDocument;
                previewDialog.Width = 800;
                previewDialog.Height = 600;
                previewDialog.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في طباعة الفاتورة: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSaleInvoiceData(int saleID)
        {
            using (var conn = DatabaseConnection.GetConnection())
            {
                invoiceData = new DataSet();
                
                string query = @"
                    SELECT S.SALEID, S.INVOICENUMBER, S.INVOICEDATE, S.TOTALAMOUNT, S.PAIDAMOUNT, 
                           (S.TOTALAMOUNT - COALESCE(S.PAIDAMOUNT,0)) AS REMAININGAMOUNT, 
                           COALESCE(S.PAYMENTTYPE,'') AS PAYMENTTYPE, 
                           COALESCE(S.NOTES,'') AS NOTES, 
                           C.CUSTOMERNAME, C.PHONE AS CUSTOMERPHONE,
                           S.SUPPLIERID, S.SUPPLIERINVOICENUMBER,
                           SUPP.SUPPLIERNAME, SUPP.PHONE AS SUPPLIERPHONE, SUPP.ADDRESS AS SUPPLIERADDRESS
                    FROM SALEINVOICES S
                    LEFT JOIN CUSTOMERS C ON S.CUSTOMERID = C.CUSTOMERID
                    LEFT JOIN SUPPLIERS SUPP ON S.SUPPLIERID = SUPP.SUPPLIERID
                    WHERE S.SALEID = @SaleID";

                var adapter = new FbDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@SaleID", saleID);
                adapter.Fill(invoiceData, "Invoice");

                string itemsQuery = @"
                    SELECT P.ProductName, SD.Quantity, SD.UnitPrice, SD.TotalPrice,
                           COALESCE(SD.EXPIRYDATE, pd.EXPIRYDATE) AS EXPIRYDATE
                    FROM SaleDetails SD
                    INNER JOIN Products P ON SD.ProductID = P.ProductID
                    LEFT JOIN PURCHASEDETAILS pd ON pd.PURCHASEDETAILID = (
                        SELECT FIRST 1 f.REFERENCEDETAILID FROM INVENTORYFIFOLAYERS f
                        WHERE f.PRODUCTID = SD.PRODUCTID AND f.REFERENCETYPE = 'Purchase'
                    )
                    WHERE SD.SaleID = @SaleID";

                var itemsAdapter = new FbDataAdapter(itemsQuery, conn);
                itemsAdapter.SelectCommand.Parameters.AddWithValue("@SaleID", saleID);
                itemsAdapter.Fill(invoiceData, "Items");
            }
        }

        private void LoadPurchaseInvoiceData(int purchaseID)
        {
            using (var conn = DatabaseConnection.GetConnection())
            {
                invoiceData = new DataSet();
                
                string query = @"
                    SELECT P.PURCHASEID, P.INVOICENUMBER, P.INVOICEDATE, P.TOTALAMOUNT, P.PAIDAMOUNT,
                           (P.TOTALAMOUNT - COALESCE(P.PAIDAMOUNT,0)) AS REMAININGAMOUNT, 
                           COALESCE(P.PAYMENTTYPE,'') AS PAYMENTTYPE, 
                           COALESCE(P.NOTES,'') AS NOTES, 
                           S.SUPPLIERNAME, S.PHONE AS SUPPLIERPHONE
                    FROM PURCHASEINVOICES P
                    LEFT JOIN SUPPLIERS S ON P.SUPPLIERID = S.SUPPLIERID
                    WHERE P.PURCHASEID = @PurchaseID";

                var adapter = new FbDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@PurchaseID", purchaseID);
                adapter.Fill(invoiceData, "Invoice");

                string itemsQuery = @"
                    SELECT P.PRODUCTNAME, PD.QUANTITY, PD.UNITPRICE, PD.TOTALPRICE
                    FROM PURCHASEDETAILS PD
                    INNER JOIN PRODUCTS P ON PD.PRODUCTID = P.PRODUCTID
                    WHERE PD.PURCHASEID = @PurchaseID";

                var itemsAdapter = new FbDataAdapter(itemsQuery, conn);
                itemsAdapter.SelectCommand.Parameters.AddWithValue("@PurchaseID", purchaseID);
                itemsAdapter.Fill(invoiceData, "Items");
            }
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            
            // Handle receipt printing
            if (invoiceType == "Receipt" && !string.IsNullOrEmpty(receiptText))
            {
                Font receiptFont = new Font("Courier New", 10);
                int receiptYPos = 50;
                int receiptLeftMargin = 100;
                
                string[] lines = receiptText.Split(new[] { Environment.NewLine }, StringSplitOptions.None);
                foreach (string line in lines)
                {
                    g.DrawString(line, receiptFont, Brushes.Black, receiptLeftMargin, receiptYPos);
                    receiptYPos += 20;
                    
                    if (receiptYPos > e.PageBounds.Height - 100)
                        break;
                }
                
                e.HasMorePages = false;
                return;
            }
            
            // Handle invoice printing
            if (invoiceData == null || invoiceData.Tables["Invoice"].Rows.Count == 0)
                return;
            Font titleFont = new Font("Arial", 18, FontStyle.Bold);
            Font headerFont = new Font("Arial", 12, FontStyle.Bold);
            Font normalFont = new Font("Arial", 10);

            int yPos = 50;
            int leftMargin = 50;
            int rightMargin = e.PageBounds.Width - 50;

            string title = invoiceType == "Sale" ? "فاتورة بيع" : "فاتورة شراء";
            SizeF titleSize = g.MeasureString(title, titleFont);
            g.DrawString(title, titleFont, Brushes.Black, (e.PageBounds.Width - titleSize.Width) / 2, yPos);
            yPos += 40;

            g.DrawLine(Pens.Black, leftMargin, yPos, rightMargin, yPos);
            yPos += 20;

            DataRow row = invoiceData.Tables["Invoice"].Rows[0];
            
            // عرض بيانات المورد في الجزء الأيمن العلوي (لمبيعات الموردين)
            if (invoiceType == "Sale" && row["SUPPLIERID"] != DBNull.Value)
            {
                string supplierName = row["SUPPLIERNAME"] != DBNull.Value ? row["SUPPLIERNAME"].ToString() : "-";
                string supplierPhone = row["SUPPLIERPHONE"] != DBNull.Value ? row["SUPPLIERPHONE"].ToString() : "-";
                string supplierAddress = row["SUPPLIERADDRESS"] != DBNull.Value ? row["SUPPLIERADDRESS"].ToString() : "-";
                string supplierInvNo = row["SUPPLIERINVOICENUMBER"] != DBNull.Value ? row["SUPPLIERINVOICENUMBER"].ToString() : "-";

                string supplierHeader =
                    $"المورد: {supplierName}\n" +
                    $"الرقم: {supplierPhone}\n" +
                    $"العنوان: {supplierAddress}\n" +
                    $"رقم الفاتورة: {supplierInvNo}";

                g.DrawString(supplierHeader, new Font("Arial", 10, FontStyle.Bold), Brushes.DarkBlue, rightMargin, 45, new StringFormat { Alignment = StringAlignment.Far });
                
                yPos += 20;
            }

            string invNo = row.Table.Columns.Contains("INVOICENUMBER") ? row["INVOICENUMBER"].ToString() : row["InvoiceNumber"].ToString();
            string invDate = row.Table.Columns.Contains("INVOICEDATE") ? Convert.ToDateTime(row["INVOICEDATE"]).ToString("yyyy-MM-dd") : Convert.ToDateTime(row["InvoiceDate"]).ToString("yyyy-MM-dd");
            string custField = invoiceType == "Sale" ? (row.Table.Columns.Contains("CUSTOMERNAME") ? "CUSTOMERNAME" : "CustomerName") : (row.Table.Columns.Contains("SUPPLIERNAME") ? "SUPPLIERNAME" : "SupplierName");

            g.DrawString($"رقم الفاتورة: {invNo}", normalFont, Brushes.Black, rightMargin - 200, yPos, new StringFormat { Alignment = StringAlignment.Far });
            yPos += 25;
            
            g.DrawString($"التاريخ: {invDate}", normalFont, Brushes.Black, rightMargin - 200, yPos, new StringFormat { Alignment = StringAlignment.Far });
            yPos += 25;

            g.DrawString($"{(invoiceType == "Sale" ? "العميل" : "المورد")}: {row[custField]}", normalFont, Brushes.Black, rightMargin - 200, yPos, new StringFormat { Alignment = StringAlignment.Far });
            yPos += 40;

            if (invoiceData.Tables["Items"].Rows.Count > 0)
            {
                int col1 = rightMargin - 50;
                int col2 = rightMargin - 200;
                int col3 = rightMargin - 350;
                int col4 = rightMargin - 500;
                int col5 = rightMargin - 750;

                g.FillRectangle(Brushes.LightGray, leftMargin, yPos, rightMargin - leftMargin, 25);
                g.DrawString("الإجمالي",       headerFont, Brushes.Black, col1, yPos + 5, new StringFormat { Alignment = StringAlignment.Far });
                g.DrawString("السعر",           headerFont, Brushes.Black, col2, yPos + 5, new StringFormat { Alignment = StringAlignment.Far });
                g.DrawString("الكمية",          headerFont, Brushes.Black, col3, yPos + 5, new StringFormat { Alignment = StringAlignment.Far });
                g.DrawString("تاريخ الانتهاء", headerFont, Brushes.Black, col4, yPos + 5, new StringFormat { Alignment = StringAlignment.Far });
                g.DrawString("المنتج",          headerFont, Brushes.Black, col5, yPos + 5);
                yPos += 30;

                string totalCol = invoiceData.Tables["Items"].Columns.Contains("TOTALPRICE") ? "TOTALPRICE" : "TotalPrice";
                string unitCol  = invoiceData.Tables["Items"].Columns.Contains("UNITPRICE")  ? "UNITPRICE"  : "UnitPrice";
                string qtyCol   = invoiceData.Tables["Items"].Columns.Contains("QUANTITY")   ? "QUANTITY"   : "Quantity";
                string nameCol  = invoiceData.Tables["Items"].Columns.Contains("PRODUCTNAME") ? "PRODUCTNAME" : "ProductName";
                bool hasExpiry  = invoiceData.Tables["Items"].Columns.Contains("EXPIRYDATE");

                foreach (DataRow item in invoiceData.Tables["Items"].Rows)
                {
                    string expiryStr = "";
                    if (hasExpiry && item["EXPIRYDATE"] != DBNull.Value)
                        expiryStr = Convert.ToDateTime(item["EXPIRYDATE"]).ToString("yyyy-MM-dd");

                    g.DrawString(Convert.ToDecimal(item[totalCol]).ToString("N2"), normalFont, Brushes.Black, col1, yPos, new StringFormat { Alignment = StringAlignment.Far });
                    g.DrawString(Convert.ToDecimal(item[unitCol]).ToString("N2"),  normalFont, Brushes.Black, col2, yPos, new StringFormat { Alignment = StringAlignment.Far });
                    g.DrawString(item[qtyCol].ToString(),                          normalFont, Brushes.Black, col3, yPos, new StringFormat { Alignment = StringAlignment.Far });
                    g.DrawString(expiryStr,                                        normalFont, Brushes.Black, col4, yPos, new StringFormat { Alignment = StringAlignment.Far });
                    g.DrawString(item[nameCol].ToString(),                         normalFont, Brushes.Black, col5, yPos);
                    yPos += 25;
                }
            }

            yPos += 20;
            g.DrawLine(Pens.Black, leftMargin, yPos, rightMargin, yPos);
            yPos += 20;

            decimal total = row.Table.Columns.Contains("TOTALAMOUNT") ? Convert.ToDecimal(row["TOTALAMOUNT"]) : Convert.ToDecimal(row["TotalAmount"]);
            decimal paid = row.Table.Columns.Contains("PAIDAMOUNT") ? Convert.ToDecimal(row["PAIDAMOUNT"]) : Convert.ToDecimal(row["PaidAmount"]);
            decimal remaining = row.Table.Columns.Contains("REMAININGAMOUNT") ? Convert.ToDecimal(row["REMAININGAMOUNT"]) : Convert.ToDecimal(row["RemainingAmount"]);
            g.DrawString($"الإجمالي: {total:N2}", headerFont, Brushes.Black, rightMargin - 200, yPos, new StringFormat { Alignment = StringAlignment.Far });
            yPos += 30;
            g.DrawString($"المدفوع: {paid:N2}", normalFont, Brushes.Black, rightMargin - 200, yPos, new StringFormat { Alignment = StringAlignment.Far });
            yPos += 25;
            g.DrawString($"المتبقي: {remaining:N2}", normalFont, Brushes.Red, rightMargin - 200, yPos, new StringFormat { Alignment = StringAlignment.Far });

            e.HasMorePages = false;
        }
    }
}
