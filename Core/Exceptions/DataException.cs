using System;

namespace InventaPro.Core.Exceptions
{
    /// <summary>
    /// استثناء خاص بعمليات قاعدة البيانات
    /// </summary>
    public class DataException : Exception
    {
        /// <summary>
        /// نوع العملية التي فشلت
        /// </summary>
        public string OperationType { get; set; }
        
        /// <summary>
        /// اسم الجدول
        /// </summary>
        public string TableName { get; set; }
        
        public DataException(string message) : base(message)
        {
        }
        
        public DataException(string message, string operationType) : base(message)
        {
            OperationType = operationType;
        }
        
        public DataException(string message, string operationType, string tableName) 
            : base(message)
        {
            OperationType = operationType;
            TableName = tableName;
        }
        
        public DataException(string message, Exception innerException) 
            : base(message, innerException)
        {
        }
    }
}
