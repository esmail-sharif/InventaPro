namespace InventaPro.Forms
{
    partial class SalesInvoiceSearchForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlSearch           = new System.Windows.Forms.Panel();
            this.lblSearchType       = new System.Windows.Forms.Label();
            this.cmbSearchType       = new System.Windows.Forms.ComboBox();
            this.lblSearch           = new System.Windows.Forms.Label();
            this.txtSearch           = new System.Windows.Forms.TextBox();
            this.lblCustomer         = new System.Windows.Forms.Label();
            this.cmbCustomer         = new System.Windows.Forms.ComboBox();
            this.lblSupplier         = new System.Windows.Forms.Label();
            this.cmbSupplier         = new System.Windows.Forms.ComboBox();
            this.lblPaymentStatus    = new System.Windows.Forms.Label();
            this.cmbPaymentStatus    = new System.Windows.Forms.ComboBox();
            this.lblFromDate         = new System.Windows.Forms.Label();
            this.dtpFromDate         = new System.Windows.Forms.DateTimePicker();
            this.lblToDate           = new System.Windows.Forms.Label();
            this.dtpToDate           = new System.Windows.Forms.DateTimePicker();
            this.btnReset            = new System.Windows.Forms.Button();
            this.btnSearch           = new System.Windows.Forms.Button();
            this.dgvResults          = new System.Windows.Forms.DataGridView();
            this.lblSummary          = new System.Windows.Forms.Label();
            this.pnlPagination       = new System.Windows.Forms.Panel();
            this.cmbPageSize         = new System.Windows.Forms.ComboBox();
            this.lblPageInfo         = new System.Windows.Forms.Label();
            this.btnFirstPage        = new System.Windows.Forms.Button();
            this.btnPreviousPage     = new System.Windows.Forms.Button();
            this.btnNextPage         = new System.Windows.Forms.Button();
            this.btnLastPage         = new System.Windows.Forms.Button();
            this.pnlActions          = new System.Windows.Forms.Panel();
            this.btnViewDetails      = new System.Windows.Forms.Button();
            this.btnRegisterPayment  = new System.Windows.Forms.Button();
            this.btnReturn           = new System.Windows.Forms.Button();
            this.btnPrint            = new System.Windows.Forms.Button();
            this.btnExport           = new System.Windows.Forms.Button();
            this.btnClose            = new System.Windows.Forms.Button();
            this.btnPaymentVouchers  = new System.Windows.Forms.Button();
            this.btnDiscountVouchers = new System.Windows.Forms.Button();

            this.pnlSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).BeginInit();
            this.pnlPagination.SuspendLayout();
            this.pnlActions.SuspendLayout();
            this.SuspendLayout();

            // ── pnlSearch ────────────────────────────────────────────────────
            this.pnlSearch.BackColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.pnlSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSearch.Controls.Add(this.lblSearchType);
            this.pnlSearch.Controls.Add(this.cmbSearchType);
            this.pnlSearch.Controls.Add(this.lblSearch);
            this.pnlSearch.Controls.Add(this.txtSearch);
            this.pnlSearch.Controls.Add(this.lblCustomer);
            this.pnlSearch.Controls.Add(this.cmbCustomer);
            this.pnlSearch.Controls.Add(this.lblSupplier);
            this.pnlSearch.Controls.Add(this.cmbSupplier);
            this.pnlSearch.Controls.Add(this.lblPaymentStatus);
            this.pnlSearch.Controls.Add(this.cmbPaymentStatus);
            this.pnlSearch.Controls.Add(this.lblFromDate);
            this.pnlSearch.Controls.Add(this.dtpFromDate);
            this.pnlSearch.Controls.Add(this.lblToDate);
            this.pnlSearch.Controls.Add(this.dtpToDate);
            this.pnlSearch.Controls.Add(this.btnReset);
            this.pnlSearch.Controls.Add(this.btnSearch);
            this.pnlSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSearch.Height = 110;
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Padding = new System.Windows.Forms.Padding(8);
            this.pnlSearch.TabIndex = 0;

            // Row 1 — نوع البحث + نص البحث + العميل + الشركة
            // lblSearchType
            this.lblSearchType.AutoSize = true;
            this.lblSearchType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSearchType.Location = new System.Drawing.Point(1060, 14);
            this.lblSearchType.Name = "lblSearchType";
            this.lblSearchType.TabIndex = 0;
            this.lblSearchType.Text = "نوع البحث:";

            this.cmbSearchType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSearchType.Location = new System.Drawing.Point(900, 12);
            this.cmbSearchType.Name = "cmbSearchType";
            this.cmbSearchType.Size = new System.Drawing.Size(150, 24);
            this.cmbSearchType.TabIndex = 1;

            // lblSearch
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSearch.Location = new System.Drawing.Point(820, 14);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.TabIndex = 2;
            this.lblSearch.Text = "بحث:";

            this.txtSearch.Location = new System.Drawing.Point(620, 12);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(190, 24);
            this.txtSearch.TabIndex = 3;

            // lblCustomer
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCustomer.Location = new System.Drawing.Point(560, 14);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.TabIndex = 4;
            this.lblCustomer.Text = "العميل:";

            this.cmbCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCustomer.Location = new System.Drawing.Point(360, 12);
            // cmbCustomer — قابل للكتابة مع AutoComplete
            this.cmbCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.cmbCustomer.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCustomer.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCustomer.Name = "cmbCustomer";
            this.cmbCustomer.Size = new System.Drawing.Size(190, 24);
            this.cmbCustomer.TabIndex = 5;

            // lblSupplier
            this.lblSupplier.AutoSize = true;
            this.lblSupplier.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSupplier.Location = new System.Drawing.Point(300, 14);
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.TabIndex = 6;
            this.lblSupplier.Text = "الشركة:";

            // cmbSupplier — قابل للكتابة مع AutoComplete
            this.cmbSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.cmbSupplier.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSupplier.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSupplier.Location = new System.Drawing.Point(100, 12);
            this.cmbSupplier.Name = "cmbSupplier";
            this.cmbSupplier.Size = new System.Drawing.Size(190, 24);
            this.cmbSupplier.TabIndex = 7;

            // Row 2 — حالة الدفع + من تاريخ + إلى تاريخ + إعادة تعيين
            // lblPaymentStatus
            this.lblPaymentStatus.AutoSize = true;
            this.lblPaymentStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPaymentStatus.Location = new System.Drawing.Point(1060, 52);
            this.lblPaymentStatus.Name = "lblPaymentStatus";
            this.lblPaymentStatus.TabIndex = 8;
            this.lblPaymentStatus.Text = "حالة الدفع:";

            this.cmbPaymentStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaymentStatus.Location = new System.Drawing.Point(900, 50);
            this.cmbPaymentStatus.Name = "cmbPaymentStatus";
            this.cmbPaymentStatus.Size = new System.Drawing.Size(150, 24);
            this.cmbPaymentStatus.TabIndex = 9;

            // lblFromDate
            this.lblFromDate.AutoSize = true;
            this.lblFromDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFromDate.Location = new System.Drawing.Point(820, 52);
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.TabIndex = 10;
            this.lblFromDate.Text = "من تاريخ:";

            this.dtpFromDate.Checked = false;
            this.dtpFromDate.Location = new System.Drawing.Point(640, 50);
            this.dtpFromDate.Name = "dtpFromDate";
            this.dtpFromDate.RightToLeftLayout = true;
            this.dtpFromDate.ShowCheckBox = true;
            this.dtpFromDate.Size = new System.Drawing.Size(170, 24);
            this.dtpFromDate.TabIndex = 11;

            // lblToDate
            this.lblToDate.AutoSize = true;
            this.lblToDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblToDate.Location = new System.Drawing.Point(580, 52);
            this.lblToDate.Name = "lblToDate";
            this.lblToDate.TabIndex = 12;
            this.lblToDate.Text = "إلى تاريخ:";

            this.dtpToDate.Checked = false;
            this.dtpToDate.Location = new System.Drawing.Point(400, 50);
            this.dtpToDate.Name = "dtpToDate";
            this.dtpToDate.RightToLeftLayout = true;
            this.dtpToDate.ShowCheckBox = true;
            this.dtpToDate.Size = new System.Drawing.Size(170, 24);
            this.dtpToDate.TabIndex = 13;

            // btnReset
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(149, 165, 166);
            this.btnReset.FlatAppearance.BorderSize = 0;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.Location = new System.Drawing.Point(100, 50);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(110, 28);
            this.btnReset.TabIndex = 14;
            this.btnReset.Text = "🔄 إعادة تعيين";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);

            // btnSearch — مخفي، يُستخدم برمجياً فقط
            this.btnSearch.Location = new System.Drawing.Point(-200, 50);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(1, 1);
            this.btnSearch.TabIndex = 15;
            this.btnSearch.Visible = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            // ── dgvResults ───────────────────────────────────────────────────
            this.dgvResults.AllowUserToAddRows = false;
            this.dgvResults.AllowUserToDeleteRows = false;
            this.dgvResults.BackgroundColor = System.Drawing.Color.White;
            this.dgvResults.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvResults.MultiSelect = false;
            this.dgvResults.Name = "dgvResults";
            this.dgvResults.ReadOnly = true;
            this.dgvResults.RowHeadersVisible = false;
            this.dgvResults.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvResults.TabIndex = 1;
            this.dgvResults.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvResults_CellDoubleClick);

            // ── lblSummary ───────────────────────────────────────────────────
            this.lblSummary.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
            this.lblSummary.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblSummary.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSummary.Height = 28;
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblSummary.TabIndex = 2;
            this.lblSummary.Text = "لا توجد نتائج";
            this.lblSummary.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblSummary.Click += new System.EventHandler(this.lblSummary_Click);

            // ── pnlPagination ────────────────────────────────────────────────
            this.pnlPagination.BackColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.pnlPagination.Controls.Add(this.cmbPageSize);
            this.pnlPagination.Controls.Add(this.lblPageInfo);
            this.pnlPagination.Controls.Add(this.btnFirstPage);
            this.pnlPagination.Controls.Add(this.btnPreviousPage);
            this.pnlPagination.Controls.Add(this.btnNextPage);
            this.pnlPagination.Controls.Add(this.btnLastPage);
            this.pnlPagination.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlPagination.Height = 40;
            this.pnlPagination.Name = "pnlPagination";
            this.pnlPagination.TabIndex = 3;

            this.cmbPageSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPageSize.Location = new System.Drawing.Point(8, 8);
            this.cmbPageSize.Name = "cmbPageSize";
            this.cmbPageSize.Size = new System.Drawing.Size(70, 24);
            this.cmbPageSize.TabIndex = 0;

            this.lblPageInfo.Location = new System.Drawing.Point(90, 10);
            this.lblPageInfo.Name = "lblPageInfo";
            this.lblPageInfo.Size = new System.Drawing.Size(300, 22);
            this.lblPageInfo.TabIndex = 1;
            this.lblPageInfo.Text = "الصفحة 0 من 0";
            this.lblPageInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.btnFirstPage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFirstPage.Location = new System.Drawing.Point(850, 6);
            this.btnFirstPage.Name = "btnFirstPage";
            this.btnFirstPage.Size = new System.Drawing.Size(80, 28);
            this.btnFirstPage.TabIndex = 2;
            this.btnFirstPage.Text = "<< الأولى";
            this.btnFirstPage.Click += new System.EventHandler(this.btnFirstPage_Click);

            this.btnPreviousPage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPreviousPage.Location = new System.Drawing.Point(940, 6);
            this.btnPreviousPage.Name = "btnPreviousPage";
            this.btnPreviousPage.Size = new System.Drawing.Size(80, 28);
            this.btnPreviousPage.TabIndex = 3;
            this.btnPreviousPage.Text = "< السابقة";
            this.btnPreviousPage.Click += new System.EventHandler(this.btnPreviousPage_Click);

            this.btnNextPage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNextPage.Location = new System.Drawing.Point(750, 6);
            this.btnNextPage.Name = "btnNextPage";
            this.btnNextPage.Size = new System.Drawing.Size(80, 28);
            this.btnNextPage.TabIndex = 4;
            this.btnNextPage.Text = "التالية >";
            this.btnNextPage.Click += new System.EventHandler(this.btnNextPage_Click);

            this.btnLastPage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLastPage.Location = new System.Drawing.Point(660, 6);
            this.btnLastPage.Name = "btnLastPage";
            this.btnLastPage.Size = new System.Drawing.Size(80, 28);
            this.btnLastPage.TabIndex = 5;
            this.btnLastPage.Text = "الأخيرة >>";
            this.btnLastPage.Click += new System.EventHandler(this.btnLastPage_Click);

            // ── pnlActions ───────────────────────────────────────────────────
            this.pnlActions.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
            this.pnlActions.Controls.Add(this.btnClose);
            this.pnlActions.Controls.Add(this.btnExport);
            this.pnlActions.Controls.Add(this.btnPrint);
            this.pnlActions.Controls.Add(this.btnReturn);
            this.pnlActions.Controls.Add(this.btnRegisterPayment);
            this.pnlActions.Controls.Add(this.btnViewDetails);
            this.pnlActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlActions.Height = 46;
            this.pnlActions.Name = "pnlActions";
            this.pnlActions.TabIndex = 4;

            this.btnViewDetails.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnViewDetails.FlatAppearance.BorderSize = 0;
            this.btnViewDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewDetails.ForeColor = System.Drawing.Color.White;
            this.btnViewDetails.Location = new System.Drawing.Point(1060, 8);
            this.btnViewDetails.Name = "btnViewDetails";
            this.btnViewDetails.Size = new System.Drawing.Size(110, 30);
            this.btnViewDetails.TabIndex = 0;
            this.btnViewDetails.Text = "🔍 التفاصيل (F1)";
            this.btnViewDetails.UseVisualStyleBackColor = false;
            this.btnViewDetails.Click += new System.EventHandler(this.btnViewDetails_Click);

            this.btnRegisterPayment.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
            this.btnRegisterPayment.FlatAppearance.BorderSize = 0;
            this.btnRegisterPayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegisterPayment.ForeColor = System.Drawing.Color.White;
            this.btnRegisterPayment.Location = new System.Drawing.Point(940, 8);
            this.btnRegisterPayment.Name = "btnRegisterPayment";
            this.btnRegisterPayment.Size = new System.Drawing.Size(110, 30);
            this.btnRegisterPayment.TabIndex = 1;
            this.btnRegisterPayment.Text = "💵 تسجيل دفع (F3)";
            this.btnRegisterPayment.UseVisualStyleBackColor = false;
            this.btnRegisterPayment.Click += new System.EventHandler(this.btnRegisterPayment_Click);

            this.btnReturn.BackColor = System.Drawing.Color.FromArgb(230, 126, 34);
            this.btnReturn.FlatAppearance.BorderSize = 0;
            this.btnReturn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReturn.ForeColor = System.Drawing.Color.White;
            this.btnReturn.Location = new System.Drawing.Point(820, 8);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(110, 30);
            this.btnReturn.TabIndex = 2;
            this.btnReturn.Text = "↩ مرتجع (F7)";
            this.btnReturn.UseVisualStyleBackColor = false;
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);

            this.btnPrint.BackColor = System.Drawing.Color.FromArgb(155, 89, 182);
            this.btnPrint.FlatAppearance.BorderSize = 0;
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrint.ForeColor = System.Drawing.Color.White;
            this.btnPrint.Location = new System.Drawing.Point(700, 8);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(110, 30);
            this.btnPrint.TabIndex = 3;
            this.btnPrint.Text = "🖨️ طباعة النتائج";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);

            this.btnExport.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.btnExport.FlatAppearance.BorderSize = 0;
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Location = new System.Drawing.Point(580, 8);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(110, 30);
            this.btnExport.TabIndex = 4;
            this.btnExport.Text = "📊 تصدير Excel";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);

            this.btnClose.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(8, 8);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 30);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "إغلاق (Esc)";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // ── SalesInvoiceSearchForm ────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.Controls.Add(this.dgvResults);
            this.Controls.Add(this.lblSummary);
            this.Controls.Add(this.pnlPagination);
            this.Controls.Add(this.pnlActions);
            this.Controls.Add(this.pnlSearch);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "SalesInvoiceSearchForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "🔍 بحث فواتير المبيعات";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.SalesInvoiceSearchForm_Load);

            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).EndInit();
            this.pnlPagination.ResumeLayout(false);
            this.pnlActions.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel          pnlSearch;
        private System.Windows.Forms.Label          lblSearchType;
        private System.Windows.Forms.ComboBox       cmbSearchType;
        private System.Windows.Forms.Label          lblSearch;
        private System.Windows.Forms.TextBox        txtSearch;
        private System.Windows.Forms.Label          lblCustomer;
        private System.Windows.Forms.ComboBox       cmbCustomer;
        private System.Windows.Forms.Label          lblSupplier;
        private System.Windows.Forms.ComboBox       cmbSupplier;
        private System.Windows.Forms.Label          lblPaymentStatus;
        private System.Windows.Forms.ComboBox       cmbPaymentStatus;
        private System.Windows.Forms.Label          lblFromDate;
        private System.Windows.Forms.DateTimePicker dtpFromDate;
        private System.Windows.Forms.Label          lblToDate;
        private System.Windows.Forms.DateTimePicker dtpToDate;
        private System.Windows.Forms.Button         btnReset;
        private System.Windows.Forms.Button         btnSearch;
        private System.Windows.Forms.DataGridView   dgvResults;
        private System.Windows.Forms.Label          lblSummary;
        private System.Windows.Forms.Panel          pnlPagination;
        private System.Windows.Forms.ComboBox       cmbPageSize;
        private System.Windows.Forms.Label          lblPageInfo;
        private System.Windows.Forms.Button         btnFirstPage;
        private System.Windows.Forms.Button         btnPreviousPage;
        private System.Windows.Forms.Button         btnNextPage;
        private System.Windows.Forms.Button         btnLastPage;
        private System.Windows.Forms.Panel          pnlActions;
        private System.Windows.Forms.Button         btnViewDetails;
        private System.Windows.Forms.Button         btnRegisterPayment;
        private System.Windows.Forms.Button         btnReturn;
        private System.Windows.Forms.Button         btnPrint;
        private System.Windows.Forms.Button         btnExport;
        private System.Windows.Forms.Button         btnClose;
        private System.Windows.Forms.Button         btnPaymentVouchers;
        private System.Windows.Forms.Button         btnDiscountVouchers;
    }
}
