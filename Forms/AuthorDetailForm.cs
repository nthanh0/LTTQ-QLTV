using LTTQ_QLTV.Models;
using LTTQ_QLTV.BLL;

namespace LTTQ_QLTV.Forms
{
    public partial class AuthorDetailForm : Form
    {
        private Author? _author;

        public AuthorDetailForm(Author? author = null)
        {
            _author = author;
            InitializeComponent();
        }

        private void AuthorDetailForm_Load(object? sender, EventArgs e)
        {
            if (_author != null)
            {
                LoadAuthorData();
                this.Text = "Sửa thông tin tác giả";
            }
            else
            {
                this.Text = "Thêm tác giả mới";
                lblAuthorId.Text = "(Tự động)";
            }
        }

        private void LoadAuthorData()
        {
            if (_author == null) return;

            lblAuthorId.Text = _author.AuthorId.ToString();
            txtAuthorName.Text = _author.AuthorName;
            txtWebsite.Text = _author.Website;
            txtNote.Text = _author.Note;
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAuthorName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên tác giả!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAuthorName.Focus();
                return;
            }

            var author = _author ?? new Author();
            author.AuthorName = txtAuthorName.Text.Trim();
            author.Website = txtWebsite.Text.Trim();
            author.Note = txtNote.Text.Trim();

            bool success = _author == null 
                ? MasterDataService.InsertAuthor(author) 
                : MasterDataService.UpdateAuthor(author);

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
