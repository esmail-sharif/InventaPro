using System.Drawing;
using System.Windows.Forms;

namespace InventaPro.Helpers
{
    public static class FormStyleDisabler
    {
        public static void RevertToSystemStyles(Form form)
        {
            if (form == null) return;
            foreach (Control c in GetAllControls(form))
            {
                if (c is Button b)
                {
                    b.FlatStyle = FlatStyle.Standard;
                    b.BackColor = SystemColors.Control;
                    b.ForeColor = SystemColors.ControlText;
                    b.Cursor = Cursors.Default;
                }
                else if (c is Panel p)
                {
                    p.BackColor = SystemColors.Control;
                    p.BorderStyle = BorderStyle.None;
                }
                else if (c is Label l)
                {
                    l.ForeColor = SystemColors.ControlText;
                    l.BackColor = SystemColors.Control;
                }
                else if (c is DataGridView dgv)
                {
                    dgv.EnableHeadersVisualStyles = true;
                    dgv.AlternatingRowsDefaultCellStyle.BackColor = SystemColors.Window;
                    dgv.RowsDefaultCellStyle.BackColor = SystemColors.Window;
                    dgv.DefaultCellStyle.SelectionBackColor = SystemColors.Highlight;
                    dgv.DefaultCellStyle.SelectionForeColor = SystemColors.HighlightText;
                    dgv.ColumnHeadersDefaultCellStyle.BackColor = SystemColors.Control;
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor = SystemColors.ControlText;
                    dgv.BackgroundColor = SystemColors.Window;
                    dgv.GridColor = SystemColors.ControlDark;
                    dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Raised;
                    dgv.CellBorderStyle = DataGridViewCellBorderStyle.Single;
                    dgv.BorderStyle = BorderStyle.Fixed3D;
                }
                else if (c is GroupBox g)
                {
                    g.BackColor = SystemColors.Control;
                    g.ForeColor = SystemColors.ControlText;
                }
                else if (c is TextBox tb)
                {
                    tb.BackColor = SystemColors.Window;
                    tb.BorderStyle = BorderStyle.Fixed3D;
                }
                else if (c is ComboBox cb)
                {
                    cb.BackColor = SystemColors.Window;
                }
            }
        }

        private static System.Collections.Generic.IEnumerable<Control> GetAllControls(Control container)
        {
            foreach (Control c in container.Controls)
            {
                yield return c;
                foreach (var child in GetAllControls(c))
                    yield return child;
            }
        }
    }
}
