using LTTQ_QLTV.BLL;
using LTTQ_QLTV.Models;

namespace LTTQ_QLTV.Forms
{
    public partial class PublisherManagementForm : Form
    {
        public PublisherManagementForm()
        {
            InitializeComponent();
        }

        private void PublisherManagementForm_Load(object? sender, EventArgs e)
        {
            txtSearch.TextChanged += txtSearch_TextChanged;
            LoadData();
        }
        
        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text)) { LoadData(); return; }
            try
            {
                var publishers = MasterDataService.GetAllPublishers()
                    .Where(p => p.PublisherName.Contains(txtSearch.Text, StringComparison.OrdinalIgnoreCase) || 
                               (p.Address?.Contains(txtSearch.Text, StringComparison.OrdinalIgnoreCase) ?? false))
                    .ToList();
                dgvPublishers.DataSource = publishers;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Real-time search error: {ex.Message}"); }
        }

        private void LoadData()
        {
            try
            {
                var publishers = MasterDataService.GetAllPublishers();
                dgvPublishers.DataSource = publishers;
                if (dgvPublishers.Columns["PublisherId"] != null) 
                    dgvPublishers.Columns["PublisherId"].HeaderText = "ID";
                if (dgvPublishers.Columns["PublisherName"] != null) 
                    dgvPublishers.Columns["PublisherName"].HeaderText = "Tên nhà xuất bản";
                if (dgvPublishers.Columns["Address"] != null) 
                    dgvPublishers.Columns["Address"].HeaderText = "Địa chỉ";
                if (dgvPublishers.Columns["Email"] != null) 
                    dgvPublishers.Columns["Email"].HeaderText = "Email";
            }
            catch (Exception ex)
            { 
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); 
            }
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text)) 
            { 
                LoadData(); 
                return; 
            }
            var publishers = MasterDataService.GetAllPublishers()
                .Where(p => p.PublisherName.Contains(txtSearch.Text, StringComparison.OrdinalIgnoreCase) || 
                           (p.Address?.Contains(txtSearch.Text, StringComparison.OrdinalIgnoreCase) ?? false))
                .ToList();
            dgvPublishers.DataSource = publishers;
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            var form = new PublisherDetailForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void btnEdit_Click(object? sender, EventArgs e) => EditSelected();

        private void dgvPublishers_DoubleClick(object? sender, EventArgs e) => EditSelected();

        private void EditSelected()
        {
            if (dgvPublishers.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn nhà xuất bản cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvPublishers.CurrentRow.DataBoundItem is not Publisher publisher) return;

            var form = new PublisherDetailForm(publisher);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvPublishers.CurrentRow == null) return;
            var publisher = (Publisher)dgvPublishers.CurrentRow.DataBoundItem;
            if (MessageBox.Show($"Xóa '{publisher.PublisherName}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (MasterDataService.DeletePublisher(publisher.PublisherId)) 
                { 
                    MessageBox.Show("Xóa thành công!"); 
                    LoadData(); 
                }
                else 
                { 
                    MessageBox.Show("Xóa thất bại! NXB đang được sử dụng.", "Lỗi"); 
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
