using LTTQ_QLTV.BLL;
using LTTQ_QLTV.Models;
using System.ComponentModel;

namespace LTTQ_QLTV.Forms
{
    public partial class BookManagementForm : Form
    {
        public BookManagementForm()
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
                if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
                var list = BookService.GetAllBookTitles();
                dgvBooks.DataSource = list;
                ConfigureGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi");
            }
        }

        private void ConfigureGrid()
        {
            if (dgvBooks.Columns.Count == 0) return;
            
            // Hide ID columns
            if (dgvBooks.Columns["BookTitleId"] != null) 
                dgvBooks.Columns["BookTitleId"].Visible = false;
            if (dgvBooks.Columns["CategoryId"] != null) 
                dgvBooks.Columns["CategoryId"].Visible = false;
            if (dgvBooks.Columns["PublisherId"] != null) 
                dgvBooks.Columns["PublisherId"].Visible = false;
            
            // Configure visible columns with Vietnamese headers
            if (dgvBooks.Columns["BookCode"] != null) 
                dgvBooks.Columns["BookCode"].HeaderText = "Mã";
            if (dgvBooks.Columns["Name"] != null) 
                dgvBooks.Columns["Name"].HeaderText = "Tên sách";
            if (dgvBooks.Columns["YearOfPublic"] != null) 
                dgvBooks.Columns["YearOfPublic"].HeaderText = "Năm XB";
            if (dgvBooks.Columns["NumOfPage"] != null) 
                dgvBooks.Columns["NumOfPage"].HeaderText = "Trang";
            if (dgvBooks.Columns["Cost"] != null) 
            { 
                dgvBooks.Columns["Cost"].HeaderText = "Giá"; 
                dgvBooks.Columns["Cost"].DefaultCellStyle.Format = "N0"; 
            }
            if (dgvBooks.Columns["CategoryName"] != null) 
                dgvBooks.Columns["CategoryName"].HeaderText = "Thể loại";
            if (dgvBooks.Columns["PublisherName"] != null) 
                dgvBooks.Columns["PublisherName"].HeaderText = "NXB";
            if (dgvBooks.Columns["ImageURL"] != null) 
                dgvBooks.Columns["ImageURL"].HeaderText = "Ảnh";
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                dgvBooks.DataSource = BookService.SearchBookTitles(txtSearch.Text.Trim());
            else LoadData();
        }

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadData();
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            
            var form = new BookDetailForm();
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

        private void dgvBooks_DoubleClick(object? sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            EditSelected();
        }

        private void EditSelected()
        {
            if (dgvBooks.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một đầu sách để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvBooks.CurrentRow.DataBoundItem is not BookTitle book) return;

            var form = new BookDetailForm(book);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvBooks.CurrentRow == null) return;
            if (dgvBooks.CurrentRow.DataBoundItem is not BookTitle book) return;
            if (MessageBox.Show($"Xóa đầu sách '{book.Name}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    LTTQ_QLTV.DAL.DatabaseHelper.ExecuteNonQuery("DELETE FROM BookTitle WHERE BookTitleId = @Id", new System.Data.SqlClient.SqlParameter[] { new("@Id", book.BookTitleId) });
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
                var books = BookService.SearchBookTitles(txtSearch.Text.Trim());
                dgvBooks.DataSource = books;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Real-time search error: {ex.Message}"); }
        }
    }
}
