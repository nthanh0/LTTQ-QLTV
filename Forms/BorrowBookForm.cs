using LTTQ_QLTV.BLL;
using LTTQ_QLTV.Models;
using LTTQ_QLTV.Utilities;

namespace LTTQ_QLTV.Forms
{
    public partial class BorrowBookForm : Form
    {
        private Reader? selectedReader;
        private List<(int CopyId, string Barcode, string BookName, DateTime ExpiredDate, int ConditionId)> borrowCart = new();
        private const int MAX_BOOKS_PER_LOAN = 5;

        public BorrowBookForm()
        {
            InitializeComponent();
            LoadConditions();
        }

        private void LoadConditions()
        {
            try
            {
                var conditions = MasterDataService.GetAllBookConditions();
                cboLoanCondition.DataSource = conditions;
                cboLoanCondition.DisplayMember = "ConditionName";
                cboLoanCondition.ValueMember = "ConditionId";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải tình trạng sách: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearchReader_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtReaderSearch.Text))
            {
                MessageBox.Show("Vui lòng nhập thông tin độc giả!", "Thông báo");
                return;
            }

            var readers = ReaderService.Search(txtReaderSearch.Text);
            if (readers.Count == 0)
            {
                MessageBox.Show("Không tìm thấy độc giả!", "Thông báo");
                return;
            }

            if (readers.Count > 1)
            {
                using var picker = new ReaderPickerForm(readers);
                if (picker.ShowDialog(this) == DialogResult.OK && picker.SelectedReader != null)
                {
                    selectedReader = picker.SelectedReader;
                }
                else
                {
                    return;
                }
            }
            else
            {
                selectedReader = readers[0];
            }

            int currentBorrowing = LoanService.GetCurrentBorrowingCount(selectedReader.ReaderId);
            lblReaderInfo.Text = $"Mã: {selectedReader.ReaderCode} | Tên: {selectedReader.FullName}\nLoại: {selectedReader.ReaderTypeName} | Khoa: {selectedReader.DepartmentName}";
            lblBorrowLimit.Text = $"Đang mượn:\n{currentBorrowing}/{MAX_BOOKS_PER_LOAN}";

            if (currentBorrowing >= MAX_BOOKS_PER_LOAN)
            {
                lblBorrowLimit.ForeColor = Color.Red;
                lblBorrowLimit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                MessageBox.Show($"Độc giả đã mượn {currentBorrowing}/{MAX_BOOKS_PER_LOAN} cuốn.\nKhông thể mượn thêm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (currentBorrowing >= MAX_BOOKS_PER_LOAN - 1)
            {
                lblBorrowLimit.ForeColor = Color.Orange;
            }
            else
            {
                lblBorrowLimit.ForeColor = Color.Blue;
            }

            txtBarcode.Focus();
        }

        private void txtBarcode_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnAddBook_Click(sender, e);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void btnAddBook_Click(object? sender, EventArgs e)
        {
            if (selectedReader == null)
            {
                MessageBox.Show("Vui lòng chọn độc giả trước!", "Thông báo");
                return;
            }

            int currentBorrowing = LoanService.GetCurrentBorrowingCount(selectedReader.ReaderId);
            int totalAfterAdd = currentBorrowing + borrowCart.Count + 1;
            if (totalAfterAdd > MAX_BOOKS_PER_LOAN)
            {
                MessageBox.Show($"Vượt quá giới hạn mượn!\nĐộc giả đang mượn: {currentBorrowing}\nGiỏ hiện tại: {borrowCart.Count}\nTối đa: {MAX_BOOKS_PER_LOAN}", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtBarcode.Text))
            {
                MessageBox.Show("Vui lòng nhập mã vạch!", "Thông báo");
                return;
            }

            var copy = BookService.GetBookCopyByBarcode(txtBarcode.Text.Trim());
            if (copy == null)
            {
                MessageBox.Show("Không tìm thấy sách với mã vạch này!", "Thông báo");
                return;
            }

            if (copy.StatusName != "Sẵn sàng")
            {
                MessageBox.Show($"Sách này đang ở trạng thái: {copy.StatusName}", "Thông báo");
                return;
            }

            if (borrowCart.Any(x => x.CopyId == copy.CopyId))
            {
                MessageBox.Show("Sách này đã có trong giỏ!", "Thông báo");
                return;
            }

            // Kiểm tra an toàn
            if (cboLoanCondition.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn tình trạng sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var conditionId = (int)cboLoanCondition.SelectedValue;
            var conditionName = cboLoanCondition.Text;
            borrowCart.Add((copy.CopyId, copy.Barcode, copy.BookTitleName ?? "", dtpExpiredDate.Value, conditionId));
            dgvBorrowCart.Rows.Add(copy.Barcode, copy.BookTitleName, dtpExpiredDate.Value.ToShortDateString(), conditionName);
            txtBarcode.Clear();
            txtBarcode.Focus();
        }

        private void btnBorrow_Click(object? sender, EventArgs e)
        {
            if (selectedReader == null)
            {
                MessageBox.Show("Vui lòng chọn độc giả!", "Thông báo");
                return;
            }

            if (borrowCart.Count == 0)
            {
                MessageBox.Show("Vui lòng thêm sách vào giỏ!", "Thông báo");
                return;
            }

            int currentBorrowing = LoanService.GetCurrentBorrowingCount(selectedReader.ReaderId);
            int totalAfterSave = currentBorrowing + borrowCart.Count;
            if (totalAfterSave > MAX_BOOKS_PER_LOAN)
            {
                MessageBox.Show($"Không thể hoàn tất! Vượt quá giới hạn {MAX_BOOKS_PER_LOAN} cuốn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var loanItems = borrowCart.Select(x => (x.CopyId, x.ExpiredDate, x.ConditionId)).ToList();
            var employeeId = SessionManager.CurrentEmployee?.EmployeeId ?? 0;
            var (success, message, loanId) = LoanService.BorrowBooks(selectedReader.ReaderId, employeeId, loanItems);

            if (success)
            {
                MessageBox.Show($"{message}\nMã phiếu mượn: PM{loanId:D5}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblExpiredDate_Click(object sender, EventArgs e)
        {

        }

        private void lblCondition_Click(object sender, EventArgs e)
        {

        }
    }
}
