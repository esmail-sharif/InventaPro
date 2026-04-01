using System;
using System.Data;
using System.Windows.Forms;
using InventaPro.BLL;
using FirebirdSql.Data.FirebirdClient;

namespace InventaPro.Helpers
{
    /// <summary>
    /// مساعد الإكمال التلقائي
    /// يوفر إكمال تلقائي للمنتجات والعملاء والموردين
    /// </summary>
    public static class AutoCompleteHelper
    {
        /// <summary>
        /// تفعيل الإكمال التلقائي للمنتجات
        /// </summary>
        public static void SetupProductAutoComplete(TextBox textBox)
        {
            try
            {
                var productBLL = new ProductBLL();
                var products = productBLL.GetAllProductsWithStock();

                var autoCompleteCollection = new AutoCompleteStringCollection();

                foreach (var product in products)
                {
                    // إضافة اسم المنتج
                    if (!string.IsNullOrEmpty(product.ProductName))
                        autoCompleteCollection.Add(product.ProductName);

                    // إضافة الكود الداخلي
                    if (!string.IsNullOrEmpty(product.InternalCode))
                        autoCompleteCollection.Add(product.InternalCode);

                    // إضافة الباركود إذا وجد
                    if (!string.IsNullOrEmpty(product.Barcode))
                        autoCompleteCollection.Add(product.Barcode);
                }

                textBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                textBox.AutoCompleteSource = AutoCompleteSource.CustomSource;
                textBox.AutoCompleteCustomSource = autoCompleteCollection;
            }
            catch (Exception ex)
            {
                // تجاهل الأخطاء - الإكمال التلقائي اختياري
                System.Diagnostics.Debug.WriteLine($"خطأ في إعداد الإكمال التلقائي للمنتجات: {ex.Message}");
            }
        }

        /// <summary>
        /// تفعيل الإكمال التلقائي للعملاء
        /// </summary>
        public static void SetupCustomerAutoComplete(TextBox textBox)
        {
            try
            {
                var autoCompleteCollection = new AutoCompleteStringCollection();

                using (var conn = DAL.DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT CustomerName, Phone FROM Customers WHERE IsActive = 1";
                    
                    using (var cmd = new FbCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // إضافة اسم العميل
                            string customerName = reader["CustomerName"].ToString();
                            if (!string.IsNullOrEmpty(customerName))
                                autoCompleteCollection.Add(customerName);

                            // إضافة رقم الهاتف
                            string phone = reader["Phone"]?.ToString();
                            if (!string.IsNullOrEmpty(phone))
                                autoCompleteCollection.Add(phone);
                        }
                    }
                }

                textBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                textBox.AutoCompleteSource = AutoCompleteSource.CustomSource;
                textBox.AutoCompleteCustomSource = autoCompleteCollection;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"خطأ في إعداد الإكمال التلقائي للعملاء: {ex.Message}");
            }
        }

        /// <summary>
        /// تفعيل الإكمال التلقائي للموردين
        /// </summary>
        public static void SetupSupplierAutoComplete(TextBox textBox)
        {
            try
            {
                var autoCompleteCollection = new AutoCompleteStringCollection();

                using (var conn = DAL.DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT SupplierName, Phone FROM Suppliers WHERE IsActive = 1";
                    
                    using (var cmd = new FbCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // إضافة اسم المورد
                            string supplierName = reader["SupplierName"].ToString();
                            if (!string.IsNullOrEmpty(supplierName))
                                autoCompleteCollection.Add(supplierName);

                            // إضافة رقم الهاتف
                            string phone = reader["Phone"]?.ToString();
                            if (!string.IsNullOrEmpty(phone))
                                autoCompleteCollection.Add(phone);
                        }
                    }
                }

                textBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                textBox.AutoCompleteSource = AutoCompleteSource.CustomSource;
                textBox.AutoCompleteCustomSource = autoCompleteCollection;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"خطأ في إعداد الإكمال التلقائي للموردين: {ex.Message}");
            }
        }

        /// <summary>
        /// تفعيل الإكمال التلقائي المخصص
        /// </summary>
        public static void SetupCustomAutoComplete(TextBox textBox, AutoCompleteStringCollection collection)
        {
            textBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            textBox.AutoCompleteSource = AutoCompleteSource.CustomSource;
            textBox.AutoCompleteCustomSource = collection;
        }

        /// <summary>
        /// تعطيل الإكمال التلقائي
        /// </summary>
        public static void DisableAutoComplete(TextBox textBox)
        {
            textBox.AutoCompleteMode = AutoCompleteMode.None;
            textBox.AutoCompleteSource = AutoCompleteSource.None;
            textBox.AutoCompleteCustomSource = null;
        }

        /// <summary>
        /// تحديث الإكمال التلقائي (إعادة تحميل البيانات)
        /// </summary>
        public static void RefreshProductAutoComplete(TextBox textBox)
        {
            SetupProductAutoComplete(textBox);
        }

        /// <summary>
        /// تحديث الإكمال التلقائي للعملاء
        /// </summary>
        public static void RefreshCustomerAutoComplete(TextBox textBox)
        {
            SetupCustomerAutoComplete(textBox);
        }

        /// <summary>
        /// تحديث الإكمال التلقائي للموردين
        /// </summary>
        public static void RefreshSupplierAutoComplete(TextBox textBox)
        {
            SetupSupplierAutoComplete(textBox);
        }
    }
}
