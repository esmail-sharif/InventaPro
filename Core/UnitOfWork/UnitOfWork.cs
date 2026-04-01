using System;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.Core.Interfaces;
using InventaPro.Core.Repositories;
using InventaPro.Core.Exceptions;

namespace InventaPro.Core.UnitOfWork
{
    /// <summary>
    /// Unit of Work لإدارة العمليات والمعاملات
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        private readonly string connectionString;
        private FbConnection connection;
        private FbTransaction transaction;
        
        private IProductRepository productRepository;
        private SaleRepository saleRepository;
        private PurchaseRepository purchaseRepository;
        
        public UnitOfWork(string connectionString)
        {
            this.connectionString = connectionString;
        }
        
        public IProductRepository Products
        {
            get
            {
                if (productRepository == null)
                {
                    productRepository = new ProductRepository(connectionString);
                }
                return productRepository;
            }
        }
        
        public SaleRepository Sales
        {
            get
            {
                if (saleRepository == null)
                {
                    saleRepository = new SaleRepository(connectionString);
                }
                return saleRepository;
            }
        }
        
        public PurchaseRepository Purchases
        {
            get
            {
                if (purchaseRepository == null)
                {
                    purchaseRepository = new PurchaseRepository(connectionString);
                }
                return purchaseRepository;
            }
        }
        
        public void BeginTransaction()
        {
            try
            {
                if (connection == null)
                {
                    connection = new FbConnection(connectionString);
                    connection.Open();
                }
                
                if (transaction == null)
                {
                    transaction = connection.BeginTransaction();
                }
            }
            catch (Exception ex)
            {
                throw new DataException("فشل بدء المعاملة", ex);
            }
        }
        
        public void Commit()
        {
            try
            {
                if (transaction != null)
                {
                    transaction.Commit();
                    transaction.Dispose();
                    transaction = null;
                }
            }
            catch (Exception ex)
            {
                throw new DataException("فشل حفظ المعاملة", ex);
            }
        }
        
        public void Rollback()
        {
            try
            {
                if (transaction != null)
                {
                    transaction.Rollback();
                    transaction.Dispose();
                    transaction = null;
                }
            }
            catch (Exception ex)
            {
                throw new DataException("فشل التراجع عن المعاملة", ex);
            }
        }
        
        public int SaveChanges()
        {
            // في SQLite، التغييرات تحفظ مباشرة
            // هذه الدالة للتوافق مع الواجهة
            return 1;
        }
        
        public void Dispose()
        {
            if (transaction != null)
            {
                transaction.Dispose();
                transaction = null;
            }
            
            if (connection != null)
            {
                connection.Close();
                connection.Dispose();
                connection = null;
            }
        }
    }
}
