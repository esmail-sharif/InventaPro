using System;
using System.Collections.Generic;
using FirebirdSql.Data.FirebirdClient;
using System.Linq.Expressions;
using InventaPro.Core.Interfaces;
using InventaPro.Core.Exceptions;

namespace InventaPro.Core.Repositories
{
    /// <summary>
    /// Repository أساسي يحتوي على العمليات المشتركة
    /// </summary>
    public abstract class BaseRepository<T> : IRepository<T> where T : class
    {
        protected readonly string connectionString;
        protected readonly string tableName;
        
        protected BaseRepository(string connectionString, string tableName)
        {
            this.connectionString = connectionString;
            this.tableName = tableName;
        }
        
        public abstract T GetById(int id);
        public abstract IEnumerable<T> GetAll();
        public abstract IEnumerable<T> Find(Expression<Func<T, bool>> predicate);
        public abstract void Add(T entity);
        public abstract void Update(T entity);
        public abstract void Delete(int id);
        
        public virtual int SaveChanges()
        {
            // في SQLite، التغييرات تحفظ مباشرة
            return 1;
        }
        
        protected FbConnection GetConnection()
        {
            try
            {
                var connection = new FbConnection(connectionString);
                connection.Open();
                return connection;
            }
            catch (Exception ex)
            {
                throw new DataException("فشل الاتصال بقاعدة البيانات", ex);
            }
        }
        
        protected void ExecuteNonQuery(string query, Dictionary<string, object> parameters = null)
        {
            using (var connection = GetConnection())
            using (var command = new FbCommand(query, connection))
            {
                if (parameters != null)
                {
                    foreach (var param in parameters)
                    {
                        command.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                    }
                }
                
                try
                {
                    command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw new DataException($"فشل تنفيذ الأمر على جدول {tableName}", ex);
                }
            }
        }
        
        protected object ExecuteScalar(string query, Dictionary<string, object> parameters = null)
        {
            using (var connection = GetConnection())
            using (var command = new FbCommand(query, connection))
            {
                if (parameters != null)
                {
                    foreach (var param in parameters)
                    {
                        command.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                    }
                }
                
                try
                {
                    return command.ExecuteScalar();
                }
                catch (Exception ex)
                {
                    throw new DataException($"فشل تنفيذ الأمر على جدول {tableName}", ex);
                }
            }
        }
    }
}
