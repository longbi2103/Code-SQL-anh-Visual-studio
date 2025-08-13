using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Register_and_Login_Function
{
    public class LoginForm
    {
        public LoginForm()
        {
            //InitializeComponent();
        }


        private void btnLogin_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new DatabaseHelper().GetConnection())
            {
                string sql = @"SELECT StaffID, FullName, AccessLevel 
                           FROM Staff 
                           WHERE LoginID=@login 
                           AND EncryptedPassword = HASHBYTES('SHA2_256', @pass)";

                SqlCommand cmd = new SqlCommand(sql, conn);
                //cmd.Parameters.AddWithValue("@login", txtUsername.Text);
                //cmd.Parameters.AddWithValue("@pass", txtPassword.Text);

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    int staffId = Convert.ToInt32(dr["StaffID"]);
                    string fullName = dr["FullName"].ToString();
                    int accessLevel = Convert.ToInt32(dr["AccessLevel"]);

                    MainForm mf = new MainForm(staffId, fullName, accessLevel);
                    mf.Show();
                    //this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid username or password!");
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
