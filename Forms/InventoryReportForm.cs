using LTTQ_QLTV.BLL;

namespace LTTQ_QLTV.Forms
{
    public partial class InventoryReportForm : Form
    {
        public InventoryReportForm()
        {
            InitializeComponent();
        }

        private void InventoryReportForm_Load(object? sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                var inventory = BookService.GetAllBookCopies();
                dgvInventory.DataSource = inventory;
                
                // Calculate statistics
                var available = inventory.Count(x => x.StatusName == "Sẵn sàng");
                var onLoan = inventory.Count(x => x.StatusName == "Đang mượn");
                var maintenance = inventory.Count(x => x.StatusName == "Bảo trì");
                var lost = inventory.Count(x => x.StatusName == "Đã mất");
                
                // Update summary panel
                panelSummary.Controls.Clear();
                var lblSummary = new Label
                {
                    Text = $"Tổng: {inventory.Count} | Sẵn sàng: {available} | Đang mượn: {onLoan} | Bảo trì: {maintenance} | Đã mất: {lost}",
                    Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter
                };
                panelSummary.Controls.Add(lblSummary);
                
                ConfigureGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi");
            }
        }

        private void ConfigureGrid()
        {
            if (dgvInventory.Columns.Count == 0) return;
            
            // Hide ID columns
            HideColumn("CopyId");
            HideColumn("BookTitleId");
            HideColumn("BookStatusId");
            HideColumn("BookConditionId");
            HideColumn("CurrentStatus");
            HideColumn("CurrentCondition");
            
            // Configure column headers
            SetHeader("Barcode", "Mã vạch");
            SetHeader("BookTitleName", "Tên sách");
            SetHeader("CategoryName", "Thể loại");
            SetHeader("Position", "Vị trí kệ");
            SetHeader("StatusName", "Trạng thái");
            SetHeader("ConditionName", "Tình trạng");
            
            if (dgvInventory.Columns["AcquiredDate"] != null)
            {
                dgvInventory.Columns["AcquiredDate"].HeaderText = "Ngày nhập";
                dgvInventory.Columns["AcquiredDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
        }

        private void HideColumn(string columnName)
        {
            if (dgvInventory.Columns[columnName] != null)
                dgvInventory.Columns[columnName].Visible = false;
        }

        private void SetHeader(string columnName, string headerText)
        {
            if (dgvInventory.Columns[columnName] != null)
                dgvInventory.Columns[columnName].HeaderText = headerText;
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            this.Close();
        }
    }
}
