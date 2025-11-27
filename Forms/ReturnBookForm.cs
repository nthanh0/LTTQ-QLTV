using LTTQ_QLTV.BLL;
using LTTQ_QLTV.Models;
using LTTQ_QLTV.Utilities;

namespace LTTQ_QLTV.Forms
{
    public partial class ReturnBookForm : Form
    {
        private Reader? selectedReader; // Lưu độc giả đã chọn
        
        public ReturnBookForm()
        {
            InitializeComponent();
            LoadConditions();
        }

        private void LoadConditions()
        {
            var conditions = MasterDataService.GetAllBookConditions();
            cboReturnCondition.DataSource = conditions;
            cboReturnCondition.DisplayMember = "ConditionName";
            cboReturnCondition.ValueMember = "ConditionId";
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                MessageBox.Show("Vui lòng nhập thông tin tìm kiếm!", "Thông báo");
                return;
            }

            var readers = ReaderService.Search(txtSearch.Text);
            if (readers.Count == 0)
            {
                MessageBox.Show("Không tìm thấy độc giả!", "Thông báo");
                return;
            }

            Reader reader;
            if (readers.Count > 1)
            {
                using var picker = new ReaderPickerForm(readers);
                if (picker.ShowDialog(this) == DialogResult.OK && picker.SelectedReader != null)
                {
                    reader = picker.SelectedReader;
                }
                else
                {
                    return;
                }
            }
            else
            {
                reader = readers[0];
            }

            selectedReader = reader; // Lưu độc giả đã chọn
            LoadBorrowedBooks(showMessageIfEmpty: true);
        }

        private void LoadBorrowedBooks(bool showMessageIfEmpty = false)
        {
            if (selectedReader == null) return;

            lblReaderInfo.Text = $"Độc giả: {selectedReader.FullName} ({selectedReader.ReaderCode})";

            var borrowedBooks = LoanService.GetBorrowedBooksByReader(selectedReader.ReaderId);
            dgvBorrowedBooks.DataSource = borrowedBooks;

            ConfigureGridColumns();

            if (borrowedBooks.Count == 0)
            {
                if (showMessageIfEmpty)
                {
                    MessageBox.Show("Độc giả này không có sách đang mượn!", "Thông báo");
                }
            }
            else
            {
                dgvBorrowedBooks.SelectionChanged += (s, ev) =>
                {
                    if (dgvBorrowedBooks.CurrentRow != null)
                    {
                        var detail = (LoanDetail)dgvBorrowedBooks.CurrentRow.DataBoundItem;
                        var fine = LoanService.CalculateFine(detail.ExpiredDate);
                        txtFineAmount.Text = fine.ToString();
                    }
                };
            }
        }

        private void ConfigureGridColumns()
        {
            if (dgvBorrowedBooks.Columns.Count == 0) return;

            if (dgvBorrowedBooks.Columns["LoanDetailId"] != null)
                dgvBorrowedBooks.Columns["LoanDetailId"].Visible = false;
            if (dgvBorrowedBooks.Columns["LoanId"] != null)
                dgvBorrowedBooks.Columns["LoanId"].Visible = false;
            if (dgvBorrowedBooks.Columns["CopyId"] != null)
                dgvBorrowedBooks.Columns["CopyId"].Visible = false;
            if (dgvBorrowedBooks.Columns["LoanConditionId"] != null)
                dgvBorrowedBooks.Columns["LoanConditionId"].Visible = false;
            if (dgvBorrowedBooks.Columns["ReturnConditionId"] != null)
                dgvBorrowedBooks.Columns["ReturnConditionId"].Visible = false;

            if (dgvBorrowedBooks.Columns["LoanCode"] != null)
            {
                dgvBorrowedBooks.Columns["LoanCode"].HeaderText = "Mã phiếu";
                dgvBorrowedBooks.Columns["LoanCode"].Width = 100;
            }
            if (dgvBorrowedBooks.Columns["Barcode"] != null)
            {
                dgvBorrowedBooks.Columns["Barcode"].HeaderText = "Mã vạch";
                dgvBorrowedBooks.Columns["Barcode"].Width = 120;
            }
            if (dgvBorrowedBooks.Columns["BookTitleName"] != null)
            {
                dgvBorrowedBooks.Columns["BookTitleName"].HeaderText = "Tên sách";
                dgvBorrowedBooks.Columns["BookTitleName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            if (dgvBorrowedBooks.Columns["ExpiredDate"] != null)
            {
                dgvBorrowedBooks.Columns["ExpiredDate"].HeaderText = "Hạn trả";
                dgvBorrowedBooks.Columns["ExpiredDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvBorrowedBooks.Columns["ExpiredDate"].Width = 100;
            }
            if (dgvBorrowedBooks.Columns["LoanConditionName"] != null)
            {
                dgvBorrowedBooks.Columns["LoanConditionName"].HeaderText = "Tình trạng mượn";
                dgvBorrowedBooks.Columns["LoanConditionName"].Width = 130;
            }
            if (dgvBorrowedBooks.Columns["LoanDate"] != null)
            {
                dgvBorrowedBooks.Columns["LoanDate"].HeaderText = "Ngày mượn";
                dgvBorrowedBooks.Columns["LoanDate"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                dgvBorrowedBooks.Columns["LoanDate"].Width = 140;
            }
            if (dgvBorrowedBooks.Columns["ActualReturnDate"] != null)
            {
                dgvBorrowedBooks.Columns["ActualReturnDate"].HeaderText = "Ngày trả";
                dgvBorrowedBooks.Columns["ActualReturnDate"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                dgvBorrowedBooks.Columns["ActualReturnDate"].Width = 140;
            }
            if (dgvBorrowedBooks.Columns["FineAmount"] != null)
            {
                dgvBorrowedBooks.Columns["FineAmount"].HeaderText = "Tiền phạt";
                dgvBorrowedBooks.Columns["FineAmount"].DefaultCellStyle.Format = "N0";
                dgvBorrowedBooks.Columns["FineAmount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvBorrowedBooks.Columns["FineAmount"].Width = 100;
            }
            if (dgvBorrowedBooks.Columns["Note"] != null)
            {
                dgvBorrowedBooks.Columns["Note"].HeaderText = "Ghi chú";
                dgvBorrowedBooks.Columns["Note"].Width = 150;
            }
        }

        private void btnReturn_Click(object? sender, EventArgs e)
        {
            if (dgvBorrowedBooks.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sách cần trả!", "Thông báo");
                return;
            }

            var detail = (LoanDetail)dgvBorrowedBooks.CurrentRow.DataBoundItem;
            var returnConditionId = (int)cboReturnCondition.SelectedValue;
            if (!decimal.TryParse(txtFineAmount.Text, out var fineAmount)) fineAmount = 0;
            var note = txtNote.Text;

            if (LoanService.ReturnBook(detail.LoanDetailId, returnConditionId, fineAmount, note))
            {
                MessageBox.Show("Trả sách thành công!", "Thành công");
                LoadBorrowedBooks(showMessageIfEmpty: false); // Không hiển thị thông báo khi refresh
            }
            else
            {
                MessageBox.Show("Trả sách thất bại!", "Lỗi");
            }
        }
    }
}
