using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace MyhticalPonsell
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }
        SqlConnection con;
        string constr;
        SqlDataAdapter da;
        SqlCommand cmd;
        string query;
        DataSet ds;
        DataRow dr;
        DataColumn[] dc = new DataColumn[1]; //1 PK

        private void Koneksi()
        {
            try
            {
                constr = "Data Source = localhost; Initial Catalog = MythicalCell; Integrated Security = true";
                con = new SqlConnection(constr);
                con.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadData()
        {
            ds = new DataSet();
            query = "SELECT * FROM Login";
            cmd = new SqlCommand(query, con);
            da = new SqlDataAdapter(cmd);
            da.Fill(ds, "Login");
            dc[0] = ds.Tables["Login"].Columns[0];
            ds.Tables["Login"].PrimaryKey = dc;
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            Koneksi();
            txtPassword.PasswordChar = '*';
            this.AcceptButton = btnLogin;
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowPassword.Checked)
            {
                txtPassword.PasswordChar = '\0';
            }
            else
            {
                txtPassword.PasswordChar = '*';
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            LoadData();
            dr = ds.Tables["Login"].Rows.Find(txtUsername.Text);
            if (dr != null)
            {
                if (dr[1].ToString() == txtPassword.Text)
                {
                    MessageBox.Show("Login Berhasil", "Login", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frmMain mainForm = new frmMain(this);
                    this.Hide();
                    mainForm.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Username atau Password salah!", "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Username " + txtUsername.Text + " tidak ada.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Error); //User ID yang diinput tidak ada
            }
        }
    }
}
