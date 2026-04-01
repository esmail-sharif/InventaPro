using System;

namespace InventaPro.Core.Exceptions
{
    /// <summary>
    /// استثناء خاص بمنطق الأعمال
    /// </summary>
    public class BusinessException : Exception
    {
        /// <summary>
        /// رسالة للمستخدم النهائي
        /// </summary>
        public string UserMessage { get; set; }
        
        /// <summary>
        /// كود الخطأ
        /// </summary>
        public string ErrorCode { get; set; }
        
        public BusinessException(string message) : base(message)
        {
            UserMessage = message;
        }
        
        public BusinessException(string message, string userMessage) : base(message)
        {
            UserMessage = userMessage;
        }
        
        public BusinessException(string message, string userMessage, string errorCode) 
            : base(message)
        {
            UserMessage = userMessage;
            ErrorCode = errorCode;
        }
        
        public BusinessException(string message, Exception innerException) 
            : base(message, innerException)
        {
            UserMessage = message;
        }
    }
}
