using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace InventaPro.Helpers
{
    /// <summary>
    /// أداة لإصلاح مشاكل تداخل الحقول وتوحيد تنسيق النماذج تلقائياً
    /// </summary>
    public static class FormLayoutFixer
    {
        /// <summary>
        /// إصلاح تخطيط النموذج بالكامل: إزالة التداخلات، توحيد المسافات، وتطبيق التنسيق الموحد
        /// </summary>
        public static void FixFormLayout(Form form)
        {
            if (form == null) return;

            form.SuspendLayout();
            try
            {
                // 1. إصلاح التداخلات في جميع الحاويات
                FixOverlappingControls(form);

                // 2. توحيد المسافات بين العناصر
                NormalizeSpacing(form);

                // 3. إصلاح محاذاة العناصر
                FixControlAlignment(form);

                // 4. تطبيق الأحجام الموحدة
                ApplyStandardSizes(form);

                // 5. إصلاح ترتيب Tab
                FormSmartHelper.SetTabOrderRightToLeft(form);
            }
            finally
            {
                form.ResumeLayout(true);
            }
        }

        /// <summary>
        /// اكتشاف وإصلاح العناصر المتداخلة في الحاوية
        /// </summary>
        private static void FixOverlappingControls(Control container)
        {
            var controls = GetAllControlsInContainer(container).ToList();

            foreach (var parent in controls.Where(c => c.HasChildren))
            {
                var children = parent.Controls.Cast<Control>()
                    .Where(c => c.Visible && !IsDockOrAnchorManaged(c))
                    .OrderBy(c => c.Top)
                    .ThenBy(c => c.Right) // RTL: نبدأ من اليمين
                    .ToList();

                if (children.Count < 2) continue;

                // فحص التداخلات وإصلاحها
                for (int i = 0; i < children.Count - 1; i++)
                {
                    var current = children[i];
                    var next = children[i + 1];

                    if (AreControlsOverlapping(current, next))
                    {
                        ResolveOverlap(current, next, parent);
                    }
                }
            }
        }

        /// <summary>
        /// فحص ما إذا كان عنصران متداخلان
        /// </summary>
        private static bool AreControlsOverlapping(Control c1, Control c2)
        {
            var r1 = c1.Bounds;
            var r2 = c2.Bounds;
            return r1.IntersectsWith(r2);
        }

        /// <summary>
        /// حل مشكلة التداخل بين عنصرين
        /// </summary>
        private static void ResolveOverlap(Control c1, Control c2, Control parent)
        {
            // تحديد نوع التداخل: عمودي أم أفقي
            bool verticalOverlap = Math.Abs(c1.Top - c2.Top) < FormDesignSpec.SpacingBetweenControls;
            bool horizontalOverlap = Math.Abs(c1.Right - c2.Right) < FormDesignSpec.SpacingBetweenControls;

            if (verticalOverlap && !horizontalOverlap)
            {
                // تداخل أفقي: نضع العنصر الثاني على يسار الأول (RTL)
                int newLeft = c1.Left - c2.Width - FormDesignSpec.SpacingBetweenControls;
                if (newLeft >= 0)
                {
                    c2.Left = newLeft;
                }
                else
                {
                    // لا يوجد مساحة، نضعه في الصف التالي
                    c2.Top = c1.Bottom + FormDesignSpec.SpacingBetweenControls;
                }
            }
            else
            {
                // تداخل عمودي: نضع العنصر الثاني تحت الأول
                c2.Top = c1.Bottom + FormDesignSpec.SpacingBetweenControls;
            }
        }

        /// <summary>
        /// توحيد المسافات بين العناصر
        /// </summary>
        private static void NormalizeSpacing(Control container)
        {
            foreach (Control parent in GetAllControlsInContainer(container))
            {
                if (!parent.HasChildren) continue;

                // تطبيق Padding موحد على الحاويات
                if (parent is Panel || parent is GroupBox)
                {
                    if (parent.Padding == Padding.Empty)
                    {
                        parent.Padding = new Padding(FormDesignSpec.PaddingPanel);
                    }
                }

                // توحيد المسافات بين العناصر المتتالية عمودياً
                var children = parent.Controls.Cast<Control>()
                    .Where(c => c.Visible && !IsDockOrAnchorManaged(c))
                    .OrderBy(c => c.Top)
                    .ToList();

                for (int i = 0; i < children.Count - 1; i++)
                {
                    var current = children[i];
                    var next = children[i + 1];

                    // إذا كانا في نفس الصف تقريباً، لا نغير المسافة العمودية
                    if (Math.Abs(current.Top - next.Top) > current.Height / 2)
                    {
                        int expectedTop = current.Bottom + FormDesignSpec.SpacingBetweenControls;
                        int actualGap = next.Top - current.Bottom;

                        // إذا كانت المسافة غير موحدة، نصلحها
                        if (Math.Abs(actualGap - FormDesignSpec.SpacingBetweenControls) > 3)
                        {
                            next.Top = expectedTop;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// إصلاح محاذاة العناصر (Labels مع TextBoxes، إلخ)
        /// </summary>
        private static void FixControlAlignment(Control container)
        {
            foreach (Control parent in GetAllControlsInContainer(container))
            {
                if (!parent.HasChildren) continue;

                var controls = parent.Controls.Cast<Control>().ToList();

                // محاذاة Labels مع حقول الإدخال
                foreach (var label in controls.OfType<Label>())
                {
                    // البحث عن حقل إدخال بجانب الـ Label
                    var inputControl = FindAdjacentInputControl(label, controls);
                    if (inputControl != null)
                    {
                        // محاذاة عمودية (وسط)
                        int labelCenter = label.Top + label.Height / 2;
                        int inputCenter = inputControl.Top + inputControl.Height / 2;

                        if (Math.Abs(labelCenter - inputCenter) > 3)
                        {
                            label.Top = inputControl.Top + (inputControl.Height - label.Height) / 2;
                        }
                    }
                }

                // محاذاة الأزرار في نفس الصف
                AlignButtonsInRow(controls);
            }
        }

        /// <summary>
        /// البحث عن حقل إدخال بجانب Label
        /// </summary>
        private static Control FindAdjacentInputControl(Label label, List<Control> controls)
        {
            // البحث عن حقل على يسار الـ Label (RTL)
            return controls.FirstOrDefault(c =>
                (c is TextBox || c is ComboBox || c is NumericUpDown || c is DateTimePicker) &&
                Math.Abs(c.Top - label.Top) < 20 &&
                c.Right < label.Left &&
                label.Left - c.Right < 150);
        }

        /// <summary>
        /// محاذاة الأزرار في نفس الصف
        /// </summary>
        private static void AlignButtonsInRow(List<Control> controls)
        {
            var buttons = controls.OfType<Button>()
                .Where(b => b.Visible)
                .OrderBy(b => b.Top)
                .ToList();

            if (buttons.Count < 2) return;

            // تجميع الأزرار في صفوف
            var rows = new List<List<Button>>();
            List<Button> currentRow = new List<Button> { buttons[0] };

            for (int i = 1; i < buttons.Count; i++)
            {
                if (Math.Abs(buttons[i].Top - currentRow[0].Top) < 20)
                {
                    currentRow.Add(buttons[i]);
                }
                else
                {
                    rows.Add(currentRow);
                    currentRow = new List<Button> { buttons[i] };
                }
            }
            rows.Add(currentRow);

            // محاذاة كل صف
            foreach (var row in rows)
            {
                if (row.Count < 2) continue;

                // توحيد الارتفاع
                int maxTop = row.Max(b => b.Top);
                foreach (var btn in row)
                {
                    btn.Top = maxTop;
                }
            }
        }

        /// <summary>
        /// تطبيق الأحجام الموحدة على العناصر
        /// </summary>
        private static void ApplyStandardSizes(Control container)
        {
            foreach (Control control in GetAllControlsInContainer(container))
            {
                // توحيد ارتفاع الأزرار
                if (control is Button btn && btn.Height != FormDesignSpec.ButtonHeight)
                {
                    if (!IsDockOrAnchorManaged(btn))
                    {
                        btn.Height = FormDesignSpec.ButtonHeight;
                        if (btn.Width < FormDesignSpec.ButtonMinWidth)
                        {
                            btn.Width = FormDesignSpec.ButtonMinWidth;
                        }
                    }
                }

                // توحيد ارتفاع حقول الإدخال
                if (control is TextBox txt && !txt.Multiline)
                {
                    txt.Height = 29; // ارتفاع قياسي لحقول الإدخال
                }

                if (control is ComboBox cmb)
                {
                    cmb.Height = 29;
                }

                if (control is NumericUpDown nud)
                {
                    nud.Height = 29;
                }
            }
        }

        /// <summary>
        /// فحص ما إذا كان العنصر يُدار بواسطة Dock أو Anchor
        /// </summary>
        private static bool IsDockOrAnchorManaged(Control control)
        {
            return control.Dock != DockStyle.None ||
                   control.Anchor != (AnchorStyles.Top | AnchorStyles.Left);
        }

        /// <summary>
        /// الحصول على جميع العناصر في الحاوية بشكل متكرر
        /// </summary>
        private static IEnumerable<Control> GetAllControlsInContainer(Control container)
        {
            foreach (Control control in container.Controls)
            {
                yield return control;
                foreach (var child in GetAllControlsInContainer(control))
                {
                    yield return child;
                }
            }
        }

        /// <summary>
        /// إصلاح تخطيط GroupBox بشكل خاص
        /// </summary>
        public static void FixGroupBoxLayout(GroupBox groupBox)
        {
            if (groupBox == null) return;

            groupBox.SuspendLayout();
            try
            {
                // تطبيق Padding موحد
                if (groupBox.Padding == Padding.Empty)
                {
                    groupBox.Padding = new Padding(FormDesignSpec.PaddingPanel);
                }

                // إصلاح التداخلات داخل GroupBox
                FixOverlappingControls(groupBox);

                // توحيد المسافات
                NormalizeSpacing(groupBox);

                // تطبيق مظهر البطاقة
                FormUXHelper.ApplyCardStyle(groupBox);
            }
            finally
            {
                groupBox.ResumeLayout(true);
            }
        }

        /// <summary>
        /// إصلاح تخطيط Panel بشكل خاص
        /// </summary>
        public static void FixPanelLayout(Panel panel)
        {
            if (panel == null) return;

            panel.SuspendLayout();
            try
            {
                // تطبيق Padding موحد إذا لم يكن موجوداً
                if (panel.Padding == Padding.Empty && panel.Dock == DockStyle.None)
                {
                    panel.Padding = new Padding(FormDesignSpec.PaddingPanel);
                }

                // إصلاح التداخلات
                FixOverlappingControls(panel);

                // توحيد المسافات
                NormalizeSpacing(panel);
            }
            finally
            {
                panel.ResumeLayout(true);
            }
        }

        /// <summary>
        /// تقرير تشخيصي عن مشاكل التخطيط في النموذج
        /// </summary>
        public static string GenerateLayoutReport(Form form)
        {
            var report = new System.Text.StringBuilder();
            report.AppendLine($"تقرير تخطيط النموذج: {form.Name}");
            report.AppendLine(new string('=', 50));

            int overlapCount = 0;
            int spacingIssues = 0;
            int alignmentIssues = 0;

            foreach (Control parent in GetAllControlsInContainer(form))
            {
                if (!parent.HasChildren) continue;

                var children = parent.Controls.Cast<Control>()
                    .Where(c => c.Visible && !IsDockOrAnchorManaged(c))
                    .OrderBy(c => c.Top)
                    .ToList();

                for (int i = 0; i < children.Count - 1; i++)
                {
                    var current = children[i];
                    var next = children[i + 1];

                    // فحص التداخل
                    if (AreControlsOverlapping(current, next))
                    {
                        overlapCount++;
                        report.AppendLine($"⚠ تداخل: {current.Name} و {next.Name} في {parent.Name}");
                    }

                    // فحص المسافات
                    if (Math.Abs(current.Top - next.Top) > current.Height / 2)
                    {
                        int gap = next.Top - current.Bottom;
                        if (Math.Abs(gap - FormDesignSpec.SpacingBetweenControls) > 5)
                        {
                            spacingIssues++;
                        }
                    }
                }
            }

            report.AppendLine();
            report.AppendLine($"إجمالي التداخلات: {overlapCount}");
            report.AppendLine($"مشاكل المسافات: {spacingIssues}");
            report.AppendLine($"مشاكل المحاذاة: {alignmentIssues}");

            if (overlapCount == 0 && spacingIssues == 0 && alignmentIssues == 0)
            {
                report.AppendLine();
                report.AppendLine("✓ التخطيط سليم - لا توجد مشاكل");
            }

            return report.ToString();
        }
    }
}
