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
    public partial class frmCariPelanggan : Form
    {
        public frmCariPelanggan()
        {
            InitializeComponent();
        }
        Master.frmPelanggan frmPelanggan;
        public frmCariPelanggan(Master.frmPelanggan frmPelanggan)
        {
            InitializeComponent();
            this.frmPelanggan = frmPelanggan;
        }
        Transaksi.frmPenjualan TransaksiPenjualan;
        public frmCariPelanggan(Transaksi.frmPenjualan TransaksiPenjualan)
        {
            InitializeComponent();
            this.TransaksiPenjualan = TransaksiPenjualan;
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
            if (this.Tag == frmPelanggan)
            {
                query = "SELECT * FROM Pelanggan";
            }
            else if (this.Tag == TransaksiPenjualan)
            {
                query = "SELECT * FROM Pelanggan WHERE Status = 'true'";
            }
            cmd = new SqlCommand(query, con);
            da = new SqlDataAdapter(cmd);
            da.Fill(ds, "Pelanggan");
            dc[0] = ds.Tables["Pelanggan"].Columns[0];
            ds.Tables["Pelanggan"].PrimaryKey = dc;
        }

        private void TampilData()
        {
            dgvData.DataSource = ds.Tables["Pelanggan"];
            dgvData.Columns[0].HeaderText = "ID Pemasok";
            dgvData.Columns[1].HeaderText = "Nama Pemasok";
            dgvData.Columns[2].HeaderText = "Alamat";
            dgvData.Columns[3].HeaderText = "Telepon";
            dgvData.Columns[4].HeaderText = "Status";
            dgvData.AllowUserToAddRows = false;
            dgvData.ReadOnly = true;
            lblCount.Text = dgvData.RowCount.ToString();
        }
        private void frmCariPelanggan_Load(object sender, EventArgs e)
        {
            Koneksi();
            LoadData();
            TampilData();
            if (this.Tag == frmPelanggan)
            {
                chkActive.Checked = false;
                chkActive.Enabled = true;
            }
            else if (this.Tag == TransaksiPenjualan)
            {
                chkActive.Checked = true;
                chkActive.Enabled = false;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ds = new DataSet();
            if (this.Tag == frmPelanggan)
            {
                if (chkActive.Checked)
                {
                    if (rdoIDPelanggan.Checked)
                    {
                        query = "SELECT * FROM Pelanggan WHERE Status = 'true' AND IDPelanggan LIKE '%" + txtSearch.Text + "%'";
                    }
                    else if (rdoNamaPelanggan.Checked)
                    {
                        query = "SELECT * FROM Pelanggan WHERE Status = 'true' AND NamaPelanggan LIKE '%" + txtSearch.Text + "%'";
                    }
                }
                else
                {
                    if (rdoIDPelanggan.Checked)
                    {
                        query = "SELECT * FROM Pelanggan WHERE IDPelanggan LIKE '%" + txtSearch.Text + "%'";
                    }
                    else if (rdoNamaPelanggan.Checked)
                    {
                        query = "SELECT * FROM Pelanggan WHERE NamaPelanggan LIKE '%" + txtSearch.Text + "%'";
                    }
                }
            }
            else if (this.Tag == TransaksiPenjualan)
            {
                if (rdoIDPelanggan.Checked)
                {
                    query = "SELECT * FROM Pelanggan WHERE Status = 'true' AND IDPelanggan LIKE '%" + txtSearch.Text + "%'";
                }
                else if (rdoNamaPelanggan.Checked)
                {
                    query = "SELECT * FROM Pelanggan WHERE Status = 'true' AND NamaPelanggan LIKE '%" + txtSearch.Text + "%'";
                }
            }
            cmd = new SqlCommand(query, con);
            da = new SqlDataAdapter(cmd);
            da.Fill(ds, "Pelanggan");
            dc[0] = ds.Tables["Pelanggan"].Columns[0];
            ds.Tables["Pelanggan"].PrimaryKey = dc;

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
            if (this.Tag == frmPelanggan)
            {
                frmPelanggan.txtIDPelanggan.Text = dgvData[0, baris].Value.ToString();
                frmPelanggan.txtNamaPelanggan.Text = dgvData[1, baris].Value.ToString();
                frmPelanggan.txtAlamat.Text = dgvData[2, baris].Value.ToString();
                frmPelanggan.txtTelepon.Text = dgvData[3, baris].Value.ToString();
                if (bool.Parse(dgvData[4, baris].Value.ToString()) == true)
                {
                    frmPelanggan.rdoActive.Checked = true;
                }
                else
                {
                    frmPelanggan.rdoNonActive.Checked = true;
                }
            }
            else if (this.Tag == TransaksiPenjualan)
            {
                TransaksiPenjualan.lblIDPelanggan.Text = dgvData[0, baris].Value.ToString();
                TransaksiPenjualan.lblDeskPelanggan.Text = dgvData[1, baris].Value.ToString() + "\r\n" + dgvData[2, baris].Value.ToString() + "\r\n" + dgvData[3, baris].Value.ToString() + "\r\n" + dgvData[4, baris].Value.ToString();
            }
            this.Close();
        }
    }
}
