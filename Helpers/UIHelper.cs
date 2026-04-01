using System;
using System.Drawing;
using System.Windows.Forms;

namespace InventaPro.Helpers
{
    /// <summary>
    /// مساعد واجهة المستخدم
    /// يوفر دوال مساعدة لتحسين الواجهة البصرية
    /// </summary>
    public static class UIHelper
    {
        public static bool StylingEnabled = false;
        // ألوان النجاح والخطأ والتحذير (متوافقة مع FormDesignSpec)
        private static readonly Color SuccessColor = FormDesignSpec.ButtonSuccess;
        private static readonly Color ErrorColor = FormDesignSpec.ButtonDanger;
        private static readonly Color WarningColor = FormDesignSpec.ButtonWarning;
        private static readonly Color InfoColor = FormDesignSpec.ButtonPrimary;
        /// <summary>لون شريط عنوان النماذج (موحّد لجميع الشاشات)</summary>
        public static readonly Color HeaderPanelColor = FormDesignSpec.HeaderBackColor;
        /// <summary>خط النظام الموحّد للواجهات</summary>
        public static readonly Font UnifiedFont = FormDesignSpec.BodyFont;

        public static void ShowToast(Form owner, string message, bool isSuccess = true)
        {
            Form toast = new Form
            {
                Size = new Size(300, 60),
                FormBorderStyle = FormBorderStyle.None,
                StartPosition = FormStartPosition.Manual,
                BackColor = isSuccess ? Color.FromArgb(46, 204, 113) : Color.FromArgb(231, 76, 60),
                ShowInTaskbar = false,
                TopMost = true,
                Opacity = 0
            };

            Label lbl = new Label
            {
                Text = message,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                RightToLeft = RightToLeft.Yes
            };
            toast.Controls.Add(lbl);

            // تحديد الموقع (أسفل اليمين بالنسبة للنموذج الأب)
            Point location = owner.PointToScreen(new Point(owner.Width - toast.Width - 20, owner.Height - toast.Height - 50));
            toast.Location = location;

            Timer timer = new Timer { Interval = 10 };
            int step = 0;
            timer.Tick += (s, e) =>
            {
                step++;
                if (step <= 20) toast.Opacity += 0.05;
                else if (step > 150 && step <= 170) toast.Opacity -= 0.05;
                else if (step > 170) { toast.Close(); timer.Stop(); }
            };

            toast.Show();
            timer.Start();
        }

        /// <summary>
        /// عرض رسالة نجاح
        /// </summary>
        public static void ShowSuccess(string message, string title = "نجاح")
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// عرض رسالة خطأ
        /// </summary>
        public static void ShowError(string message, string title = "خطأ")
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>
        /// عرض رسالة تحذير
        /// </summary>
        public static void ShowWarning(string message, string title = "تحذير")
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        /// <summary>
        /// عرض رسالة معلومات
        /// </summary>
        public static void ShowInfo(string message, string title = "معلومات")
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// عرض رسالة تأكيد
        /// </summary>
        public static bool ShowConfirmation(string message, string title = "تأكيد")
        {
            var result = MessageBox.Show(message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            return result == DialogResult.Yes;
        }

        /// <summary>
        /// تطبيق ألوان متناوبة على DataGridView
        /// </summary>
        public static void ApplyAlternatingColors(DataGridView dgv, 
            Color? evenRowColor = null, 
            Color? oddRowColor = null)
        {
            if (!StylingEnabled) return;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = oddRowColor ?? FormDesignSpec.GridAltRowBackColor;
            dgv.RowsDefaultCellStyle.BackColor = evenRowColor ?? FormDesignSpec.GridRowBackColor;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = FormDesignSpec.GridHeaderBackColor;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = FormDesignSpec.GridHeaderForeColor;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font(FormDesignSpec.FontFamily, 9.5f, FontStyle.Bold);
            dgv.ColumnHeadersHeight = FormDesignSpec.GridHeaderHeight;
            if (dgv.RowTemplate != null)
                dgv.RowTemplate.Height = FormDesignSpec.GridRowHeight;
            dgv.DefaultCellStyle.SelectionBackColor = FormDesignSpec.GridSelectionBackColor;
            dgv.DefaultCellStyle.SelectionForeColor = FormDesignSpec.GridSelectionForeColor;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgv.BackgroundColor = FormDesignSpec.ContentPanelBackColor;
            dgv.GridColor = FormDesignSpec.GridBorderColor;
            AddGridRowHoverEffect(dgv);
        }

        /// <summary>تأثير تمرير المؤشر على صفوف الشبكة لتحسين القراءة</summary>
        private static void AddGridRowHoverEffect(DataGridView dgv)
        {
            dgv.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex >= 0 && !dgv.Rows[e.RowIndex].Selected)
                    dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = FormDesignSpec.GridHoverBackColor;
            };
            dgv.CellMouseLeave += (s, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    var row = dgv.Rows[e.RowIndex];
                    if (row.Selected) return;
                    row.DefaultCellStyle.BackColor = (e.RowIndex % 2 == 0)
                        ? FormDesignSpec.GridRowBackColor
                        : FormDesignSpec.GridAltRowBackColor;
                }
            };
        }

        /// <summary>
        /// تطبيق ألوان Dark Mode على DataGridView
        /// </summary>
        public static void ApplyDarkModeToDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.FromArgb(45, 45, 48);
            dgv.ForeColor = Color.White;
            dgv.GridColor = Color.FromArgb(62, 62, 66);
            
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(37, 37, 38);
            dgv.RowsDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48);
            dgv.RowsDefaultCellStyle.ForeColor = Color.White;
            
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(62, 62, 66);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font(dgv.Font, FontStyle.Bold);
            
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 122, 204);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
        }

        /// <summary>
        /// تحسين مظهر الأزرار
        /// </summary>
        public static void StyleButton(Button button, Color? backColor = null, Color? foreColor = null)
        {
            if (!StylingEnabled) return;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = backColor ?? FormDesignSpec.ButtonPrimary;
            button.ForeColor = foreColor ?? FormDesignSpec.ButtonForeColor;
            button.Cursor = Cursors.Hand;
            button.Font = new Font(FormDesignSpec.FontFamily, button.Font.Size, FontStyle.Bold);
            if (button.Height < FormDesignSpec.ButtonHeight)
                button.Height = FormDesignSpec.ButtonHeight;
            if (button.MinimumSize.Width == 0 && button.Width < FormDesignSpec.ButtonMinWidth && button.Text.Length <= 12)
                button.MinimumSize = new Size(FormDesignSpec.ButtonMinWidth, FormDesignSpec.ButtonHeight);
        }

        public static void ApplyModernGridStyle(DataGridView dgv)
        {
            if (!StylingEnabled) return;

            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 128, 185);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 40;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgv.RowTemplate.Height = 32;
            
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.RowHeadersVisible = false;
            dgv.GridColor = Color.FromArgb(230, 235, 245);
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AllowUserToResizeRows = false;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            // إضافة تأثير التظليل للصف عند مرور الماوس
            dgv.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                {
                    dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(235, 245, 251);
                }
            };
            dgv.CellMouseLeave += (s, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = (e.RowIndex % 2 == 0) ? dgv.DefaultCellStyle.BackColor : dgv.AlternatingRowsDefaultCellStyle.BackColor;
                }
            };
        }

        public static void StyleInputControl(Control ctrl)
        {
            if (!StylingEnabled) return;

            ctrl.Enter += (s, e) =>
            {
                if (ctrl is TextBox || ctrl is ComboBox || ctrl is NumericUpDown)
                {
                    ctrl.BackColor = Color.FromArgb(253, 254, 254);
                    if (ctrl.Parent is Panel p)
                    {
                        // محاكاة Border ملون عند التركيز إذا كان الحقل داخل لوحة
                        // p.BackColor = Color.FromArgb(52, 152, 219); 
                    }
                }
            };

            ctrl.Leave += (s, e) =>
            {
                ctrl.BackColor = Color.White;
            };
        }

        public static void ApplyFormGlobalStyles(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is TextBox || ctrl is ComboBox || ctrl is NumericUpDown || ctrl is DateTimePicker)
                {
                    StyleInputControl(ctrl);
                }
                
                if (ctrl is GroupBox gb)
                {
                    gb.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    gb.ForeColor = Color.FromArgb(44, 62, 80);
                }

                if (ctrl.HasChildren)
                {
                    ApplyFormGlobalStyles(ctrl);
                }
            }
        }

        public static void AddHoverEffect(Button btn)
        { 
            if (!StylingEnabled) return;

            Color originalColor = btn.BackColor;
            btn.MouseEnter += (s, e) => btn.BackColor = ControlPaint.Light(originalColor, 0.2f);
            btn.MouseLeave += (s, e) => btn.BackColor = originalColor;
        }

        public static void AddHoverEffect(Control ctrl, Color hoverColor)
        { 
            if (!StylingEnabled) return;

            Color originalColor = ctrl.BackColor;
            ctrl.MouseEnter += (s, e) => ctrl.BackColor = hoverColor;
            ctrl.MouseLeave += (s, e) => ctrl.BackColor = originalColor;
        }

        public static void StylePrimaryButton(Button btn)
        { 
            if (!StylingEnabled) return;
            btn.BackColor = Color.FromArgb(52, 152, 219);
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            AddHoverEffect(btn);
        }

        /// <summary>
        /// تحسين مظهر زر النجاح
        /// </summary>
        public static void StyleSuccessButton(Button button)
        { 
            if (!StylingEnabled) return;
            button.BackColor = Color.FromArgb(46, 204, 113);
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            AddHoverEffect(button);
        }

        /// <summary>
        /// تحسين مظهر زر الخطر
        /// </summary>
        public static void StyleDangerButton(Button button)
        { 
            if (!StylingEnabled) return;
            button.BackColor = Color.FromArgb(231, 76, 60);
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            AddHoverEffect(button);
        }

        /// <summary>
        /// تحسين مظهر زر التحذير
        /// </summary>
        public static void StyleWarningButton(Button button)
        {
            StyleButton(button, WarningColor, Color.White);
        }

        /// <summary>
        /// تحسين مظهر زر المعلومات
        /// </summary>
        public static void StyleInfoButton(Button button)
        { 
            if (!StylingEnabled) return;
            button.BackColor = Color.FromArgb(155, 89, 182);
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            AddHoverEffect(button);
        }

        /// <summary>
        /// إضافة تأثير Hover للزر
        /// </summary>
        public static void AddButtonHoverEffect(Button button)
        {
            if (!StylingEnabled) return;
            Color originalColor = button.BackColor;
            
            button.MouseEnter += (s, e) =>
            {
                button.BackColor = ControlPaint.Light(originalColor, 0.2f);
            };
            
            button.MouseLeave += (s, e) =>
            {
                button.BackColor = originalColor;
            };
        }

        /// <summary>
        /// تحسين مظهر TextBox
        /// </summary>
        public static void StyleTextBox(TextBox textBox)
        {
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.Font = new Font(textBox.Font.FontFamily, 10);
        }

        /// <summary>
        /// تمييز حقل مطلوب
        /// </summary>
        public static void MarkAsRequired(Control control, bool isRequired = true)
        {
            control.BackColor = isRequired ? FormDesignSpec.RequiredFieldHint : SystemColors.Window;
        }

        /// <summary>
        /// تمييز حقل بخطأ
        /// </summary>
        public static void MarkAsError(Control control, bool hasError = true)
        {
            control.BackColor = hasError ? FormDesignSpec.ErrorFieldHint : SystemColors.Window;
        }

        /// <summary>
        /// إضافة Tooltip لعنصر
        /// </summary>
        public static void AddTooltip(Control control, string text, ToolTip tooltip = null)
        {
            if (tooltip == null)
            {
                tooltip = new ToolTip();
                tooltip.AutoPopDelay = 5000;
                tooltip.InitialDelay = 500;
                tooltip.ReshowDelay = 100;
            }
            
            tooltip.SetToolTip(control, text);
        }

        /// <summary>
        /// تطبيق تنسيق موحد على النموذج
        /// </summary>
        public static void ApplyFormStyling(Form form)
        {
            ApplyUnifiedTheme(form);
        }

        /// <summary>
        /// تطبيق مظهر موحّد مرئي على كامل النموذج: خط، ألوان رؤوس، أزرار، شبكات، حقول.
        /// يستخدم FormDesignSpec لضمان عدم اختلاف تنسيق ومظهر الواجهات.
        /// </summary>
        public static void ApplyUnifiedTheme(Form form)
        {
            if (!StylingEnabled) return;
            if (form == null) return;
            form.Font = UnifiedFont;
            form.BackColor = FormDesignSpec.FormBackColor;

            foreach (Control control in GetAllControls(form))
            {
                if (control is Panel panel)
                {
                    if (panel.Dock == DockStyle.Top && panel.Height >= 40 && panel.Height <= 140)
                    {
                        panel.BackColor = FormDesignSpec.HeaderBackColor;
                        panel.Padding = new Padding(FormDesignSpec.PaddingPanel);
                        foreach (Control c in panel.Controls)
                        {
                            if (c is Label lbl)
                            {
                                lbl.ForeColor = FormDesignSpec.HeaderForeColor;
                                lbl.Font = FormDesignSpec.FormTitleFont;
                                lbl.BackColor = FormDesignSpec.HeaderBackColor;
                            }
                        }
                    }
                    else if (panel.BackColor == SystemColors.Control || panel.BackColor.ToArgb() == Color.WhiteSmoke.ToArgb() ||
                             (panel.Dock != DockStyle.None && panel.Dock != DockStyle.Top))
                    {
                        panel.BackColor = FormDesignSpec.ToolbarBackColor;
                    }
                }
                else if (control is Label lbl && lbl.Parent != null && lbl.Parent is Panel p && p.Dock == DockStyle.Top)
                {
                    lbl.ForeColor = FormDesignSpec.HeaderForeColor;
                    lbl.BackColor = FormDesignSpec.HeaderBackColor;
                    lbl.Font = FormDesignSpec.FormTitleFont;
                }
                else if (control is Label label)
                {
                    if (label.Parent is Panel pTitle && pTitle.Dock == DockStyle.Top && pTitle.Height >= 40 && pTitle.Height <= 140)
                        label.Font = FormDesignSpec.FormTitleFont;
                    else
                    {
                        label.Font = UnifiedFont;
                        label.ForeColor = FormDesignSpec.LabelForeColor;
                    }
                }
                else if (control is Button button)
                {
                    string t = (button.Text ?? "").Trim();
                    if (t.Contains("إغلاق") || t.Contains("إلغاء") || t.Contains("الغاء"))
                        StyleButton(button, FormDesignSpec.ButtonNeutral, FormDesignSpec.ButtonForeColor);
                    else if (t.Contains("حفظ") || t.Contains("تسجيل") || t.Contains("إضافة") || t.Contains("موافق"))
                        StyleSuccessButton(button);
                    else if (t.Contains("تصدير") || t.Contains("طباعة"))
                        StyleButton(button, FormDesignSpec.ButtonSecondary, FormDesignSpec.ButtonForeColor);
                    else if (t.Contains("حذف") || t.Contains("الغاء") && t.Length < 15)
                        StyleDangerButton(button);
                    else
                        StyleButton(button, InfoColor, FormDesignSpec.ButtonForeColor);
                    AddButtonHoverEffect(button);
                }
                else if (control is DataGridView dgv)
                {
                    ApplyAlternatingColors(dgv);
                    dgv.Font = UnifiedFont;
                    dgv.BackgroundColor = FormDesignSpec.ContentPanelBackColor;
                    dgv.GridColor = FormDesignSpec.GridBorderColor;
                }
                else if (control is TextBox textBox)
                {
                    textBox.Font = UnifiedFont;
                    textBox.BorderStyle = BorderStyle.FixedSingle;
                    textBox.BackColor = FormDesignSpec.ContentPanelBackColor;
                }
                else if (control is ComboBox cmb)
                {
                    cmb.Font = UnifiedFont;
                    cmb.BackColor = FormDesignSpec.ContentPanelBackColor;
                }
                else if (control is GroupBox grp)
                {
                    grp.Font = FormDesignSpec.SectionTitleFont;
                    grp.ForeColor = FormDesignSpec.LabelForeColor;
                    grp.BackColor = FormDesignSpec.ContentPanelBackColor;
                    FormUXHelper.ApplyCardStyle(grp);
                }
                else if (control is NumericUpDown nud)
                {
                    nud.Font = UnifiedFont;
                    nud.BackColor = FormDesignSpec.ContentPanelBackColor;
                }
                else if (control is DateTimePicker dtp)
                {
                    dtp.Font = UnifiedFont;
                    dtp.CalendarTitleBackColor = FormDesignSpec.HeaderBackColor;
                    dtp.CalendarTitleForeColor = FormDesignSpec.HeaderForeColor;
                }
                else if (control is TabControl tab)
                {
                    tab.Font = UnifiedFont;
                }
            }
        }

        /// <summary>
        /// الحصول على جميع العناصر في النموذج (بما في ذلك المتداخلة)
        /// </summary>
        private static System.Collections.Generic.IEnumerable<Control> GetAllControls(Control container)
        {
            var controls = new System.Collections.Generic.List<Control>();
            
            foreach (Control control in container.Controls)
            {
                controls.Add(control);
                controls.AddRange(GetAllControls(control));
            }
            
            return controls;
        }

        /// <summary>
        /// إنشاء ProgressBar مخصص
        /// </summary>
        public static ProgressBar CreateProgressBar(Control parent, int width = 300, int height = 20)
        {
            var progressBar = new ProgressBar
            {
                Width = width,
                Height = height,
                Style = ProgressBarStyle.Marquee,
                MarqueeAnimationSpeed = 30,
                Visible = false
            };
            
            // وضع في المنتصف
            progressBar.Left = (parent.Width - progressBar.Width) / 2;
            progressBar.Top = (parent.Height - progressBar.Height) / 2;
            
            parent.Controls.Add(progressBar);
            progressBar.BringToFront();
            
            return progressBar;
        }

        /// <summary>
        /// عرض/إخفاء ProgressBar
        /// </summary>
        public static void ShowProgress(ProgressBar progressBar, bool show = true)
        {
            if (progressBar != null)
            {
                progressBar.Visible = show;
            }
        }
    }
}
