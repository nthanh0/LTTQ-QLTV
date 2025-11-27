using LTTQ_QLTV.BLL;
using LTTQ_QLTV.Models;
using System.ComponentModel;

namespace LTTQ_QLTV.Forms
{
    public partial class DepartmentManagementForm : Form
    {
        public DepartmentManagementForm()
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
                var departments = MasterDataService.GetAllDepartments()
                    .Where(d => d.DepartmentName.Contains(txtSearch.Text, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                dgvDepartments.DataSource = departments;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Real-time search error: {ex.Message}"); }
        }

        private void LoadData()
        {
            try
            {
                var departments = MasterDataService.GetAllDepartments();
                dgvDepartments.DataSource = departments;
                if (dgvDepartments.Columns["DepartmentId"] != null)
                    dgvDepartments.Columns["DepartmentId"].HeaderText = "ID";
                if (dgvDepartments.Columns["DepartmentName"] != null)
                    dgvDepartments.Columns["DepartmentName"].HeaderText = "Tên khoa/phòng ban";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi");
            }
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            if (string.IsNullOrWhiteSpace(txtSearch.Text)) { LoadData(); return; }
            var departments = MasterDataService.GetAllDepartments()
                .Where(d => d.DepartmentName.Contains(txtSearch.Text, StringComparison.OrdinalIgnoreCase)).ToList();
            dgvDepartments.DataSource = departments;
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            var form = new DepartmentDetailForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void btnEdit_Click(object? sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            EditSelected();
        }

        private void dgvDepartments_DoubleClick(object? sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            EditSelected();
        }

        private void EditSelected()
        {
            if (dgvDepartments.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn khoa/phòng ban để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvDepartments.CurrentRow.DataBoundItem is not Department department) return;

            var form = new DepartmentDetailForm(department);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            if (dgvDepartments.CurrentRow == null) return;
            if (dgvDepartments.CurrentRow.DataBoundItem is not Department department) return;
            if (MessageBox.Show($"Xóa '{department.DepartmentName}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (MasterDataService.DeleteDepartment(department.DepartmentId))
                {
                    MessageBox.Show("Xóa thành công!");
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại! Khoa/phòng ban đang được sử dụng.", "Lỗi");
                }
            }
        }

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            txtSearch.Clear();
            LoadData();
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            this.Close();
        }
    }
}
