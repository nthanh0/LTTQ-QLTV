using LTTQ_QLTV.BLL;
using LTTQ_QLTV.Models;
using LTTQ_QLTV.DAL;
using System.ComponentModel;

namespace LTTQ_QLTV.Forms
{
    public partial class BookCopyManagementForm : Form
    {
        public BookCopyManagementForm()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            txtSearch.TextChanged += txtSearch_TextChanged;
            LoadData();
        }

        private void LoadData()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            try
            {
                var list = BookService.GetAllBookCopies();
                dgvCopies.DataSource = list;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi");
            }
        }

        private void ConfigureGrid()
        {
            try
            {
                if (dgvCopies.Columns.Count == 0) return;
                HideColumn("CopyId");
                HideColumn("BookTitleId");
                HideColumn("BookStatusId");
                HideColumn("BookConditionId");
                HideColumn("CurrentStatus");
                HideColumn("CurrentCondition");

                SetHeader("Barcode", "Mã vạch", 120);
                SetHeaderFill("BookTitleName", "Tên sách");
                SetHeader("CategoryName", "Thể loại", 150);
                SetHeader("Position", "Vị trí kệ", 100);
                SetHeader("StatusName", "Trạng thái", 120);
                SetHeader("ConditionName", "Tình trạng", 120);
                if (dgvCopies.Columns["AcquiredDate"] != null)
                {
                    dgvCopies.Columns["AcquiredDate"].HeaderText = "Ngày nhập";
                    dgvCopies.Columns["AcquiredDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    dgvCopies.Columns["AcquiredDate"].Width = 100;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ConfigureGrid Error: {ex.Message}");
            }
        }

        private void HideColumn(string name)
        {
            if (dgvCopies.Columns[name] != null)
                dgvCopies.Columns[name].Visible = false;
        }

        private void SetHeader(string name, string header, int width)
        {
            if (dgvCopies.Columns[name] != null)
            {
                dgvCopies.Columns[name].HeaderText = header;
                dgvCopies.Columns[name].Width = width;
            }
        }

        private void SetHeaderFill(string name, string header)
        {
            if (dgvCopies.Columns[name] != null)
            {
                dgvCopies.Columns[name].HeaderText = header;
                dgvCopies.Columns[name].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            try
            {
                if (string.IsNullOrWhiteSpace(txtSearch.Text)) { LoadData(); return; }
                var keyword = txtSearch.Text.Trim().ToLower();
                var filtered = BookService.GetAllBookCopies()
                    .Where(c => (c.Barcode?.ToLower().Contains(keyword) ?? false) || (c.BookTitleName?.ToLower().Contains(keyword) ?? false))
                    .ToList();
                dgvCopies.DataSource = filtered;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tìm kiếm: {ex.Message}");
            }
        }

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadData();
        }

        private void dgvCopies_DoubleClick(object? sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            EditSelected();
        }

        private void dgvCopies_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            ConfigureGrid();
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            
            var form = new BookCopyDetailForm();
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

        private void EditSelected()
        {
            if (dgvCopies.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một bản sao để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvCopies.CurrentRow.DataBoundItem is not BookCopy copy) return;

            var form = new BookCopyDetailForm(copy);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvCopies.CurrentRow == null) return;
            if (dgvCopies.CurrentRow.DataBoundItem is not BookCopy copy) return;
            if (MessageBox.Show($"Xóa bản sao '{copy.Barcode}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    DatabaseHelper.ExecuteNonQuery("DELETE FROM BookCopy WHERE CopyId=@Id", new System.Data.SqlClient.SqlParameter[] { new("@Id", copy.CopyId) });
                    MessageBox.Show("Xóa thành công!");
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Xóa thất bại: {ex.Message}");
                }
            }
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            if (string.IsNullOrWhiteSpace(txtSearch.Text)) { LoadData(); return; }
            try
            {
                var keyword = txtSearch.Text.Trim().ToLower();
                var filtered = BookService.GetAllBookCopies()
                    .Where(c => (c.Barcode?.ToLower().Contains(keyword) ?? false) || 
                               (c.BookTitleName?.ToLower().Contains(keyword) ?? false))
                    .ToList();
                dgvCopies.DataSource = filtered;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Real-time search error: {ex.Message}"); }
        }
    }
}
