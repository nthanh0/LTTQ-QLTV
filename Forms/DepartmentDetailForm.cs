using LTTQ_QLTV.Models;
using LTTQ_QLTV.BLL;

namespace LTTQ_QLTV.Forms
{
    public partial class DepartmentDetailForm : Form
    {
        private Department? _department;

        public DepartmentDetailForm(Department? department = null)
        {
            _department = department;
            InitializeComponent();
        }

        private void DepartmentDetailForm_Load(object? sender, EventArgs e)
        {
            if (_department != null)
            {
                LoadDepartmentData();
                this.Text = "Sửa thông tin phòng/khoa";
            }
            else
            {
                this.Text = "Thêm phòng/khoa mới";
                lblDepartmentId.Text = "(Tự động)";
            }
        }

        private void LoadDepartmentData()
        {
            if (_department == null) return;

            lblDepartmentId.Text = _department.DepartmentId.ToString();
            txtDepartmentName.Text = _department.DepartmentName;
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDepartmentName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên phòng/khoa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDepartmentName.Focus();
                return;
            }

            var department = _department ?? new Department();
            department.DepartmentName = txtDepartmentName.Text.Trim();

            bool success = _department == null 
                ? MasterDataService.InsertDepartment(department) 
                : MasterDataService.UpdateDepartment(department);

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
