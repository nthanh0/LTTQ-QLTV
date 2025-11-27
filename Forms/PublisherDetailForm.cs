using LTTQ_QLTV.Models;
using LTTQ_QLTV.BLL;

namespace LTTQ_QLTV.Forms
{
    public partial class PublisherDetailForm : Form
    {
        private Publisher? _publisher;

        public PublisherDetailForm(Publisher? publisher = null)
        {
            _publisher = publisher;
            InitializeComponent();
        }

        private void PublisherDetailForm_Load(object? sender, EventArgs e)
        {
            if (_publisher != null)
            {
                LoadPublisherData();
                this.Text = "Sửa thông tin nhà xuất bản";
            }
            else
            {
                this.Text = "Thêm nhà xuất bản mới";
                lblPublisherId.Text = "(Tự động)";
            }
        }

        private void LoadPublisherData()
        {
            if (_publisher == null) return;

            lblPublisherId.Text = _publisher.PublisherId.ToString();
            txtPublisherName.Text = _publisher.PublisherName;
            txtAddress.Text = _publisher.Address;
            txtEmail.Text = _publisher.Email;
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPublisherName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên nhà xuất bản!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPublisherName.Focus();
                return;
            }

            var publisher = _publisher ?? new Publisher();
            publisher.PublisherName = txtPublisherName.Text.Trim();
            publisher.Address = txtAddress.Text.Trim();
            publisher.Email = txtEmail.Text.Trim();

            bool success = _publisher == null 
                ? MasterDataService.InsertPublisher(publisher) 
                : MasterDataService.UpdatePublisher(publisher);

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
