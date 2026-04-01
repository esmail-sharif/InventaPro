namespace InventaPro.Forms
{
    using System.Windows.Forms;
    partial class CustomerPaymentForm : Form
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.cmbCustomer = new System.Windows.Forms.ComboBox();
            this.lblPendingInvoices = new System.Windows.Forms.Label();
            this.dgvPendingInvoices = new System.Windows.Forms.DataGridView();
            this.lblTotalRemaining = new System.Windows.Forms.Label();
            this.lblPaidAmount = new System.Windows.Forms.Label();
            this.nudPaidAmount = new System.Windows.Forms.NumericUpDown();
            this.lblPaymentMethod = new System.Windows.Forms.Label();
            this.cmbPaymentMethod = new System.Windows.Forms.ComboBox();
            this.lblPaymentDate = new System.Windows.Forms.Label();
            this.dtpPaymentDate = new System.Windows.Forms.DateTimePicker();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.lblDistribution = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblSupplierFilter = new System.Windows.Forms.Label();
            this.cmbSupplierFilter = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPendingInvoices)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPaidAmount)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(12, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblTitle.Size = new System.Drawing.Size(860, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "تسجيل دفعة من عميل";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCustomer
            // 
            this.lblCustomer.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblCustomer.Location = new System.Drawing.Point(9, 51);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblCustomer.Size = new System.Drawing.Size(83, 23);
            this.lblCustomer.TabIndex = 1;
            this.lblCustomer.Text = "العميل:";
            this.lblCustomer.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbCustomer — قابل للكتابة مع AutoComplete
            this.cmbCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.cmbCustomer.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCustomer.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCustomer.Font = new System.Drawing.Font("Tahoma", 10F);
            this.cmbCustomer.FormattingEnabled = true;
            this.cmbCustomer.Location = new System.Drawing.Point(118, 50);
            this.cmbCustomer.Name = "cmbCustomer";
            this.cmbCustomer.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbCustomer.Size = new System.Drawing.Size(360, 24);
            this.cmbCustomer.TabIndex = 2;
            this.cmbCustomer.SelectedIndexChanged += new System.EventHandler(this.cmbCustomer_SelectedIndexChanged);
            // 
            // lblSupplierFilter
            // 
            this.lblSupplierFilter.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblSupplierFilter.Location = new System.Drawing.Point(484, 51);
            this.lblSupplierFilter.Name = "lblSupplierFilter";
            this.lblSupplierFilter.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblSupplierFilter.Size = new System.Drawing.Size(100, 23);
            this.lblSupplierFilter.TabIndex = 17;
            this.lblSupplierFilter.Text = "فلترة بالشركة:";
            this.lblSupplierFilter.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbSupplierFilter — قابل للكتابة مع AutoComplete
            this.cmbSupplierFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.cmbSupplierFilter.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSupplierFilter.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSupplierFilter.Font = new System.Drawing.Font("Tahoma", 10F);
            this.cmbSupplierFilter.FormattingEnabled = true;
            this.cmbSupplierFilter.Location = new System.Drawing.Point(590, 50);
            this.cmbSupplierFilter.Name = "cmbSupplierFilter";
            this.cmbSupplierFilter.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbSupplierFilter.Size = new System.Drawing.Size(282, 24);
            this.cmbSupplierFilter.TabIndex = 18;
            this.cmbSupplierFilter.SelectedIndexChanged += new System.EventHandler(this.cmbSupplierFilter_SelectedIndexChanged);
            // 
            // lblPendingInvoices
            // 
            this.lblPendingInvoices.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblPendingInvoices.Location = new System.Drawing.Point(12, 90);
            this.lblPendingInvoices.Name = "lblPendingInvoices";
            this.lblPendingInvoices.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblPendingInvoices.Size = new System.Drawing.Size(134, 23);
            this.lblPendingInvoices.TabIndex = 3;
            this.lblPendingInvoices.Text = "الفواتير المعلقة:";
            this.lblPendingInvoices.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dgvPendingInvoices
            // 
            this.dgvPendingInvoices.AllowUserToAddRows = false;
            this.dgvPendingInvoices.AllowUserToDeleteRows = false;
            this.dgvPendingInvoices.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPendingInvoices.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPendingInvoices.Location = new System.Drawing.Point(12, 120);
            this.dgvPendingInvoices.Name = "dgvPendingInvoices";
            this.dgvPendingInvoices.ReadOnly = true;
            this.dgvPendingInvoices.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvPendingInvoices.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPendingInvoices.Size = new System.Drawing.Size(860, 200);
            this.dgvPendingInvoices.TabIndex = 4;
            // 
            // lblTotalRemaining
            // 
            this.lblTotalRemaining.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalRemaining.ForeColor = System.Drawing.Color.Red;
            this.lblTotalRemaining.Location = new System.Drawing.Point(12, 330);
            this.lblTotalRemaining.Name = "lblTotalRemaining";
            this.lblTotalRemaining.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblTotalRemaining.Size = new System.Drawing.Size(860, 23);
            this.lblTotalRemaining.TabIndex = 5;
            this.lblTotalRemaining.Text = "إجمالي المتبقي: 0";
            this.lblTotalRemaining.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblPaidAmount
            // 
            this.lblPaidAmount.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblPaidAmount.Location = new System.Drawing.Point(26, 369);
            this.lblPaidAmount.Name = "lblPaidAmount";
            this.lblPaidAmount.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblPaidAmount.Size = new System.Drawing.Size(108, 23);
            this.lblPaidAmount.TabIndex = 6;
            this.lblPaidAmount.Text = "المبلغ المدفوع:";
            this.lblPaidAmount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // nudPaidAmount
            // 
            this.nudPaidAmount.DecimalPlaces = 2;
            this.nudPaidAmount.Font = new System.Drawing.Font("Tahoma", 10F);
            this.nudPaidAmount.Location = new System.Drawing.Point(140, 369);
            this.nudPaidAmount.Maximum = new decimal(new int[] {
            999999999,
            0,
            0,
            0});
            this.nudPaidAmount.Name = "nudPaidAmount";
            this.nudPaidAmount.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.nudPaidAmount.Size = new System.Drawing.Size(190, 24);
            this.nudPaidAmount.TabIndex = 7;
            this.nudPaidAmount.ThousandsSeparator = true;
            this.nudPaidAmount.ValueChanged += new System.EventHandler(this.nudPaidAmount_ValueChanged);
            // 
            // lblPaymentMethod
            // 
            this.lblPaymentMethod.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblPaymentMethod.Location = new System.Drawing.Point(26, 409);
            this.lblPaymentMethod.Name = "lblPaymentMethod";
            this.lblPaymentMethod.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblPaymentMethod.Size = new System.Drawing.Size(108, 23);
            this.lblPaymentMethod.TabIndex = 8;
            this.lblPaymentMethod.Text = "طريقة الدفع:";
            this.lblPaymentMethod.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbPaymentMethod
            // 
            this.cmbPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaymentMethod.Font = new System.Drawing.Font("Tahoma", 10F);
            this.cmbPaymentMethod.FormattingEnabled = true;
            this.cmbPaymentMethod.Location = new System.Drawing.Point(140, 409);
            this.cmbPaymentMethod.Name = "cmbPaymentMethod";
            this.cmbPaymentMethod.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbPaymentMethod.Size = new System.Drawing.Size(190, 24);
            this.cmbPaymentMethod.TabIndex = 9;
            // 
            // lblPaymentDate
            // 
            this.lblPaymentDate.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblPaymentDate.Location = new System.Drawing.Point(26, 449);
            this.lblPaymentDate.Name = "lblPaymentDate";
            this.lblPaymentDate.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblPaymentDate.Size = new System.Drawing.Size(108, 23);
            this.lblPaymentDate.TabIndex = 10;
            this.lblPaymentDate.Text = "تاريخ الدفع:";
            this.lblPaymentDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dtpPaymentDate
            // 
            this.dtpPaymentDate.Font = new System.Drawing.Font("Tahoma", 10F);
            this.dtpPaymentDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpPaymentDate.Location = new System.Drawing.Point(140, 449);
            this.dtpPaymentDate.Name = "dtpPaymentDate";
            this.dtpPaymentDate.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dtpPaymentDate.RightToLeftLayout = true;
            this.dtpPaymentDate.Size = new System.Drawing.Size(190, 24);
            this.dtpPaymentDate.TabIndex = 11;
            // 
            // lblNotes
            // 
            this.lblNotes.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblNotes.Location = new System.Drawing.Point(26, 489);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblNotes.Size = new System.Drawing.Size(108, 23);
            this.lblNotes.TabIndex = 12;
            this.lblNotes.Text = "ملاحظات:";
            this.lblNotes.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtNotes
            // 
            this.txtNotes.Font = new System.Drawing.Font("Tahoma", 10F);
            this.txtNotes.Location = new System.Drawing.Point(140, 489);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtNotes.Size = new System.Drawing.Size(190, 60);
            this.txtNotes.TabIndex = 13;
            // 
            // lblDistribution
            // 
            this.lblDistribution.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblDistribution.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lblDistribution.Location = new System.Drawing.Point(368, 372);
            this.lblDistribution.Name = "lblDistribution";
            this.lblDistribution.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblDistribution.Size = new System.Drawing.Size(490, 180);
            this.lblDistribution.TabIndex = 14;
            this.lblDistribution.Text = "التوزيع: -";
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(518, 569);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(150, 40);
            this.btnSave.TabIndex = 15;
            this.btnSave.Text = "حفظ (F9)";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Gray;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Tahoma", 11F);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(708, 569);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(150, 40);
            this.btnClose.TabIndex = 16;
            this.btnClose.Text = "إغلاق (Esc)";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // CustomerPaymentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(884, 621);
            this.Controls.Add(this.cmbSupplierFilter);
            this.Controls.Add(this.lblSupplierFilter);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblDistribution);
            this.Controls.Add(this.txtNotes);
            this.Controls.Add(this.lblNotes);
            this.Controls.Add(this.dtpPaymentDate);
            this.Controls.Add(this.lblPaymentDate);
            this.Controls.Add(this.cmbPaymentMethod);
            this.Controls.Add(this.lblPaymentMethod);
            this.Controls.Add(this.nudPaidAmount);
            this.Controls.Add(this.lblPaidAmount);
            this.Controls.Add(this.lblTotalRemaining);
            this.Controls.Add(this.dgvPendingInvoices);
            this.Controls.Add(this.lblPendingInvoices);
            this.Controls.Add(this.cmbCustomer);
            this.Controls.Add(this.lblCustomer);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CustomerPaymentForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "تسجيل دفعة من عميل";
            this.Load += new System.EventHandler(this.CustomerPaymentForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPendingInvoices)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPaidAmount)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.ComboBox cmbCustomer;
        private System.Windows.Forms.Label lblPendingInvoices;
        private System.Windows.Forms.DataGridView dgvPendingInvoices;
        private System.Windows.Forms.Label lblTotalRemaining;
        private System.Windows.Forms.Label lblPaidAmount;
        private System.Windows.Forms.NumericUpDown nudPaidAmount;
        private System.Windows.Forms.Label lblPaymentMethod;
        private System.Windows.Forms.ComboBox cmbPaymentMethod;
        private System.Windows.Forms.Label lblPaymentDate;
        private System.Windows.Forms.DateTimePicker dtpPaymentDate;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Label lblDistribution;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblSupplierFilter;
        private System.Windows.Forms.ComboBox cmbSupplierFilter;
    }
}
