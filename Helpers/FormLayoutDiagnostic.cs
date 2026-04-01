using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

namespace InventaPro.Helpers
{
    /// <summary>
    /// أداة تشخيصية لفحص وإصلاح جميع نماذج المشروع
    /// </summary>
    public static class FormLayoutDiagnostic
    {
        /// <summary>
        /// فحص جميع النماذج في المشروع وإنشاء تقرير شامل
        /// </summary>
        public static string ScanAllForms()
        {
            var report = new StringBuilder();
            report.AppendLine("═══════════════════════════════════════════════════");
            report.AppendLine("    تقرير فحص تخطيط النماذج - InventaPro");
            report.AppendLine("═══════════════════════════════════════════════════");
            report.AppendLine($"التاريخ: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            report.AppendLine();

            var assembly = Assembly.GetExecutingAssembly();
            var formTypes = assembly.GetTypes()
                .Where(t => t.IsSubclassOf(typeof(Form)) && !t.IsAbstract)
                .OrderBy(t => t.Name)
                .ToList();

            report.AppendLine($"عدد النماذج المكتشفة: {formTypes.Count}");
            report.AppendLine();

            int totalOverlaps = 0;
            int totalSpacingIssues = 0;
            int formsWithIssues = 0;

            foreach (var formType in formTypes)
            {
                try
                {
                    // محاولة إنشاء نسخة من النموذج
                    var form = Activator.CreateInstance(formType) as Form;
                    if (form == null) continue;

                    var formReport = AnalyzeForm(form);
                    
                    if (formReport.OverlapCount > 0 || formReport.SpacingIssues > 0)
                    {
                        formsWithIssues++;
                        totalOverlaps += formReport.OverlapCount;
                        totalSpacingIssues += formReport.SpacingIssues;

                        report.AppendLine($"▼ {formType.Name}");
                        report.AppendLine($"   التداخلات: {formReport.OverlapCount}");
                        report.AppendLine($"   مشاكل المسافات: {formReport.SpacingIssues}");
                        
                        if (formReport.Issues.Count > 0)
                        {
                            foreach (var issue in formReport.Issues.Take(5)) // أول 5 مشاكل فقط
                            {
                                report.AppendLine($"   • {issue}");
                            }
                            if (formReport.Issues.Count > 5)
                            {
                                report.AppendLine($"   ... و {formReport.Issues.Count - 5} مشكلة أخرى");
                            }
                        }
                        report.AppendLine();
                    }

                    form.Dispose();
                }
                catch (Exception ex)
                {
                    report.AppendLine($"✗ {formType.Name}: خطأ في التحليل - {ex.Message}");
                    report.AppendLine();
                }
            }

            report.AppendLine("═══════════════════════════════════════════════════");
            report.AppendLine("                    الملخص");
            report.AppendLine("═══════════════════════════════════════════════════");
            report.AppendLine($"النماذج التي تحتوي على مشاكل: {formsWithIssues} من {formTypes.Count}");
            report.AppendLine($"إجمالي التداخلات: {totalOverlaps}");
            report.AppendLine($"إجمالي مشاكل المسافات: {totalSpacingIssues}");
            report.AppendLine();

            if (formsWithIssues == 0)
            {
                report.AppendLine("✓ جميع النماذج سليمة - لا توجد مشاكل في التخطيط");
            }
            else
            {
                report.AppendLine($"⚠ يُنصح بتطبيق FormLayoutFixer على النماذج المذكورة");
            }

            return report.ToString();
        }

        /// <summary>
        /// تحليل نموذج واحد
        /// </summary>
        private static FormAnalysisReport AnalyzeForm(Form form)
        {
            var report = new FormAnalysisReport { FormName = form.Name };

            foreach (Control parent in GetAllControls(form))
            {
                if (!parent.HasChildren) continue;

                var children = parent.Controls.Cast<Control>()
                    .Where(c => c.Visible && !IsDockOrAnchorManaged(c))
                    .OrderBy(c => c.Top)
                    .ThenBy(c => c.Right)
                    .ToList();

                for (int i = 0; i < children.Count - 1; i++)
                {
                    var current = children[i];
                    var next = children[i + 1];

                    // فحص التداخل
                    if (AreControlsOverlapping(current, next))
                    {
                        report.OverlapCount++;
                        report.Issues.Add($"تداخل: {current.Name} ({current.GetType().Name}) و {next.Name} ({next.GetType().Name})");
                    }

                    // فحص المسافات
                    if (Math.Abs(current.Top - next.Top) > current.Height / 2)
                    {
                        int gap = next.Top - current.Bottom;
                        if (gap < 0)
                        {
                            report.OverlapCount++;
                        }
                        else if (Math.Abs(gap - FormDesignSpec.SpacingBetweenControls) > 5)
                        {
                            report.SpacingIssues++;
                        }
                    }
                }
            }

            return report;
        }

        /// <summary>
        /// إصلاح جميع النماذج في المشروع (استخدام حذر!)
        /// </summary>
        public static string FixAllForms()
        {
            var report = new StringBuilder();
            report.AppendLine("═══════════════════════════════════════════════════");
            report.AppendLine("    تقرير إصلاح تخطيط النماذج - InventaPro");
            report.AppendLine("═══════════════════════════════════════════════════");
            report.AppendLine($"التاريخ: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            report.AppendLine();

            var assembly = Assembly.GetExecutingAssembly();
            var formTypes = assembly.GetTypes()
                .Where(t => t.IsSubclassOf(typeof(Form)) && !t.IsAbstract)
                .OrderBy(t => t.Name)
                .ToList();

            int fixedCount = 0;
            int errorCount = 0;

            foreach (var formType in formTypes)
            {
                try
                {
                    var form = Activator.CreateInstance(formType) as Form;
                    if (form == null) continue;

                    var beforeReport = AnalyzeForm(form);
                    
                    if (beforeReport.OverlapCount > 0 || beforeReport.SpacingIssues > 0)
                    {
                        // تطبيق الإصلاح
                        FormLayoutFixer.FixFormLayout(form);
                        
                        var afterReport = AnalyzeForm(form);
                        
                        report.AppendLine($"✓ {formType.Name}");
                        report.AppendLine($"   قبل: {beforeReport.OverlapCount} تداخل، {beforeReport.SpacingIssues} مشكلة مسافات");
                        report.AppendLine($"   بعد: {afterReport.OverlapCount} تداخل، {afterReport.SpacingIssues} مشكلة مسافات");
                        report.AppendLine();
                        
                        fixedCount++;
                    }

                    form.Dispose();
                }
                catch (Exception ex)
                {
                    report.AppendLine($"✗ {formType.Name}: خطأ - {ex.Message}");
                    report.AppendLine();
                    errorCount++;
                }
            }

            report.AppendLine("═══════════════════════════════════════════════════");
            report.AppendLine($"تم إصلاح: {fixedCount} نموذج");
            report.AppendLine($"أخطاء: {errorCount}");
            report.AppendLine("═══════════════════════════════════════════════════");

            return report.ToString();
        }

        /// <summary>
        /// حفظ التقرير في ملف
        /// </summary>
        public static void SaveReportToFile(string report, string filename = "FormLayoutReport.txt")
        {
            try
            {
                string path = Path.Combine(Application.StartupPath, filename);
                File.WriteAllText(path, report, Encoding.UTF8);
                MessageBox.Show($"تم حفظ التقرير في:\n{path}", "تم الحفظ", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في حفظ التقرير: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static bool AreControlsOverlapping(Control c1, Control c2)
        {
            return c1.Bounds.IntersectsWith(c2.Bounds);
        }

        private static bool IsDockOrAnchorManaged(Control control)
        {
            return control.Dock != DockStyle.None ||
                   control.Anchor != (AnchorStyles.Top | AnchorStyles.Left);
        }

        private static IEnumerable<Control> GetAllControls(Control container)
        {
            foreach (Control control in container.Controls)
            {
                yield return control;
                foreach (var child in GetAllControls(control))
                {
                    yield return child;
                }
            }
        }

        private class FormAnalysisReport
        {
            public string FormName { get; set; }
            public int OverlapCount { get; set; }
            public int SpacingIssues { get; set; }
            public List<string> Issues { get; set; } = new List<string>();
        }
    }
}
