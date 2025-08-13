using System.Windows.Forms;
using System;

namespace Register_and_Login_Function
{
   public partial class MainForm
    {
        private readonly int _staffId;
        private readonly string _fullName;
        private readonly int _accessLevel;

        public MainForm(int staffId, string fullName, int accessLevel)
        {
            InitializeComponent();
            _staffId = staffId;
            _fullName = fullName;
            _accessLevel = accessLevel;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            lblUser.Text = $"Welcome, {_fullName} (Access: {_accessLevel})";

            // Chỉ admin (ví dụ AccessLevel >= 5) mới quản lý nhân viên
            btnManageStaff.Enabled = _accessLevel >= 5;

            // (Tuỳ chọn) hiện thông tin trạng thái
            // statusText.Text = $"Connected to SalesManagement at {DateTime.Now:yyyy-MM-dd HH:mm}";
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            using (var pf = new ProductForm())
            {
                pf.ShowDialog(this);
            }
        }

        private void btnManageStaff_Click(object sender, EventArgs e)
        {
            // TODO: Mở form quản lý nhân viên (nếu có)
            MessageBox.Show("Staff management is for admins only.");
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // Quay lại màn hình đăng nhập
            Hide();
            var lf = new LoginForm();
            //lf.FormClosed += (_, __) => this.Close();
            //lf.Show();
        }

        private Label lblUser;
        private Button btnProducts;
        private Button btnManageStaff;
        private Button btnLogout;
    }
}