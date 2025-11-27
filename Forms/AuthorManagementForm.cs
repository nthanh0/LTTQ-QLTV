using LTTQ_QLTV.BLL;
using LTTQ_QLTV.Models;
using System.ComponentModel;

namespace LTTQ_QLTV.Forms
{
    public partial class AuthorManagementForm : Form
    {
        public AuthorManagementForm()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            txtSearch.TextChanged += txtSearch_TextChanged;
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                var authors = MasterDataService.GetAllAuthors();
                dgvAuthors.DataSource = authors;
                if (dgvAuthors.Columns["AuthorId"] != null)
                    dgvAuthors.Columns["AuthorId"].HeaderText = "ID";
                if (dgvAuthors.Columns["AuthorName"] != null)
                    dgvAuthors.Columns["AuthorName"].HeaderText = "Tên tác giả";
                if (dgvAuthors.Columns["Website"] != null)
                    dgvAuthors.Columns["Website"].HeaderText = "Website";
                if (dgvAuthors.Columns["Note"] != null)
                    dgvAuthors.Columns["Note"].HeaderText = "Ghi chú";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi");
            }
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            if (string.IsNullOrWhiteSpace(txtSearch.Text)) { LoadData(); return; }
            try
            {
                var authors = MasterDataService.GetAllAuthors()
                    .Where(a => a.AuthorName.Contains(txtSearch.Text, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                dgvAuthors.DataSource = authors;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Real-time search error: {ex.Message}"); }
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            if (string.IsNullOrWhiteSpace(txtSearch.Text)) { LoadData(); return; }
            var authors = MasterDataService.GetAllAuthors()
                .Where(a => a.AuthorName.Contains(txtSearch.Text, StringComparison.OrdinalIgnoreCase))
                .ToList();
            dgvAuthors.DataSource = authors;
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            var form = new AuthorDetailForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void btnEdit_Click(object? sender, EventArgs e) => EditSelected();
        private void dgvAuthors_DoubleClick(object? sender, EventArgs e) => EditSelected();

        private void EditSelected()
        {
            if (dgvAuthors.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn tác giả cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvAuthors.CurrentRow.DataBoundItem is not Author author) return;

            var form = new AuthorDetailForm(author);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvAuthors.CurrentRow == null) return;
            if (dgvAuthors.CurrentRow.DataBoundItem is not Author author) return;
            if (MessageBox.Show($"Xóa tác giả '{author.AuthorName}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (MasterDataService.DeleteAuthor(author.AuthorId))
                {
                    MessageBox.Show("Xóa thành công!");
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại! Tác giả đang được sử dụng.", "Lỗi");
                }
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
    }
}
