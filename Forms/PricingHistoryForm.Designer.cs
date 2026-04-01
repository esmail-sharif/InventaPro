using System.Drawing;
using System.Windows.Forms;

namespace InventaPro.Forms
{
    partial class PricingHistoryForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelTop;
        private Label lblTitle;
        private TableLayoutPanel tableInputRow1;
        private TableLayoutPanel tableInputRow2;
        private ComboBox cmbProduct;
        private ComboBox cmbUnit;
        private ComboBox cmbCategory;
        private NumericUpDown nudSalePrice;
        private DateTimePicker dtpEffective;
        private DateTimePicker dtpFrom;
        private DateTimePicker dtpTo;
        private Button btnLoad;
        private Button btnAdd;
        private Button btnActivate;
        private DataGridView dgv;
        private Label lblProduct;
        private Label lblUnit;
        private Label lblCategory;
        private Label lblSalePrice;
        private Label lblEffective;
        private Label lblFrom;
        private Label lblTo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tableInputRow1 = new System.Windows.Forms.TableLayoutPanel();
            this.lblProduct = new System.Windows.Forms.Label();
            this.cmbProduct = new System.Windows.Forms.ComboBox();
            this.lblUnit = new System.Windows.Forms.Label();
            this.cmbUnit = new System.Windows.Forms.ComboBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblSalePrice = new System.Windows.Forms.Label();
            this.nudSalePrice = new System.Windows.Forms.NumericUpDown();
            this.lblEffective = new System.Windows.Forms.Label();
            this.dtpEffective = new System.Windows.Forms.DateTimePicker();
            this.tableInputRow2 = new System.Windows.Forms.TableLayoutPanel();
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnActivate = new System.Windows.Forms.Button();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.panelTop.SuspendLayout();
            this.tableInputRow1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSalePrice)).BeginInit();
            this.tableInputRow2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1000, 50);
            this.panelTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1000, 50);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "سجل الأسعار";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tableInputRow1
            // 
            this.tableInputRow1.ColumnCount = 10;
            this.tableInputRow1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableInputRow1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 28F));
            this.tableInputRow1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableInputRow1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18F));
            this.tableInputRow1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableInputRow1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableInputRow1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableInputRow1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16F));
            this.tableInputRow1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableInputRow1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18F));
            this.tableInputRow1.Controls.Add(this.lblProduct, 0, 0);
            this.tableInputRow1.Controls.Add(this.cmbProduct, 1, 0);
            this.tableInputRow1.Controls.Add(this.lblUnit, 2, 0);
            this.tableInputRow1.Controls.Add(this.cmbUnit, 3, 0);
            this.tableInputRow1.Controls.Add(this.lblCategory, 4, 0);
            this.tableInputRow1.Controls.Add(this.cmbCategory, 5, 0);
            this.tableInputRow1.Controls.Add(this.lblSalePrice, 6, 0);
            this.tableInputRow1.Controls.Add(this.nudSalePrice, 7, 0);
            this.tableInputRow1.Controls.Add(this.lblEffective, 8, 0);
            this.tableInputRow1.Controls.Add(this.dtpEffective, 9, 0);
            this.tableInputRow1.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableInputRow1.Location = new System.Drawing.Point(0, 50);
            this.tableInputRow1.Name = "tableInputRow1";
            this.tableInputRow1.Padding = new System.Windows.Forms.Padding(8, 8, 8, 4);
            this.tableInputRow1.RowCount = 1;
            this.tableInputRow1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tableInputRow1.Size = new System.Drawing.Size(1000, 60);
            this.tableInputRow1.TabIndex = 1;
            // 
            // lblProduct
            // 
            this.lblProduct.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblProduct.AutoSize = true;
            this.lblProduct.Location = new System.Drawing.Point(942, 22);
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.Size = new System.Drawing.Size(47, 19);
            this.lblProduct.TabIndex = 0;
            this.lblProduct.Text = "المنتج:";
            // 
            // cmbProduct
            // 
            this.cmbProduct.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProduct.Location = new System.Drawing.Point(760, 11);
            this.cmbProduct.Name = "cmbProduct";
            this.cmbProduct.Size = new System.Drawing.Size(176, 25);
            this.cmbProduct.TabIndex = 1;
            // 
            // lblUnit
            // 
            this.lblUnit.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblUnit.AutoSize = true;
            this.lblUnit.Location = new System.Drawing.Point(704, 22);
            this.lblUnit.Name = "lblUnit";
            this.lblUnit.Size = new System.Drawing.Size(50, 19);
            this.lblUnit.TabIndex = 2;
            this.lblUnit.Text = "الوحدة:";
            // 
            // cmbUnit
            // 
            this.cmbUnit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUnit.Location = new System.Drawing.Point(587, 11);
            this.cmbUnit.Name = "cmbUnit";
            this.cmbUnit.Size = new System.Drawing.Size(111, 25);
            this.cmbUnit.TabIndex = 3;
            // 
            // lblCategory
            // 
            this.lblCategory.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new System.Drawing.Point(511, 22);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(70, 19);
            this.lblCategory.TabIndex = 4;
            this.lblCategory.Text = "فئة السعر:";
            // 
            // cmbCategory
            // 
            this.cmbCategory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Location = new System.Drawing.Point(381, 11);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(124, 25);
            this.cmbCategory.TabIndex = 5;
            // 
            // lblSalePrice
            // 
            this.lblSalePrice.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblSalePrice.AutoSize = true;
            this.lblSalePrice.Location = new System.Drawing.Point(328, 22);
            this.lblSalePrice.Name = "lblSalePrice";
            this.lblSalePrice.Size = new System.Drawing.Size(47, 19);
            this.lblSalePrice.TabIndex = 6;
            this.lblSalePrice.Text = "السعر:";
            // 
            // nudSalePrice
            // 
            this.nudSalePrice.DecimalPlaces = 2;
            this.nudSalePrice.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudSalePrice.Location = new System.Drawing.Point(224, 11);
            this.nudSalePrice.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudSalePrice.Name = "nudSalePrice";
            this.nudSalePrice.Size = new System.Drawing.Size(98, 25);
            this.nudSalePrice.TabIndex = 7;
            // 
            // lblEffective
            // 
            this.lblEffective.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblEffective.AutoSize = true;
            this.lblEffective.Location = new System.Drawing.Point(130, 22);
            this.lblEffective.Name = "lblEffective";
            this.lblEffective.Size = new System.Drawing.Size(88, 19);
            this.lblEffective.TabIndex = 8;
            this.lblEffective.Text = "تاريخ التفعيل:";
            // 
            // dtpEffective
            // 
            this.dtpEffective.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpEffective.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEffective.Location = new System.Drawing.Point(11, 11);
            this.dtpEffective.Name = "dtpEffective";
            this.dtpEffective.Size = new System.Drawing.Size(113, 25);
            this.dtpEffective.TabIndex = 9;
            this.dtpEffective.Value = new System.DateTime(2026, 3, 28, 0, 0, 0, 0);
            // 
            // tableInputRow2
            // 
            this.tableInputRow2.ColumnCount = 7;
            this.tableInputRow2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableInputRow2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18F));
            this.tableInputRow2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableInputRow2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18F));
            this.tableInputRow2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableInputRow2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22F));
            this.tableInputRow2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22F));
            this.tableInputRow2.Controls.Add(this.lblFrom, 0, 0);
            this.tableInputRow2.Controls.Add(this.dtpFrom, 1, 0);
            this.tableInputRow2.Controls.Add(this.lblTo, 2, 0);
            this.tableInputRow2.Controls.Add(this.dtpTo, 3, 0);
            this.tableInputRow2.Controls.Add(this.btnLoad, 4, 0);
            this.tableInputRow2.Controls.Add(this.btnAdd, 5, 0);
            this.tableInputRow2.Controls.Add(this.btnActivate, 6, 0);
            this.tableInputRow2.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableInputRow2.Location = new System.Drawing.Point(0, 110);
            this.tableInputRow2.Name = "tableInputRow2";
            this.tableInputRow2.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.tableInputRow2.RowCount = 1;
            this.tableInputRow2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 47F));
            this.tableInputRow2.Size = new System.Drawing.Size(1000, 55);
            this.tableInputRow2.TabIndex = 2;
            // 
            // lblFrom
            // 
            this.lblFrom.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblFrom.AutoSize = true;
            this.lblFrom.Location = new System.Drawing.Point(960, 18);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(29, 19);
            this.lblFrom.TabIndex = 0;
            this.lblFrom.Text = "من:";
            // 
            // dtpFrom
            // 
            this.dtpFrom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(797, 7);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(157, 25);
            this.dtpFrom.TabIndex = 1;
            this.dtpFrom.Value = new System.DateTime(2026, 2, 28, 0, 0, 0, 0);
            // 
            // lblTo
            // 
            this.lblTo.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblTo.AutoSize = true;
            this.lblTo.Location = new System.Drawing.Point(758, 18);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(33, 19);
            this.lblTo.TabIndex = 2;
            this.lblTo.Text = "إلى:";
            // 
            // dtpTo
            // 
            this.dtpTo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(595, 7);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(157, 25);
            this.dtpTo.TabIndex = 3;
            this.dtpTo.Value = new System.DateTime(2026, 3, 28, 0, 0, 0, 0);
            // 
            // btnLoad
            // 
            this.btnLoad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnLoad.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoad.ForeColor = System.Drawing.Color.White;
            this.btnLoad.Location = new System.Drawing.Point(413, 7);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(176, 41);
            this.btnLoad.TabIndex = 4;
            this.btnLoad.Text = "عرض السجل";
            this.btnLoad.UseVisualStyleBackColor = false;
            this.btnLoad.Click += new System.EventHandler(this.BtnLoad_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnAdd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(213, 7);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(194, 41);
            this.btnAdd.TabIndex = 5;
            this.btnAdd.Text = "إضافة إلى السجل";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.BtnAdd_Click);
            // 
            // btnActivate
            // 
            this.btnActivate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnActivate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnActivate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActivate.ForeColor = System.Drawing.Color.White;
            this.btnActivate.Location = new System.Drawing.Point(11, 7);
            this.btnActivate.Name = "btnActivate";
            this.btnActivate.Size = new System.Drawing.Size(196, 41);
            this.btnActivate.TabIndex = 6;
            this.btnActivate.Text = "تفعيل السعر";
            this.btnActivate.UseVisualStyleBackColor = false;
            this.btnActivate.Click += new System.EventHandler(this.BtnActivate_Click);
            // 
            // dgv
            // 
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv.Location = new System.Drawing.Point(0, 165);
            this.dgv.Name = "dgv";
            this.dgv.ReadOnly = true;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.Size = new System.Drawing.Size(1000, 485);
            this.dgv.TabIndex = 3;
            // 
            // PricingHistoryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.tableInputRow2);
            this.Controls.Add(this.tableInputRow1);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "PricingHistoryForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "إدارة سجل الأسعار";
            this.panelTop.ResumeLayout(false);
            this.tableInputRow1.ResumeLayout(false);
            this.tableInputRow1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSalePrice)).EndInit();
            this.tableInputRow2.ResumeLayout(false);
            this.tableInputRow2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
