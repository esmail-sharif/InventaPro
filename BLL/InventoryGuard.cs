using System;
using InventaPro.DAL;

namespace InventaPro.BLL
{
    /// <summary>
    /// حماية المخزون: منع الرصيد السالب عبر التحقق قبل أي خصم.
    /// </summary>
    public class InventoryGuard : IInventoryGuard
    {
        private readonly IProductDAL _productDAL;

        public InventoryGuard(IProductDAL productDAL = null)
        {
            _productDAL = productDAL ?? new ProductDAL();
        }

        public void EnsureStockAvailable(int productId, decimal quantityRequiredInBaseUnit, string contextInfo = null)
        {
            if (quantityRequiredInBaseUnit <= 0)
                return;
            decimal current = _productDAL.GetCurrentStock(productId);
            if (current < quantityRequiredInBaseUnit)
            {
                string msg = string.IsNullOrEmpty(contextInfo)
                    ? $"المخزون غير كافٍ للمنتج (معرف: {productId}). المتوفر: {current:N2}، المطلوب: {quantityRequiredInBaseUnit:N2}."
                    : $"{contextInfo}: المخزون غير كافٍ. المتوفر: {current:N2}، المطلوب: {quantityRequiredInBaseUnit:N2}.";
                throw new InvalidOperationException(msg);
            }
        }
    }
}
