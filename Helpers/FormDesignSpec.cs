using System;
using System.Drawing;

namespace InventaPro.Helpers
{
    /// <summary>
    /// مواصفات التصميم الموحد لجميع نماذج النظام — مظهر احترافي مميز لبرامج محاسبية.
    /// مستوحى من أفضل ممارسات واجهات البرامج المحاسبية وسهولة الاستخدام.
    /// </summary>
    public static class FormDesignSpec
    {
        // ─── الخطوط ─────────────────────────────────────────────────────────
        public const string FontFamily = "Segoe UI";
        /// <summary>نص الجسم والعناصر</summary>
        public static readonly Font BodyFont = new Font(FontFamily, 9.5f);
        /// <summary>عناوين الأقسام داخل النموذج</summary>
        public static readonly Font SectionTitleFont = new Font(FontFamily, 10.5f, FontStyle.Bold);
        /// <summary>عنوان النموذج في الشريط العلوي</summary>
        public static readonly Font FormTitleFont = new Font(FontFamily, 15f, FontStyle.Bold);
        /// <summary>نص صغير (تلميحات، تواريخ ثانوية)</summary>
        public static readonly Font SmallFont = new Font(FontFamily, 8.5f);
        /// <summary>للأرقام والمبالغ (واضح للقراءة)</summary>
        public static readonly Font NumericFont = new Font(FontFamily, 10f);

        // ─── الألوان الرئيسية (هوية بصرية احترافية) ───────────────────────
        /// <summary>لون الشريط العلوي — ثقة واحتراف (أزرق محاسبي)</summary>
        public static readonly Color HeaderBackColor = Color.FromArgb(30, 98, 145);
        public static readonly Color HeaderForeColor = Color.White;

        /// <summary>خلفية النموذج — رمادي فاتح يريح العين</summary>
        public static readonly Color FormBackColor = Color.FromArgb(242, 244, 246);

        /// <summary>خلفية البطاقات ومناطق المحتوى — أبيض نقي</summary>
        public static readonly Color ContentPanelBackColor = Color.White;
        /// <summary>حدود البطاقات — رمادي خفيف</summary>
        public static readonly Color ContentPanelBorderColor = Color.FromArgb(214, 218, 223);
        /// <summary>ظل خفيف للبطاقات (لون حدود ثانوي)</summary>
        public static readonly Color CardShadowColor = Color.FromArgb(0, 0, 0, 35);

        /// <summary>شريط الفلاتر والأزرار السفلي</summary>
        public static readonly Color ToolbarBackColor = Color.FromArgb(248, 249, 251);

        // ─── ألوان الأزرار (واضحة ومتناسقة) ─────────────────────────────────
        public static readonly Color ButtonPrimary = Color.FromArgb(30, 98, 145);
        public static readonly Color ButtonSuccess = Color.FromArgb(34, 139, 94);
        public static readonly Color ButtonDanger = Color.FromArgb(185, 58, 52);
        public static readonly Color ButtonWarning = Color.FromArgb(212, 165, 38);
        public static readonly Color ButtonSecondary = Color.FromArgb(88, 103, 124);
        public static readonly Color ButtonNeutral = Color.FromArgb(108, 117, 125);
        public static readonly Color ButtonForeColor = Color.White;

        // ─── ألوان المحتوى والنص ─────────────────────────────────────────────
        public static readonly Color LabelForeColor = Color.FromArgb(33, 37, 41);
        public static readonly Color MutedTextColor = Color.FromArgb(108, 117, 125);
        /// <summary>مبالغ موجبة (أرباح، إيرادات)</summary>
        public static readonly Color AccentPositive = Color.FromArgb(34, 139, 94);
        /// <summary>مبالغ سالبة (خسائر، مصروفات، مديونية)</summary>
        public static readonly Color AccentNegative = Color.FromArgb(185, 58, 52);
        public static readonly Color RequiredFieldHint = Color.FromArgb(255, 253, 231);
        public static readonly Color ErrorFieldHint = Color.FromArgb(255, 238, 238);

        // ─── DataGridView (جداول احترافية) ───────────────────────────────────
        public static readonly Color GridHeaderBackColor = Color.FromArgb(44, 62, 80);
        public static readonly Color GridHeaderForeColor = Color.White;
        /// <summary>ارتفاع رأس الجدول — يُحجَّم حسب DPI.</summary>
        public static int GridHeaderHeight => DpiHelper.ScaleY(40);
        /// <summary>ارتفاع صف الجدول — يُحجَّم حسب DPI.</summary>
        public static int GridRowHeight => DpiHelper.ScaleY(34);
        public static readonly Color GridRowBackColor = Color.White;
        public static readonly Color GridAltRowBackColor = Color.FromArgb(248, 250, 252);
        public static readonly Color GridHoverBackColor = Color.FromArgb(235, 242, 250);
        public static readonly Color GridSelectionBackColor = Color.FromArgb(30, 98, 145);
        public static readonly Color GridSelectionForeColor = Color.White;
        public static readonly Color GridBorderColor = Color.FromArgb(222, 226, 230);

        // ─── المسافات والأبعاد (تجميع بصري وتنفس) — أبعاد مرجعية 96 DPI ثم تُحجَّم تلقائياً ───
        public static int PaddingForm => DpiHelper.ScaleY(16);
        public static int PaddingPanel => DpiHelper.ScaleY(20);
        public static int SpacingBetweenControls => DpiHelper.ScaleY(10);
        public static int SectionGap => DpiHelper.ScaleY(24);
        public static int HeaderPanelHeight => DpiHelper.ScaleY(60);
        public static int ButtonHeight => DpiHelper.ScaleY(36);
        public static int ButtonMinWidth => DpiHelper.ScaleX(100);
        public static int CardBorderWidth => Math.Max(1, DpiHelper.ScaleX(1));
        public static int CardCornerRadius => DpiHelper.ScaleX(4);
    }
}
