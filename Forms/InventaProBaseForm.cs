using System;
using System.Drawing;
using System.Windows.Forms;
using InventaPro.Helpers;

namespace InventaPro.Forms
{
    /// <summary>
    /// نموذج أساسي لجميع نوافذ النظام: يطبّق تلقائياً RTL، شريط عنوان موحد، وتنسيقاً مرئياً عند التحميل.
    /// </summary>
    public partial class InventaProBaseForm : Form
    {
        /// <summary>خط النظام الموحّد (من FormDesignSpec)</summary>
        public static readonly Font UnifiedFont = FormDesignSpec.BodyFont;

        public InventaProBaseForm()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            FormSmartHelper.ApplyEnglishCulture(this);
            AutoCheckHeaderVisibility();
            if (lblBaseTitle != null) lblBaseTitle.Text = this.Text;
        }

        /// <summary>التحقق التلقائي من وجود شريط عنوان آخر؛ إذا لم يوجد يتم إظهار الشريط الأساسي.</summary>
        private void AutoCheckHeaderVisibility()
        {
            if (HeaderBarPanel == null) return;

            bool hasAnotherTopBar = false;
            foreach (Control c in this.Controls)
            {
                if (c != HeaderBarPanel && c is Panel p && p.Dock == DockStyle.Top && p.Height >= 30)
                {
                    hasAnotherTopBar = true;
                    break;
                }
            }

            // إظهار الشريط فقط إذا لم يكن هناك شريط آخر مصمم في النموذج الفرعي
            HeaderBarPanel.Visible = !hasAnotherTopBar;
            if (HeaderBarPanel.Visible)
            {
                HeaderBarPanel.SendToBack(); // إرساله للخلف لضمان عدم حجب أي عناصر أخرى غير راسية
            }
        }

        /// <summary>ضمان وجود شريط عنوان مرئي في أعلى النموذج.</summary>
        protected virtual void EnsureVisibleHeaderBar()
        {
            if (HeaderBarPanel != null)
            {
                HeaderBarPanel.Visible = true;
                HeaderBarPanel.BringToFront();
                if (lblBaseTitle != null) lblBaseTitle.Text = this.Text;
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // اختصارات عامة لجميع النماذج
            switch (keyData)
            {
                case Keys.Escape:
                    this.Close();
                    return true;
                case Keys.F5:
                    // محاولة استدعاء دالة التحديث إذا كانت موجودة
                    var refreshMethod = this.GetType().GetMethod("RefreshData", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);
                    refreshMethod?.Invoke(this, null);
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        /// <summary>تطبيق تنسيق ومظهر موحّد على النموذج - معطّلة لتجنب تغيير تنسيق الواجهات.</summary>
        public void ApplyUnifiedFormat()
        {
            // تم تعطيل هذه الدالة لإيقاف التغييرات التلقائية على تنسيق الواجهات
        }
    }
}
