namespace InventaPro.Forms
{
    partial class InventaProBaseForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.HeaderBarPanel = new System.Windows.Forms.Panel();
            this.lblBaseTitle = new System.Windows.Forms.Label();
            this.HeaderBarPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // HeaderBarPanel
            // 
            this.HeaderBarPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.HeaderBarPanel.Controls.Add(this.lblBaseTitle);
            this.HeaderBarPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.HeaderBarPanel.Location = new System.Drawing.Point(0, 0);
            this.HeaderBarPanel.Name = "HeaderBarPanel";
            this.HeaderBarPanel.Padding = new System.Windows.Forms.Padding(10);
            this.HeaderBarPanel.Size = new System.Drawing.Size(800, 50);
            this.HeaderBarPanel.TabIndex = 0;
            this.HeaderBarPanel.Visible = false; // جعله مخفياً افتراضياً لتجنب حجب العناصر
            // 
            // lblBaseTitle
            // 
            this.lblBaseTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBaseTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblBaseTitle.ForeColor = System.Drawing.Color.White;
            this.lblBaseTitle.Location = new System.Drawing.Point(10, 10);
            this.lblBaseTitle.Name = "lblBaseTitle";
            this.lblBaseTitle.Size = new System.Drawing.Size(780, 30);
            this.lblBaseTitle.TabIndex = 0;
            this.lblBaseTitle.Text = "Title";
            this.lblBaseTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // InventaProBaseForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.HeaderBarPanel);
            this.Name = "InventaProBaseForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.HeaderBarPanel.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout(); // إضافة PerformLayout لضمان ترتيب العناصر


        }

        #endregion

        protected System.Windows.Forms.Panel HeaderBarPanel;
        protected System.Windows.Forms.Label lblBaseTitle;
    }
}
