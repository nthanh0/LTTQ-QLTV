namespace LTTQ_QLTV.Forms
{
    partial class BorrowBookForm
    {
        private System.ComponentModel.IContainer components = null;

        private TextBox txtReaderSearch;
        private TextBox txtBarcode;
        private Button btnSearchReader;
        private Button btnAddBook;
        private Button btnBorrow;
        private Button btnCancel;
        private Label lblReaderInfo;
        private Label lblBorrowLimit;
        private DataGridView dgvBorrowCart;
        private DateTimePicker dtpExpiredDate;
        private ComboBox cboLoanCondition;
        private TableLayoutPanel root;
        private TableLayoutPanel panelSearch;
        private FlowLayoutPanel panelMeta;
        private FlowLayoutPanel panelActions;
        private Label lblTitle;
        private Label lblReader;
        private Label lblBarcode;
        private Label lblExpiredDate;
        private Label lblCondition;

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
            root = new TableLayoutPanel();
            lblTitle = new Label();
            panelSearch = new TableLayoutPanel();
            lblReader = new Label();
            txtReaderSearch = new TextBox();
            btnSearchReader = new Button();
            lblBarcode = new Label();
            txtBarcode = new TextBox();
            btnAddBook = new Button();
            panelMeta = new FlowLayoutPanel();
            lblReaderInfo = new Label();
            lblBorrowLimit = new Label();
            lblExpiredDate = new Label();
            dtpExpiredDate = new DateTimePicker();
            lblCondition = new Label();
            cboLoanCondition = new ComboBox();
            dgvBorrowCart = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            panelActions = new FlowLayoutPanel();
            btnBorrow = new Button();
            btnCancel = new Button();
            root.SuspendLayout();
            panelSearch.SuspendLayout();
            panelMeta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrowCart).BeginInit();
            panelActions.SuspendLayout();
            SuspendLayout();
            // 
            // root
            // 
            root.ColumnCount = 1;
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            root.Controls.Add(lblTitle, 0, 0);
            root.Controls.Add(panelSearch, 0, 1);
            root.Controls.Add(panelMeta, 0, 2);
            root.Controls.Add(dgvBorrowCart, 0, 3);
            root.Controls.Add(panelActions, 0, 4);
            root.Dock = DockStyle.Fill;
            root.Location = new Point(0, 0);
            root.Name = "root";
            root.Padding = new Padding(15);
            root.RowCount = 5;
            root.RowStyles.Add(new RowStyle());
            root.RowStyles.Add(new RowStyle());
            root.RowStyles.Add(new RowStyle());
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle());
            root.Size = new Size(1200, 720);
            root.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(18, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Padding = new Padding(0, 0, 0, 10);
            lblTitle.Size = new Size(1164, 40);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "MƯỢN SÁCH";
            // 
            // panelSearch
            // 
            panelSearch.AutoSize = true;
            panelSearch.ColumnCount = 6;
            panelSearch.ColumnStyles.Add(new ColumnStyle());
            panelSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 350F));
            panelSearch.ColumnStyles.Add(new ColumnStyle());
            panelSearch.ColumnStyles.Add(new ColumnStyle());
            panelSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300F));
            panelSearch.ColumnStyles.Add(new ColumnStyle());
            panelSearch.Controls.Add(lblReader, 0, 0);
            panelSearch.Controls.Add(txtReaderSearch, 1, 0);
            panelSearch.Controls.Add(btnSearchReader, 2, 0);
            panelSearch.Controls.Add(lblBarcode, 3, 0);
            panelSearch.Controls.Add(txtBarcode, 4, 0);
            panelSearch.Controls.Add(btnAddBook, 5, 0);
            panelSearch.Dock = DockStyle.Top;
            panelSearch.Location = new Point(18, 58);
            panelSearch.Name = "panelSearch";
            panelSearch.RowCount = 1;
            panelSearch.RowStyles.Add(new RowStyle());
            panelSearch.Size = new Size(1164, 33);
            panelSearch.TabIndex = 1;
            // 
            // lblReader
            // 
            lblReader.Anchor = AnchorStyles.Left;
            lblReader.AutoSize = true;
            lblReader.Location = new Point(3, 9);
            lblReader.Name = "lblReader";
            lblReader.Size = new Size(50, 15);
            lblReader.TabIndex = 0;
            lblReader.Text = "Độc giả:";
            // 
            // txtReaderSearch
            // 
            txtReaderSearch.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtReaderSearch.Location = new Point(59, 5);
            txtReaderSearch.Name = "txtReaderSearch";
            txtReaderSearch.PlaceholderText = "Mã hoặc tên độc giả...";
            txtReaderSearch.Size = new Size(344, 23);
            txtReaderSearch.TabIndex = 1;
            txtReaderSearch.KeyDown += txtReaderSearch_KeyDown;
            // 
            // btnSearchReader
            // 
            btnSearchReader.AutoSize = true;
            btnSearchReader.Location = new Point(409, 3);
            btnSearchReader.Name = "btnSearchReader";
            btnSearchReader.Size = new Size(50, 25);
            btnSearchReader.TabIndex = 2;
            btnSearchReader.Text = "Tìm";
            btnSearchReader.UseVisualStyleBackColor = true;
            btnSearchReader.Click += btnSearchReader_Click;
            // 
            // lblBarcode
            // 
            lblBarcode.Anchor = AnchorStyles.Left;
            lblBarcode.AutoSize = true;
            lblBarcode.Location = new Point(465, 9);
            lblBarcode.Name = "lblBarcode";
            lblBarcode.Size = new Size(55, 15);
            lblBarcode.TabIndex = 3;
            lblBarcode.Text = "Mã vạch:";
            // 
            // txtBarcode
            // 
            txtBarcode.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtBarcode.Location = new Point(526, 5);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.Size = new Size(294, 23);
            txtBarcode.TabIndex = 4;
            txtBarcode.KeyDown += txtBarcode_KeyDown;
            // 
            // btnAddBook
            // 
            btnAddBook.AutoSize = true;
            btnAddBook.Location = new Point(826, 3);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(90, 27);
            btnAddBook.TabIndex = 5;
            btnAddBook.Text = "Thêm sách";
            btnAddBook.UseVisualStyleBackColor = true;
            btnAddBook.Click += btnAddBook_Click;
            // 
            // panelMeta
            // 
            panelMeta.AutoSize = true;
            panelMeta.Controls.Add(lblReaderInfo);
            panelMeta.Controls.Add(lblBorrowLimit);
            panelMeta.Controls.Add(lblExpiredDate);
            panelMeta.Controls.Add(dtpExpiredDate);
            panelMeta.Controls.Add(lblCondition);
            panelMeta.Controls.Add(cboLoanCondition);
            panelMeta.Dock = DockStyle.Top;
            panelMeta.Location = new Point(18, 97);
            panelMeta.Name = "panelMeta";
            panelMeta.Padding = new Padding(0, 10, 0, 10);
            panelMeta.Size = new Size(1164, 80);
            panelMeta.TabIndex = 2;
            // 
            // lblReaderInfo
            // 
            lblReaderInfo.BorderStyle = BorderStyle.FixedSingle;
            lblReaderInfo.Location = new Point(3, 10);
            lblReaderInfo.Name = "lblReaderInfo";
            lblReaderInfo.Padding = new Padding(8);
            lblReaderInfo.Size = new Size(500, 60);
            lblReaderInfo.TabIndex = 0;
            lblReaderInfo.Text = "Chưa chọn độc giả";
            lblReaderInfo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblBorrowLimit
            // 
            lblBorrowLimit.BorderStyle = BorderStyle.FixedSingle;
            lblBorrowLimit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBorrowLimit.ForeColor = SystemColors.ControlText;
            lblBorrowLimit.Location = new Point(509, 10);
            lblBorrowLimit.Name = "lblBorrowLimit";
            lblBorrowLimit.Size = new Size(150, 60);
            lblBorrowLimit.TabIndex = 1;
            lblBorrowLimit.Text = "Đang mượn: 0/5";
            lblBorrowLimit.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblExpiredDate
            // 
            lblExpiredDate.AutoSize = true;
            lblExpiredDate.Location = new Point(665, 10);
            lblExpiredDate.Name = "lblExpiredDate";
            lblExpiredDate.Padding = new Padding(10, 5, 0, 0);
            lblExpiredDate.Size = new Size(59, 20);
            lblExpiredDate.TabIndex = 2;
            lblExpiredDate.Text = "Hạn trả:";
            lblExpiredDate.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dtpExpiredDate
            // 
            dtpExpiredDate.Format = DateTimePickerFormat.Short;
            dtpExpiredDate.Location = new Point(730, 13);
            dtpExpiredDate.Name = "dtpExpiredDate";
            dtpExpiredDate.Size = new Size(150, 23);
            dtpExpiredDate.TabIndex = 3;
            // 
            // lblCondition
            // 
            lblCondition.AutoSize = true;
            lblCondition.Location = new Point(886, 10);
            lblCondition.Name = "lblCondition";
            lblCondition.Padding = new Padding(10, 5, 0, 0);
            lblCondition.Size = new Size(74, 20);
            lblCondition.TabIndex = 4;
            lblCondition.Text = "Tình trạng:";
            lblCondition.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboLoanCondition
            // 
            cboLoanCondition.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoanCondition.FormattingEnabled = true;
            cboLoanCondition.Location = new Point(966, 13);
            cboLoanCondition.Name = "cboLoanCondition";
            cboLoanCondition.Size = new Size(180, 23);
            cboLoanCondition.TabIndex = 5;
            // 
            // dgvBorrowCart
            // 
            dgvBorrowCart.AllowUserToAddRows = false;
            dgvBorrowCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBorrowCart.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4 });
            dgvBorrowCart.Dock = DockStyle.Fill;
            dgvBorrowCart.Location = new Point(18, 183);
            dgvBorrowCart.Name = "dgvBorrowCart";
            dgvBorrowCart.ReadOnly = true;
            dgvBorrowCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBorrowCart.Size = new Size(1164, 457);
            dgvBorrowCart.TabIndex = 3;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "Mã vạch";
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Tên sách";
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Hạn trả";
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.HeaderText = "Tình trạng";
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // panelActions
            // 
            panelActions.AutoSize = true;
            panelActions.Controls.Add(btnBorrow);
            panelActions.Controls.Add(btnCancel);
            panelActions.Dock = DockStyle.Fill;
            panelActions.FlowDirection = FlowDirection.RightToLeft;
            panelActions.Location = new Point(18, 646);
            panelActions.Name = "panelActions";
            panelActions.Padding = new Padding(0, 10, 0, 0);
            panelActions.Size = new Size(1164, 56);
            panelActions.TabIndex = 4;
            // 
            // btnBorrow
            // 
            btnBorrow.Location = new Point(1021, 13);
            btnBorrow.Name = "btnBorrow";
            btnBorrow.Size = new Size(140, 40);
            btnBorrow.TabIndex = 0;
            btnBorrow.Text = "Hoàn tất Mượn";
            btnBorrow.UseVisualStyleBackColor = true;
            btnBorrow.Click += btnBorrow_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(915, 13);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 40);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Đóng";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // BorrowBookForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 720);
            Controls.Add(root);
            MinimumSize = new Size(1000, 650);
            Name = "BorrowBookForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Mượn sách [F1]";
            Load += BorrowBookForm_Load;
            root.ResumeLayout(false);
            root.PerformLayout();
            panelSearch.ResumeLayout(false);
            panelSearch.PerformLayout();
            panelMeta.ResumeLayout(false);
            panelMeta.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrowCart).EndInit();
            panelActions.ResumeLayout(false);
            ResumeLayout(false);
        }

        private void txtReaderSearch_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSearchReader_Click(sender, e);
                e.Handled = true;
            }
        }
        
        private void btnCancel_Click(object? sender, EventArgs e)
        {
            this.Close();
        }
        
        private void BorrowBookForm_Load(object? sender, EventArgs e)
        {
            // Set initial values for date picker
            dtpExpiredDate.Value = DateTime.Now.AddDays(14);
        }
        
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
    }
}
