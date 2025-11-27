using LTTQ_QLTV.Models;
using LTTQ_QLTV.BLL;

namespace LTTQ_QLTV.Forms
{
    public partial class BookDetailForm : Form
    {
        private BookTitle? _book;

        public BookDetailForm(BookTitle? book = null)
        {
            _book = book;
            InitializeComponent();
        }

        private void BookDetailForm_Load(object? sender, EventArgs e)
        {
            LoadComboBoxes();
            
            if (_book != null)
            {
                LoadBookData();
                this.Text = "Sửa thông tin đầu sách";
            }
            else
            {
                this.Text = "Thêm đầu sách mới";
                lblBookCode.Text = "(Tự động)";
            }
        }

        private void LoadComboBoxes()
        {
            var categories = MasterDataService.GetAllCategories();
            cboCategory.DataSource = categories;
            cboCategory.DisplayMember = "CategoryName";
            cboCategory.ValueMember = "CategoryId";
            
            var publishers = MasterDataService.GetAllPublishers();
            cboPublisher.DataSource = publishers;
            cboPublisher.DisplayMember = "PublisherName";
            cboPublisher.ValueMember = "PublisherId";
        }

        private void LoadBookData()
        {
            if (_book == null) return;
            
            lblBookCode.Text = _book.BookCode;
            txtName.Text = _book.Name;
            txtYear.Text = _book.YearOfPublic?.ToString() ?? "";
            txtPages.Text = _book.NumOfPage?.ToString() ?? "";
            txtCost.Text = _book.Cost?.ToString() ?? "";
            txtImageUrl.Text = _book.ImageURL ?? "";
            
            if (_book.CategoryId.HasValue)
                cboCategory.SelectedValue = _book.CategoryId.Value;
            if (_book.PublisherId.HasValue)
                cboPublisher.SelectedValue = _book.PublisherId.Value;
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            if (cboCategory.SelectedValue == null || cboPublisher.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn thể loại và nhà xuất bản!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var book = _book ?? new BookTitle();
            book.Name = txtName.Text.Trim();
            book.YearOfPublic = int.TryParse(txtYear.Text, out var year) ? year : null;
            book.NumOfPage = int.TryParse(txtPages.Text, out var pages) ? pages : null;
            book.Cost = decimal.TryParse(txtCost.Text, out var cost) ? cost : null;
            book.CategoryId = cboCategory.SelectedValue is int catId ? catId : null;
            book.PublisherId = cboPublisher.SelectedValue is int pubId ? pubId : null;
            book.ImageURL = string.IsNullOrWhiteSpace(txtImageUrl.Text) ? null : txtImageUrl.Text.Trim();

            bool success = _book == null 
                ? BookService.InsertBookTitle(book) 
                : BookService.UpdateBookTitle(book);

            if (success)
            {
                MessageBox.Show("Lưu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Lưu thất bại! Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            this.Close();
        }
    }
}
