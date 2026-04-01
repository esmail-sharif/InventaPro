using System;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.DAL;

namespace InventaPro.Helpers
{
    public static class DatabaseUpdater
    {
        /// <summary>
        /// إنشاء فهارس تشغيلية لتحسين أداء الاستعلامات الشائعة في التقارير ولوحة المعلومات
        /// (تُنشأ فقط إذا لم تكن موجودة).
        /// </summary>
        public static void EnsureOperationalIndexes()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    
                    // SALEINVOICES
                    if (TableExists(conn, "SALEINVOICES"))
                    {
                        if (ColumnExists(conn, "SALEINVOICES", "INVOICEDATE") && !IndexExists(conn, "IDX_SALEINV_DATE"))
                            SafeCreateIndex(conn, "CREATE INDEX IDX_SALEINV_DATE ON SALEINVOICES(INVOICEDATE)");
                        if (ColumnExists(conn, "SALEINVOICES", "CUSTOMERID") && !IndexExists(conn, "IDX_SALEINV_CUST"))
                            SafeCreateIndex(conn, "CREATE INDEX IDX_SALEINV_CUST ON SALEINVOICES(CUSTOMERID)");
                        if (ColumnExists(conn, "SALEINVOICES", "TOTALAMOUNT") && ColumnExists(conn, "SALEINVOICES", "PAIDAMOUNT") && !IndexExists(conn, "IDX_SALEINV_AMOUNTS"))
                            SafeCreateIndex(conn, "CREATE INDEX IDX_SALEINV_AMOUNTS ON SALEINVOICES(TOTALAMOUNT, PAIDAMOUNT)");
                        if (ColumnExists(conn, "SALEINVOICES", "INVOICENUMBER") && !IndexExists(conn, "UQ_SALEINV_NUMBER"))
                            SafeCreateIndex(conn, "CREATE UNIQUE INDEX UQ_SALEINV_NUMBER ON SALEINVOICES(INVOICENUMBER)");
                    }
                    
                    // PURCHASEINVOICES
                    if (TableExists(conn, "PURCHASEINVOICES"))
                    {
                        if (ColumnExists(conn, "PURCHASEINVOICES", "INVOICEDATE") && !IndexExists(conn, "IDX_PURCHINV_DATE"))
                            SafeCreateIndex(conn, "CREATE INDEX IDX_PURCHINV_DATE ON PURCHASEINVOICES(INVOICEDATE)");
                        if (ColumnExists(conn, "PURCHASEINVOICES", "SUPPLIERID") && !IndexExists(conn, "IDX_PURCHINV_SUPP"))
                            SafeCreateIndex(conn, "CREATE INDEX IDX_PURCHINV_SUPP ON PURCHASEINVOICES(SUPPLIERID)");
                        if (ColumnExists(conn, "PURCHASEINVOICES", "INVOICENUMBER") && !IndexExists(conn, "UQ_PURCHINV_NUMBER"))
                            SafeCreateIndex(conn, "CREATE UNIQUE INDEX UQ_PURCHINV_NUMBER ON PURCHASEINVOICES(INVOICENUMBER)");
                    }
                    
                    // PRODUCTUNITPRICES (Composite for frequent lookups)
                    if (TableExists(conn, "PRODUCTUNITPRICES") &&
                        ColumnExists(conn, "PRODUCTUNITPRICES", "PRODUCTID") &&
                        ColumnExists(conn, "PRODUCTUNITPRICES", "PRICECATEGORYID") &&
                        ColumnExists(conn, "PRODUCTUNITPRICES", "UNITID") &&
                        !IndexExists(conn, "IDX_PUP_PROD_CAT_UNIT"))
                    {
                        SafeCreateIndex(conn, "CREATE INDEX IDX_PUP_PROD_CAT_UNIT ON PRODUCTUNITPRICES(PRODUCTID, PRICECATEGORYID, UNITID)");
                    }
                    
                    // INVENTORYFIFOLAYERS (Archive-related)
                    if (TableExists(conn, "INVENTORYFIFOLAYERS"))
                    {
                        if (ColumnExists(conn, "INVENTORYFIFOLAYERS", "ISARCHIVED") && !IndexExists(conn, "IDX_FIFO_ARCHIVE"))
                            SafeCreateIndex(conn, "CREATE INDEX IDX_FIFO_ARCHIVE ON INVENTORYFIFOLAYERS(ISARCHIVED)");
                        if (ColumnExists(conn, "INVENTORYFIFOLAYERS", "PRODUCTID") && ColumnExists(conn, "INVENTORYFIFOLAYERS", "ISARCHIVED") && !IndexExists(conn, "IDX_FIFO_PROD_ARCHIVE"))
                            SafeCreateIndex(conn, "CREATE INDEX IDX_FIFO_PROD_ARCHIVE ON INVENTORYFIFOLAYERS(PRODUCTID, ISARCHIVED)");
                    }
                    
                    // PAYMENTVOUCHERDETAILS
                    if (TableExists(conn, "PAYMENTVOUCHERDETAILS"))
                    {
                        if (ColumnExists(conn, "PAYMENTVOUCHERDETAILS", "VOUCHERID") && !IndexExists(conn, "IDX_PVD_VOUCHER"))
                            SafeCreateIndex(conn, "CREATE INDEX IDX_PVD_VOUCHER ON PAYMENTVOUCHERDETAILS(VOUCHERID)");
                        if (ColumnExists(conn, "PAYMENTVOUCHERDETAILS", "SALEINVOICEID") && !IndexExists(conn, "IDX_PVD_SALE"))
                            SafeCreateIndex(conn, "CREATE INDEX IDX_PVD_SALE ON PAYMENTVOUCHERDETAILS(SALEINVOICEID)");
                        if (ColumnExists(conn, "PAYMENTVOUCHERDETAILS", "PURCHASEINVOICEID") && !IndexExists(conn, "IDX_PVD_PURCHASE"))
                            SafeCreateIndex(conn, "CREATE INDEX IDX_PVD_PURCHASE ON PAYMENTVOUCHERDETAILS(PURCHASEINVOICEID)");
                    }
                    
                    Console.WriteLine("EnsureOperationalIndexes: تم التحقق من الفهارس التشغيلية.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"EnsureOperationalIndexes: {ex.Message}");
            }
        }
        
        public static void EnsureDataIntegrityConstraints()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    
                    if (TableExists(conn, "PAYMENTVOUCHERS") &&
                        ColumnExists(conn, "PAYMENTVOUCHERS", "VOUCHERTYPE") &&
                        ColumnExists(conn, "PAYMENTVOUCHERS", "VOUCHERNUMBER") &&
                        !IndexExists(conn, "UQ_PAYVOUCH_NUMTYPE"))
                    {
                        SafeCreateIndex(conn, "CREATE UNIQUE INDEX UQ_PAYVOUCH_NUMTYPE ON PAYMENTVOUCHERS(VOUCHERTYPE, VOUCHERNUMBER)");
                    }
                    
                    if (TableExists(conn, "STOCKTRANSACTIONS") &&
                        ColumnExists(conn, "STOCKTRANSACTIONS", "PRODUCTID") &&
                        TableExists(conn, "PRODUCTS"))
                    {
                        if (!ConstraintExists(conn, "FK_STOCKTRANS_PROD"))
                            SafeCreateConstraint(conn, "ALTER TABLE STOCKTRANSACTIONS ADD CONSTRAINT FK_STOCKTRANS_PROD FOREIGN KEY (PRODUCTID) REFERENCES PRODUCTS(PRODUCTID)");
                    }
                    
                    if (TableExists(conn, "MARKETDISCOUNTS"))
                    {
                        if (ColumnExists(conn, "MARKETDISCOUNTS", "CUSTOMERID") && TableExists(conn, "CUSTOMERS") && !ConstraintExists(conn, "FK_MD_CUSTOMER"))
                            SafeCreateConstraint(conn, "ALTER TABLE MARKETDISCOUNTS ADD CONSTRAINT FK_MD_CUSTOMER FOREIGN KEY (CUSTOMERID) REFERENCES CUSTOMERS(CUSTOMERID)");
                        if (ColumnExists(conn, "MARKETDISCOUNTS", "SUPPLIERID") && TableExists(conn, "SUPPLIERS") && !ConstraintExists(conn, "FK_MD_SUPPLIER"))
                            SafeCreateConstraint(conn, "ALTER TABLE MARKETDISCOUNTS ADD CONSTRAINT FK_MD_SUPPLIER FOREIGN KEY (SUPPLIERID) REFERENCES SUPPLIERS(SUPPLIERID)");
                    }
                    
                    if (TableExists(conn, "MARKETDISCOUNTS") &&
                        ColumnExists(conn, "MARKETDISCOUNTS", "AMOUNT") &&
                        !ConstraintExists(conn, "CHK_MD_AMOUNT_NONNEG"))
                    {
                        SafeCreateConstraint(conn, "ALTER TABLE MARKETDISCOUNTS ADD CONSTRAINT CHK_MD_AMOUNT_NONNEG CHECK (AMOUNT >= 0)");
                    }
                    
                    // قيود على تفاصيل البيع والشراء (آمنة مع التحذير عند التعارض)
                    if (TableExists(conn, "SALEDETAILS"))
                    {
                        if (ColumnExists(conn, "SALEDETAILS", "PRODUCTID") && TableExists(conn, "PRODUCTS") && !ConstraintExists(conn, "FK_SALEDET_PROD"))
                            SafeCreateConstraint(conn, "ALTER TABLE SALEDETAILS ADD CONSTRAINT FK_SALEDET_PROD FOREIGN KEY (PRODUCTID) REFERENCES PRODUCTS(PRODUCTID)");
                        if (ColumnExists(conn, "SALEDETAILS", "SALEID") && TableExists(conn, "SALEINVOICES") && !ConstraintExists(conn, "FK_SALEDET_SALE"))
                            SafeCreateConstraint(conn, "ALTER TABLE SALEDETAILS ADD CONSTRAINT FK_SALEDET_SALE FOREIGN KEY (SALEID) REFERENCES SALEINVOICES(SALEID)");

                        // New fields for Snapshot logic
                        if (!ColumnExists(conn, "SALEDETAILS", "LAYERID"))
                            ExecuteNonQuery(conn, "ALTER TABLE SALEDETAILS ADD LAYERID INTEGER");
                        if (!ColumnExists(conn, "SALEDETAILS", "MARKETDISCOUNTID"))
                            ExecuteNonQuery(conn, "ALTER TABLE SALEDETAILS ADD MARKETDISCOUNTID INTEGER");
                    }
                    if (TableExists(conn, "PURCHASEDETAILS"))
                    {
                        if (ColumnExists(conn, "PURCHASEDETAILS", "PRODUCTID") && TableExists(conn, "PRODUCTS") && !ConstraintExists(conn, "FK_PURCHDET_PROD"))
                            SafeCreateConstraint(conn, "ALTER TABLE PURCHASEDETAILS ADD CONSTRAINT FK_PURCHDET_PROD FOREIGN KEY (PRODUCTID) REFERENCES PRODUCTS(PRODUCTID)");
                        if (ColumnExists(conn, "PURCHASEDETAILS", "PURCHASEID") && TableExists(conn, "PURCHASEINVOICES") && !ConstraintExists(conn, "FK_PURCHDET_PURCH"))
                            SafeCreateConstraint(conn, "ALTER TABLE PURCHASEDETAILS ADD CONSTRAINT FK_PURCHDET_PURCH FOREIGN KEY (PURCHASEID) REFERENCES PURCHASEINVOICES(PURCHASEID)");
                    }
                    
                    // فهارس فريدة اختيارية إذا لم توجد حالات مكررة (سيتجاهل الإنشاء عند التعارض)
                    if (TableExists(conn, "USERS") && ColumnExists(conn, "USERS", "USERNAME") && !IndexExists(conn, "UQ_USERS_USERNAME"))
                        SafeCreateIndex(conn, "CREATE UNIQUE INDEX UQ_USERS_USERNAME ON USERS(USERNAME)");
                    if (TableExists(conn, "PRODUCTS") && ColumnExists(conn, "PRODUCTS", "INTERNALCODE") && !IndexExists(conn, "UQ_PRODUCTS_INTERNALCODE"))
                        SafeCreateIndex(conn, "CREATE UNIQUE INDEX UQ_PRODUCTS_INTERNALCODE ON PRODUCTS(INTERNALCODE)");

                    // PAYMENTVOUCHERDETAILS: FKs وChecks
                    if (TableExists(conn, "PAYMENTVOUCHERDETAILS"))
                    {
                        if (TableExists(conn, "PAYMENTVOUCHERS") && ColumnExists(conn, "PAYMENTVOUCHERDETAILS", "VOUCHERID") && !ConstraintExists(conn, "FK_PVD_VOUCHER"))
                            SafeCreateConstraint(conn, "ALTER TABLE PAYMENTVOUCHERDETAILS ADD CONSTRAINT FK_PVD_VOUCHER FOREIGN KEY (VOUCHERID) REFERENCES PAYMENTVOUCHERS(VOUCHERID) ON DELETE CASCADE");
                        if (TableExists(conn, "SALEINVOICES") && ColumnExists(conn, "PAYMENTVOUCHERDETAILS", "SALEINVOICEID") && !ConstraintExists(conn, "FK_PVD_SALE"))
                            SafeCreateConstraint(conn, "ALTER TABLE PAYMENTVOUCHERDETAILS ADD CONSTRAINT FK_PVD_SALE FOREIGN KEY (SALEINVOICEID) REFERENCES SALEINVOICES(SALEID) ON DELETE SET NULL");
                        if (TableExists(conn, "PURCHASEINVOICES") && ColumnExists(conn, "PAYMENTVOUCHERDETAILS", "PURCHASEINVOICEID") && !ConstraintExists(conn, "FK_PVD_PURCHASE"))
                            SafeCreateConstraint(conn, "ALTER TABLE PAYMENTVOUCHERDETAILS ADD CONSTRAINT FK_PVD_PURCHASE FOREIGN KEY (PURCHASEINVOICEID) REFERENCES PURCHASEINVOICES(PURCHASEID) ON DELETE SET NULL");
                        if (ColumnExists(conn, "PAYMENTVOUCHERDETAILS", "PAIDAMOUNT") && !ConstraintExists(conn, "CHK_PVD_PAID_NONNEG"))
                            SafeCreateConstraint(conn, "ALTER TABLE PAYMENTVOUCHERDETAILS ADD CONSTRAINT CHK_PVD_PAID_NONNEG CHECK (PAIDAMOUNT >= 0)");
                        if (ColumnExists(conn, "PAYMENTVOUCHERDETAILS", "REMAININGAMOUNT") && !ConstraintExists(conn, "CHK_PVD_REM_NONNEG"))
                            SafeCreateConstraint(conn, "ALTER TABLE PAYMENTVOUCHERDETAILS ADD CONSTRAINT CHK_PVD_REM_NONNEG CHECK (REMAININGAMOUNT >= 0)");
                    }

                    if (TableExists(conn, "PURCHASERETURNS"))
                    {
                        if (!ColumnExists(conn, "PURCHASERETURNS", "SUPPLIERRECEIPTNO"))
                        {
                            ExecuteNonQuery(conn, "ALTER TABLE PURCHASERETURNS ADD SUPPLIERRECEIPTNO VARCHAR(50)");
                            Console.WriteLine("تم إضافة عمود SUPPLIERRECEIPTNO لجدول PURCHASERETURNS");
                        }
                    }

                    // PURCHASERETURNITEMS: إضافة أعمدة مفقودة لدعم الإرجاع من دفعات محددة وتخزين التفاصيل الكاملة
                    if (TableExists(conn, "PURCHASERETURNITEMS"))
                    {
                        if (!ColumnExists(conn, "PURCHASERETURNITEMS", "UNITID"))
                        {
                            ExecuteNonQuery(conn, "ALTER TABLE PURCHASERETURNITEMS ADD UNITID INTEGER");
                            SafeCreateConstraint(conn, "ALTER TABLE PURCHASERETURNITEMS ADD CONSTRAINT FK_PURCHRETITM_UNIT FOREIGN KEY (UNITID) REFERENCES PRODUCTUNITS(UNITID) ON DELETE SET NULL");
                        }
                        if (!ColumnExists(conn, "PURCHASERETURNITEMS", "LAYERID"))
                        {
                            ExecuteNonQuery(conn, "ALTER TABLE PURCHASERETURNITEMS ADD LAYERID INTEGER");
                            // لا نضع FK على FIFO Layers لأنها قد تُحذف أو تُؤرشف، ولكن نستخدمه كمرجع
                        }
                        if (!ColumnExists(conn, "PURCHASERETURNITEMS", "STOCKTYPE"))
                        {
                            ExecuteNonQuery(conn, "ALTER TABLE PURCHASERETURNITEMS ADD STOCKTYPE VARCHAR(50)");
                        }
                        if (!ColumnExists(conn, "PURCHASERETURNITEMS", "EXPIRYDATE"))
                        {
                            ExecuteNonQuery(conn, "ALTER TABLE PURCHASERETURNITEMS ADD EXPIRYDATE DATE");
                        }
                        if (!ColumnExists(conn, "PURCHASERETURNITEMS", "BATCHNUMBER"))
                        {
                            ExecuteNonQuery(conn, "ALTER TABLE PURCHASERETURNITEMS ADD BATCHNUMBER VARCHAR(50)");
                        }
                        if (!ColumnExists(conn, "PURCHASERETURNITEMS", "PURCHASEDATE"))
                        {
                            ExecuteNonQuery(conn, "ALTER TABLE PURCHASERETURNITEMS ADD PURCHASEDATE DATE");
                        }
                    }

                    // SALERETURNITEMS: إضافة أعمدة مفقودة لدعم الإرجاع بوحدات مختلفة
                    if (TableExists(conn, "SALERETURNITEMS"))
                    {
                        if (!ColumnExists(conn, "SALERETURNITEMS", "UNITID"))
                        {
                            ExecuteNonQuery(conn, "ALTER TABLE SALERETURNITEMS ADD UNITID INTEGER");
                            SafeCreateConstraint(conn, "ALTER TABLE SALERETURNITEMS ADD CONSTRAINT FK_SALERETITM_UNIT FOREIGN KEY (UNITID) REFERENCES PRODUCTUNITS(UNITID) ON DELETE SET NULL");
                        }
                        // Step 1 — Accounting Refactoring: LAYERID + UNITCOST لعكس COGS بدقة
                        if (!ColumnExists(conn, "SALERETURNITEMS", "LAYERID"))
                            ExecuteNonQuery(conn, "ALTER TABLE SALERETURNITEMS ADD LAYERID INTEGER");
                        if (!ColumnExists(conn, "SALERETURNITEMS", "UNITCOST"))
                            ExecuteNonQuery(conn, "ALTER TABLE SALERETURNITEMS ADD UNITCOST DECIMAL(18,4) DEFAULT 0");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"EnsureDataIntegrityConstraints: {ex.Message}");
            }
        }

        /// <summary>
        /// تحديث شجرة الحسابات (Chart of Accounts) بالحسابات المفقودة.
        /// </summary>
        public static void EnsureChartOfAccounts()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    
                    // حسابات جديدة مطلوبة
                    var accounts = new[]
                    {
                        new { Code = "5110", Name = "مرتجعات المشتريات", Type = "CostOfSales", NormalBalance = "C", ParentCode = "5000" },
                        new { Code = "5120", Name = "خصومات الموردين",   Type = "CostOfSales", NormalBalance = "C", ParentCode = "5000" },
                        new { Code = "4200", Name = "إيرادات العمولة",   Type = "Revenue",     NormalBalance = "C", ParentCode = "4000" }
                    };

                    foreach (var acc in accounts)
                    {
                        string checkQuery = "SELECT COUNT(*) FROM CHARTOFACCOUNTS WHERE ACCOUNTCODE = @Code";
                        using (var cmd = new FbCommand(checkQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@Code", acc.Code);
                            int count = Convert.ToInt32(cmd.ExecuteScalar());
                            if (count == 0)
                            {
                                string insertQuery = @"
                                    INSERT INTO CHARTOFACCOUNTS (ACCOUNTCODE, ACCOUNTNAME, ACCOUNTTYPE, NORMALBALANCE, PARENTACCOUNTID, ISACTIVE)
                                    VALUES (@Code, @Name, @Type, @Normal, (SELECT ACCOUNTID FROM CHARTOFACCOUNTS WHERE ACCOUNTCODE = @ParentCode), 1)";
                                using (var insCmd = new FbCommand(insertQuery, conn))
                                {
                                    insCmd.Parameters.AddWithValue("@Code", acc.Code);
                                    insCmd.Parameters.AddWithValue("@Name", acc.Name);
                                    insCmd.Parameters.AddWithValue("@Type", acc.Type);
                                    insCmd.Parameters.AddWithValue("@Normal", acc.NormalBalance);
                                    insCmd.Parameters.AddWithValue("@ParentCode", acc.ParentCode);
                                    insCmd.ExecuteNonQuery();
                                    Console.WriteLine($"تم إضافة حساب: {acc.Name} ({acc.Code})");
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"خطأ في تحديث شجرة الحسابات: {ex.Message}");
            }
        }

        /// <summary>
        /// حواجز تحديث على المستندات بعد الحالة 'Posted' أو 'مكتمل': منع تعديل الحقول الحرجة.
        /// يسمح بتحديث المبلغ المدفوع (PaidAmount) لتسجيل الدفعات.
        /// </summary>
        public static void EnsurePostedDocumentUpdateGuards()
        {
            try
            {
                using (var conn = new FbConnection(FirebirdConnection.GetConnectionString()))
                {
                    conn.Open();
                    if (TableExists(conn, "SALEINVOICES"))
                    {
                        // استخدام RECREATE TRIGGER لتحديث التريجر إذا كان موجوداً بالفعل
                        ExecuteNonQuery(conn, @"
RECREATE TRIGGER TRG_SALEINV_NOUPDATE_POSTED FOR SALEINVOICES
ACTIVE BEFORE UPDATE POSITION 0
AS
BEGIN
  IF (OLD.STATUS IN ('Posted','مكتمل')) THEN
  BEGIN
    /* نسمح بتحديث PAIDAMOUNT و STATUS و ISACTIVE، ونمنع الحقول الأساسية */
    IF (NEW.TOTALAMOUNT <> OLD.TOTALAMOUNT OR
        NEW.INVOICEDATE <> OLD.INVOICEDATE OR
        NEW.CUSTOMERID <> OLD.CUSTOMERID) THEN
    BEGIN
      EXCEPTION EX_NOUPDATE_POSTED;
    END
  END
END");
                    }
                    if (TableExists(conn, "PURCHASEINVOICES"))
                    {
                        ExecuteNonQuery(conn, @"
RECREATE TRIGGER TRG_PURCHINV_NOUPDATE_POSTED FOR PURCHASEINVOICES
ACTIVE BEFORE UPDATE POSITION 0
AS
BEGIN
  IF (OLD.STATUS IN ('Posted','مكتمل')) THEN
  BEGIN
    /* نسمح بتحديث PAIDAMOUNT و STATUS و ISACTIVE، ونمنع الحقول الأساسية */
    IF (NEW.TOTALAMOUNT <> OLD.TOTALAMOUNT OR
        NEW.INVOICEDATE <> OLD.INVOICEDATE OR
        NEW.SUPPLIERID <> OLD.SUPPLIERID) THEN
    BEGIN
      EXCEPTION EX_NOUPDATE_POSTED;
    END
  END
END");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"EnsurePostedDocumentUpdateGuards: {ex.Message}");
            }
        }
        
        public static void ArchiveConsumedFifoLayers()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    if (!TableExists(conn, "INVENTORYFIFOLAYERS") || !ColumnExists(conn, "INVENTORYFIFOLAYERS", "ISARCHIVED"))
                        return;
                    var q = "UPDATE INVENTORYFIFOLAYERS SET ISARCHIVED = 1 WHERE ISARCHIVED = 0 AND COALESCE(REMAININGQTY, 0) <= 0";
                    ExecuteNonQuery(conn, q);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ArchiveConsumedFifoLayers: {ex.Message}");
            }
        }
        
        public static void UpdatePaymentVouchersTable()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    
                    // التحقق من وجود العمود CHECKNUMBER
                    if (!ColumnExists(conn, "PAYMENTVOUCHERS", "CHECKNUMBER"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE PAYMENTVOUCHERS ADD CHECKNUMBER VARCHAR(50)");
                        Console.WriteLine("تم إضافة عمود CHECKNUMBER");
                    }
                    
                    // التحقق من وجود العمود CHECKDATE
                    if (!ColumnExists(conn, "PAYMENTVOUCHERS", "CHECKDATE"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE PAYMENTVOUCHERS ADD CHECKDATE DATE");
                        Console.WriteLine("تم إضافة عمود CHECKDATE");
                    }
                    
                    // التحقق من وجود العمود BANKNAME
                    if (!ColumnExists(conn, "PAYMENTVOUCHERS", "BANKNAME"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE PAYMENTVOUCHERS ADD BANKNAME VARCHAR(100)");
                        Console.WriteLine("تم إضافة عمود BANKNAME");
                    }
                    
                    // التحقق من وجود العمود TRANSFERREFERENCE
                    if (!ColumnExists(conn, "PAYMENTVOUCHERS", "TRANSFERREFERENCE"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE PAYMENTVOUCHERS ADD TRANSFERREFERENCE VARCHAR(100)");
                        Console.WriteLine("تم إضافة عمود TRANSFERREFERENCE");
                    }
                    if (!ColumnExists(conn, "PAYMENTVOUCHERS", "SUPPLIERRECEIPTNO"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE PAYMENTVOUCHERS ADD SUPPLIERRECEIPTNO VARCHAR(100)");
                        Console.WriteLine("تم إضافة عمود SUPPLIERRECEIPTNO (رقم سند القبض من المورد)");
                    }
                    Console.WriteLine("تم تحديث جدول PAYMENTVOUCHERS بنجاح");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"خطأ في تحديث جدول PAYMENTVOUCHERS: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// تحديث قاعدة البيانات لدعم مبيعات الموردين (منتجات خاصة لكل مورد وأرقام فواتير خاصة).
        /// </summary>
        public static void EnsureSupplierSalesSupport()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    // 1. إضافة SUPPLIERID لجدول المنتجات
                    if (TableExists(conn, "PRODUCTS") && !ColumnExists(conn, "PRODUCTS", "SUPPLIERID"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE PRODUCTS ADD SUPPLIERID INTEGER");
                        if (TableExists(conn, "SUPPLIERS"))
                            SafeCreateConstraint(conn, "ALTER TABLE PRODUCTS ADD CONSTRAINT FK_PRODUCTS_SUPPLIER FOREIGN KEY (SUPPLIERID) REFERENCES SUPPLIERS(SUPPLIERID) ON DELETE SET NULL");
                    }

                    // 2. إضافة SUPPLIERID ورقم فاتورة المورد لجدول فواتير المبيعات
                    if (TableExists(conn, "SALEINVOICES"))
                    {
                        if (!ColumnExists(conn, "SALEINVOICES", "SUPPLIERID"))
                        {
                            ExecuteNonQuery(conn, "ALTER TABLE SALEINVOICES ADD SUPPLIERID INTEGER");
                            if (TableExists(conn, "SUPPLIERS"))
                                SafeCreateConstraint(conn, "ALTER TABLE SALEINVOICES ADD CONSTRAINT FK_SALEINV_SUPPLIER FOREIGN KEY (SUPPLIERID) REFERENCES SUPPLIERS(SUPPLIERID) ON DELETE SET NULL");
                        }
                        if (!ColumnExists(conn, "SALEINVOICES", "SUPPLIERINVOICENUMBER"))
                        {
                            ExecuteNonQuery(conn, "ALTER TABLE SALEINVOICES ADD SUPPLIERINVOICENUMBER VARCHAR(50)");
                        }
                    }

                    // 3. إضافة حقول التحكم في الترقيم لجدول الموردين
                    if (TableExists(conn, "SUPPLIERS"))
                    {
                        if (!ColumnExists(conn, "SUPPLIERS", "LASTSALEINVOICENUMBER"))
                            ExecuteNonQuery(conn, "ALTER TABLE SUPPLIERS ADD LASTSALEINVOICENUMBER INTEGER DEFAULT 0");
                        if (!ColumnExists(conn, "SUPPLIERS", "INVOICEPREFIX"))
                            ExecuteNonQuery(conn, "ALTER TABLE SUPPLIERS ADD INVOICEPREFIX VARCHAR(10)");
                    }
                    
                    Console.WriteLine("EnsureSupplierSalesSupport: تم تحديث قاعدة البيانات لدعم مبيعات الموردين.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"EnsureSupplierSalesSupport: {ex.Message}");
            }
        }
        
        public static void CreateSupplierBalancesTable()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    
                    // التحقق من وجود الجدول
                    if (!TableExists(conn, "SUPPLIERBALANCES"))
                    {
                        // إنشاء الجدول
                        string createTableQuery = @"
                            CREATE TABLE SUPPLIERBALANCES (
                                BALANCEID INTEGER NOT NULL,
                                SUPPLIERID INTEGER NOT NULL,
                                BALANCETYPE VARCHAR(20) DEFAULT 'Credit' NOT NULL,
                                AMOUNT DECIMAL(18,3) DEFAULT 0 NOT NULL,
                                USEDAMOUNT DECIMAL(18,3) DEFAULT 0 NOT NULL,
                                REMAININGAMOUNT DECIMAL(18,3) DEFAULT 0 NOT NULL,
                                REFERENCETYPE VARCHAR(50),
                                REFERENCEID INTEGER,
                                STATUS VARCHAR(20) DEFAULT 'Active' NOT NULL,
                                EXPIRYDATE DATE,
                                CREATEDAT TIMESTAMP DEFAULT CURRENT_TIMESTAMP NOT NULL,
                                UPDATEDAT TIMESTAMP,
                                NOTES VARCHAR(500),
                                CONSTRAINT PK_SUPPLIERBALANCES PRIMARY KEY (BALANCEID),
                                CONSTRAINT FK_SUPPLIERBALANCES_SUPPLIER FOREIGN KEY (SUPPLIERID) REFERENCES SUPPLIERS(SUPPLIERID) ON DELETE CASCADE
                            )";
                        ExecuteNonQuery(conn, createTableQuery);
                        Console.WriteLine("تم إنشاء جدول SUPPLIERBALANCES");
                        
                        // إنشاء Generator
                        ExecuteNonQuery(conn, "CREATE GENERATOR GEN_SUPPLIERBALANCES_ID");
                        Console.WriteLine("تم إنشاء Generator");
                        
                        // إنشاء Trigger للإدخال
                        string createInsertTrigger = @"
                            CREATE TRIGGER SUPPLIERBALANCES_BI FOR SUPPLIERBALANCES
                            ACTIVE BEFORE INSERT POSITION 0
                            AS
                            BEGIN
                              IF (NEW.BALANCEID IS NULL) THEN
                                NEW.BALANCEID = GEN_ID(GEN_SUPPLIERBALANCES_ID, 1);
                            END";
                        ExecuteNonQuery(conn, createInsertTrigger);
                        Console.WriteLine("تم إنشاء Trigger للإدخال");
                        
                        // إنشاء Trigger للتحديث
                        string createUpdateTrigger = @"
                            CREATE TRIGGER SUPPLIERBALANCES_BU FOR SUPPLIERBALANCES
                            ACTIVE BEFORE UPDATE POSITION 0
                            AS
                            BEGIN
                              NEW.UPDATEDAT = CURRENT_TIMESTAMP;
                            END";
                        ExecuteNonQuery(conn, createUpdateTrigger);
                        Console.WriteLine("تم إنشاء Trigger للتحديث");
                        
                        // إنشاء الفهارس
                        ExecuteNonQuery(conn, "CREATE INDEX IDX_SUPPLIERBALANCES_SUPPLIER ON SUPPLIERBALANCES(SUPPLIERID)");
                        ExecuteNonQuery(conn, "CREATE INDEX IDX_SUPPLIERBALANCES_STATUS ON SUPPLIERBALANCES(STATUS)");
                        ExecuteNonQuery(conn, "CREATE INDEX IDX_SUPPLIERBALANCES_EXPIRY ON SUPPLIERBALANCES(EXPIRYDATE)");
                        Console.WriteLine("تم إنشاء الفهارس");
                        
                        Console.WriteLine("تم إنشاء جدول SUPPLIERBALANCES بنجاح");
                    }
                    else
                    {
                        Console.WriteLine("جدول SUPPLIERBALANCES موجود بالفعل");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"خطأ في إنشاء جدول SUPPLIERBALANCES: {ex.Message}");
                throw;
            }
        }
        
        public static void AddPriceCategoryToSaleDetails()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    
                    // التحقق من وجود العمود PRICECATEGORYID
                    if (!ColumnExists(conn, "SALEDETAILS", "PRICECATEGORYID"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE SALEDETAILS ADD PRICECATEGORYID INTEGER");
                        Console.WriteLine("تم إضافة عمود PRICECATEGORYID إلى SALEDETAILS");
                        
                        // إضافة Foreign Key
                        try
                        {
                            ExecuteNonQuery(conn, @"ALTER TABLE SALEDETAILS ADD CONSTRAINT FK_SALEDET_PRICECAT 
                                FOREIGN KEY (PRICECATEGORYID) REFERENCES PRICECATEGORIES(PRICECATEGORYID) ON DELETE SET NULL");
                            Console.WriteLine("تم إضافة Foreign Key");
                        }
                        catch (Exception fkEx)
                        {
                            Console.WriteLine($"تحذير: لم يتم إضافة Foreign Key: {fkEx.Message}");
                        }
                        
                        // إنشاء Index
                        try
                        {
                            ExecuteNonQuery(conn, "CREATE INDEX IDX_SALEDETAILS_PRICECAT ON SALEDETAILS(PRICECATEGORYID)");
                            Console.WriteLine("تم إنشاء Index");
                        }
                        catch (Exception idxEx)
                        {
                            Console.WriteLine($"تحذير: لم يتم إنشاء Index: {idxEx.Message}");
                        }
                        
                        Console.WriteLine("تم تحديث جدول SALEDETAILS بنجاح");
                    }
                    else
                    {
                        Console.WriteLine("عمود PRICECATEGORYID موجود بالفعل في SALEDETAILS");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"خطأ في تحديث جدول SALEDETAILS: {ex.Message}");
                throw;
            }
        }
        
        public static void AddCostProfitToSaleInvoices()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    
                    // التحقق من وجود العمود TOTALCOST
                    if (!ColumnExists(conn, "SALEINVOICES", "TOTALCOST"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE SALEINVOICES ADD TOTALCOST DECIMAL(18,3) DEFAULT 0");
                        Console.WriteLine("تم إضافة عمود TOTALCOST إلى SALEINVOICES");
                        
                        // إنشاء Index
                        try
                        {
                            ExecuteNonQuery(conn, "CREATE INDEX IDX_SALEINV_COST ON SALEINVOICES(TOTALCOST)");
                            Console.WriteLine("تم إنشاء Index لـ TOTALCOST");
                        }
                        catch (Exception idxEx)
                        {
                            Console.WriteLine($"تحذير: لم يتم إنشاء Index: {idxEx.Message}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("عمود TOTALCOST موجود بالفعل في SALEINVOICES");
                    }
                    
                    // التحقق من وجود العمود TOTALPROFIT
                    if (!ColumnExists(conn, "SALEINVOICES", "TOTALPROFIT"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE SALEINVOICES ADD TOTALPROFIT DECIMAL(18,3) DEFAULT 0");
                        Console.WriteLine("تم إضافة عمود TOTALPROFIT إلى SALEINVOICES");
                        
                        // إنشاء Index
                        try
                        {
                            ExecuteNonQuery(conn, "CREATE INDEX IDX_SALEINV_PROFIT ON SALEINVOICES(TOTALPROFIT)");
                            Console.WriteLine("تم إنشاء Index لـ TOTALPROFIT");
                        }
                        catch (Exception idxEx)
                        {
                            Console.WriteLine($"تحذير: لم يتم إنشاء Index: {idxEx.Message}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("عمود TOTALPROFIT موجود بالفعل في SALEINVOICES");
                    }
                    
                    if (!ColumnExists(conn, "SALEINVOICES", "NOTES"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE SALEINVOICES ADD NOTES VARCHAR(500)");
                        Console.WriteLine("تم إضافة عمود NOTES إلى SALEINVOICES");
                    }
                    if (!ColumnExists(conn, "PURCHASEINVOICES", "NOTES"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE PURCHASEINVOICES ADD NOTES VARCHAR(500)");
                        Console.WriteLine("تم إضافة عمود NOTES إلى PURCHASEINVOICES");
                    }
                    Console.WriteLine("تم تحديث جدول SALEINVOICES بنجاح");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"خطأ في تحديث جدول SALEINVOICES: {ex.Message}");
                throw;
            }
        }
        
        public static void AddSupplierIDToPurchaseReturns()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    
                    // التحقق من وجود العمود SUPPLIERID
                    if (!ColumnExists(conn, "PURCHASERETURNS", "SUPPLIERID"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE PURCHASERETURNS ADD SUPPLIERID INTEGER");
                        Console.WriteLine("تم إضافة عمود SUPPLIERID إلى PURCHASERETURNS");
                        
                        // إضافة Foreign Key
                        try
                        {
                            ExecuteNonQuery(conn, @"ALTER TABLE PURCHASERETURNS ADD CONSTRAINT FK_PURCHRET_SUPP 
                                FOREIGN KEY (SUPPLIERID) REFERENCES SUPPLIERS(SUPPLIERID) ON DELETE SET NULL");
                            Console.WriteLine("تم إضافة Foreign Key");
                        }
                        catch (Exception fkEx)
                        {
                            Console.WriteLine($"تحذير: لم يتم إضافة Foreign Key: {fkEx.Message}");
                        }
                        
                        // إنشاء Index
                        try
                        {
                            ExecuteNonQuery(conn, "CREATE INDEX IDX_PURCHRET_SUPPID ON PURCHASERETURNS(SUPPLIERID)");
                            Console.WriteLine("تم إنشاء Index");
                        }
                        catch (Exception idxEx)
                        {
                            Console.WriteLine($"تحذير: لم يتم إنشاء Index: {idxEx.Message}");
                        }
                        
                        Console.WriteLine("تم تحديث جدول PURCHASERETURNS بنجاح");
                    }
                    else
                    {
                        Console.WriteLine("عمود SUPPLIERID موجود بالفعل في PURCHASERETURNS");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"خطأ في تحديث جدول PURCHASERETURNS: {ex.Message}");
                throw;
            }
        }
        
        /// <summary>
        /// إضافة عمود IS_DISCOUNTED لجدول SALEDETAILS لتمييز البنود المخفضة (تخفيض مخزن أو سوق).
        /// يُحدِّث الفواتير القديمة بثلاثة معايير دقيقة على مستوى كل سطر.
        /// </summary>
        public static void EnsureSaleDetailsIsDiscounted()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    if (!TableExists(conn, "SALEDETAILS")) return;

                    // 1. إضافة العمود إن لم يكن موجوداً
                    if (!ColumnExists(conn, "SALEDETAILS", "IS_DISCOUNTED"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE SALEDETAILS ADD IS_DISCOUNTED SMALLINT DEFAULT 0");
                        Console.WriteLine("تم إضافة عمود IS_DISCOUNTED لجدول SALEDETAILS");
                    }
                    // MARKETDISCOUNTID — ربط السطر المخفض بسند الخصم (لمعرفة أي SaleDetail تم إرجاعه)
                    if (!ColumnExists(conn, "SALEDETAILS", "MARKETDISCOUNTID"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE SALEDETAILS ADD MARKETDISCOUNTID INTEGER");
                        Console.WriteLine("تم إضافة عمود MARKETDISCOUNTID لجدول SALEDETAILS");
                    }

                    // 2. تحديث الفواتير القديمة — ثلاثة معايير على مستوى السطر:
                    //
                    // المعيار أ: تخفيض سوق — وُجد سجل في MARKETDISCOUNTS لنفس SALEID+PRODUCTID+UNITID
                    //
                    // المعيار ب: تخفيض مخزن — UNITCOST يطابق تكلفة طبقة FIFO مخفضة (SALEPRICE_OVERRIDE>0)
                    //            للمنتج نفسه وتاريخ قريب من تاريخ الفاتورة (±30 يوم)
                    //
                    // المعيار ج: UNITCOST أقل بنسبة 5%+ من تكلفة طبقة FIFO عادية للمنتج
                    //            في نفس الفترة الزمنية (للتعامل مع حالات عدم تطابق التكلفة تماماً)
                    string updateSql = @"
                        UPDATE SALEDETAILS SD
                        SET IS_DISCOUNTED = 1
                        WHERE COALESCE(SD.IS_DISCOUNTED, 0) = 0
                          AND (
                              -- أ) تخفيض سوق
                              EXISTS (
                                  SELECT 1 FROM MARKETDISCOUNTS MD
                                  WHERE MD.SALEID = SD.SALEID
                                    AND MD.PRODUCTID = SD.PRODUCTID
                                    AND COALESCE(MD.UNITID, 0) = COALESCE(SD.UNITID, 0)
                              )
                              OR
                              -- ب) تخفيض مخزن: UNITCOST يطابق طبقة FIFO مخفضة للمنتج
                              (
                                  COALESCE(SD.UNITCOST, 0) > 0
                                  AND EXISTS (
                                      SELECT 1 FROM INVENTORYFIFOLAYERS F
                                      INNER JOIN SALEINVOICES SI ON SI.SALEID = SD.SALEID
                                      WHERE F.PRODUCTID = SD.PRODUCTID
                                        AND COALESCE(F.SALEPRICE_OVERRIDE, 0) > 0
                                        AND F.UNITCOST > 0
                                        AND ABS(F.UNITCOST - SD.UNITCOST) <= F.UNITCOST * 0.02
                                        AND F.LAYERDATE <= SI.INVOICEDATE
                                  )
                              )
                              OR
                              -- ج) UNITCOST أقل بنسبة 5%+ من متوسط الطبقات العادية في نفس الفترة
                              (
                                  COALESCE(SD.UNITCOST, 0) > 0
                                  AND EXISTS (
                                      SELECT 1 FROM SALEINVOICES SI2
                                      WHERE SI2.SALEID = SD.SALEID
                                        AND SD.UNITCOST < (
                                            SELECT AVG(F3.UNITCOST) * 0.95
                                            FROM INVENTORYFIFOLAYERS F3
                                            WHERE F3.PRODUCTID = SD.PRODUCTID
                                              AND COALESCE(F3.SALEPRICE_OVERRIDE, 0) = 0
                                              AND F3.UNITCOST > 0
                                              AND F3.LAYERDATE <= SI2.INVOICEDATE
                                        )
                                        AND EXISTS (
                                            SELECT 1 FROM INVENTORYFIFOLAYERS F4
                                            WHERE F4.PRODUCTID = SD.PRODUCTID
                                              AND COALESCE(F4.SALEPRICE_OVERRIDE, 0) > 0
                                              AND F4.LAYERDATE <= SI2.INVOICEDATE
                                        )
                                  )
                              )
                          )";

                    ExecuteNonQuery(conn, updateSql);
                    Console.WriteLine("تم تحديث IS_DISCOUNTED للفواتير القديمة في SALEDETAILS");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"EnsureSaleDetailsIsDiscounted: {ex.Message}");
            }
        }

        private static bool TableExists(FbConnection conn, string tableName)
        {
            try
            {
                string query = @"
                    SELECT COUNT(*) 
                    FROM RDB$RELATIONS 
                    WHERE RDB$RELATION_NAME = @TableName 
                      AND RDB$SYSTEM_FLAG = 0";
                
                using (var cmd = new FbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TableName", tableName);
                    
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
            catch
            {
                return false;
            }
        }
        
        private static bool ColumnExists(FbConnection conn, string tableName, string columnName)
        {
            try
            {
                string query = @"
                    SELECT COUNT(*) 
                    FROM RDB$RELATION_FIELDS 
                    WHERE RDB$RELATION_NAME = @TableName 
                      AND RDB$FIELD_NAME = @ColumnName";
                
                using (var cmd = new FbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TableName", tableName);
                    cmd.Parameters.AddWithValue("@ColumnName", columnName);
                    
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
            catch
            {
                return false;
            }
        }
        
        private static void ExecuteNonQuery(FbConnection conn, string query)
        {
            using (var cmd = new FbCommand(query, conn))
            {
                cmd.ExecuteNonQuery();
            }
        }
        
        private static bool IndexExists(FbConnection conn, string indexName)
        {
            try
            {
                string q = "SELECT COUNT(*) FROM RDB$INDICES WHERE RDB$INDEX_NAME = @N";
                using (var cmd = new FbCommand(q, conn))
                {
                    cmd.Parameters.AddWithValue("@N", indexName);
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
            catch { return false; }
        }
        
        private static void SafeCreateIndex(FbConnection conn, string ddl)
        {
            try { ExecuteNonQuery(conn, ddl); }
            catch (Exception ex) { Console.WriteLine($"تحذير إنشاء فهرس: {ex.Message}"); }
        }
        
        private static bool ConstraintExists(FbConnection conn, string constraintName)
        {
            try
            {
                string q = "SELECT COUNT(*) FROM RDB$RELATION_CONSTRAINTS WHERE RDB$CONSTRAINT_NAME = @N";
                using (var cmd = new FbCommand(q, conn))
                {
                    cmd.Parameters.AddWithValue("@N", constraintName);
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
            catch { return false; }
        }
        
        private static void SafeCreateConstraint(FbConnection conn, string ddl)
        {
            try { ExecuteNonQuery(conn, ddl); }
            catch (Exception ex) { Console.WriteLine($"تحذير إنشاء قيد: {ex.Message}"); }
        }

        /// <summary>
        /// إنشاء جدول الفترات المحاسبية وبذرة فترة السنة الحالية إن كان الجدول فارغاً.
        /// </summary>
        private static void EnsureAccountingPeriodsTable(FbConnection conn)
        {
            if (TableExists(conn, "ACCOUNTINGPERIODS"))
            {
                var checkCmd = new FbCommand("SELECT COUNT(*) FROM ACCOUNTINGPERIODS", conn);
                int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                if (count > 0) return;
            }
            else
            {
                ExecuteNonQuery(conn, @"
                    CREATE TABLE ACCOUNTINGPERIODS (
                        PERIODID INTEGER NOT NULL,
                        PERIODNAME VARCHAR(50),
                        STARTDATE DATE NOT NULL,
                        ENDDATE DATE NOT NULL,
                        STATUS VARCHAR(20) DEFAULT 'Open' NOT NULL,
                        ALLOWADMINOVERRIDE SMALLINT DEFAULT 0 NOT NULL,
                        CREATEDAT TIMESTAMP DEFAULT CURRENT_TIMESTAMP NOT NULL,
                        CREATEDBY INTEGER,
                        CLOSEDAT TIMESTAMP,
                        CLOSEDBY INTEGER,
                        CONSTRAINT PK_ACCOUNTINGPERIODS PRIMARY KEY (PERIODID),
                        CONSTRAINT CHK_PERIOD_STATUS CHECK (STATUS IN ('Open', 'Closed', 'Archived'))
                    )");
                try { ExecuteNonQuery(conn, "CREATE GENERATOR GEN_ACCOUNTINGPERIODS_ID"); } catch { }
                ExecuteNonQuery(conn, @"
                    CREATE TRIGGER ACCOUNTINGPERIODS_BI FOR ACCOUNTINGPERIODS
                    ACTIVE BEFORE INSERT POSITION 0 AS BEGIN
                      IF (NEW.PERIODID IS NULL) THEN NEW.PERIODID = GEN_ID(GEN_ACCOUNTINGPERIODS_ID, 1);
                    END");
                ExecuteNonQuery(conn, "CREATE INDEX IDX_ACCPER_START ON ACCOUNTINGPERIODS(STARTDATE)");
                ExecuteNonQuery(conn, "CREATE INDEX IDX_ACCPER_END ON ACCOUNTINGPERIODS(ENDDATE)");
                ExecuteNonQuery(conn, "CREATE INDEX IDX_ACCPER_STATUS ON ACCOUNTINGPERIODS(STATUS)");
                Console.WriteLine("تم إنشاء جدول الفترات المحاسبية (ACCOUNTINGPERIODS)");
            }
            int year = DateTime.Today.Year;
            var checkYearCmd = new FbCommand("SELECT COUNT(*) FROM ACCOUNTINGPERIODS WHERE EXTRACT(YEAR FROM STARTDATE) = @Y", conn);
            checkYearCmd.Parameters.AddWithValue("@Y", year);
            if (Convert.ToInt32(checkYearCmd.ExecuteScalar()) > 0) return;
            var startDate = new DateTime(year, 1, 1);
            var endDate = new DateTime(year, 12, 31);
            var insertCmd = new FbCommand(@"INSERT INTO ACCOUNTINGPERIODS (PERIODNAME, STARTDATE, ENDDATE, STATUS, ALLOWADMINOVERRIDE) VALUES (@Name, @Start, @End, 'Open', 0)", conn);
            insertCmd.Parameters.AddWithValue("@Name", "السنة المالية " + year);
            insertCmd.Parameters.AddWithValue("@Start", startDate);
            insertCmd.Parameters.AddWithValue("@End", endDate);
            insertCmd.ExecuteNonQuery();
            Console.WriteLine("تم إضافة فترة السنة الحالية مفتوحة");
        }

        /// <summary>
        /// إضافة حساب مردودات المبيعات (405) وعرض دفتر الأستاذ العام (GENERALLEDGER) إن لم يكونا موجودين.
        /// </summary>
        public static void EnsureAccountingChartAndGeneralLedgerView()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    // تحديث أسماء الحسابات لتطابق طلب المستخدم
                    string updateAccountNames = @"
                        UPDATE CHARTOFACCOUNTS SET ACCOUNTNAME = 'إيرادات المبيعات' WHERE ACCOUNTCODE = '4100';
                        UPDATE CHARTOFACCOUNTS SET ACCOUNTNAME = 'المشتريات' WHERE ACCOUNTCODE = '5000';
                        UPDATE CHARTOFACCOUNTS SET ACCOUNTNAME = 'مردودات المبيعات' WHERE ACCOUNTCODE = '405';
                        UPDATE CHARTOFACCOUNTS SET ACCOUNTNAME = 'مردود المشتريات' WHERE ACCOUNTCODE = '5010';";
                    try { ExecuteNonQuery(conn, updateAccountNames); } catch { }

                    // إضافة حساب 405 (مردودات المبيعات) إن لم يكن موجوداً
                    string insert405 = @"
                        INSERT INTO CHARTOFACCOUNTS (ACCOUNTCODE, ACCOUNTNAME, ACCOUNTTYPE, NORMALBALANCE, PARENTACCOUNTID, ISACTIVE)
                        SELECT '405', 'مردودات المبيعات', 'Revenue', 'D', ACCOUNTID, 1
                        FROM CHARTOFACCOUNTS WHERE ACCOUNTCODE = '4000'
                        AND NOT EXISTS (SELECT 1 FROM CHARTOFACCOUNTS WHERE ACCOUNTCODE = '405')";
                    try
                    {
                        ExecuteNonQuery(conn, insert405);
                        Console.WriteLine("تم إضافة حساب مردودات المبيعات (405) إن وُجدت الحاجة");
                    }
                    catch (Exception ex) { Console.WriteLine($"ملاحظة حساب 405: {ex.Message}"); }

                    // إضافة حسابات 3200 (المسحوبات) و 3300 (الأرباح المحتجزة) إن لم تكونا موجودتين
                    string insert3200 = @"
                        INSERT INTO CHARTOFACCOUNTS (ACCOUNTCODE, ACCOUNTNAME, ACCOUNTTYPE, NORMALBALANCE, PARENTACCOUNTID, ISACTIVE)
                        SELECT '3200', 'المسحوبات', 'Equity', 'D', ACCOUNTID, 1 FROM CHARTOFACCOUNTS WHERE ACCOUNTCODE = '3000'
                        AND NOT EXISTS (SELECT 1 FROM CHARTOFACCOUNTS WHERE ACCOUNTCODE = '3200')";
                    string insert3300 = @"
                        INSERT INTO CHARTOFACCOUNTS (ACCOUNTCODE, ACCOUNTNAME, ACCOUNTTYPE, NORMALBALANCE, PARENTACCOUNTID, ISACTIVE)
                        SELECT '3300', 'الأرباح المحتجزة', 'Equity', 'C', ACCOUNTID, 1 FROM CHARTOFACCOUNTS WHERE ACCOUNTCODE = '3000'
                        AND NOT EXISTS (SELECT 1 FROM CHARTOFACCOUNTS WHERE ACCOUNTCODE = '3300')";
                    try { ExecuteNonQuery(conn, insert3200); Console.WriteLine("تم إضافة حساب المسحوبات (3200) إن وُجدت الحاجة"); } catch (Exception ex) { Console.WriteLine($"ملاحظة 3200: {ex.Message}"); }
                    try { ExecuteNonQuery(conn, insert3300); Console.WriteLine("تم إضافة حساب الأرباح المحتجزة (3300) إن وُجدت الحاجة"); } catch (Exception ex) { Console.WriteLine($"ملاحظة 3300: {ex.Message}"); }

                    // إضافة حساب مردود المشتريات (5010) كحساب مقابل للمصروفات إن لم يكن موجوداً
                    string insert5010 = @"
                        INSERT INTO CHARTOFACCOUNTS (ACCOUNTCODE, ACCOUNTNAME, ACCOUNTTYPE, NORMALBALANCE, PARENTACCOUNTID, ISACTIVE)
                        SELECT '5010', 'مردود المشتريات', 'Expense', 'C', ACCOUNTID, 1
                        FROM CHARTOFACCOUNTS WHERE ACCOUNTCODE = '5000'
                        AND NOT EXISTS (SELECT 1 FROM CHARTOFACCOUNTS WHERE ACCOUNTCODE = '5010')";
                    try { ExecuteNonQuery(conn, insert5010); Console.WriteLine("تم إضافة حساب مردود المشتريات (5010) إن وُجدت الحاجة"); } catch (Exception ex) { Console.WriteLine($"ملاحظة 5010: {ex.Message}"); }

                    // إنشاء جدول الفترات المحاسبية إن لم يكن موجوداً
                    EnsureAccountingPeriodsTable(conn);

                    // إنشاء عرض دفتر الأستاذ العام إن لم يكن موجوداً
                    if (!TableExists(conn, "GENERALLEDGER"))
                    {
                        string createView = @"
                            CREATE VIEW GENERALLEDGER (ACCOUNTID, ACCOUNTCODE, ACCOUNTNAME, ACCOUNTTYPE, BALANCE) AS
                            SELECT ca.ACCOUNTID, ca.ACCOUNTCODE, ca.ACCOUNTNAME, ca.ACCOUNTTYPE,
                              COALESCE(SUM(CASE WHEN atxn.TRANSACTIONID IS NOT NULL THEN je.DEBITAMOUNT - je.CREDITAMOUNT ELSE 0 END), 0)
                            FROM CHARTOFACCOUNTS ca
                            LEFT JOIN JOURNALENTRIES je ON je.ACCOUNTID = ca.ACCOUNTID
                            LEFT JOIN ACCOUNTINGTRANSACTIONS atxn ON atxn.TRANSACTIONID = je.TRANSACTIONID
                              AND (atxn.STATUS = 'Posted' OR atxn.STATUS = 'مكتمل')
                            WHERE ca.ISACTIVE = 1
                            GROUP BY ca.ACCOUNTID, ca.ACCOUNTCODE, ca.ACCOUNTNAME, ca.ACCOUNTTYPE";
                        ExecuteNonQuery(conn, createView);
                        Console.WriteLine("تم إنشاء عرض دفتر الأستاذ العام (GENERALLEDGER)");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"خطأ في تحديث المحاسبة/دفتر الأستاذ: {ex.Message}");
            }
        }

        /// <summary>
        /// إنشاء جدول سجل التدقيق (Audit Trail) إن لم يكن موجوداً.
        /// </summary>
        public static void EnsureAuditLogsTable()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    if (TableExists(conn, "AUDITLOGS"))
                        return;
                    ExecuteNonQuery(conn, @"
                        CREATE TABLE AUDITLOGS (
                            LOGID INTEGER NOT NULL,
                            USERID INTEGER,
                            ACTION VARCHAR(100) NOT NULL,
                            TABLENAME VARCHAR(100),
                            RECORDID INTEGER,
                            LOGDATE TIMESTAMP DEFAULT CURRENT_TIMESTAMP NOT NULL,
                            OLDVALUE VARCHAR(4000),
                            NEWVALUE VARCHAR(4000),
                            DETAILS VARCHAR(1000),
                            CONSTRAINT PK_AUDITLOGS PRIMARY KEY (LOGID)
                        )");
                    try { ExecuteNonQuery(conn, "CREATE GENERATOR GEN_AUDITLOGS_ID"); } catch { }
                    ExecuteNonQuery(conn, @"
                        CREATE TRIGGER AUDITLOGS_BI FOR AUDITLOGS
                        ACTIVE BEFORE INSERT POSITION 0 AS BEGIN
                          IF (NEW.LOGID IS NULL) THEN NEW.LOGID = GEN_ID(GEN_AUDITLOGS_ID, 1);
                        END");
                    ExecuteNonQuery(conn, "CREATE INDEX IDX_AUDITLOGS_USER ON AUDITLOGS(USERID)");
                    ExecuteNonQuery(conn, "CREATE INDEX IDX_AUDITLOGS_DATE ON AUDITLOGS(LOGDATE)");
                    ExecuteNonQuery(conn, "CREATE INDEX IDX_AUDITLOGS_TABLE ON AUDITLOGS(TABLENAME)");
                    Console.WriteLine("تم إنشاء جدول سجل التدقيق (AUDITLOGS)");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ملاحظة سجل التدقيق: {ex.Message}");
            }
        }

        /// <summary>
        /// إنشاء جدول سجل أحداث النظام والأخطاء (SYSTEMLOGS) — تقني، بجانب AUDITLOGS (تدقيق أعمال).
        /// </summary>
        public static void EnsureSystemLogsTable()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    if (TableExists(conn, "SYSTEMLOGS"))
                        return;
                    ExecuteNonQuery(conn, @"
                        CREATE TABLE SYSTEMLOGS (
                            LOGID INTEGER NOT NULL,
                            LOGTYPE VARCHAR(20) NOT NULL,
                            MESSAGE VARCHAR(1000),
                            STACKTRACE VARCHAR(4000),
                            USERID INTEGER,
                            CREATEDAT TIMESTAMP DEFAULT CURRENT_TIMESTAMP NOT NULL,
                            CONSTRAINT PK_SYSTEMLOGS PRIMARY KEY (LOGID)
                        )");
                    try { ExecuteNonQuery(conn, "CREATE GENERATOR GEN_SYSTEMLOGS_ID"); } catch { }
                    ExecuteNonQuery(conn, @"
                        CREATE TRIGGER SYSTEMLOGS_BI FOR SYSTEMLOGS
                        ACTIVE BEFORE INSERT POSITION 0 AS BEGIN
                          IF (NEW.LOGID IS NULL) THEN NEW.LOGID = GEN_ID(GEN_SYSTEMLOGS_ID, 1);
                        END");
                    ExecuteNonQuery(conn, "CREATE INDEX IDX_SYSTEMLOGS_TYPE ON SYSTEMLOGS(LOGTYPE)");
                    ExecuteNonQuery(conn, "CREATE INDEX IDX_SYSTEMLOGS_DATE ON SYSTEMLOGS(CREATEDAT)");
                    Console.WriteLine("تم إنشاء جدول سجل النظام (SYSTEMLOGS)");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ملاحظة SYSTEMLOGS: {ex.Message}");
            }
        }

        /// <summary>
        /// إنشاء جدول تعديلات تكلفة الدفعات (Workflow: Draft → PendingApproval → Approved → Posted).
        /// </summary>
        public static void EnsureBatchCostAdjustmentsTable()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    if (TableExists(conn, "BATCHCOSTADJUSTMENTS"))
                        return;
                    ExecuteNonQuery(conn, @"
                        CREATE TABLE BATCHCOSTADJUSTMENTS (
                            ADJUSTMENTID INTEGER NOT NULL,
                            LAYERID INTEGER NOT NULL,
                            SUPPLIERID INTEGER NOT NULL,
                            OLDCOST DECIMAL(18,4) NOT NULL,
                            NEWCOST DECIMAL(18,4) NOT NULL,
                            DIFFERENCE DECIMAL(18,4) NOT NULL,
                            SOLDQTY DECIMAL(18,3) NOT NULL,
                            REMAININGQTY DECIMAL(18,3) NOT NULL,
                            INVENTORYIMPACT DECIMAL(18,4) NOT NULL,
                            COGSIMPACT DECIMAL(18,4) NOT NULL,
                            NEW_SALE_PRICE DECIMAL(18,4),
                            NEW_WW_PRICE DECIMAL(18,4),
                            NEW_W_PRICE DECIMAL(18,4),
                            NEW_R_PRICE DECIMAL(18,4),
                            STATUS VARCHAR(20) DEFAULT 'Draft',
                            APPROVEDBY INTEGER,
                            APPROVEDAT TIMESTAMP,
                            TRANSACTIONID INTEGER,
                            CREATEDBY INTEGER,
                            CREATEDAT TIMESTAMP DEFAULT CURRENT_TIMESTAMP NOT NULL,
                            CONSTRAINT PK_BATCHCOSTADJUSTMENTS PRIMARY KEY (ADJUSTMENTID)
                        )");
                    try { ExecuteNonQuery(conn, "CREATE GENERATOR GEN_BATCHCOSTADJUSTMENTS_ID"); } catch { }
                    ExecuteNonQuery(conn, @"
                        CREATE TRIGGER BATCHCOSTADJUSTMENTS_BI FOR BATCHCOSTADJUSTMENTS
                        ACTIVE BEFORE INSERT POSITION 0 AS BEGIN
                          IF (NEW.ADJUSTMENTID IS NULL) THEN NEW.ADJUSTMENTID = GEN_ID(GEN_BATCHCOSTADJUSTMENTS_ID, 1);
                        END");
                    ExecuteNonQuery(conn, "CREATE INDEX IDX_BCA_STATUS ON BATCHCOSTADJUSTMENTS(STATUS)");
                    ExecuteNonQuery(conn, "CREATE INDEX IDX_BCA_LAYER ON BATCHCOSTADJUSTMENTS(LAYERID)");
                    Console.WriteLine("تم إنشاء جدول تعديلات تكلفة الدفعات (BATCHCOSTADJUSTMENTS)");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ملاحظة BATCHCOSTADJUSTMENTS: {ex.Message}");
            }
        }

        /// <summary>إضافة عمود NEW_SALE_PRICE لجدول BATCHCOSTADJUSTMENTS (سعر البيع الجديد عند إعادة التسعير).</summary>
        public static void EnsureBatchCostAdjustmentsNewSalePrice()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    if (TableExists(conn, "BATCHCOSTADJUSTMENTS") && !ColumnExists(conn, "BATCHCOSTADJUSTMENTS", "NEW_SALE_PRICE"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE BATCHCOSTADJUSTMENTS ADD NEW_SALE_PRICE DECIMAL(18,4)");
                        Console.WriteLine("تم إضافة عمود NEW_SALE_PRICE لـ BATCHCOSTADJUSTMENTS");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ملاحظة NEW_SALE_PRICE: {ex.Message}");
            }
        }

        /// <summary>إضافة أعمدة NEW_WW_PRICE و NEW_W_PRICE و NEW_R_PRICE لجدول BATCHCOSTADJUSTMENTS (أسعار الفئات الجديدة).</summary>
        public static void EnsureBatchCostAdjustmentsNewPrices()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    if (TableExists(conn, "BATCHCOSTADJUSTMENTS"))
                    {
                        if (!ColumnExists(conn, "BATCHCOSTADJUSTMENTS", "NEW_WW_PRICE"))
                        {
                            ExecuteNonQuery(conn, "ALTER TABLE BATCHCOSTADJUSTMENTS ADD NEW_WW_PRICE DECIMAL(18,4)");
                            Console.WriteLine("تم إضافة عمود NEW_WW_PRICE لـ BATCHCOSTADJUSTMENTS");
                        }
                        if (!ColumnExists(conn, "BATCHCOSTADJUSTMENTS", "NEW_W_PRICE"))
                        {
                            ExecuteNonQuery(conn, "ALTER TABLE BATCHCOSTADJUSTMENTS ADD NEW_W_PRICE DECIMAL(18,4)");
                            Console.WriteLine("تم إضافة عمود NEW_W_PRICE لـ BATCHCOSTADJUSTMENTS");
                        }
                        if (!ColumnExists(conn, "BATCHCOSTADJUSTMENTS", "NEW_R_PRICE"))
                        {
                            ExecuteNonQuery(conn, "ALTER TABLE BATCHCOSTADJUSTMENTS ADD NEW_R_PRICE DECIMAL(18,4)");
                            Console.WriteLine("تم إضافة عمود NEW_R_PRICE لـ BATCHCOSTADJUSTMENTS");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ملاحظة NEW_PRICES: {ex.Message}");
            }
        }

        /// <summary>إضافة عمود OLD_SALE_PRICE لجدول BATCHCOSTADJUSTMENTS.</summary>
        public static void EnsureBatchCostAdjustmentsOldSalePrice()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    if (TableExists(conn, "BATCHCOSTADJUSTMENTS") && !ColumnExists(conn, "BATCHCOSTADJUSTMENTS", "OLD_SALE_PRICE"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE BATCHCOSTADJUSTMENTS ADD OLD_SALE_PRICE DECIMAL(18,4)");
                        Console.WriteLine("تم إضافة عمود OLD_SALE_PRICE لـ BATCHCOSTADJUSTMENTS");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ملاحظة OLD_SALE_PRICE: {ex.Message}");
            }
        }

        /// <summary>
        /// إنشاء جدول خصم على البضاعة في السوق (عميل + مورد + مبلغ؛ قيد مدين 2110 دائن 1140).
        /// </summary>
        public static void EnsureMarketDiscountsTable()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    if (!TableExists(conn, "MARKETDISCOUNTS"))
                    {
                        ExecuteNonQuery(conn, @"
                            CREATE TABLE MARKETDISCOUNTS (
                                MARKETDISCOUNTID INTEGER NOT NULL,
                                CUSTOMERID INTEGER NOT NULL,
                                SUPPLIERID INTEGER NOT NULL,
                                PRODUCTID INTEGER,
                                AMOUNT DECIMAL(18,4) NOT NULL,
                                TRANSACTIONID INTEGER,
                                NOTES VARCHAR(500),
                                CREATEDAT TIMESTAMP DEFAULT CURRENT_TIMESTAMP NOT NULL,
                                CREATEDBY INTEGER,
                                CONSTRAINT PK_MARKETDISCOUNTS PRIMARY KEY (MARKETDISCOUNTID)
                            )");
                        try { ExecuteNonQuery(conn, "CREATE GENERATOR GEN_MARKETDISCOUNTS_ID"); } catch { }
                        ExecuteNonQuery(conn, @"
                            CREATE TRIGGER MARKETDISCOUNTS_BI FOR MARKETDISCOUNTS
                            ACTIVE BEFORE INSERT POSITION 0 AS BEGIN
                              IF (NEW.MARKETDISCOUNTID IS NULL) THEN NEW.MARKETDISCOUNTID = GEN_ID(GEN_MARKETDISCOUNTS_ID, 1);
                            END");
                        ExecuteNonQuery(conn, "CREATE INDEX IDX_MD_SUPPLIER ON MARKETDISCOUNTS(SUPPLIERID)");
                        ExecuteNonQuery(conn, "CREATE INDEX IDX_MD_CUSTOMER ON MARKETDISCOUNTS(CUSTOMERID)");
                        Console.WriteLine("تم إنشاء جدول خصم السوق (MARKETDISCOUNTS)");
                    }
                    if (!ColumnExists(conn, "MARKETDISCOUNTS", "SALEID"))
                        ExecuteNonQuery(conn, "ALTER TABLE MARKETDISCOUNTS ADD SALEID INTEGER");
                    if (!ColumnExists(conn, "MARKETDISCOUNTS", "QTY"))
                        ExecuteNonQuery(conn, "ALTER TABLE MARKETDISCOUNTS ADD QTY DECIMAL(18,4)");
                    if (!ColumnExists(conn, "MARKETDISCOUNTS", "OLD_PURCHASE_PRICE"))
                        ExecuteNonQuery(conn, "ALTER TABLE MARKETDISCOUNTS ADD OLD_PURCHASE_PRICE DECIMAL(18,4)");
                    if (!ColumnExists(conn, "MARKETDISCOUNTS", "NEW_PURCHASE_PRICE"))
                        ExecuteNonQuery(conn, "ALTER TABLE MARKETDISCOUNTS ADD NEW_PURCHASE_PRICE DECIMAL(18,4)");
                    if (!ColumnExists(conn, "MARKETDISCOUNTS", "OLD_SALE_PRICE"))
                        ExecuteNonQuery(conn, "ALTER TABLE MARKETDISCOUNTS ADD OLD_SALE_PRICE DECIMAL(18,4)");
                    if (!ColumnExists(conn, "MARKETDISCOUNTS", "NEW_SALE_PRICE"))
                        ExecuteNonQuery(conn, "ALTER TABLE MARKETDISCOUNTS ADD NEW_SALE_PRICE DECIMAL(18,4)");
                    if (!ColumnExists(conn, "MARKETDISCOUNTS", "CUSTOMER_DISCOUNT"))
                        ExecuteNonQuery(conn, "ALTER TABLE MARKETDISCOUNTS ADD CUSTOMER_DISCOUNT DECIMAL(18,4)");
                    if (!ColumnExists(conn, "MARKETDISCOUNTS", "SUPPLIER_DISCOUNT"))
                        ExecuteNonQuery(conn, "ALTER TABLE MARKETDISCOUNTS ADD SUPPLIER_DISCOUNT DECIMAL(18,4)");
                    if (!ColumnExists(conn, "MARKETDISCOUNTS", "LAYERID"))
                        ExecuteNonQuery(conn, "ALTER TABLE MARKETDISCOUNTS ADD LAYERID INTEGER");
                    if (!ColumnExists(conn, "MARKETDISCOUNTS", "NEW_WW_PRICE"))
                        ExecuteNonQuery(conn, "ALTER TABLE MARKETDISCOUNTS ADD NEW_WW_PRICE DECIMAL(18,4)");
                    if (!ColumnExists(conn, "MARKETDISCOUNTS", "NEW_W_PRICE"))
                        ExecuteNonQuery(conn, "ALTER TABLE MARKETDISCOUNTS ADD NEW_W_PRICE DECIMAL(18,4)");
                    if (!ColumnExists(conn, "MARKETDISCOUNTS", "NEW_R_PRICE"))
                        ExecuteNonQuery(conn, "ALTER TABLE MARKETDISCOUNTS ADD NEW_R_PRICE DECIMAL(18,4)");
                    if (!ColumnExists(conn, "MARKETDISCOUNTS", "VOUCHERNUMBER"))
                        ExecuteNonQuery(conn, "ALTER TABLE MARKETDISCOUNTS ADD VOUCHERNUMBER VARCHAR(50)");
                    if (!ColumnExists(conn, "MARKETDISCOUNTS", "UNITID"))
                        ExecuteNonQuery(conn, "ALTER TABLE MARKETDISCOUNTS ADD UNITID INTEGER");
                    if (!ColumnExists(conn, "MARKETDISCOUNTS", "ADJUSTMENT_NUMBER"))
                        ExecuteNonQuery(conn, "ALTER TABLE MARKETDISCOUNTS ADD ADJUSTMENT_NUMBER INTEGER DEFAULT 0");

                    // Step 4 — ربط MarketDiscount بـ SaleDetailID لدقة COGS
                    if (!ColumnExists(conn, "MARKETDISCOUNTS", "SALEDETAILID"))
                        ExecuteNonQuery(conn, "ALTER TABLE MARKETDISCOUNTS ADD SALEDETAILID INTEGER");

                    // إضافة عمود تسلسل سندات الخصم للموردين
                    if (TableExists(conn, "SUPPLIERS") && !ColumnExists(conn, "SUPPLIERS", "LASTMARKETDISCOUNTNUMBER"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE SUPPLIERS ADD LASTMARKETDISCOUNTNUMBER INTEGER DEFAULT 0");
                        Console.WriteLine("تم إضافة عمود LASTMARKETDISCOUNTNUMBER لجدول SUPPLIERS");
                    }

                    if (TableExists(conn, "SUPPLIERS") && !ColumnExists(conn, "SUPPLIERS", "LASTPAYMENTVOUCHERNUMBER"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE SUPPLIERS ADD LASTPAYMENTVOUCHERNUMBER INTEGER DEFAULT 0");
                        Console.WriteLine("تم إضافة عمود LASTPAYMENTVOUCHERNUMBER لجدول SUPPLIERS");
                    }

                    if (TableExists(conn, "PAYMENTVOUCHERS") && !ColumnExists(conn, "PAYMENTVOUCHERS", "SUPPLIERID"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE PAYMENTVOUCHERS ADD SUPPLIERID INTEGER");
                        Console.WriteLine("تم إضافة عمود SUPPLIERID لجدول PAYMENTVOUCHERS");
                    }

                    // إضافة أعمدة تجاوز الأسعار لجدول طبقات المخزون لجميع الفئات
                    if (!ColumnExists(conn, "INVENTORYFIFOLAYERS", "WW_PRICE_OVERRIDE"))
                        ExecuteNonQuery(conn, "ALTER TABLE INVENTORYFIFOLAYERS ADD WW_PRICE_OVERRIDE DECIMAL(18,4)");
                    if (!ColumnExists(conn, "INVENTORYFIFOLAYERS", "W_PRICE_OVERRIDE"))
                        ExecuteNonQuery(conn, "ALTER TABLE INVENTORYFIFOLAYERS ADD W_PRICE_OVERRIDE DECIMAL(18,4)");
                    if (!ColumnExists(conn, "INVENTORYFIFOLAYERS", "R_PRICE_OVERRIDE"))
                        ExecuteNonQuery(conn, "ALTER TABLE INVENTORYFIFOLAYERS ADD R_PRICE_OVERRIDE DECIMAL(18,4)");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ملاحظة MARKETDISCOUNTS: {ex.Message}");
            }
        }

        /// <summary>
        /// إضافة عمود ISARCHIVED لجدول INVENTORYFIFOLAYERS (أرشفة الدفعة عند نفاد الكمية).
        /// </summary>
        public static void EnsureFifoLayersIsArchived()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    if (!TableExists(conn, "INVENTORYFIFOLAYERS"))
                        return;
                    if (!ColumnExists(conn, "INVENTORYFIFOLAYERS", "ISARCHIVED"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE INVENTORYFIFOLAYERS ADD ISARCHIVED SMALLINT DEFAULT 0");
                        Console.WriteLine("تم إضافة عمود ISARCHIVED لـ INVENTORYFIFOLAYERS");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ملاحظة ISARCHIVED: {ex.Message}");
            }
        }

        /// <summary>
        /// إضافة عمود HASSUPPLIERDISCOUNT لجدول PRODUCTS (بضاعة عليها خصم مورد).
        /// </summary>
        public static void EnsureProductsHasSupplierDiscount()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    if (!TableExists(conn, "PRODUCTS"))
                        return;
                    if (!ColumnExists(conn, "PRODUCTS", "HASSUPPLIERDISCOUNT"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE PRODUCTS ADD HASSUPPLIERDISCOUNT SMALLINT DEFAULT 0");
                        Console.WriteLine("تم إضافة عمود HASSUPPLIERDISCOUNT لـ PRODUCTS");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ملاحظة HASSUPPLIERDISCOUNT: {ex.Message}");
            }
        }
        
        public static void EnsurePurchaseInvoicesDiscountAmount()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    if (!TableExists(conn, "PURCHASEINVOICES"))
                        return;
                    if (!ColumnExists(conn, "PURCHASEINVOICES", "DISCOUNTAMOUNT"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE PURCHASEINVOICES ADD DISCOUNTAMOUNT DECIMAL(18,3) DEFAULT 0");
                        try
                        {
                            ExecuteNonQuery(conn, "CREATE INDEX IDX_PURCHINV_DISCOUNT ON PURCHASEINVOICES(DISCOUNTAMOUNT)");
                        }
                        catch (Exception idxEx)
                        {
                            Console.WriteLine($"تحذير: لم يتم إنشاء Index: {idxEx.Message}");
                        }
                        Console.WriteLine("تم إضافة عمود DISCOUNTAMOUNT إلى PURCHASEINVOICES");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"EnsurePurchaseInvoicesDiscountAmount: {ex.Message}");
            }
        }

        /// <summary>
        /// إنشاء جدول طبقات FIFO للمخزون وعمود تكلفة الوحدة في تفاصيل البيع.
        /// </summary>
        public static void EnsureFIFOLayersAndSaleDetailCost()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    if (!TableExists(conn, "INVENTORYFIFOLAYERS"))
                    {
                        ExecuteNonQuery(conn, @"
                            CREATE TABLE INVENTORYFIFOLAYERS (
                                LAYERID INTEGER NOT NULL,
                                PRODUCTID INTEGER NOT NULL,
                                REFERENCETYPE VARCHAR(50),
                                REFERENCEID INTEGER,
                                REFERENCEDETAILID INTEGER,
                                LAYERDATE TIMESTAMP DEFAULT CURRENT_TIMESTAMP NOT NULL,
                                QUANTITY DECIMAL(18,4) NOT NULL,
                                UNITCOST DECIMAL(18,4) NOT NULL,
                                REMAININGQTY DECIMAL(18,4) NOT NULL,
                                CONSTRAINT PK_FIFOLAYERS PRIMARY KEY (LAYERID),
                                CONSTRAINT FK_FIFO_PROD FOREIGN KEY (PRODUCTID) REFERENCES PRODUCTS(PRODUCTID) ON DELETE CASCADE
                            )");
                        try { ExecuteNonQuery(conn, "CREATE GENERATOR GEN_INVENTORYFIFOLAYERS_ID"); } catch { }
                        ExecuteNonQuery(conn, @"
                            CREATE TRIGGER INVENTORYFIFOLAYERS_BI FOR INVENTORYFIFOLAYERS
                            ACTIVE BEFORE INSERT POSITION 0 AS BEGIN
                              IF (NEW.LAYERID IS NULL) THEN NEW.LAYERID = GEN_ID(GEN_INVENTORYFIFOLAYERS_ID, 1);
                            END");
                        ExecuteNonQuery(conn, "CREATE INDEX IDX_FIFO_PROD ON INVENTORYFIFOLAYERS(PRODUCTID)");
                        ExecuteNonQuery(conn, "CREATE INDEX IDX_FIFO_DATE ON INVENTORYFIFOLAYERS(LAYERDATE)");
                        Console.WriteLine("تم إنشاء جدول طبقات FIFO (INVENTORYFIFOLAYERS)");
                    }
                    // عمود سعر بيع مخصص للدفعة
                    if (!ColumnExists(conn, "INVENTORYFIFOLAYERS", "SALEPRICE_OVERRIDE"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE INVENTORYFIFOLAYERS ADD SALEPRICE_OVERRIDE DECIMAL(18,4)");
                        ExecuteNonQuery(conn, "CREATE INDEX IDX_FIFO_SALEPRICE_OVERRIDE ON INVENTORYFIFOLAYERS(SALEPRICE_OVERRIDE)");
                        Console.WriteLine("تم إضافة عمود SALEPRICE_OVERRIDE لـ INVENTORYFIFOLAYERS");
                    }
                    if (!ColumnExists(conn, "INVENTORYFIFOLAYERS", "ADJ_COUNT"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE INVENTORYFIFOLAYERS ADD ADJ_COUNT INTEGER DEFAULT 0");
                        Console.WriteLine("تم إضافة عمود ADJ_COUNT لـ INVENTORYFIFOLAYERS");
                    }
                    if (!ColumnExists(conn, "INVENTORYFIFOLAYERS", "SUPPLIERID"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE INVENTORYFIFOLAYERS ADD SUPPLIERID INTEGER");
                        ExecuteNonQuery(conn, "CREATE INDEX IDX_FIFO_SUPPLIER ON INVENTORYFIFOLAYERS(SUPPLIERID)");
                        Console.WriteLine("تم إضافة عمود SUPPLIERID لـ INVENTORYFIFOLAYERS");
                    }
                    if (!ColumnExists(conn, "INVENTORYFIFOLAYERS", "BATCHNUMBER"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE INVENTORYFIFOLAYERS ADD BATCHNUMBER VARCHAR(50)");
                        Console.WriteLine("تم إضافة عمود BATCHNUMBER لـ INVENTORYFIFOLAYERS");
                    }
                    if (!ColumnExists(conn, "INVENTORYFIFOLAYERS", "EXPIRYDATE"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE INVENTORYFIFOLAYERS ADD EXPIRYDATE DATE");
                        Console.WriteLine("تم إضافة عمود EXPIRYDATE لـ INVENTORYFIFOLAYERS");
                    }
                    if (!ColumnExists(conn, "SALEDETAILS", "UNITCOST"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE SALEDETAILS ADD UNITCOST DECIMAL(18,4) DEFAULT 0");
                        Console.WriteLine("تم إضافة عمود UNITCOST لجدول SALEDETAILS");
                    }
                    if (!ColumnExists(conn, "SALEDETAILS", "BATCHNUMBER"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE SALEDETAILS ADD BATCHNUMBER VARCHAR(50)");
                        Console.WriteLine("تم إضافة عمود BATCHNUMBER لجدول SALEDETAILS");
                    }
                    if (!ColumnExists(conn, "SALEDETAILS", "EXPIRYDATE"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE SALEDETAILS ADD EXPIRYDATE DATE");
                        Console.WriteLine("تم إضافة عمود EXPIRYDATE لجدول SALEDETAILS");
                    }
                    if (!ColumnExists(conn, "SALEDETAILS", "ADJ_COUNT"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE SALEDETAILS ADD ADJ_COUNT INTEGER DEFAULT 0");
                        Console.WriteLine("تم إضافة عمود ADJ_COUNT لجدول SALEDETAILS");
                    }
                    if (!ColumnExists(conn, "PURCHASEDETAILS", "ADJ_COUNT"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE PURCHASEDETAILS ADD ADJ_COUNT INTEGER DEFAULT 0");
                        Console.WriteLine("تم إضافة عمود ADJ_COUNT لجدول PURCHASEDETAILS");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ملاحظة FIFO: {ex.Message}");
            }
        }

        /// <summary>إضافة عمود VOUCHERNUMBER لجدول BATCHCOSTADJUSTMENTS — رقم سند خاص بكل شركة.</summary>
        public static void EnsureBatchCostAdjustmentsVoucherNumber()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    if (TableExists(conn, "BATCHCOSTADJUSTMENTS") && !ColumnExists(conn, "BATCHCOSTADJUSTMENTS", "VOUCHERNUMBER"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE BATCHCOSTADJUSTMENTS ADD VOUCHERNUMBER VARCHAR(50)");
                        ExecuteNonQuery(conn, @"
                            UPDATE BATCHCOSTADJUSTMENTS SET VOUCHERNUMBER = 'BCA-' || ADJUSTMENTID
                            WHERE VOUCHERNUMBER IS NULL");
                        Console.WriteLine("تم إضافة عمود VOUCHERNUMBER لـ BATCHCOSTADJUSTMENTS");
                    }
                    // عمود العداد في SUPPLIERS
                    if (TableExists(conn, "SUPPLIERS") && !ColumnExists(conn, "SUPPLIERS", "LASTBCAVOUCHERNUMBER"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE SUPPLIERS ADD LASTBCAVOUCHERNUMBER INTEGER DEFAULT 0");
                        Console.WriteLine("تم إضافة عمود LASTBCAVOUCHERNUMBER لـ SUPPLIERS");
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine($"EnsureBatchCostAdjustmentsVoucherNumber: {ex.Message}"); }
        }

        /// <summary>إضافة عمود نطاق تطبيق سعر البيع لتعديلات الدفعات (BatchOnly/All).</summary>
        public static void EnsureBatchCostAdjustmentsApplyScope()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    if (!TableExists(conn, "BATCHCOSTADJUSTMENTS"))
                        return;
                    if (!ColumnExists(conn, "BATCHCOSTADJUSTMENTS", "APPLY_SCOPE"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE BATCHCOSTADJUSTMENTS ADD APPLY_SCOPE VARCHAR(16)");
                        Console.WriteLine("تم إضافة عمود APPLY_SCOPE لـ BATCHCOSTADJUSTMENTS");
                    }
                    if (TableExists(conn, "BATCHCOSTADJUSTMENTS") && !ColumnExists(conn, "BATCHCOSTADJUSTMENTS", "ADJUSTMENT_NUMBER"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE BATCHCOSTADJUSTMENTS ADD ADJUSTMENT_NUMBER INTEGER DEFAULT 1");
                        Console.WriteLine("تم إضافة عمود ADJUSTMENT_NUMBER لـ BATCHCOSTADJUSTMENTS");
                    }
                    if (TableExists(conn, "MARKETDISCOUNTS") && !ColumnExists(conn, "MARKETDISCOUNTS", "ADJUSTMENT_NUMBER"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE MARKETDISCOUNTS ADD ADJUSTMENT_NUMBER INTEGER DEFAULT 1");
                        Console.WriteLine("تم إضافة عمود ADJUSTMENT_NUMBER لـ MARKETDISCOUNTS");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ملاحظة APPLY_SCOPE: {ex.Message}");
            }
        }

        public static void EnsureMarketDiscountDetailsColumns()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    // 1. تحديث جدول SALEDETAILS
                    if (TableExists(conn, "SALEDETAILS"))
                    {
                        if (!ColumnExists(conn, "SALEDETAILS", "LAYERID"))
                        {
                            ExecuteNonQuery(conn, "ALTER TABLE SALEDETAILS ADD LAYERID INTEGER");
                            Console.WriteLine("تم إضافة عمود LAYERID لـ SALEDETAILS");
                        }
                        if (!ColumnExists(conn, "SALEDETAILS", "ADJ_COUNT"))
                        {
                            ExecuteNonQuery(conn, "ALTER TABLE SALEDETAILS ADD ADJ_COUNT INTEGER DEFAULT 0");
                            Console.WriteLine("تم إضافة عمود ADJ_COUNT لـ SALEDETAILS");
                        }
                        if (!ColumnExists(conn, "SALEDETAILS", "BATCHNUMBER"))
                        {
                            ExecuteNonQuery(conn, "ALTER TABLE SALEDETAILS ADD BATCHNUMBER VARCHAR(50)");
                        }
                        if (!ColumnExists(conn, "SALEDETAILS", "EXPIRYDATE"))
                        {
                            ExecuteNonQuery(conn, "ALTER TABLE SALEDETAILS ADD EXPIRYDATE DATE");
                        }
                        if (!ColumnExists(conn, "SALEDETAILS", "UNITCOST"))
                        {
                            ExecuteNonQuery(conn, "ALTER TABLE SALEDETAILS ADD UNITCOST DECIMAL(18,4)");
                        }
                    }

                    // 2. تحديث جدول MARKETDISCOUNTS
                    if (TableExists(conn, "MARKETDISCOUNTS"))
                    {
                        if (!ColumnExists(conn, "MARKETDISCOUNTS", "BATCHNUMBER"))
                        {
                            ExecuteNonQuery(conn, "ALTER TABLE MARKETDISCOUNTS ADD BATCHNUMBER VARCHAR(50)");
                        }
                        if (!ColumnExists(conn, "MARKETDISCOUNTS", "EXPIRYDATE"))
                        {
                            ExecuteNonQuery(conn, "ALTER TABLE MARKETDISCOUNTS ADD EXPIRYDATE DATE");
                        }
                        if (!ColumnExists(conn, "MARKETDISCOUNTS", "STOCKTYPE"))
                        {
                            ExecuteNonQuery(conn, "ALTER TABLE MARKETDISCOUNTS ADD STOCKTYPE VARCHAR(50)");
                        }
                        if (!ColumnExists(conn, "MARKETDISCOUNTS", "PURCHASEDATE"))
                        {
                            ExecuteNonQuery(conn, "ALTER TABLE MARKETDISCOUNTS ADD PURCHASEDATE DATE");
                        }
                        if (!ColumnExists(conn, "MARKETDISCOUNTS", "PRICECATEGORYID"))
                        {
                            ExecuteNonQuery(conn, "ALTER TABLE MARKETDISCOUNTS ADD PRICECATEGORYID INTEGER");
                            Console.WriteLine("تم إضافة عمود PRICECATEGORYID لـ MARKETDISCOUNTS");
                        }
                    }

                    // 3. تحديث جدول SUPPLIERS للترقيم
                    if (TableExists(conn, "SUPPLIERS") && !ColumnExists(conn, "SUPPLIERS", "LASTMARKETDISCOUNTNUMBER"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE SUPPLIERS ADD LASTMARKETDISCOUNTNUMBER INTEGER DEFAULT 0");
                        Console.WriteLine("تم إضافة عمود LASTMARKETDISCOUNTNUMBER لـ SUPPLIERS");
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine($"EnsureMarketDiscountDetailsColumns: {ex.Message}"); }
        }

        public static void EnsureProductPricingHistoryTable()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    if (TableExists(conn, "PRODUCTPRICINGHISTORY"))
                        return;
                    ExecuteNonQuery(conn, @"
                        CREATE TABLE PRODUCTPRICINGHISTORY (
                            PRICEID INTEGER NOT NULL,
                            PRODUCTID INTEGER,
                            UNITID INTEGER,
                            PRICECATEGORYID INTEGER,
                            SALEPRICE DECIMAL(18,3),
                            EFFECTIVEDATE DATE,
                            ISACTIVE SMALLINT DEFAULT 1,
                            CREATEDBY INTEGER,
                            CREATEDAT TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                            CONSTRAINT PK_PRODUCTPRICINGHISTORY PRIMARY KEY (PRICEID)
                        )");
                    try { ExecuteNonQuery(conn, "CREATE GENERATOR GEN_PRODUCTPRICINGHISTORY_ID"); } catch { }
                    ExecuteNonQuery(conn, @"
                        CREATE TRIGGER PRODUCTPRICINGHISTORY_BI FOR PRODUCTPRICINGHISTORY
                        ACTIVE BEFORE INSERT POSITION 0 AS BEGIN
                          IF (NEW.PRICEID IS NULL) THEN NEW.PRICEID = GEN_ID(GEN_PRODUCTPRICINGHISTORY_ID, 1);
                        END");
                    ExecuteNonQuery(conn, "CREATE INDEX IDX_PPH_PROD ON PRODUCTPRICINGHISTORY(PRODUCTID)");
                    ExecuteNonQuery(conn, "CREATE INDEX IDX_PPH_UNIT ON PRODUCTPRICINGHISTORY(UNITID)");
                    ExecuteNonQuery(conn, "CREATE INDEX IDX_PPH_CAT ON PRODUCTPRICINGHISTORY(PRICECATEGORYID)");
                    ExecuteNonQuery(conn, "CREATE INDEX IDX_PPH_EFFECTIVE ON PRODUCTPRICINGHISTORY(EFFECTIVEDATE)");
                    Console.WriteLine("تم إنشاء جدول PRODUCTPRICINGHISTORY");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ملاحظة PRODUCTPRICINGHISTORY: {ex.Message}");
            }
        }

        /// <summary>
        /// إضافة عمود ISSYSTEM لجدول USERS وإنشاء حساب المطور المخفي.
        /// الحساب لا يظهر في قوائم المستخدمين ولا يمكن حذفه.
        /// </summary>
        public static void EnsureDeveloperAccount()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    // 1. إضافة عمود ISSYSTEM إن لم يكن موجوداً
                    if (!ColumnExists(conn, "USERS", "ISSYSTEM"))
                    {
                        ExecuteNonQuery(conn, "ALTER TABLE USERS ADD ISSYSTEM SMALLINT DEFAULT 0");
                        Console.WriteLine("تم إضافة عمود ISSYSTEM لجدول USERS");
                    }

                    // 2. التحقق من وجود حساب المطور
                    const string checkSql = "SELECT COUNT(*) FROM USERS WHERE USERNAME = 'esmail.714'";
                    using (var cmd = new FirebirdSql.Data.FirebirdClient.FbCommand(checkSql, conn))
                    {
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        if (count > 0) return; // موجود بالفعل
                    }

                    // 3. حساب PBKDF2 hash لكلمة المرور
                    string passwordHash = ComputePbkdf2Hash("esmail714277989");

                    // 4. إدراج حساب المطور
                    const string insertSql = @"
                        INSERT INTO USERS (USERNAME, PASSWORDHASH, FULLNAME, EMAIL, ISACTIVE, ISSYSTEM, CREATEDAT)
                        VALUES ('esmail.714', @Hash, 'Esmail Sharif', 'es.sharif1996@gmail.com', 1, 1, CURRENT_TIMESTAMP)";
                    using (var cmd = new FirebirdSql.Data.FirebirdClient.FbCommand(insertSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Hash", passwordHash);
                        cmd.ExecuteNonQuery();
                    }

                    // 5. تعيين دور Admin لحساب المطور
                    const string getRoleSql = "SELECT FIRST 1 ROLEID FROM ROLES WHERE ROLENAME = 'Admin'";
                    int roleId = 0;
                    using (var cmd = new FirebirdSql.Data.FirebirdClient.FbCommand(getRoleSql, conn))
                    {
                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            roleId = Convert.ToInt32(result);
                    }

                    if (roleId > 0)
                    {
                        const string getUserSql = "SELECT FIRST 1 USERID FROM USERS WHERE USERNAME = 'esmail.714'";
                        int userId = 0;
                        using (var cmd = new FirebirdSql.Data.FirebirdClient.FbCommand(getUserSql, conn))
                        {
                            var result = cmd.ExecuteScalar();
                            if (result != null) userId = Convert.ToInt32(result);
                        }

                        if (userId > 0)
                        {
                            const string assignSql = @"
                                INSERT INTO USERROLES (USERID, ROLEID, ASSIGNEDAT)
                                SELECT @UID, @RID, CURRENT_TIMESTAMP
                                FROM RDB$DATABASE
                                WHERE NOT EXISTS (SELECT 1 FROM USERROLES WHERE USERID=@UID AND ROLEID=@RID)";
                            using (var cmd = new FirebirdSql.Data.FirebirdClient.FbCommand(assignSql, conn))
                            {
                                cmd.Parameters.AddWithValue("@UID", userId);
                                cmd.Parameters.AddWithValue("@RID", roleId);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    Console.WriteLine("تم إنشاء حساب المطور (esmail.714)");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"EnsureDeveloperAccount: {ex.Message}");
            }
        }

        private static string ComputePbkdf2Hash(string password)
        {
            const int iterations = 10000;
            const int saltSize   = 16;
            const int hashSize   = 32;

            byte[] salt = new byte[saltSize];
            using (var rng = System.Security.Cryptography.RandomNumberGenerator.Create())
                rng.GetBytes(salt);

            using (var pbkdf2 = new System.Security.Cryptography.Rfc2898DeriveBytes(
                System.Text.Encoding.UTF8.GetBytes(password), salt, iterations,
                System.Security.Cryptography.HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(hashSize);
                return $"PBKDF2${iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
            }
        }
    }
}
