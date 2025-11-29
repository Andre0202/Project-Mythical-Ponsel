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

namespace MyhticalPonsell.Transaksi
{
    public partial class CariPenjualan : Form
    {
        public CariPenjualan()
        {
            InitializeComponent();
        }
        Transaksi.frmPenjualan frmPenjualan;
        public CariPenjualan(Transaksi.frmPenjualan frmPenjualan)
        {
            InitializeComponent();
            this.frmPenjualan = frmPenjualan;
        }
        SqlConnection con;
        string constr;
        SqlDataAdapter da;
        SqlCommand cmd;
        string query;
        DataSet ds;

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
            query = "SELECT ph.IDPenjualan, ph.TglPenjualan, p.IDPelanggan, p.NamaPelanggan, p.Alamat, p.Telepon, ph.Total FROM PenjualanHeader ph INNER JOIN Pelanggan p ON ph.IDPelanggan = p.IDPelanggan";
            cmd = new SqlCommand(query, con);
            da = new SqlDataAdapter(cmd);
            da.Fill(ds, "JoinPhPel");
        }

        private void Tampildata()
        {
            dgvData.DataSource = ds.Tables["JoinPhPel"];
            dgvData.Columns[0].HeaderText = "ID Penjualan";
            dgvData.Columns[1].HeaderText = "Tgl Penjualan";
            dgvData.Columns[2].HeaderText = "ID Pelanggan";
            dgvData.Columns[3].HeaderText = "Nama Pelanggan";
            dgvData.Columns[4].HeaderText = "Alamat";
            dgvData.Columns[5].HeaderText = "Telepon";
            dgvData.Columns[6].HeaderText = "Total";
            dgvData.AllowUserToAddRows = false;
            dgvData.ReadOnly = true;
        }

        private void CariPenjualan_Load(object sender, EventArgs e)
        {
            dtpFrom.CustomFormat = "dd-MM-yyyy";
            dtpFrom.Format = DateTimePickerFormat.Custom;
            dtpTo.CustomFormat = "dd-MM-yyyy";
            dtpTo.Format = DateTimePickerFormat.Custom;
            dgvData.AllowUserToAddRows = false;
            dgvData.ReadOnly = true;
            Koneksi();
            LoadData();
            Tampildata();
        }

        private void dgvData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int baris = dgvData.CurrentCell.RowIndex;
            frmPenjualan.txtIDPenjualan.Text = dgvData[0, baris].Value.ToString();
            frmPenjualan.dtpTanggalPenjualan.Value = DateTime.Parse(dgvData[1, baris].Value.ToString());
            frmPenjualan.lblIDPelanggan.Text = dgvData[2, baris].Value.ToString();
            frmPenjualan.lblDeskPelanggan.Text = dgvData[3, baris].Value.ToString() + "\r\n" + dgvData[4, baris].Value.ToString() + "\r\n" + dgvData[5, baris].Value.ToString();
            frmPenjualan.lblTotal.Text = dgvData[6, baris].Value.ToString();
            this.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ds = new DataSet();
            if (rdoIDPenjualan.Checked)
            {
                query = "SELECT ph.IDPenjualan, ph.TglPenjualan, p.IDPelanggan, p.NamaPelanggan, p.Alamat, p.Telepon, ph.Total FROM PenjualanHeader ph INNER JOIN Pelanggan p ON ph.IDPelanggan = p.IDPelanggan WHERE ph.IDPenjualan LIKE '%" + txtSearch.Text + "%' AND ph.TglPenjualan BETWEEN '" + dtpFrom.Value.ToString("yyyy-MM-dd") + "' AND '" + dtpTo.Value.ToString("yyyy-MM-dd") + "'";
            }
            else
            {
                query = "SELECT ph.IDPenjualan, ph.TglPenjualan, p.IDPelanggan, p.NamaPelanggan, p.Alamat, p.Telepon, ph.Total FROM PenjualanHeader ph INNER JOIN Pelanggan p ON ph.IDPelanggan = p.IDPelanggan WHERE p.NamaPelanggan LIKE '%" + txtSearch.Text + "%' AND ph.TglPenjualan BETWEEN '" + dtpFrom.Value.ToString("yyyy-MM-dd") + "' AND '" + dtpTo.Value.ToString("yyyy-MM-dd") + "'";
            }

            cmd = new SqlCommand(query, con);
            da = new SqlDataAdapter(cmd);
            da.Fill(ds, "JoinPhPel");
            Tampildata();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            rdoIDPenjualan.Checked = true;
            txtSearch.Clear();
            dtpFrom.Value = DateTime.Today;
            dtpTo.Value = DateTime.Today;
            Koneksi();
            LoadData();
            Tampildata();
        }
    }
}
