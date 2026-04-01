using System;
using System.Collections.Generic;

namespace InventaPro.Core.Exceptions
{
    /// <summary>
    /// استثناء خاص بالتحقق من صحة البيانات
    /// </summary>
    public class ValidationException : Exception
    {
        /// <summary>
        /// قائمة أخطاء التحقق
        /// </summary>
        public List<string> Errors { get; set; }
        
        public ValidationException(string message) : base(message)
        {
            Errors = new List<string> { message };
        }
        
        public ValidationException(List<string> errors) 
            : base("فشل التحقق من صحة البيانات")
        {
            Errors = errors ?? new List<string>();
        }
        
        public ValidationException(string message, List<string> errors) : base(message)
        {
            Errors = errors ?? new List<string>();
        }
        
        /// <summary>
        /// الحصول على جميع الأخطاء كنص واحد
        /// </summary>
        public string GetAllErrors()
        {
            return string.Join("\n", Errors);
        }
    }
}
