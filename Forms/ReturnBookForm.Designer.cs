namespace LTTQ_QLTV.Forms
{
    partial class ReturnBookForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        
        private TextBox txtSearch;
        private Button btnSearch;
        private DataGridView dgvBorrowedBooks;
        private ComboBox cboReturnCondition;
        private TextBox txtFineAmount;
        private TextBox txtNote;
        private Button btnReturn;
        private Button btnCancel;
        private Label lblReaderInfo;
        private TableLayoutPanel root;
        private Label lblTitle;
        private TableLayoutPanel panelSearch;
        private Label lblSearch;
        private TableLayoutPanel panelMeta;
        private Label lblCondition;
        private Label lblFine;
        private Label lblNote;
        private FlowLayoutPanel panelActions;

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
            root = new TableLayoutPanel();
            lblTitle = new Label();
            panelSearch = new TableLayoutPanel();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            lblReaderInfo = new Label();
            dgvBorrowedBooks = new DataGridView();
            panelMeta = new TableLayoutPanel();
            lblCondition = new Label();
            cboReturnCondition = new ComboBox();
            lblFine = new Label();
            txtFineAmount = new TextBox();
            lblNote = new Label();
            txtNote = new TextBox();
            panelActions = new FlowLayoutPanel();
            btnReturn = new Button();
            btnCancel = new Button();
            root.SuspendLayout();
            panelSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrowedBooks).BeginInit();
            panelMeta.SuspendLayout();
            panelActions.SuspendLayout();
            SuspendLayout();
            // 
            // root
            // 
            root.ColumnCount = 1;
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            root.Controls.Add(lblTitle, 0, 0);
            root.Controls.Add(panelSearch, 0, 1);
            root.Controls.Add(dgvBorrowedBooks, 0, 2);
            root.Controls.Add(panelMeta, 0, 3);
            root.Controls.Add(panelActions, 0, 4);
            root.Dock = DockStyle.Fill;
            root.Location = new Point(0, 0);
            root.Name = "root";
            root.Padding = new Padding(15);
            root.RowCount = 5;
            root.RowStyles.Add(new RowStyle());
            root.RowStyles.Add(new RowStyle());
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            root.RowStyles.Add(new RowStyle());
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
            lblTitle.Text = "TRẢ SÁCH";
            // 
            // panelSearch
            // 
            panelSearch.AutoSize = true;
            panelSearch.ColumnCount = 4;
            panelSearch.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            panelSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 400F));
            panelSearch.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            panelSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelSearch.Controls.Add(lblSearch, 0, 0);
            panelSearch.Controls.Add(txtSearch, 1, 0);
            panelSearch.Controls.Add(btnSearch, 2, 0);
            panelSearch.Controls.Add(lblReaderInfo, 0, 1);
            panelSearch.Dock = DockStyle.Top;
            panelSearch.Location = new Point(18, 58);
            panelSearch.Name = "panelSearch";
            panelSearch.RowCount = 2;
            panelSearch.RowStyles.Add(new RowStyle());
            panelSearch.RowStyles.Add(new RowStyle());
            panelSearch.Size = new Size(1164, 65);
            panelSearch.TabIndex = 1;
            // 
            // lblSearch
            // 
            lblSearch.Anchor = AnchorStyles.Left;
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(3, 8);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(105, 15);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Độc giả / Mã sách:";
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.Location = new Point(114, 3);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Mã độc giả hoặc mã vạch sách...";
            txtSearch.Size = new Size(394, 23);
            txtSearch.TabIndex = 1;
            // 
            // btnSearch
            // 
            btnSearch.AutoSize = true;
            btnSearch.Location = new Point(612, 3);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(50, 25);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Tìm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // lblReaderInfo
            // 
            lblReaderInfo.BorderStyle = BorderStyle.FixedSingle;
            panelSearch.SetColumnSpan(lblReaderInfo, 4);
            lblReaderInfo.Dock = DockStyle.Fill;
            lblReaderInfo.Location = new Point(3, 31);
            lblReaderInfo.Name = "lblReaderInfo";
            lblReaderInfo.Padding = new Padding(8);
            lblReaderInfo.Size = new Size(1158, 34);
            lblReaderInfo.TabIndex = 3;
            lblReaderInfo.Text = "Thông tin độc giả sẽ hiển thị ở đây";
            lblReaderInfo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvBorrowedBooks
            // 
            dgvBorrowedBooks.AllowUserToAddRows = false;
            dgvBorrowedBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBorrowedBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBorrowedBooks.Dock = DockStyle.Fill;
            dgvBorrowedBooks.Location = new Point(18, 129);
            dgvBorrowedBooks.Name = "dgvBorrowedBooks";
            dgvBorrowedBooks.ReadOnly = true;
            dgvBorrowedBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBorrowedBooks.Size = new Size(1164, 405);
            dgvBorrowedBooks.TabIndex = 2;
            // 
            // panelMeta
            // 
            panelMeta.AutoSize = true;
            panelMeta.ColumnCount = 6;
            panelMeta.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            panelMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            panelMeta.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            panelMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            panelMeta.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            panelMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelMeta.Controls.Add(lblCondition, 0, 0);
            panelMeta.Controls.Add(cboReturnCondition, 1, 0);
            panelMeta.Controls.Add(lblFine, 2, 0);
            panelMeta.Controls.Add(txtFineAmount, 3, 0);
            panelMeta.Controls.Add(lblNote, 0, 1);
            panelMeta.Controls.Add(txtNote, 1, 1);
            panelMeta.Dock = DockStyle.Top;
            panelMeta.Location = new Point(18, 540);
            panelMeta.Name = "panelMeta";
            panelMeta.Padding = new Padding(0, 10, 0, 10);
            panelMeta.RowCount = 2;
            panelMeta.RowStyles.Add(new RowStyle());
            panelMeta.RowStyles.Add(new RowStyle());
            panelMeta.Size = new Size(1164, 100);
            panelMeta.TabIndex = 3;
            // 
            // lblCondition
            // 
            lblCondition.Anchor = AnchorStyles.Left;
            lblCondition.AutoSize = true;
            lblCondition.Location = new Point(3, 17);
            lblCondition.Name = "lblCondition";
            lblCondition.Size = new Size(81, 15);
            lblCondition.TabIndex = 0;
            lblCondition.Text = "Tình trạng trả:";
            // 
            // cboReturnCondition
            // 
            cboReturnCondition.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboReturnCondition.DropDownStyle = ComboBoxStyle.DropDownList;
            cboReturnCondition.FormattingEnabled = true;
            cboReturnCondition.Location = new Point(90, 13);
            cboReturnCondition.Name = "cboReturnCondition";
            cboReturnCondition.Size = new Size(144, 23);
            cboReturnCondition.TabIndex = 1;
            // 
            // lblFine
            // 
            lblFine.Anchor = AnchorStyles.Left;
            lblFine.AutoSize = true;
            lblFine.Location = new Point(216, 17);
            lblFine.Name = "lblFine";
            lblFine.Size = new Size(59, 15);
            lblFine.TabIndex = 2;
            lblFine.Text = "Tiền phạt:";
            // 
            // txtFineAmount
            // 
            txtFineAmount.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtFineAmount.Location = new Point(281, 13);
            txtFineAmount.Name = "txtFineAmount";
            txtFineAmount.Size = new Size(144, 23);
            txtFineAmount.TabIndex = 3;
            txtFineAmount.Text = "0";
            // 
            // lblNote
            // 
            lblNote.Anchor = AnchorStyles.Left;
            lblNote.AutoSize = true;
            lblNote.Location = new Point(3, 57);
            lblNote.Name = "lblNote";
            lblNote.Size = new Size(51, 15);
            lblNote.TabIndex = 4;
            lblNote.Text = "Ghi chú:";
            // 
            // txtNote
            // 
            txtNote.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            panelMeta.SetColumnSpan(txtNote, 5);
            txtNote.Dock = DockStyle.Fill;
            txtNote.Location = new Point(90, 42);
            txtNote.Multiline = true;
            txtNote.Name = "txtNote";
            txtNote.Size = new Size(1071, 45);
            txtNote.TabIndex = 5;
            // 
            // panelActions
            // 
            panelActions.AutoSize = true;
            panelActions.Controls.Add(btnReturn);
            panelActions.Controls.Add(btnCancel);
            panelActions.Dock = DockStyle.Fill;
            panelActions.FlowDirection = FlowDirection.RightToLeft;
            panelActions.Location = new Point(18, 646);
            panelActions.Name = "panelActions";
            panelActions.Padding = new Padding(0, 10, 0, 0);
            panelActions.Size = new Size(1164, 56);
            panelActions.TabIndex = 4;
            // 
            // btnReturn
            // 
            btnReturn.Location = new Point(1031, 13);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(130, 40);
            btnReturn.TabIndex = 0;
            btnReturn.Text = "Trả sách";
            btnReturn.UseVisualStyleBackColor = true;
            btnReturn.Click += btnReturn_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(925, 13);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 40);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Đóng";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // ReturnBookForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 720);
            Controls.Add(root);
            MinimumSize = new Size(1000, 650);
            Name = "ReturnBookForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Trả sách [F2]";
            root.ResumeLayout(false);
            root.PerformLayout();
            panelSearch.ResumeLayout(false);
            panelSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrowedBooks).EndInit();
            panelMeta.ResumeLayout(false);
            panelMeta.PerformLayout();
            panelActions.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            this.Close();
        }
    }
}
