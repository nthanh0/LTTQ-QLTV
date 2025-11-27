using LTTQ_QLTV.Models;
using LTTQ_QLTV.BLL;

namespace LTTQ_QLTV.Forms
{
    public partial class ReaderDetailForm : Form
    {
        private Reader? _reader;

        public ReaderDetailForm(Reader? reader = null)
        {
            _reader = reader;
            InitializeComponent();
        }

        private void ReaderDetailForm_Load(object? sender, EventArgs e)
        {
            LoadComboBoxes();
            
            if (_reader != null)
            {
                LoadReaderData();
                this.Text = "Sửa thông tin độc giả";
            }
            else
            {
                this.Text = "Thêm độc giả mới";
                lblReaderCode.Text = "(Tự động)";
                cboGender.SelectedIndex = 0;
                chkIsActive.Checked = true;
            }
        }

        private void LoadComboBoxes()
        {
            var readerTypes = MasterDataService.GetAllReaderTypes();
            cboReaderType.DataSource = readerTypes;
            cboReaderType.DisplayMember = "TypeName";
            cboReaderType.ValueMember = "ReaderTypeId";
            
            var departments = MasterDataService.GetAllDepartments();
            cboDepartment.DataSource = departments;
            cboDepartment.DisplayMember = "DepartmentName";
            cboDepartment.ValueMember = "DepartmentId";
        }

        private void LoadReaderData()
        {
            if (_reader == null) return;
            
            lblReaderCode.Text = _reader.ReaderCode;
            txtFullName.Text = _reader.FullName;
            cboGender.SelectedIndex = _reader.Gender == true ? 0 : 1;
            if (_reader.DateOfBirth.HasValue)
                dtpDateOfBirth.Value = _reader.DateOfBirth.Value;
            txtNationalId.Text = _reader.NationalId;
            if (_reader.ReaderTypeId.HasValue)
                cboReaderType.SelectedValue = _reader.ReaderTypeId.Value;
            if (_reader.DepartmentId.HasValue)
                cboDepartment.SelectedValue = _reader.DepartmentId.Value;
            txtEmail.Text = _reader.Email;
            txtTelephone.Text = _reader.Telephone;
            txtAddress.Text = _reader.Address;
            chkIsActive.Checked = _reader.IsActive;
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!", "Thông báo");
                return;
            }

            var reader = _reader ?? new Reader();
            reader.FullName = txtFullName.Text.Trim();
            reader.Gender = cboGender.SelectedIndex == 0;
            reader.DateOfBirth = dtpDateOfBirth.Value;
            reader.NationalId = txtNationalId.Text.Trim();
            reader.ReaderTypeId = (int?)cboReaderType.SelectedValue;
            reader.DepartmentId = (int?)cboDepartment.SelectedValue;
            reader.Email = txtEmail.Text.Trim();
            reader.Telephone = txtTelephone.Text.Trim();
            reader.Address = txtAddress.Text.Trim();
            reader.IsActive = chkIsActive.Checked;

            bool success = _reader == null ? ReaderService.Insert(reader) : ReaderService.Update(reader);

            if (success)
            {
                MessageBox.Show("Lưu thành công!", "Thông báo");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Lưu thất bại!", "Lỗi");
            }
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            this.Close();
        }
    }
}
