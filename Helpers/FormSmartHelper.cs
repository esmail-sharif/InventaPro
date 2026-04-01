using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace InventaPro.Helpers
{
    /// <summary>
    /// جعل النماذج ذكية: تحقق من الحقول المطلوبة، ترتيب تبويب، قيود إدخال، رسائل موحّدة.
    /// </summary>
    public static class FormSmartHelper
    {
        private static readonly CultureInfo _en = AccountingFormatHelper.DisplayCulture;

        /// <summary>
        /// يُطبَّق على كل نموذج — يضمن أرقاماً إنجليزية وتاريخاً ميلادياً
        /// في DateTimePicker و NumericUpDown وكل عناصر التحكم.
        /// </summary>
        public static void ApplyEnglishCulture(Control root)
        {
            if (root == null) return;
            foreach (Control c in root.Controls)
            {
                switch (c)
                {
                    case DateTimePicker dtp:
                        // تاريخ ميلادي بأرقام إنجليزية
                        if (dtp.ShowCheckBox && !dtp.Checked)
                        {
                            // لا نغير format للـ unchecked checkboxes
                        }
                        else
                        {
                            dtp.Format       = DateTimePickerFormat.Custom;
                            dtp.CustomFormat = "yyyy/MM/dd";
                        }
                        break;

                    case NumericUpDown nud:
                        nud.ThousandsSeparator = true;
                        break;
                }
                if (c.HasChildren) ApplyEnglishCulture(c);
            }
        }

        /// <summary>التحقق من أن الحقول المطلوبة غير فارغة وعرض رسالة خطأ موحّدة.</summary>
        /// <param name="pairs">قائمة (عنصر تحكم, اسم العرض للمستخدم)</param>
        /// <returns>صحيح إذا كانت كل الحقول معبأة</returns>
        public static bool ValidateRequired(IEnumerable<(Control control, string displayName)> pairs, out string firstError)
        {
            firstError = null;
            foreach (var (control, displayName) in pairs)
            {
                string value = null;
                if (control is TextBox tb)
                    value = tb.Text?.Trim();
                else if (control is ComboBox cb)
                    value = cb.SelectedItem != null && cb.SelectedIndex >= 0 ? cb.Text?.Trim() : null;
                else if (control is NumericUpDown nud)
                    value = nud.Value.ToString();
                else if (control is DateTimePicker dtp)
                    value = dtp.Value.ToString();

                if (string.IsNullOrEmpty(value))
                {
                    firstError = "يجب تعبئة الحقل: " + displayName;
                    control.Focus();
                    UIHelper.MarkAsError(control, true);
                    return false;
                }
                UIHelper.MarkAsError(control, false);
            }
            return true;
        }

        /// <summary>التحقق من حقل مطلوب واحد.</summary>
        public static bool ValidateRequired(Control control, string displayName, out string error)
        {
            error = null;
            string value = null;
            if (control is TextBox tb)
                value = tb.Text?.Trim();
            else if (control is ComboBox cb)
                value = cb.SelectedItem != null && cb.SelectedIndex >= 0 ? cb.Text?.Trim() : null;

            if (string.IsNullOrEmpty(value))
            {
                error = "يجب تعبئة الحقل: " + displayName;
                control.Focus();
                UIHelper.MarkAsError(control, true);
                return false;
            }
            UIHelper.MarkAsError(control, false);
            return true;
        }

        /// <summary>منع إدخال غير الأرقام والعلامة العشرية في TextBox (للحقول الرقمية).</summary>
        public static void SetNumericOnly(TextBox txt, bool allowDecimal = true)
        {
            if (txt == null) return;
            txt.KeyPress += (s, e) =>
            {
                if (char.IsControl(e.KeyChar)) return;
                if (allowDecimal && (e.KeyChar == '.' || e.KeyChar == ','))
                {
                    e.Handled = (txt.Text.Contains(".") || txt.Text.Contains(","));
                    return;
                }
                if (!char.IsDigit(e.KeyChar))
                    e.Handled = true;
            };
        }

        /// <summary>تعيين ترتيب التبويب تلقائياً حسب ترتيب العناصر من اليمين إلى اليسار (للواجهة العربية).</summary>
        public static void EnableEnterNavigation(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is TextBox || control is ComboBox || control is NumericUpDown || control is DateTimePicker)
                {
                    control.KeyDown += (s, e) =>
                    {
                        if (e.KeyCode == Keys.Enter)
                        {
                            e.SuppressKeyPress = true;
                            // البحث عن الحقل التالي في ترتيب التبويب
                            parent.SelectNextControl(control, true, true, true, true);
                            
                            // تحديد كل النص إذا كان الحقل التالي يدعم ذلك
                            Control activeCtrl = parent is Form f ? f.ActiveControl : null;
                            if (activeCtrl == null && parent.Parent is Form pf) activeCtrl = pf.ActiveControl;
                            
                            SelectAllInControl(activeCtrl);
                        }
                    };

                    // تحديد النص عند دخول الحقل بالماوس أو التبويب أيضاً
                    control.Enter += (s, e) => SelectAllInControl(control);
                    
                    // تحسين الحقول المنسدلة للكتابة والبحث
                    if (control is ComboBox cmb)
                    {
                        try
                        {
                            // إصلاح: منع الخطأ عند استخدام AutoCompleteMode مع DropDownList
                            // يجب دائماً تعيين Style إلى DropDown قبل تفعيل البحث
                            cmb.AutoCompleteMode = AutoCompleteMode.None; // تصفير أولاً لضمان عدم حدوث تعارض
                            cmb.DropDownStyle = ComboBoxStyle.DropDown;
                            cmb.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                            cmb.AutoCompleteSource = AutoCompleteSource.ListItems;
                        }
                        catch { /* تجاهل أي أخطاء في التنسيق التلقائي */ }
                    }
                }

                if (control.HasChildren)
                {
                    EnableEnterNavigation(control);
                }
            }
        }

        private static void SelectAllInControl(Control ctrl)
        {
            if (ctrl == null) return;
            
            if (ctrl is TextBox txt) txt.SelectAll();
            else if (ctrl is NumericUpDown nud) nud.Select(0, nud.Text.Length);
            else if (ctrl is ComboBox cmb) cmb.SelectAll();
        }

        /// <summary>
        /// يُطبَّق تلقائياً على كل نموذج — يُعيّن ToolTip لكل عنصر بناءً على اسمه ونوعه.
        /// </summary>
        public static void ApplyAutoTooltips(Form form)
        {
            if (form == null) return;
            var tip = new ToolTip { AutoPopDelay = 5000, InitialDelay = 600, ReshowDelay = 300, ShowAlways = true };
            SetTooltipsRecursive(form, tip);
        }

        private static void SetTooltipsRecursive(Control root, ToolTip tip)
        {
            if (root == null) return;
            foreach (Control c in root.Controls)
            {
                string text = GetTooltipText(c);
                if (!string.IsNullOrEmpty(text)) tip.SetToolTip(c, text);
                if (c.HasChildren) SetTooltipsRecursive(c, tip);
            }
        }

        private static string GetTooltipText(Control c)
        {
            string n = (c.Name ?? "").ToLowerInvariant();
            string lbl = (c.Text ?? "").Trim();

            if (c is Button)
            {
                if (n.Contains("save")    || lbl.Contains("حفظ"))     return "💾 حفظ البيانات (F9)\nيحفظ السجل في قاعدة البيانات.\n• يُنشئ قيداً محاسبياً تلقائياً\n• يُحدّث المخزون فوراً\n• لا يمكن التراجع بعد الحفظ";
                if (n.Contains("new")     || lbl.Contains("جديد"))    return "📄 سجل جديد (F2)\nيمسح الحقول ويبدأ سجلاً جديداً.\n• يولّد رقم فاتورة جديد تلقائياً\n• البيانات غير المحفوظة ستُفقد";
                if (n.Contains("additem") || lbl.Contains("إضافة"))   return "➕ إضافة البند (F3)\nيضيف المنتج المحدد للفاتورة.\n• يتحقق من توفر المخزون\n• يحسب الإجمالي تلقائياً\n• يعود لحقل المنتج بعد الإضافة";
                if (n.Contains("remove")  || lbl.Contains("حذف"))     return "🗑 حذف السطر (Del)\nيحذف البند المحدد من الفاتورة.\n• التأثير نهائي عند الحفظ";
                if (n.Contains("close")   || lbl.Contains("إغلاق"))   return "✖ إغلاق (Esc)\nيغلق النافذة.\n• البيانات غير المحفوظة ستُفقد";
                if (n.Contains("print")   || lbl.Contains("طباعة"))   return "🖨 طباعة (Ctrl+P)\nيطبع الفاتورة أو التقرير.\n• يفتح المتصفح للطباعة\n• يمكن حفظها كـ PDF";
                if (n.Contains("export")  || lbl.Contains("تصدير"))   return "📊 تصدير إلى Excel\nيصدّر البيانات إلى ملف CSV.\n• يصدّر جميع النتائج وليس الصفحة فقط";
                if (n.Contains("refresh") || lbl.Contains("تحديث"))   return "🔄 تحديث (F5)\nيُعيد تحميل البيانات.\n• مفيد إذا تغيرت البيانات من نافذة أخرى";
                if (n.Contains("return")  || lbl.Contains("مرتجع"))   return "↩ تسجيل مرتجع (F7)\nيفتح نموذج مرتجع المبيعات.\n• يعكس الإيراد والتكلفة محاسبياً\n• يُعيد الكمية للمخزون\n• يجب تحديد فاتورة أولاً";
                if (n.Contains("payment") || lbl.Contains("تسجيل دفع") || lbl.Contains("دفعة"))
                    return "💵 تسجيل دفعة (F3)\nيسجّل دفعة للفاتورة.\n• يُقلّل المبلغ المتبقي على العميل\n• يُنشئ قيد Dr صندوق Cr عملاء";
                if (n.Contains("approve") || lbl.Contains("موافقة"))  return "✅ الموافقة\nيُغيّر الحالة إلى موافق عليه.\n• يتيح الترحيل المحاسبي\n• يتطلب صلاحية مدير";
                if (n.Contains("post")    || lbl.Contains("ترحيل"))   return "📒 ترحيل القيد\nيُرحّل التعديل للدفاتر المحاسبية.\n• يُحدّث تكلفة الدفعة في FIFO\n• لا يمكن التراجع بعد الترحيل";
                if (!string.IsNullOrEmpty(lbl)) return lbl;
                return null;
            }

            if (c is TextBox || c is MaskedTextBox)
            {
                if (n.Contains("supplierinvoice"))  return "📋 رقم فاتورة الشركة\nرقم الفاتورة الصادرة من المورد.\n• للمطابقة مع فواتير المورد\n• اختياري لكن مهم للمراجعة";
                if (n.Contains("invoicenumber") || n == "txtinvoicenumber") return "🔢 رقم الفاتورة\nالرقم التسلسلي الفريد.\n• يُولَّد تلقائياً\n• لا يمكن تكراره";
                if (n == "txtcode")             return "🏷 الكود الداخلي\nالرمز الفريد للمنتج.\n• يُستخدم في البحث السريع\n• يجب أن يكون فريداً\n• مثال: MED-001، FOOD-023";
                if (n == "txtname")             return "📝 الاسم\nالاسم الكامل كما يظهر في الفواتير.\n• يظهر في تقارير المبيعات\n• يُستخدم في البحث";
                if (n.Contains("phone"))        return "📞 رقم الهاتف\nللتواصل مع العميل أو المورد.";
                if (n.Contains("email"))        return "📧 البريد الإلكتروني\nللتواصل الرسمي. (اختياري)";
                if (n.Contains("notes"))        return "📌 ملاحظات\nمعلومات إضافية.\n• لا تؤثر على الحسابات\n• تظهر في التقارير التفصيلية";
                if (n.Contains("batch"))        return "📦 رقم الدفعة (Batch)\nرقم تعريف الدفعة من المصنع.\n• مهم لتتبع المنتجات المسحوبة\n• يُولَّد تلقائياً إذا تُرك فارغاً";
                if (n.Contains("search"))       return "🔍 البحث\nاكتب للبحث في القائمة.\n• يبحث في الاسم والكود والباركود\n• النتائج تتحدث فورياً";
                if (n.Contains("barcode"))      return "📷 الباركود\nامسح بماسح الباركود أو أدخل يدوياً.\n• يُستخدم في البيع السريع";
                return null;
            }

            if (c is ComboBox)
            {
                if (n.Contains("supplier") && !n.Contains("invoice"))
                    return "🏭 الشركة المورّدة\nاختر الشركة التي تتعامل معها.\n• اكتب للبحث بالاسم\n• تحديدها يُفلتر منتجاتها\n• يؤثر على حساب الموردين (2110)";
                if (n.Contains("customer"))
                    return "👤 العميل\nاختر العميل لهذه الفاتورة.\n• اكتب للبحث بالاسم\n• يؤثر على حساب العملاء (1140)\n• اتركه فارغاً للبيع النقدي";
                if (n.Contains("product"))
                    return "📦 المنتج\nاختر المنتج المراد إضافته.\n• اكتب للبحث بالاسم أو الكود\n• يعرض المخزون المتاح تلقائياً\n• يجب تحديد الشركة أولاً";
                if (n.Contains("unit"))
                    return "📐 وحدة القياس\nكرتون / باكت / قطعة.\n• يُحوَّل للوحدة الأساسية عند الحفظ\n• يؤثر على السعر المقترح";
                if (n.Contains("category"))
                    return "🗂 فئة المنتج\nتصنيف المنتج.\n• يُستخدم في التقارير والفلترة\n• مثال: مشروبات، حلويات";
                if (n.Contains("pricecategory") || n.Contains("price") && n.Contains("cat"))
                    return "💰 فئة السعر\nنوع السعر المطبّق.\n• جملة الجملة: للموزعين\n• جملة: للمحلات\n• تجزئة: للمستهلك\n• يُحدّد السعر تلقائياً";
                if (n.Contains("paymenttype"))
                    return "💳 نوع الدفع\n• نقدي: يُسجَّل في الصندوق فوراً\n• آجل: يُسجَّل في الذمم\n• جزئي: جزء نقدي والباقي آجل";
                if (n.Contains("paymentmethod"))
                    return "🏦 طريقة الدفع\n• نقدي: حساب الصندوق (1110)\n• بنك/شيك: حساب البنك (1120)";
                if (n.Contains("reason"))
                    return "❓ سبب الإرجاع\nسبب إرجاع البضاعة.\n• يُسجَّل في تقارير المرتجعات";
                return "اختر من القائمة — يمكن الكتابة للبحث";
            }

            if (c is NumericUpDown)
            {
                if (n.Contains("quantity"))     return "🔢 الكمية\nعدد الوحدات.\n• بالوحدة المحددة\n• يتحقق من المخزون عند البيع\n• اضغط Enter للانتقال للتالي";
                if (n.Contains("unitprice"))    return "💲 سعر الوحدة\nسعر الوحدة الواحدة.\n• يُملأ تلقائياً من جدول الأسعار\n• الإجمالي = الكمية × السعر";
                if (n.Contains("total"))        return "🧮 الإجمالي\nيُحسب تلقائياً = مجموع البنود.\n• لا يمكن تعديله يدوياً";
                if (n.Contains("paid"))         return "💵 المبلغ المدفوع\nما دفعه العميل فعلياً.\n• الفرق = المتبقي على العميل\n• يُسجَّل في الصندوق أو البنك";
                if (n.Contains("discount"))     return "🏷 الخصم\nمبلغ الخصم على الفاتورة.\n• يُخصم من الإجمالي\n• يؤثر على الربح الصافي";
                if (n.Contains("minstock"))     return "⚠ الحد الأدنى للمخزون\nتنبيه عند الوصول لهذا الرقم.\n• يظهر في تقارير المخزون المنخفض\n• صفر = تعطيل التنبيه";
                if (n.Contains("profit") || n.Contains("profitpct"))
                    return "📈 نسبة العمولة\nنسبة الربح من عملية التسديد.\n• العمولة = النسبة × مبلغ السداد\n• تُضاف للربح الكلي\n• الافتراضي 2.5%";
                if (n.Contains("cost"))         return "💰 تكلفة الوحدة\nمن طبقة FIFO.\n• تتغير عند تعديل تكلفة الدفعة\n• تُستخدم لحساب COGS عند البيع";
                if (n.Contains("packs"))        return "📦 باكت / كرتون\nعدد الباكتات في الكرتون.\n• يُستخدم لتحويل الكميات\n• مثال: 12 باكت في الكرتون";
                return "أدخل القيمة العددية";
            }

            if (c is DateTimePicker)
            {
                if (n.Contains("expiry"))       return "📅 تاريخ انتهاء الصلاحية\nتنبيه تلقائي قبل 30 يوم.\n• يظهر في تقارير الدفعات القريبة من الانتهاء\n• اتركه غير محدد إذا لا يوجد تاريخ انتهاء";
                if (n.Contains("production"))   return "🏭 تاريخ الإنتاج\nتاريخ تصنيع المنتج. (اختياري)\n• يُستخدم في تتبع الدفعات";
                if (n.Contains("invoicedate") || n == "dtpinvoicedate")
                    return "📅 تاريخ الفاتورة\nالتاريخ الرسمي للفاتورة.\n• يجب أن يكون ضمن فترة محاسبية مفتوحة\n• يؤثر على حساب أعمار الديون";
                if (n.Contains("from") || n.Contains("start"))  return "📅 تاريخ البداية\nبداية الفترة الزمنية للبحث أو التقرير.";
                if (n.Contains("to")   || n.Contains("end"))    return "📅 تاريخ النهاية\nنهاية الفترة الزمنية للبحث أو التقرير.";
                if (n.Contains("payment") || n.Contains("voucher"))
                    return "📅 تاريخ الدفع\nالتاريخ الفعلي للدفع.\n• يُستخدم في تقارير التدفق النقدي";
                if (n.Contains("return"))       return "📅 تاريخ الإرجاع\nالتاريخ الفعلي لإرجاع البضاعة.";
                return "📅 اختر التاريخ\nانقر السهم لفتح التقويم\nأو اكتب بصيغة yyyy/MM/dd";
            }

            if (c is CheckBox)
            {
                if (n.Contains("active"))   return "✅ تفعيل / تعطيل\n• مُفعَّل: يظهر في القوائم\n• مُعطَّل: مخفي لكن محفوظ\n• لا يحذف البيانات";
                if (n.Contains("carton"))   return "📦 وحدة الكرتون\nتفعيل البيع بالكرتون.\n• يتطلب تحديد عدد الباكتات في الكرتون";
                if (n.Contains("pack"))     return "📦 وحدة الباكت\nتفعيل البيع بالباكت.\n• الوحدة الوسطى بين الكرتون والقطعة";
                if (n.Contains("piece"))    return "🔹 وحدة القطعة\nالوحدة الأساسية في النظام.\n• جميع الكميات تُخزَّن بالقطعة داخلياً";
                return !string.IsNullOrEmpty(lbl) ? lbl : null;
            }

            if (c is DataGridView)
            {
                if (n.Contains("items"))    return "📋 بنود الفاتورة\n• انقر لتحديد سطر\n• Del لحذف السطر\n• الإجمالي يُحسب تلقائياً";
                if (n.Contains("result"))   return "🔍 نتائج البحث\n• انقر مرتين للتفاصيل\n• ▼ لعرض بنود الفاتورة\n• ↩ لعرض المرتجعات\n• 💵 لعرض سندات السداد\n• 🏷 لعرض سندات الخصم";
                if (n.Contains("product"))  return "📦 قائمة المنتجات\n• أحمر: نفذ المخزون\n• أصفر: مخزون منخفض\n• ▼ لعرض الدفعات والتكاليف";
                if (n.Contains("batch") || n.Contains("layer"))
                    return "📦 دفعات المنتج (FIFO)\nكل سطر = عملية شراء منفصلة.\n• التكاليف مختلفة لأن كل شراء بسعر مختلف\n• البيع يستهلك من أقدم دفعة أولاً";
                return "انقر لتحديد — انقر مرتين للتفاصيل";
            }

            // ── Labels ────────────────────────────────────────────────────────
            if (c is Label)
            {
                if (n.Contains("remaining") || n.Contains("متبقي"))
                    return "💰 المبلغ المتبقي\nالفرق بين إجمالي الفاتورة والمبلغ المدفوع.\n• صفر = الفاتورة مسددة بالكامل\n• يُسجَّل في ذمم العملاء";
                if (n.Contains("stock") || n.Contains("مخزون"))
                    return "📦 المخزون المتاح\nالكمية المتوفرة حالياً في المخزن.\n• أحمر = نفذ المخزون\n• برتقالي = مخزون منخفض";
                if (n.Contains("balance") || n.Contains("رصيد"))
                    return "💳 رصيد العميل\nإجمالي المبالغ المستحقة على العميل.\n• يشمل جميع الفواتير غير المسددة";
                if (n.Contains("lastprice") || n.Contains("آخر سعر"))
                    return "📊 آخر سعر شراء\nآخر سعر تم شراء هذا المنتج به.\n• مرجع للتسعير الجديد";
                return null;
            }

            // ── TabPages ──────────────────────────────────────────────────────
            if (c is TabPage)
            {
                if (n.Contains("invoice") || lbl.Contains("فاتورة"))
                    return "📄 تبويب الفواتير\nيعرض قائمة الفواتير المرتبطة.";
                if (n.Contains("payment") || lbl.Contains("سداد") || lbl.Contains("دفع"))
                    return "💵 تبويب السداد\nيعرض سندات القبض والدفع.";
                if (n.Contains("return") || lbl.Contains("مرتجع"))
                    return "↩ تبويب المرتجعات\nيعرض سندات المرتجعات.";
                if (n.Contains("discount") || lbl.Contains("خصم"))
                    return "🏷 تبويب الخصومات\nيعرض سندات خصم السوق.";
                return null;
            }

            return null;
        }

        public static void SetTabOrderRightToLeft(Control container)
        {
            if (container == null) return;
            ApplyAutoTooltips(container as Form);
            ApplyEnglishCulture(container);
            var controls = GetTabOrderControlsSortedByPosition(container).ToList();
            for (int i = 0; i < controls.Count; i++)
            {
                try { controls[i].TabIndex = i; }
                catch { }
            }
        }

        private static IEnumerable<Control> GetTabOrderControls(Control parent)
        {
            var list = new List<Control>();
            foreach (Control c in parent.Controls)
            {
                if (c.CanFocus && (c is TextBox || c is ComboBox || c is NumericUpDown || c is DateTimePicker || c is Button || c is DataGridView))
                    list.Add(c);
                if (c.HasChildren)
                    list.AddRange(GetTabOrderControls(c));
            }
            return list;
        }

        private static IEnumerable<Control> GetTabOrderControlsSortedByPosition(Control parent)
        {
            var list = GetTabOrderControls(parent).ToList();
            bool rtl = parent.RightToLeft == RightToLeft.Yes;
            return list.OrderBy(c =>
            {
                var p = c.Parent;
                int x = c.Location.X + (p != null ? p.Location.X : 0);
                return rtl ? -x : x;
            }).ToList();
        }

        /// <summary>ربط زر الموافقة (OK) بزر Enter وزر الإلغاء (Cancel) بمفتاح Escape إن وُجدت.</summary>
        public static void SetAcceptCancelButtons(Form form, Button acceptButton = null, Button cancelButton = null)
        {
            if (form == null) return;
            if (acceptButton != null)
                form.AcceptButton = acceptButton;
            if (cancelButton != null)
                form.CancelButton = cancelButton;
        }
    }
}
