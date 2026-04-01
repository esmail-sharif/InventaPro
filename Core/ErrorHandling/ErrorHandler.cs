using System;
using System.Windows.Forms;
using InventaPro.Core.Exceptions;
using InventaPro.Core.Logging;

namespace InventaPro.Core.ErrorHandling
{
    /// <summary>
    /// معالج الأخطاء المركزي
    /// </summary>
    public class ErrorHandler
    {
        /// <summary>
        /// معالجة الخطأ وعرض رسالة مناسبة للمستخدم
        /// </summary>
        public static void Handle(Exception ex)
        {
            // تسجيل الخطأ
            Logger.LogError(ex);
            
            // عرض رسالة مناسبة حسب نوع الخطأ
            if (ex is ValidationException validationEx)
            {
                MessageBox.Show(
                    validationEx.GetAllErrors(),
                    "خطأ في البيانات",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            else if (ex is BusinessException businessEx)
            {
                MessageBox.Show(
                    businessEx.UserMessage,
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            else if (ex is DataException dataEx)
            {
                MessageBox.Show(
                    $"حدث خطأ في قاعدة البيانات:\n{dataEx.Message}",
                    "خطأ في قاعدة البيانات",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            else
            {
                MessageBox.Show(
                    "حدث خطأ غير متوقع. يرجى المحاولة مرة أخرى.\n\n" +
                    "إذا استمرت المشكلة، يرجى الاتصال بالدعم الفني.",
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        
        /// <summary>
        /// معالجة الخطأ مع رسالة مخصصة
        /// </summary>
        public static void Handle(Exception ex, string customMessage)
        {
            Logger.LogError(customMessage, ex);
            
            MessageBox.Show(
                customMessage,
                "خطأ",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
        
        /// <summary>
        /// معالجة الخطأ بدون عرض رسالة (تسجيل فقط)
        /// </summary>
        public static void LogOnly(Exception ex)
        {
            Logger.LogError(ex);
        }
        
        /// <summary>
        /// معالجة الخطأ وإرجاع قيمة منطقية
        /// </summary>
        public static bool HandleWithResult(Exception ex)
        {
            Handle(ex);
            return false;
        }
    }
}
