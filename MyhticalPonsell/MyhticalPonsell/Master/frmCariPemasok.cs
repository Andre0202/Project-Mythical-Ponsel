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

namespace MyhticalPonsell.Master
{
    public partial class frmCariPemasok : Form
    {
        public frmCariPemasok()
        {
            InitializeComponent();
        }
        Master.frmPemasok frmPemasok;
        public frmCariPemasok(Master.frmPemasok frmPemasok)
        {
            InitializeComponent();
            this.frmPemasok = frmPemasok;
        }
        Transaksi.frmPembelian TransaksiPembelian;
        public frmCariPemasok(Transaksi.frmPembelian TransaksiPembelian)
        {
            InitializeComponent();
            this.TransaksiPembelian = TransaksiPembelian;
        }

        SqlConnection con;
        string constr;
        SqlDataAdapter da;
        SqlCommand cmd;
        string query;
        DataSet ds;
        DataRow dr;
        DataColumn[] dc = new DataColumn[1];
        private void Koneksi()
        {
            try
            {
                constr = "Data source = LocalHost; Initial Catalog = MythicalCell; Integrated Security = true";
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
            if (this.Tag == frmPemasok)
            {
                query = "SELECT * FROM Pemasok";
            }
            else if (this.Tag == TransaksiPembelian)
            {
                query = "SELECT * FROM Pemasok WHERE Status = 'true'";
            }
            cmd = new SqlCommand(query, con);
            da = new SqlDataAdapter(cmd);
            da.Fill(ds, "Pemasok");
            dc[0] = ds.Tables["Pemasok"].Columns[0];
            ds.Tables["Pemasok"].PrimaryKey = dc;
        }

        private void TampilData()
        {
            dgvData.DataSource = ds.Tables["Pemasok"];
            dgvData.Columns[0].HeaderText = "ID Pemasok";
            dgvData.Columns[1].HeaderText = "Nama Pemasok";
            dgvData.Columns[2].HeaderText = "Alamat";
            dgvData.Columns[3].HeaderText = "Telepon";
            dgvData.Columns[4].HeaderText = "Email";
            dgvData.Columns[5].HeaderText = "Status";
            dgvData.AllowUserToAddRows = false;
            dgvData.ReadOnly = true;
            lblCount.Text = dgvData.RowCount.ToString();
        }

        private void frmCariPemasok_Load(object sender, EventArgs e)
        {
            Koneksi();
            LoadData();
            TampilData();
            if (this.Tag == frmPemasok)
            {
                chkActive.Checked = false;
                chkActive.Enabled = true;
            }
            else if (this.Tag == TransaksiPembelian)
            {
                chkActive.Checked = true;
                chkActive.Enabled = false;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ds = new DataSet();
            if (this.Tag == frmPemasok)
            {
                if (chkActive.Checked)
                {
                    if (rdoIDPemasok.Checked)
                    {
                        query = "SELECT * FROM Pemasok WHERE Status = 'true' AND IDPemasok LIKE '%" + txtSearch.Text + "%'";
                    }
                    else if (rdoNamaPemasok.Checked)
                    {
                        query = "SELECT * FROM Pemasok WHERE Status = 'true' AND NamaPemasok LIKE '%" + txtSearch.Text + "%'";
                    }
                }
                else 
                {
                    if (rdoIDPemasok.Checked)
                    {
                        query = "SELECT * FROM Pemasok WHERE IDPemasok LIKE '%" + txtSearch.Text + "%'";
                    }
                    else if (rdoNamaPemasok.Checked)
                    {
                        query = "SELECT * FROM Pemasok WHERE NamaPemasok LIKE '%" + txtSearch.Text + "%'";
                    }
                }
            }
            else if (this.Tag == TransaksiPembelian)
            {
                if (rdoIDPemasok.Checked)
                {
                    query = "SELECT * FROM Pemasok WHERE Status = 'true' AND IDPemasok LIKE '%" + txtSearch.Text + "%'";
                }
                else if (rdoNamaPemasok.Checked)
                {
                    query = "SELECT * FROM Pemasok WHERE Status = 'true' AND NamaPemasok LIKE '%" + txtSearch.Text + "%'";
                }
            }
            cmd = new SqlCommand(query, con);
            da = new SqlDataAdapter(cmd);
            da.Fill(ds, "Pemasok");
            dc[0] = ds.Tables["Pemasok"].Columns[0];
            ds.Tables["Pemasok"].PrimaryKey = dc;

            TampilData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            Koneksi();
            LoadData();
            TampilData();
            txtSearch.Clear();
            chkActive.Checked = false;
            txtSearch.Focus();
        }

        private void dgvData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int baris = dgvData.CurrentCell.RowIndex;
            if (this.Tag == frmPemasok)
            {
                frmPemasok.txtPemasok.Text = dgvData[0, baris].Value.ToString();
                frmPemasok.txtNamaPemasok.Text = dgvData[1, baris].Value.ToString();
                frmPemasok.txtAlamat.Text = dgvData[2, baris].Value.ToString();
                frmPemasok.txtTelepon.Text = dgvData[3, baris].Value.ToString();
                frmPemasok.txtEmail.Text = dgvData[4, baris].Value.ToString();
                if (bool.Parse(dgvData[5, baris].Value.ToString()) == true)
                {
                    frmPemasok.rdoActive.Checked = true;
                }
                else
                {
                    frmPemasok.rdoNonActive.Checked = true;
                }
            }
            else if (this.Tag == TransaksiPembelian)
            {
                TransaksiPembelian.lblIDPemasok.Text = dgvData[0, baris].Value.ToString();
                TransaksiPembelian.lblDeskPemasok.Text = dgvData[1, baris].Value.ToString() + "\r\n" + dgvData[2, baris].Value.ToString() + "\r\n" + dgvData[3, baris].Value.ToString() + "\r\n" + dgvData[4, baris].Value.ToString();
            }
            this.Close();
        }
    }
}
