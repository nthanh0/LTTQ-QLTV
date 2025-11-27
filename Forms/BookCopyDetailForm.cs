using LTTQ_QLTV.Models;
using LTTQ_QLTV.BLL;

namespace LTTQ_QLTV.Forms
{
    public partial class BookCopyDetailForm : Form
    {
        private BookCopy? _copy;

        public BookCopyDetailForm(BookCopy? copy = null)
        {
            _copy = copy;
            InitializeComponent();
        }

        private void BookCopyDetailForm_Load(object? sender, EventArgs e)
        {
            LoadComboBoxes();
            
            if (_copy != null)
            {
                LoadCopyData();
                this.Text = "Sửa thông tin bản sao";
            }
            else
            {
                this.Text = "Thêm bản sao mới";
                lblCopyId.Text = "(Mới)";
                dtpAcquired.Value = DateTime.Now;
                
                // Set default values
                if (cboStatus.Items.Count > 0) cboStatus.SelectedIndex = 0;
                if (cboCondition.Items.Count > 0) cboCondition.SelectedIndex = 0;
            }
        }

        private void LoadComboBoxes()
        {
            var titles = BookService.GetAllBookTitles();
            cboTitle.DataSource = titles;
            cboTitle.DisplayMember = "Name";
            cboTitle.ValueMember = "BookTitleId";

            var statuses = MasterDataService.GetAllBookStatuses();
            cboStatus.DataSource = statuses;
            cboStatus.DisplayMember = "StatusName";
            cboStatus.ValueMember = "StatusId";

            var conditions = MasterDataService.GetAllBookConditions();
            cboCondition.DataSource = conditions;
            cboCondition.DisplayMember = "ConditionName";
            cboCondition.ValueMember = "ConditionId";
        }

        private void LoadCopyData()
        {
            if (_copy == null) return;
            
            lblCopyId.Text = _copy.CopyId.ToString();
            txtBarcode.Text = _copy.Barcode;
            txtPosition.Text = _copy.Position ?? "";
            dtpAcquired.Value = _copy.AcquiredDate;
            
            if (_copy.BookTitleId > 0)
                cboTitle.SelectedValue = _copy.BookTitleId;
            if (_copy.BookStatusId > 0)
                cboStatus.SelectedValue = _copy.BookStatusId;
            if (_copy.BookConditionId > 0)
                cboCondition.SelectedValue = _copy.BookConditionId;
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBarcode.Text))
            {
                MessageBox.Show("Vui lòng nhập mã vạch!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBarcode.Focus();
                return;
            }

            if (cboTitle.SelectedValue == null || cboStatus.SelectedValue == null || cboCondition.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var copy = _copy ?? new BookCopy();
            copy.Barcode = txtBarcode.Text.Trim();
            copy.BookTitleId = Convert.ToInt32(cboTitle.SelectedValue);
            copy.Position = string.IsNullOrWhiteSpace(txtPosition.Text) ? null : txtPosition.Text.Trim();
            copy.BookStatusId = Convert.ToInt32(cboStatus.SelectedValue);
            copy.BookConditionId = Convert.ToInt32(cboCondition.SelectedValue);
            copy.AcquiredDate = dtpAcquired.Value;

            bool success = _copy == null 
                ? BookService.InsertBookCopy(copy) 
                : BookService.UpdateBookCopy(copy);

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
