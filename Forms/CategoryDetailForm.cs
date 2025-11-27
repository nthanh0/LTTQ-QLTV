using LTTQ_QLTV.Models;
using LTTQ_QLTV.BLL;

namespace LTTQ_QLTV.Forms
{
    public partial class CategoryDetailForm : Form
    {
        private Category? _category;

        public CategoryDetailForm(Category? category = null)
        {
            _category = category;
            InitializeComponent();
        }

        private void CategoryDetailForm_Load(object? sender, EventArgs e)
        {
            if (_category != null)
            {
                LoadCategoryData();
                this.Text = "Sửa thông tin thể loại";
            }
            else
            {
                this.Text = "Thêm thể loại mới";
                lblCategoryId.Text = "(Tự động)";
            }
        }

        private void LoadCategoryData()
        {
            if (_category == null) return;

            lblCategoryId.Text = _category.CategoryId.ToString();
            txtCategoryCode.Text = _category.CategoryCode;
            txtCategoryName.Text = _category.CategoryName;
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryCode.Text))
            {
                MessageBox.Show("Vui lòng nhập mã thể loại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCategoryCode.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên thể loại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCategoryName.Focus();
                return;
            }

            var category = _category ?? new Category();
            category.CategoryCode = txtCategoryCode.Text.Trim();
            category.CategoryName = txtCategoryName.Text.Trim();

            bool success = _category == null 
                ? MasterDataService.InsertCategory(category) 
                : MasterDataService.UpdateCategory(category);

            if (success)
            {
                MessageBox.Show("Lưu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Lưu thất bại! Có thể mã thể loại đã tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            this.Close();
        }
    }
}
