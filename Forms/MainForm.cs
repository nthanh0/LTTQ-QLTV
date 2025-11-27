using System.Data;
using LTTQ_QLTV.BLL;
using LTTQ_QLTV.DAL;
using LTTQ_QLTV.Utilities;

namespace LTTQ_QLTV.Forms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            this.KeyPreview = true;
            this.KeyDown += MainForm_KeyDown;
            SetupDashboardButtons();
        }

        private void SetupDashboardButtons()
        {
            // Thiết lập con trỏ chuột cho các buttons
            lblBooksOnLoan.Cursor = Cursors.Hand;
            lblOverdueBooks.Cursor = Cursors.Hand;
            lblAvailableBooks.Cursor = Cursors.Hand;
            lblTotalReaders.Cursor = Cursors.Hand;
            lblBookTitles.Cursor = Cursors.Hand;
            lblBookCopies.Cursor = Cursors.Hand;
            
            // Đổi tên các buttons thành chức năng
            lblBooksOnLoan.Text = "Mượn sách\n(F1)";
            lblOverdueBooks.Text = "Trả sách\n(F2)";
            lblAvailableBooks.Text = "Danh sách độc giả";
            lblTotalReaders.Text = "Danh sách phiếu mượn\n(F3)";
            lblBookTitles.Text = "Quản lý đầu sách";
            lblBookCopies.Text = "Quản lý kho sách";
            
            // Thêm sự kiện click
            lblBooksOnLoan.Click += (s, e) => menuMuonSach_Click(s, e);
            lblOverdueBooks.Click += (s, e) => menuTraSach_Click(s, e);
            lblAvailableBooks.Click += (s, e) => menuQLDocGia_Click(s, e);
            lblTotalReaders.Click += (s, e) => menuQLPhieuMuon_Click(s, e);
            lblBookTitles.Click += (s, e) => menuQLDauSach_Click(s, e);
            lblBookCopies.Click += (s, e) => menuQLBanSao_Click(s, e);
            
            // Thêm hiệu ứng hover
            lblBooksOnLoan.MouseEnter += Label_MouseEnter;
            lblBooksOnLoan.MouseLeave += Label_MouseLeave;
            lblOverdueBooks.MouseEnter += Label_MouseEnter;
            lblOverdueBooks.MouseLeave += Label_MouseLeave;
            lblAvailableBooks.MouseEnter += Label_MouseEnter;
            lblAvailableBooks.MouseLeave += Label_MouseLeave;
            lblTotalReaders.MouseEnter += Label_MouseEnter;
            lblTotalReaders.MouseLeave += Label_MouseLeave;
            lblBookTitles.MouseEnter += Label_MouseEnter;
            lblBookTitles.MouseLeave += Label_MouseLeave;
            lblBookCopies.MouseEnter += Label_MouseEnter;
            lblBookCopies.MouseLeave += Label_MouseLeave;
        }

        private void Label_MouseEnter(object? sender, EventArgs e)
        {
            if (sender is Label lbl)
            {
                lbl.BackColor = SystemColors.ControlLight;
            }
        }

        private void Label_MouseLeave(object? sender, EventArgs e)
        {
            if (sender is Label lbl)
            {
                lbl.BackColor = SystemColors.Window;
            }
        }

        private void menuDangXuat_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                SessionManager.Logout();
                this.Hide();
                var login = new LoginForm();
                if (login.ShowDialog() == DialogResult.OK)
                {
                    this.Show();
                    MainForm_Load(sender!, e!);
                }
                else Application.Exit();
            }
        }
        
        private void menuThoat_Click(object? sender, EventArgs e) => Application.Exit();
        private void menuTheLoai_Click(object? sender, EventArgs e) => new CategoryManagementForm().ShowDialog();
        private void menuTacGia_Click(object? sender, EventArgs e) => new AuthorManagementForm().ShowDialog();
        private void menuNXB_Click(object? sender, EventArgs e) => new PublisherManagementForm().ShowDialog();
        private void menuKhoa_Click(object? sender, EventArgs e) => new DepartmentManagementForm().ShowDialog();
        private void menuQLDauSach_Click(object? sender, EventArgs e) => new BookManagementForm().ShowDialog();
        private void menuQLBanSao_Click(object? sender, EventArgs e) => new BookCopyManagementForm().ShowDialog();
        private void menuQLDocGia_Click(object? sender, EventArgs e) => new ReaderManagementForm().ShowDialog();
        private void menuTinhTrangKho_Click(object? sender, EventArgs e) => new InventoryReportForm().ShowDialog();

        private void MainForm_Load(object sender, EventArgs e)
        {
            lblUser.Text = $"Người dùng: {SessionManager.GetCurrentUserName()} ({SessionManager.GetCurrentUserRole()})";
            ConfigureMenuByRole();
        }

        private void ConfigureMenuByRole()
        {
            if (SessionManager.IsAdmin) return;
            if (SessionManager.IsLibrarian)
            {
                menuDanhMuc.Visible = false;
                return;
            }
            if (SessionManager.IsReader)
            {
                menuDanhMuc.Visible = false;
                menuSach.Visible = false;
                menuDocGia.Visible = false;
                menuMuonTra.Visible = false;
                menuBaoCao.Visible = false;
                panelStats.Visible = false;
            }
        }

        private void MainForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1) menuMuonSach_Click(sender, e);
            else if (e.KeyCode == Keys.F2) menuTraSach_Click(sender, e);
            else if (e.KeyCode == Keys.F3) menuQLPhieuMuon_Click(sender, e);
        }

        private void menuMuonSach_Click(object? sender, EventArgs e)
        {
            var form = new BorrowBookForm();
            form.ShowDialog();
        }

        private void menuTraSach_Click(object? sender, EventArgs e)
        {
            var form = new ReturnBookForm();
            form.ShowDialog();
        }

        private void menuQLPhieuMuon_Click(object? sender, EventArgs e)
        {
            var form = new LoanManagementForm();
            form.ShowDialog();
        }
    }
}
