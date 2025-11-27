using LTTQ_QLTV.BLL;
using LTTQ_QLTV.Models;
using System.ComponentModel;

namespace LTTQ_QLTV.Forms
{
    public partial class CategoryManagementForm : Form
    {
        public CategoryManagementForm()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            txtSearch.TextChanged += txtSearch_TextChanged;
            LoadData();
        }
        
        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            if (string.IsNullOrWhiteSpace(txtSearch.Text)) { LoadData(); return; }
            try
            {
                var categories = MasterDataService.GetAllCategories()
                    .Where(c => c.CategoryName.Contains(txtSearch.Text, StringComparison.OrdinalIgnoreCase) 
                             || c.CategoryCode.Contains(txtSearch.Text, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                dgvCategories.DataSource = categories;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Real-time search error: {ex.Message}"); }
        }

        private void LoadData()
        {
            try
            {
                var categories = MasterDataService.GetAllCategories();
                dgvCategories.DataSource = categories;
                
                if (dgvCategories.Columns["CategoryId"] != null) 
                    dgvCategories.Columns["CategoryId"].HeaderText = "ID";
                if (dgvCategories.Columns["CategoryCode"] != null) 
                    dgvCategories.Columns["CategoryCode"].HeaderText = "Mã thể loại";
                if (dgvCategories.Columns["CategoryName"] != null) 
                    dgvCategories.Columns["CategoryName"].HeaderText = "Tên thể loại";
            }
            catch (Exception ex)
            { 
                MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); 
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            if (string.IsNullOrWhiteSpace(txtSearch.Text)) 
            { 
                LoadData(); 
                return; 
            }
            
            try
            {
                var categories = MasterDataService.GetAllCategories()
                    .Where(c => c.CategoryName.Contains(txtSearch.Text, StringComparison.OrdinalIgnoreCase) 
                             || c.CategoryCode.Contains(txtSearch.Text, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                dgvCategories.DataSource = categories;
            }
            catch (Exception ex)
            { 
                MessageBox.Show($"Lỗi khi tìm kiếm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); 
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            var form = new CategoryDetailForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            EditSelected();
        }

        private void dgvCategories_DoubleClick(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            EditSelected();
        }

        private void EditSelected()
        {
            if (dgvCategories.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn thể loại cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvCategories.CurrentRow.DataBoundItem is not Category category) return;

            var form = new CategoryDetailForm(category);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCategories.CurrentRow == null) 
            { 
                MessageBox.Show("Vui lòng chọn thể loại cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); 
                return; 
            }
            
            if (dgvCategories.CurrentRow.DataBoundItem is not Category category) return;
            
            if (MessageBox.Show($"Bạn có chắc muốn xóa thể loại '{category.CategoryName}'?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (MasterDataService.DeleteCategory(category.CategoryId)) 
                { 
                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information); 
                    LoadData(); 
                }
                else 
                { 
                    MessageBox.Show("Xóa thất bại! Có thể thể loại này đang được sử dụng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); 
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
