using System;
using System.Windows.Forms;

namespace InventaPro.Helpers
{
    /// <summary>
    /// مساعد لضمان تطبيق إعدادات RTL (من اليمين إلى اليسار) على جميع النوافذ
    /// </summary>
    public static class RTLHelper
    {
        /// <summary>
        /// تطبيق إعدادات RTL على النموذج وجميع عناصره
        /// </summary>
        public static void ApplyRTL(Form form)
        {
            if (form == null) return;
            
            // تطبيق RTL على النموذج
            form.RightToLeft = RightToLeft.Yes;
            form.RightToLeftLayout = true;
            
            // تطبيق RTL على جميع العناصر الفرعية
            ApplyRTLToControls(form.Controls);
        }
        
        /// <summary>
        /// تطبيق RTL على مجموعة من العناصر
        /// </summary>
        private static void ApplyRTLToControls(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                // تطبيق RTL على العنصر
                control.RightToLeft = RightToLeft.Yes;
                
                // معالجة خاصة لبعض العناصر
                if (control is MenuStrip menuStrip)
                {
                    menuStrip.RightToLeft = RightToLeft.Yes;
                    foreach (ToolStripItem item in menuStrip.Items)
                    {
                        ApplyRTLToMenuItem(item);
                    }
                }
                else if (control is StatusStrip statusStrip)
                {
                    statusStrip.RightToLeft = RightToLeft.Yes;
                }
                else if (control is FlowLayoutPanel flow)
                {
                    flow.RightToLeft = RightToLeft.Yes;
                    flow.FlowDirection = FlowDirection.RightToLeft;
                }
                else if (control is DataGridView dgv)
                {
                    dgv.RightToLeft = RightToLeft.Yes;
                    dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                else if (control is TextBox txt)
                {
                    txt.RightToLeft = RightToLeft.Yes;
                    txt.TextAlign = HorizontalAlignment.Right;
                }
                else if (control is ComboBox cmb)
                {
                    cmb.RightToLeft = RightToLeft.Yes;
                }
                else if (control is ListBox lst)
                {
                    lst.RightToLeft = RightToLeft.Yes;
                }
                else if (control is ListView lv)
                {
                    lv.RightToLeft = RightToLeft.Yes;
                }
                else if (control is TreeView tv)
                {
                    tv.RightToLeft = RightToLeft.Yes;
                }
                else if (control is NumericUpDown nud)
                {
                    nud.RightToLeft = RightToLeft.Yes;
                    nud.TextAlign = HorizontalAlignment.Right;
                }
                else if (control is DateTimePicker dtp)
                {
                    dtp.RightToLeft = RightToLeft.Yes;
                }
                else if (control is GroupBox g)
                {
                    g.RightToLeft = RightToLeft.Yes;
                }
                
                // تطبيق RTL على العناصر الفرعية
                if (control.HasChildren)
                {
                    ApplyRTLToControls(control.Controls);
                }
            }
        }
        
        /// <summary>
        /// تطبيق RTL على عنصر قائمة
        /// </summary>
        private static void ApplyRTLToMenuItem(ToolStripItem item)
        {
            if (item is ToolStripMenuItem menuItem)
            {
                menuItem.RightToLeft = RightToLeft.Yes;
                menuItem.TextDirection = ToolStripTextDirection.Horizontal;
                
                foreach (ToolStripItem subItem in menuItem.DropDownItems)
                {
                    ApplyRTLToMenuItem(subItem);
                }
            }
        }
        
        /// <summary>
        /// إصلاح محاذاة الأعمدة في DataGridView (نص يمين، أرقام يمين للنظام العربي).
        /// </summary>
        public static void FixDataGridViewAlignment(DataGridView dgv)
        {
            if (dgv == null) return;
            
            dgv.RightToLeft = RightToLeft.Yes;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
    }
}
