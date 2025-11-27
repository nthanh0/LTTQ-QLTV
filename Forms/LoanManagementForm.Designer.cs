namespace LTTQ_QLTV.Forms
{
    partial class LoanManagementForm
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
            dgvLoans = new DataGridView();
            dgvLoanDetails = new DataGridView();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnRefresh = new Button();
            btnViewDetail = new Button();
            btnClose = new Button();
            dtpFrom = new DateTimePicker();
            dtpTo = new DateTimePicker();
            cboFilterStatus = new ComboBox();
            lblTotalLoans = new Label();
            lblTotalBooks = new Label();
            headerPanel = new Panel();
            lblStatus = new Label();
            lblTo = new Label();
            lblFrom = new Label();
            lblSearch = new Label();
            lblTitle = new Label();
            buttonsPanel = new Panel();
            splitMain = new SplitContainer();
            lblDetailsTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvLoans).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvLoanDetails).BeginInit();
            headerPanel.SuspendLayout();
            buttonsPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            SuspendLayout();
            // 
            // dgvLoans
            // 
            dgvLoans.AllowUserToAddRows = false;
            dgvLoans.AllowUserToDeleteRows = false;
            dgvLoans.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLoans.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLoans.Dock = DockStyle.Fill;
            dgvLoans.Location = new Point(15, 0);
            dgvLoans.Name = "dgvLoans";
            dgvLoans.ReadOnly = true;
            dgvLoans.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLoans.Size = new Size(1370, 425);
            dgvLoans.TabIndex = 0;
            dgvLoans.SelectionChanged += dgvLoans_SelectionChanged;
            // 
            // dgvLoanDetails
            // 
            dgvLoanDetails.AllowUserToAddRows = false;
            dgvLoanDetails.AllowUserToDeleteRows = false;
            dgvLoanDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLoanDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLoanDetails.Dock = DockStyle.Fill;
            dgvLoanDetails.Location = new Point(15, 29);
            dgvLoanDetails.Name = "dgvLoanDetails";
            dgvLoanDetails.ReadOnly = true;
            dgvLoanDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLoanDetails.Size = new Size(1370, 202);
            dgvLoanDetails.TabIndex = 1;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(80, 46);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Mã phiếu, độc giả, nhân viên...";
            txtSearch.Size = new Size(250, 25);
            txtSearch.TabIndex = 2;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(340, 45);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(70, 27);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "Tìm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.Location = new Point(1145, 10);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(100, 35);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "Làm mới";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnViewDetail
            // 
            btnViewDetail.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnViewDetail.Location = new Point(1015, 10);
            btnViewDetail.Name = "btnViewDetail";
            btnViewDetail.Size = new Size(120, 35);
            btnViewDetail.TabIndex = 5;
            btnViewDetail.Text = "Xem chi tiết";
            btnViewDetail.UseVisualStyleBackColor = true;
            btnViewDetail.Click += btnViewDetail_Click;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.Location = new Point(1255, 10);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(120, 35);
            btnClose.TabIndex = 6;
            btnClose.Text = "Đóng";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // dtpFrom
            // 
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(490, 46);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(130, 23);
            dtpFrom.TabIndex = 7;
            dtpFrom.ValueChanged += DateFilter_ValueChanged;
            // 
            // dtpTo
            // 
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(670, 46);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(130, 23);
            dtpTo.TabIndex = 8;
            dtpTo.ValueChanged += DateFilter_ValueChanged;
            // 
            // cboFilterStatus
            // 
            cboFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterStatus.FormattingEnabled = true;
            cboFilterStatus.Items.AddRange(new object[] { "Tất cả", "Đang mượn", "Đã trả", "Quá hạn" });
            cboFilterStatus.Location = new Point(900, 46);
            cboFilterStatus.Name = "cboFilterStatus";
            cboFilterStatus.Size = new Size(140, 23);
            cboFilterStatus.TabIndex = 9;
            cboFilterStatus.SelectedIndexChanged += cboFilterStatus_SelectedIndexChanged;
            // 
            // lblTotalLoans
            // 
            lblTotalLoans.AutoSize = true;
            lblTotalLoans.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalLoans.ForeColor = SystemColors.ControlText;
            lblTotalLoans.Location = new Point(10, 85);
            lblTotalLoans.Name = "lblTotalLoans";
            lblTotalLoans.Size = new Size(119, 19);
            lblTotalLoans.TabIndex = 10;
            lblTotalLoans.Text = "Tổng số phiếu: 0";
            // 
            // lblTotalBooks
            // 
            lblTotalBooks.AutoSize = true;
            lblTotalBooks.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalBooks.ForeColor = SystemColors.ControlText;
            lblTotalBooks.Location = new Point(320, 85);
            lblTotalBooks.Name = "lblTotalBooks";
            lblTotalBooks.Size = new Size(111, 19);
            lblTotalBooks.TabIndex = 11;
            lblTotalBooks.Text = "Tổng số sách: 0";
            // 
            // headerPanel
            // 
            headerPanel.Controls.Add(lblStatus);
            headerPanel.Controls.Add(lblTo);
            headerPanel.Controls.Add(lblFrom);
            headerPanel.Controls.Add(lblSearch);
            headerPanel.Controls.Add(lblTitle);
            headerPanel.Controls.Add(txtSearch);
            headerPanel.Controls.Add(lblTotalBooks);
            headerPanel.Controls.Add(btnSearch);
            headerPanel.Controls.Add(lblTotalLoans);
            headerPanel.Controls.Add(dtpFrom);
            headerPanel.Controls.Add(cboFilterStatus);
            headerPanel.Controls.Add(dtpTo);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Padding = new Padding(15, 15, 15, 5);
            headerPanel.Size = new Size(1400, 120);
            headerPanel.TabIndex = 12;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(820, 50);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(62, 15);
            lblStatus.TabIndex = 16;
            lblStatus.Text = "Trạng thái:";
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Location = new Point(630, 50);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(31, 15);
            lblTo.TabIndex = 15;
            lblTo.Text = "Đến:";
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.Location = new Point(430, 50);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(52, 15);
            lblFrom.TabIndex = 14;
            lblFrom.Text = "Từ ngày:";
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(10, 50);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(59, 15);
            lblSearch.TabIndex = 13;
            lblSearch.Text = "Tìm kiếm:";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(10, 5);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(257, 30);
            lblTitle.TabIndex = 12;
            lblTitle.Text = "QUẢN LÝ PHIẾU MƯỢN";
            // 
            // buttonsPanel
            // 
            buttonsPanel.Controls.Add(btnViewDetail);
            buttonsPanel.Controls.Add(btnRefresh);
            buttonsPanel.Controls.Add(btnClose);
            buttonsPanel.Dock = DockStyle.Bottom;
            buttonsPanel.Location = new Point(0, 795);
            buttonsPanel.Name = "buttonsPanel";
            buttonsPanel.Padding = new Padding(15, 5, 15, 10);
            buttonsPanel.Size = new Size(1400, 55);
            buttonsPanel.TabIndex = 13;
            // 
            // splitMain
            // 
            splitMain.Dock = DockStyle.Fill;
            splitMain.Location = new Point(0, 120);
            splitMain.Name = "splitMain";
            splitMain.Orientation = Orientation.Horizontal;
            // 
            // splitMain.Panel1
            // 
            splitMain.Panel1.Controls.Add(dgvLoans);
            splitMain.Panel1.Padding = new Padding(15, 0, 15, 5);
            // 
            // splitMain.Panel2
            // 
            splitMain.Panel2.Controls.Add(dgvLoanDetails);
            splitMain.Panel2.Controls.Add(lblDetailsTitle);
            splitMain.Panel2.Padding = new Padding(15, 5, 15, 10);
            splitMain.Size = new Size(1400, 675);
            splitMain.SplitterDistance = 430;
            splitMain.TabIndex = 14;
            // 
            // lblDetailsTitle
            // 
            lblDetailsTitle.Dock = DockStyle.Top;
            lblDetailsTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDetailsTitle.Location = new Point(15, 5);
            lblDetailsTitle.Name = "lblDetailsTitle";
            lblDetailsTitle.Size = new Size(1370, 24);
            lblDetailsTitle.TabIndex = 2;
            lblDetailsTitle.Text = "CHI TIẾT PHIẾU MƯỢN";
            // 
            // LoanManagementForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1400, 850);
            Controls.Add(splitMain);
            Controls.Add(buttonsPanel);
            Controls.Add(headerPanel);
            MinimumSize = new Size(1000, 700);
            Name = "LoanManagementForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý Phiếu mượn";
            Load += LoanManagementForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvLoans).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvLoanDetails).EndInit();
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            buttonsPanel.ResumeLayout(false);
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvLoans;
        private DataGridView dgvLoanDetails;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnRefresh;
        private Button btnViewDetail;
        private Button btnClose;
        private DateTimePicker dtpFrom;
        private DateTimePicker dtpTo;
        private ComboBox cboFilterStatus;
        private Label lblTotalLoans;
        private Label lblTotalBooks;
        private Panel headerPanel;
        private Panel buttonsPanel;
        private SplitContainer splitMain;
        private Label lblTitle;
        private Label lblSearch;
        private Label lblFrom;
        private Label lblTo;
        private Label lblStatus;
        private Label lblDetailsTitle;
    }
}
