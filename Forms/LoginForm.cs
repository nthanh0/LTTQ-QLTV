using LTTQ_QLTV.BLL;
using LTTQ_QLTV.Utilities;

namespace LTTQ_QLTV.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            this.AcceptButton = btnLogin;

            // Set default credentials for testing
            txtUsername.Text = "admin";
            txtPassword.Text = "admin@123";
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            this.Cursor = Cursors.WaitCursor;

            var (success, message, account, employee, reader) = AuthService.Login(
                txtUsername.Text.Trim(),
                txtPassword.Text);

            this.Cursor = Cursors.Default;

            if (success && account != null)
            {
                SessionManager.CurrentAccount = account;
                SessionManager.CurrentEmployee = employee;
                SessionManager.CurrentReader = reader;

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(message, "Đăng nhập thất bại",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
