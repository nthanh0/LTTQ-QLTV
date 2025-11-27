namespace LTTQ_QLTV.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuHeThong;
        private ToolStripMenuItem menuDangXuat;
        private ToolStripMenuItem menuThoat;
        private ToolStripMenuItem menuDanhMuc;
        private ToolStripMenuItem menuTheLoai;
        private ToolStripMenuItem menuTacGia;
        private ToolStripMenuItem menuNXB;
        private ToolStripMenuItem menuKhoa;
        private ToolStripMenuItem menuSach;
        private ToolStripMenuItem menuQLDauSach;
        private ToolStripMenuItem menuQLBanSao;
        private ToolStripMenuItem menuDocGia;
        private ToolStripMenuItem menuQLDocGia;
        private ToolStripMenuItem menuMuonTra;
        private ToolStripMenuItem menuMuonSach;
        private ToolStripMenuItem menuTraSach;
        private ToolStripMenuItem menuQLPhieuMuon;
        private ToolStripMenuItem menuBaoCao;
        private ToolStripMenuItem menuTinhTrangKho;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblStatus;
        private ToolStripStatusLabel lblUser;
        private Panel panelDashboard;
        private Label lblTitle;
        private TableLayoutPanel panelStats;
        private Panel pnlBooksOnLoan;
        private Panel pnlOverdueBooks;
        private Panel pnlAvailableBooks;
        private Panel pnlTotalReaders;
        private Panel pnlBookTitles;
        private Panel pnlBookCopies;
        private Label lblBooksOnLoan;
        private Label lblOverdueBooks;
        private Label lblAvailableBooks;
        private Label lblTotalReaders;
        private Label lblBookTitles;
        private Label lblBookCopies;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            menuHeThong = new ToolStripMenuItem();
            menuDangXuat = new ToolStripMenuItem();
            menuThoat = new ToolStripMenuItem();
            menuDanhMuc = new ToolStripMenuItem();
            menuTheLoai = new ToolStripMenuItem();
            menuTacGia = new ToolStripMenuItem();
            menuNXB = new ToolStripMenuItem();
            menuKhoa = new ToolStripMenuItem();
            menuSach = new ToolStripMenuItem();
            menuQLDauSach = new ToolStripMenuItem();
            menuQLBanSao = new ToolStripMenuItem();
            menuDocGia = new ToolStripMenuItem();
            menuQLDocGia = new ToolStripMenuItem();
            menuMuonTra = new ToolStripMenuItem();
            menuMuonSach = new ToolStripMenuItem();
            menuTraSach = new ToolStripMenuItem();
            menuQLPhieuMuon = new ToolStripMenuItem();
            menuBaoCao = new ToolStripMenuItem();
            menuTinhTrangKho = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            lblUser = new ToolStripStatusLabel();
            panelDashboard = new Panel();
            panelStats = new TableLayoutPanel();
            pnlBooksOnLoan = new Panel();
            lblBooksOnLoan = new Label();
            pnlOverdueBooks = new Panel();
            lblOverdueBooks = new Label();
            pnlAvailableBooks = new Panel();
            lblAvailableBooks = new Label();
            pnlTotalReaders = new Panel();
            lblTotalReaders = new Label();
            pnlBookTitles = new Panel();
            lblBookTitles = new Label();
            pnlBookCopies = new Panel();
            lblBookCopies = new Label();
            lblTitle = new Label();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            panelDashboard.SuspendLayout();
            panelStats.SuspendLayout();
            pnlBooksOnLoan.SuspendLayout();
            pnlOverdueBooks.SuspendLayout();
            pnlAvailableBooks.SuspendLayout();
            pnlTotalReaders.SuspendLayout();
            pnlBookTitles.SuspendLayout();
            pnlBookCopies.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuHeThong, menuDanhMuc, menuSach, menuDocGia, menuMuonTra, menuBaoCao });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1200, 24);
            menuStrip1.TabIndex = 0;
            // 
            // menuHeThong
            // 
            menuHeThong.DropDownItems.AddRange(new ToolStripItem[] { menuDangXuat, menuThoat });
            menuHeThong.Name = "menuHeThong";
            menuHeThong.Size = new Size(69, 20);
            menuHeThong.Text = "Hệ thống";
            // 
            // menuDangXuat
            // 
            menuDangXuat.Name = "menuDangXuat";
            menuDangXuat.Size = new Size(145, 22);
            menuDangXuat.Text = "Đăng xuất";
            menuDangXuat.Click += menuDangXuat_Click;
            // 
            // menuThoat
            // 
            menuThoat.Name = "menuThoat";
            menuThoat.Size = new Size(145, 22);
            menuThoat.Text = "Thoát";
            menuThoat.Click += menuThoat_Click;
            // 
            // menuDanhMuc
            // 
            menuDanhMuc.DropDownItems.AddRange(new ToolStripItem[] { menuTheLoai, menuTacGia, menuNXB, menuKhoa });
            menuDanhMuc.Name = "menuDanhMuc";
            menuDanhMuc.Size = new Size(74, 20);
            menuDanhMuc.Text = "Danh mục";
            // 
            // menuTheLoai
            // 
            menuTheLoai.Name = "menuTheLoai";
            menuTheLoai.Size = new Size(164, 22);
            menuTheLoai.Text = "Thể loại sách";
            menuTheLoai.Click += menuTheLoai_Click;
            // 
            // menuTacGia
            // 
            menuTacGia.Name = "menuTacGia";
            menuTacGia.Size = new Size(164, 22);
            menuTacGia.Text = "Tác giả";
            menuTacGia.Click += menuTacGia_Click;
            // 
            // menuNXB
            // 
            menuNXB.Name = "menuNXB";
            menuNXB.Size = new Size(164, 22);
            menuNXB.Text = "Nhà xuất bản";
            menuNXB.Click += menuNXB_Click;
            // 
            // menuKhoa
            // 
            menuKhoa.Name = "menuKhoa";
            menuKhoa.Size = new Size(164, 22);
            menuKhoa.Text = "Khoa/Phòng ban";
            menuKhoa.Click += menuKhoa_Click;
            // 
            // menuSach
            // 
            menuSach.DropDownItems.AddRange(new ToolStripItem[] { menuQLDauSach, menuQLBanSao });
            menuSach.Name = "menuSach";
            menuSach.Size = new Size(44, 20);
            menuSach.Text = "Sách";
            // 
            // menuQLDauSach
            // 
            menuQLDauSach.Name = "menuQLDauSach";
            menuQLDauSach.Size = new Size(165, 22);
            menuQLDauSach.Text = "Quản lý đầu sách";
            menuQLDauSach.Click += menuQLDauSach_Click;
            // 
            // menuQLBanSao
            // 
            menuQLBanSao.Name = "menuQLBanSao";
            menuQLBanSao.Size = new Size(165, 22);
            menuQLBanSao.Text = "Quản lý kho sách";
            menuQLBanSao.Click += menuQLBanSao_Click;
            // 
            // menuDocGia
            // 
            menuDocGia.DropDownItems.AddRange(new ToolStripItem[] { menuQLDocGia });
            menuDocGia.Name = "menuDocGia";
            menuDocGia.Size = new Size(59, 20);
            menuDocGia.Text = "Độc giả";
            // 
            // menuQLDocGia
            // 
            menuQLDocGia.Name = "menuQLDocGia";
            menuQLDocGia.Size = new Size(157, 22);
            menuQLDocGia.Text = "Quản lý độc giả";
            menuQLDocGia.Click += menuQLDocGia_Click;
            // 
            // menuMuonTra
            // 
            menuMuonTra.DropDownItems.AddRange(new ToolStripItem[] { menuMuonSach, menuTraSach, menuQLPhieuMuon });
            menuMuonTra.Name = "menuMuonTra";
            menuMuonTra.Size = new Size(68, 20);
            menuMuonTra.Text = "Mượn trả";
            // 
            // menuMuonSach
            // 
            menuMuonSach.Name = "menuMuonSach";
            menuMuonSach.ShortcutKeys = Keys.F1;
            menuMuonSach.Size = new Size(202, 22);
            menuMuonSach.Text = "Mượn sách";
            menuMuonSach.Click += menuMuonSach_Click;
            // 
            // menuTraSach
            // 
            menuTraSach.Name = "menuTraSach";
            menuTraSach.ShortcutKeys = Keys.F2;
            menuTraSach.Size = new Size(202, 22);
            menuTraSach.Text = "Trả sách";
            menuTraSach.Click += menuTraSach_Click;
            // 
            // menuQLPhieuMuon
            // 
            menuQLPhieuMuon.Name = "menuQLPhieuMuon";
            menuQLPhieuMuon.ShortcutKeys = Keys.F3;
            menuQLPhieuMuon.Size = new Size(202, 22);
            menuQLPhieuMuon.Text = "Quản lý phiếu mượn";
            menuQLPhieuMuon.Click += menuQLPhieuMuon_Click;
            // 
            // menuBaoCao
            // 
            menuBaoCao.DropDownItems.AddRange(new ToolStripItem[] { menuTinhTrangKho });
            menuBaoCao.Name = "menuBaoCao";
            menuBaoCao.Size = new Size(61, 20);
            menuBaoCao.Text = "Báo cáo";
            // 
            // menuTinhTrangKho
            // 
            menuTinhTrangKho.Name = "menuTinhTrangKho";
            menuTinhTrangKho.Size = new Size(151, 22);
            menuTinhTrangKho.Text = "Tình trạng kho";
            menuTinhTrangKho.Click += menuTinhTrangKho_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblStatus, lblUser });
            statusStrip1.Location = new Point(0, 726);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1200, 22);
            statusStrip1.TabIndex = 1;
            // 
            // lblStatus
            // 
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(54, 17);
            lblStatus.Text = "Sẵn sàng";
            // 
            // lblUser
            // 
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(1131, 17);
            lblUser.Spring = true;
            lblUser.TextAlign = ContentAlignment.MiddleRight;
            // 
            // panelDashboard
            // 
            panelDashboard.BackColor = SystemColors.Control;
            panelDashboard.Controls.Add(panelStats);
            panelDashboard.Controls.Add(lblTitle);
            panelDashboard.Dock = DockStyle.Fill;
            panelDashboard.Location = new Point(0, 24);
            panelDashboard.Name = "panelDashboard";
            panelDashboard.Padding = new Padding(20);
            panelDashboard.Size = new Size(1200, 702);
            panelDashboard.TabIndex = 2;
            // 
            // panelStats
            // 
            panelStats.ColumnCount = 3;
            panelStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            panelStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            panelStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            panelStats.Controls.Add(pnlBooksOnLoan, 0, 0);
            panelStats.Controls.Add(pnlOverdueBooks, 1, 0);
            panelStats.Controls.Add(pnlAvailableBooks, 2, 0);
            panelStats.Controls.Add(pnlTotalReaders, 0, 1);
            panelStats.Controls.Add(pnlBookTitles, 1, 1);
            panelStats.Controls.Add(pnlBookCopies, 2, 1);
            panelStats.Dock = DockStyle.Fill;
            panelStats.Location = new Point(20, 70);
            panelStats.Name = "panelStats";
            panelStats.Padding = new Padding(10);
            panelStats.RowCount = 2;
            panelStats.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            panelStats.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            panelStats.Size = new Size(1160, 612);
            panelStats.TabIndex = 1;
            // 
            // pnlBooksOnLoan
            // 
            pnlBooksOnLoan.BackColor = SystemColors.Control;
            pnlBooksOnLoan.Controls.Add(lblBooksOnLoan);
            pnlBooksOnLoan.Dock = DockStyle.Fill;
            pnlBooksOnLoan.Location = new Point(13, 13);
            pnlBooksOnLoan.Name = "pnlBooksOnLoan";
            pnlBooksOnLoan.Padding = new Padding(10);
            pnlBooksOnLoan.Size = new Size(374, 290);
            pnlBooksOnLoan.TabIndex = 0;
            // 
            // lblBooksOnLoan
            // 
            lblBooksOnLoan.BackColor = SystemColors.Window;
            lblBooksOnLoan.BorderStyle = BorderStyle.FixedSingle;
            lblBooksOnLoan.Dock = DockStyle.Fill;
            lblBooksOnLoan.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBooksOnLoan.ForeColor = SystemColors.ControlText;
            lblBooksOnLoan.Location = new Point(10, 10);
            lblBooksOnLoan.Name = "lblBooksOnLoan";
            lblBooksOnLoan.Size = new Size(354, 270);
            lblBooksOnLoan.TabIndex = 0;
            lblBooksOnLoan.Text = "Mượn sách\n(F1)";
            lblBooksOnLoan.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlOverdueBooks
            // 
            pnlOverdueBooks.BackColor = SystemColors.Control;
            pnlOverdueBooks.Controls.Add(lblOverdueBooks);
            pnlOverdueBooks.Dock = DockStyle.Fill;
            pnlOverdueBooks.Location = new Point(393, 13);
            pnlOverdueBooks.Name = "pnlOverdueBooks";
            pnlOverdueBooks.Padding = new Padding(10);
            pnlOverdueBooks.Size = new Size(374, 290);
            pnlOverdueBooks.TabIndex = 1;
            // 
            // lblOverdueBooks
            // 
            lblOverdueBooks.BackColor = SystemColors.Window;
            lblOverdueBooks.BorderStyle = BorderStyle.FixedSingle;
            lblOverdueBooks.Dock = DockStyle.Fill;
            lblOverdueBooks.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblOverdueBooks.ForeColor = SystemColors.ControlText;
            lblOverdueBooks.Location = new Point(10, 10);
            lblOverdueBooks.Name = "lblOverdueBooks";
            lblOverdueBooks.Size = new Size(354, 270);
            lblOverdueBooks.TabIndex = 0;
            lblOverdueBooks.Text = "Trả sách\n(F2)";
            lblOverdueBooks.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlAvailableBooks
            // 
            pnlAvailableBooks.BackColor = SystemColors.Control;
            pnlAvailableBooks.Controls.Add(lblAvailableBooks);
            pnlAvailableBooks.Dock = DockStyle.Fill;
            pnlAvailableBooks.Location = new Point(773, 13);
            pnlAvailableBooks.Name = "pnlAvailableBooks";
            pnlAvailableBooks.Padding = new Padding(10);
            pnlAvailableBooks.Size = new Size(374, 290);
            pnlAvailableBooks.TabIndex = 2;
            // 
            // lblAvailableBooks
            // 
            lblAvailableBooks.BackColor = SystemColors.Window;
            lblAvailableBooks.BorderStyle = BorderStyle.FixedSingle;
            lblAvailableBooks.Dock = DockStyle.Fill;
            lblAvailableBooks.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAvailableBooks.ForeColor = SystemColors.ControlText;
            lblAvailableBooks.Location = new Point(10, 10);
            lblAvailableBooks.Name = "lblAvailableBooks";
            lblAvailableBooks.Size = new Size(354, 270);
            lblAvailableBooks.TabIndex = 0;
            lblAvailableBooks.Text = "Danh sách độc giả";
            lblAvailableBooks.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlTotalReaders
            // 
            pnlTotalReaders.BackColor = SystemColors.Control;
            pnlTotalReaders.Controls.Add(lblTotalReaders);
            pnlTotalReaders.Dock = DockStyle.Fill;
            pnlTotalReaders.Location = new Point(13, 309);
            pnlTotalReaders.Name = "pnlTotalReaders";
            pnlTotalReaders.Padding = new Padding(10);
            pnlTotalReaders.Size = new Size(374, 290);
            pnlTotalReaders.TabIndex = 3;
            // 
            // lblTotalReaders
            // 
            lblTotalReaders.BackColor = SystemColors.Window;
            lblTotalReaders.BorderStyle = BorderStyle.FixedSingle;
            lblTotalReaders.Dock = DockStyle.Fill;
            lblTotalReaders.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalReaders.ForeColor = SystemColors.ControlText;
            lblTotalReaders.Location = new Point(10, 10);
            lblTotalReaders.Name = "lblTotalReaders";
            lblTotalReaders.Size = new Size(354, 270);
            lblTotalReaders.TabIndex = 0;
            lblTotalReaders.Text = "Danh sách phiếu mượn\n(F3)";
            lblTotalReaders.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlBookTitles
            // 
            pnlBookTitles.BackColor = SystemColors.Control;
            pnlBookTitles.Controls.Add(lblBookTitles);
            pnlBookTitles.Dock = DockStyle.Fill;
            pnlBookTitles.Location = new Point(393, 309);
            pnlBookTitles.Name = "pnlBookTitles";
            pnlBookTitles.Padding = new Padding(10);
            pnlBookTitles.Size = new Size(374, 290);
            pnlBookTitles.TabIndex = 4;
            // 
            // lblBookTitles
            // 
            lblBookTitles.BackColor = SystemColors.Window;
            lblBookTitles.BorderStyle = BorderStyle.FixedSingle;
            lblBookTitles.Dock = DockStyle.Fill;
            lblBookTitles.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBookTitles.ForeColor = SystemColors.ControlText;
            lblBookTitles.Location = new Point(10, 10);
            lblBookTitles.Name = "lblBookTitles";
            lblBookTitles.Size = new Size(354, 270);
            lblBookTitles.TabIndex = 0;
            lblBookTitles.Text = "Quản lý đầu sách";
            lblBookTitles.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlBookCopies
            // 
            pnlBookCopies.BackColor = SystemColors.Control;
            pnlBookCopies.Controls.Add(lblBookCopies);
            pnlBookCopies.Dock = DockStyle.Fill;
            pnlBookCopies.Location = new Point(773, 309);
            pnlBookCopies.Name = "pnlBookCopies";
            pnlBookCopies.Padding = new Padding(10);
            pnlBookCopies.Size = new Size(374, 290);
            pnlBookCopies.TabIndex = 5;
            // 
            // lblBookCopies
            // 
            lblBookCopies.BackColor = SystemColors.Window;
            lblBookCopies.BorderStyle = BorderStyle.FixedSingle;
            lblBookCopies.Dock = DockStyle.Fill;
            lblBookCopies.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBookCopies.ForeColor = SystemColors.ControlText;
            lblBookCopies.Location = new Point(10, 10);
            lblBookCopies.Name = "lblBookCopies";
            lblBookCopies.Size = new Size(354, 270);
            lblBookCopies.TabIndex = 0;
            lblBookCopies.Text = "Quản lý kho sách";
            lblBookCopies.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = SystemColors.ControlText;
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1160, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Trang chủ";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 748);
            Controls.Add(panelDashboard);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            MinimumSize = new Size(800, 600);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ thống Quản lý Thư viện";
            WindowState = FormWindowState.Maximized;
            Load += MainForm_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            panelDashboard.ResumeLayout(false);
            panelStats.ResumeLayout(false);
            pnlBooksOnLoan.ResumeLayout(false);
            pnlOverdueBooks.ResumeLayout(false);
            pnlAvailableBooks.ResumeLayout(false);
            pnlTotalReaders.ResumeLayout(false);
            pnlBookTitles.ResumeLayout(false);
            pnlBookCopies.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
