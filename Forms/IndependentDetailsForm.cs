using System;
using System.Data;
using System.Windows.Forms;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.DAL;

namespace InventaPro.Forms
{
    public partial class IndependentDetailsForm : Form
    {
        private string _type;
        private int _id;
        private string _number;

        public IndependentDetailsForm(string type, int id, string number)
        {
            InitializeComponent();
            _type = type;
            _id = id;
            _number = number;
            this.Text = $"تفاصيل {type} - {number}";
        }

        private void IndependentDetailsForm_Load(object sender, EventArgs e)
        {
            LoadDetails();
        }

        private void LoadDetails()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    DataTable dt = new DataTable();
                    string sql = "";

                    if (_type == "فاتورة توريد")
                    {
                        sql = @"
                            SELECT 
                                p.PRODUCTNAME AS ""اسم المنتج"",
                                u.UNITNAME AS ""الوحدة"",
                                pd.QUANTITY AS ""الكمية"",
                                pd.PRODUCTIONDATE AS ""تاريخ الانتاج"",
                                pd.EXPIRYDATE AS ""تاريخ الانتهاء"",
                                pd.BATCHNUMBER AS ""رقم الدفعة"",
                                pd.UNITPRICE AS ""قيمة المنتج"",
                                pd.TOTALPRICE AS ""الاجمالي""
                            FROM PURCHASEDETAILS pd
                            INNER JOIN PRODUCTS p ON pd.PRODUCTID = p.PRODUCTID
                            LEFT JOIN PRODUCTUNITS u ON pd.UNITID = u.UNITID
                            WHERE pd.PURCHASEID = @ID";
                    }
                    else if (_type == "سند مرتجع")
                    {
                        sql = @"
                            SELECT 
                                p.PRODUCTNAME AS ""اسم المنتج"",
                                u.UNITNAME AS ""الوحدة"",
                                pri.RETURNQUANTITY AS ""الكمية"",
                                COALESCE(pri.STOCKTYPE, 'عادي') AS ""النوع"",
                                pri.PURCHASEDATE AS ""تاريخ الشراء"",
                                pri.EXPIRYDATE AS ""تاريخ الانتهاء"",
                                pri.BATCHNUMBER AS ""رقم الدفعة""
                            FROM PURCHASERETURNITEMS pri
                            INNER JOIN PRODUCTS p ON pri.PRODUCTID = p.PRODUCTID
                            LEFT JOIN PRODUCTUNITS u ON pri.UNITID = u.UNITID
                            WHERE pri.RETURNID = @ID";
                    }

                    if (!string.IsNullOrEmpty(sql))
                    {
                        using (var cmd = new FbCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@ID", _id);
                            new FbDataAdapter(cmd).Fill(dt);
                            dgvDetails.DataSource = dt;
                            FormatGrid();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل التفاصيل: {ex.Message}");
            }
        }

        private void FormatGrid()
        {
            foreach (DataGridViewColumn col in dgvDetails.Columns)
            {
                if (col.Name.Contains("قيمة") || col.Name.Contains("الاجمالي") || col.Name.Contains("السعر"))
                {
                    col.DefaultCellStyle.Format = "N2";
                }
                if (col.Name.Contains("تاريخ"))
                {
                    col.DefaultCellStyle.Format = "yyyy/MM/dd";
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
