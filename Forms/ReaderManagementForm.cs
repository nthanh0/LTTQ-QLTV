using LTTQ_QLTV.BLL;
using LTTQ_QLTV.Models;
using System.ComponentModel; // design-time check

namespace LTTQ_QLTV.Forms
{
    public partial class ReaderManagementForm : Form
    {
        public ReaderManagementForm()
        {
            InitializeComponent();
            // Tránh gọi truy vấn DB khi đang mở trong Designer (gây form trắng)
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            
            // Subscribe to DataBindingComplete event
            dgvReaders.DataBindingComplete += DgvReaders_DataBindingComplete;
            txtSearch.TextChanged += txtSearch_TextChanged;
            
            LoadData();
        }

        private void DgvReaders_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            // This ensures columns are configured AFTER data binding is complete
            ConfigureColumns();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            // Đảm bảo dữ liệu được nạp nếu chưa (phòng trường hợp constructor bị bỏ qua trong designer scenarios)
            if (dgvReaders.DataSource == null) LoadData();
        }

        private void LoadData()
        {
            try
            {
                var readers = ReaderService.GetAll();
                dgvReaders.DataSource = readers;
                // ConfigureColumns will be called by DataBindingComplete event
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureColumns()
        {
            if (dgvReaders.Columns.Count == 0) return;

            try
            {
                // Temporarily disable AutoSizeColumnsMode to set custom widths
                dgvReaders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

                // Hide unnecessary columns
                HideColumn("ReaderId");
                HideColumn("ReaderTypeId");
                HideColumn("DepartmentId");
                HideColumn("Gender"); // Hide raw Gender, show GenderDisplay

                // Configure visible columns with specific widths
                SetColumnHeader("ReaderCode", "Mã độc giả", 100);
                SetColumnHeader("FullName", "Họ tên", 150);
                SetColumnHeader("GenderDisplay", "Giới tính", 70);
                SetColumnHeader("DateOfBirth", "Ngày sinh", 100, "dd/MM/yyyy");
                SetColumnHeader("NationalId", "CMND/CCCD", 110);
                SetColumnHeader("ReaderTypeName", "Loại độc giả", 100);
                SetColumnHeader("Email", "Email", 180);
                SetColumnHeader("Telephone", "Điện thoại", 100);
                SetColumnHeader("DepartmentName", "Khoa/Phòng", 150);
                SetColumnHeader("Address", "Địa chỉ", 200);
                SetColumnHeader("IsActive", "Hoạt động", 80);

                // Set column order
                SetColumnDisplayIndex("ReaderCode", 0);
                SetColumnDisplayIndex("FullName", 1);
                SetColumnDisplayIndex("GenderDisplay", 2);
                SetColumnDisplayIndex("DateOfBirth", 3);
                SetColumnDisplayIndex("NationalId", 4);
                SetColumnDisplayIndex("ReaderTypeName", 5);
                SetColumnDisplayIndex("Email", 6);
                SetColumnDisplayIndex("Telephone", 7);
                SetColumnDisplayIndex("DepartmentName", 8);
                SetColumnDisplayIndex("Address", 9);
                SetColumnDisplayIndex("IsActive", 10);

                // Re-enable AutoSizeColumnsMode for remaining space
                dgvReaders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error configuring columns: {ex.Message}");
            }
        }

        private void HideColumn(string columnName)
        {
            if (dgvReaders.Columns[columnName] != null)
                dgvReaders.Columns[columnName].Visible = false;
        }

        private void SetColumnHeader(string columnName, string headerText, int? width = null, string? format = null)
        {
            if (dgvReaders.Columns[columnName] == null) return;

            dgvReaders.Columns[columnName].HeaderText = headerText;
            
            if (width.HasValue)
            {
                dgvReaders.Columns[columnName].Width = width.Value;
                dgvReaders.Columns[columnName].MinimumWidth = width.Value;
            }
            
            if (!string.IsNullOrEmpty(format))
                dgvReaders.Columns[columnName].DefaultCellStyle.Format = format;
        }

        private void SetColumnDisplayIndex(string columnName, int index)
        {
            if (dgvReaders.Columns[columnName] != null)
                dgvReaders.Columns[columnName].DisplayIndex = index;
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
                var readers = ReaderService.Search(txtSearch.Text.Trim());
                dgvReaders.DataSource = readers;
                // ConfigureColumns will be called by DataBindingComplete event
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tìm kiếm: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            
            var form = new ReaderDetailForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            EditSelectedReader();
        }

        private void dgvReaders_DoubleClick(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            EditSelectedReader();
        }

        private void EditSelectedReader()
        {
            if (dgvReaders.CurrentRow == null) return;
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            if (dgvReaders.CurrentRow.DataBoundItem is not Reader reader) return;

            var form = new ReaderDetailForm(reader);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            
            if (dgvReaders.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn độc giả cần xóa!", "Thông báo", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvReaders.CurrentRow.DataBoundItem is not Reader reader) return;

            var result = MessageBox.Show(
                $"Bạn có chắc muốn xóa độc giả {reader.FullName}?", 
                "Xác nhận xóa", 
                MessageBoxButtons.YesNo, 
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (ReaderService.Delete(reader.ReaderId))
                {
                    MessageBox.Show("Xóa thành công!", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại! Có thể độc giả này đang có sách mượn.", "Lỗi", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            txtSearch.Clear();
            LoadData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            this.Close();
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            if (string.IsNullOrWhiteSpace(txtSearch.Text)) { LoadData(); return; }
            try
            {
                var readers = ReaderService.Search(txtSearch.Text.Trim());
                dgvReaders.DataSource = readers;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Real-time search error: {ex.Message}"); }
        }
    }
}
