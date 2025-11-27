using LTTQ_QLTV.BLL;
using LTTQ_QLTV.Models;
using System.Data;

namespace LTTQ_QLTV.Forms
{
    public partial class LoanManagementForm : Form
    {
        public LoanManagementForm()
        {
            InitializeComponent();
            // MỞ RỘNG khoảng thời gian mặc định để bao gồm dữ liệu mẫu
            // Từ đầu năm học (tháng 9) đến hết năm
            dtpFrom.Value = new DateTime(DateTime.Now.Year, 9, 1); // Từ 1/9 năm hiện tại
            dtpTo.Value = DateTime.Now;
            cboFilterStatus.SelectedIndex = 0;
        }

        private void LoanManagementForm_Load(object? sender, EventArgs e)
        {
            txtSearch.TextChanged += txtSearch_TextChanged;
            LoadData();
        }
        
        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text)) { LoadData(); return; }
            try
            {
                var fromDate = dtpFrom.Value.Date;
                var toDate = dtpTo.Value.Date.AddDays(1).AddSeconds(-1);
                var statusFilter = cboFilterStatus.SelectedItem?.ToString() ?? "Tất cả";
                var loans = LoanService.SearchLoans(txtSearch.Text.Trim(), fromDate, toDate, statusFilter);
                dgvLoans.DataSource = loans;
                ConfigureLoanGridColumns();
                lblTotalLoans.Text = $"Tìm thấy: {loans.Count} phiếu";
                lblTotalBooks.Text = $"Tổng số sách: {loans.Sum(x => x.TotalBooks)}";
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Real-time search error: {ex.Message}"); }
        }

        private void LoadData()
        {
            try
            {
                var fromDate = dtpFrom.Value.Date;
                var toDate = dtpTo.Value.Date.AddDays(1).AddSeconds(-1);
                var statusFilter = cboFilterStatus.SelectedItem?.ToString() ?? "Tất cả";
                var loans = LoanService.GetAllLoans(fromDate, toDate, statusFilter);
                if (loans == null || loans.Count == 0)
                {
                    dgvLoans.DataSource = null;
                    dgvLoanDetails.DataSource = null;
                    lblTotalLoans.Text = "Tổng số phiếu: 0";
                    lblTotalBooks.Text = "Tổng số sách: 0";
                    return;
                }
                dgvLoans.DataSource = loans;
                ConfigureLoanGridColumns();
                lblTotalLoans.Text = $"Tổng số phiếu: {loans.Count}";
                lblTotalBooks.Text = $"Tổng số sách: {loans.Sum(x => x.TotalBooks)}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureLoanGridColumns()
        {
            if (dgvLoans.Columns.Count == 0) return;
            if (dgvLoans.Columns[nameof(LoanSummary.LoanId)] != null)
                dgvLoans.Columns[nameof(LoanSummary.LoanId)].Visible = false;
            SetHeader(nameof(LoanSummary.LoanCode), "Mã phiếu");
            SetHeader(nameof(LoanSummary.ReaderCode), "Mã ĐG");
            SetHeader(nameof(LoanSummary.ReaderName), "Tên độc giả");
            SetHeader(nameof(LoanSummary.EmployeeName), "Nhân viên");
            if (dgvLoans.Columns[nameof(LoanSummary.LoanDate)] != null)
            {
                dgvLoans.Columns[nameof(LoanSummary.LoanDate)].HeaderText = "Ngày mượn";
                dgvLoans.Columns[nameof(LoanSummary.LoanDate)].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
            SetHeader(nameof(LoanSummary.TotalBooks), "Số sách");
            SetHeader(nameof(LoanSummary.BooksReturned), "Đã trả");
            if (dgvLoans.Columns[nameof(LoanSummary.TotalFine)] != null)
            {
                dgvLoans.Columns[nameof(LoanSummary.TotalFine)].HeaderText = "Tiền phạt";
                dgvLoans.Columns[nameof(LoanSummary.TotalFine)].DefaultCellStyle.Format = "N0";
            }
            SetHeader(nameof(LoanSummary.Status), "Trạng thái");
        }

        private void SetHeader(string columnName, string headerText)
        {
            if (dgvLoans.Columns[columnName] != null)
                dgvLoans.Columns[columnName].HeaderText = headerText;
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                LoadData();
                return;
            }
            try
            {
                var fromDate = dtpFrom.Value.Date;
                var toDate = dtpTo.Value.Date.AddDays(1).AddSeconds(-1);
                var statusFilter = cboFilterStatus.SelectedItem?.ToString() ?? "Tất cả";
                var loans = LoanService.SearchLoans(txtSearch.Text.Trim(), fromDate, toDate, statusFilter);
                dgvLoans.DataSource = loans;
                ConfigureLoanGridColumns();
                lblTotalLoans.Text = $"Tìm thấy: {loans.Count} phiếu";
                lblTotalBooks.Text = $"Tổng số sách: {loans.Sum(x => x.TotalBooks)}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tìm kiếm: {ex.Message}", "Lỗi");
            }
        }

        private void dgvLoans_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvLoans.CurrentRow == null) return;
            try
            {
                if (dgvLoans.CurrentRow.DataBoundItem is LoanSummary summary)
                {
                    var details = LoanService.GetLoanDetails(summary.LoanId);
                    dgvLoanDetails.DataSource = details;
                    ConfigureDetailGridColumns();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi");
            }
        }

        private void ConfigureDetailGridColumns()
        {
            if (dgvLoanDetails.Columns.Count == 0) return;
            Hide(dgvLoanDetails, "LoanDetailId", "LoanId", "CopyId", "LoanConditionId", "ReturnConditionId");
            SetDetailHeader("Barcode", "Mã vạch");
            SetDetailHeader("BookTitleName", "Tên sách");
            if (dgvLoanDetails.Columns["ExpiredDate"] != null)
            {
                dgvLoanDetails.Columns["ExpiredDate"].HeaderText = "Hạn trả";
                dgvLoanDetails.Columns["ExpiredDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            if (dgvLoanDetails.Columns["ActualReturnDate"] != null)
            {
                dgvLoanDetails.Columns["ActualReturnDate"].HeaderText = "Ngày trả";
                dgvLoanDetails.Columns["ActualReturnDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            SetDetailHeader("LoanConditionName", "TT mượn");
            SetDetailHeader("ReturnConditionName", "TT trả");
            if (dgvLoanDetails.Columns["FineAmount"] != null)
            {
                dgvLoanDetails.Columns["FineAmount"].HeaderText = "Phạt";
                dgvLoanDetails.Columns["FineAmount"].DefaultCellStyle.Format = "N0";
            }
        }

        private void Hide(DataGridView grid, params string[] names)
        {
            foreach (var n in names)
                if (grid.Columns[n] != null) grid.Columns[n].Visible = false;
        }
        
        private void SetDetailHeader(string columnName, string headerText)
        {
            if (dgvLoanDetails.Columns[columnName] != null)
                dgvLoanDetails.Columns[columnName].HeaderText = headerText;
        }

        private void btnViewDetail_Click(object? sender, EventArgs e)
        {
            if (dgvLoans.CurrentRow?.DataBoundItem is not LoanSummary)
            {
                MessageBox.Show("Vui lòng chọn phiếu mượn!", "Thông báo");
            }
            else
            {
                MessageBox.Show("Chi tiết phiếu mượn đang hiển thị ở bảng dưới.", "Thông tin");
            }
        }

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadData();
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void DateFilter_ValueChanged(object? sender, EventArgs e)
        {
            LoadData();
        }

        private void cboFilterStatus_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadData();
        }
    }
}
