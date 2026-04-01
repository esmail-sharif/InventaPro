namespace InventaPro.BLL
{
    /// <summary>
    /// حماية المخزون: التحقق من توفر الكميات قبل أي خصم (منع الرصيد السالب).
    /// </summary>
    public interface IInventoryGuard
    {
        /// <summary>
        /// التحقق من توفر الكمية المطلوبة للمنتج. يرمي استثناءً إذا كان المخزون غير كافٍ.
        /// </summary>
        /// <param name="productId">معرف المنتج.</param>
        /// <param name="quantityRequiredInBaseUnit">الكمية المطلوبة بالوحدة الأساسية (باكت).</param>
        /// <param name="contextInfo">وصف سياق الاستخدام (مثل "فاتورة بيع") لرسالة الخطأ.</param>
        void EnsureStockAvailable(int productId, decimal quantityRequiredInBaseUnit, string contextInfo = null);
    }
}
