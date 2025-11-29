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
    public partial class CariPembelian : Form
    {
        public CariPembelian()
        {
            InitializeComponent();
        }
        Transaksi.frmPembelian frmPembelian;
        public CariPembelian(Transaksi.frmPembelian frmPembelian)
        {
            InitializeComponent();
            this.frmPembelian = frmPembelian;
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
            query = "SELECT ph.IDPembelian, ph.TglPembelian, p.IDPemasok, p.NamaPemasok, p.Alamat, p.Telepon, p.Email, ph.Total FROM PembelianHeader ph INNER JOIN Pemasok p ON ph.IDPemasok = p.IDPemasok";
            cmd = new SqlCommand(query, con);
            da = new SqlDataAdapter(cmd);
            da.Fill(ds, "JoinPhP");
        }

        private void Tampildata()
        {
            dgvData.DataSource = ds.Tables["JoinPhP"];
            dgvData.Columns[0].HeaderText = "ID Pembelian";
            dgvData.Columns[1].HeaderText = "Tgl Pembelian";
            dgvData.Columns[2].HeaderText = "ID Pemasok";
            dgvData.Columns[3].HeaderText = "Nama Pemasok";
            dgvData.Columns[4].HeaderText = "Alamat";
            dgvData.Columns[5].HeaderText = "Telepon";
            dgvData.Columns[6].HeaderText = "Email";
            dgvData.Columns[7].HeaderText = "Total";
            dgvData.AllowUserToAddRows = false;
            dgvData.ReadOnly = true;
        }

        private void CariPembelian_Load(object sender, EventArgs e)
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
            frmPembelian.txtIDPembelian.Text = dgvData[0, baris].Value.ToString();
            frmPembelian.dtpTanggalPembelian.Value = DateTime.Parse(dgvData[1, baris].Value.ToString());
            frmPembelian.lblIDPemasok.Text = dgvData[2, baris].Value.ToString();
            frmPembelian.lblDeskPemasok.Text = dgvData[3, baris].Value.ToString() + "\r\n" + dgvData[4, baris].Value.ToString() + "\r\n" + dgvData[5, baris].Value.ToString() + "\r\n" + dgvData[6, baris].Value.ToString();
            frmPembelian.lblTotal.Text = dgvData[7, baris].Value.ToString();
            this.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ds = new DataSet();
            if (rdoIDPembelian.Checked)
            {
                query = "SELECT ph.IDPembelian, ph.TglPembelian, p.IDPemasok, p.NamaPemasok, p.Alamat, p.Telepon, p.Email, ph.Total FROM PembelianHeader ph INNER JOIN Pemasok p ON ph.IDPemasok = p.IDPemasok WHERE ph.IDPembelian LIKE '%" + txtSearch.Text + "%' AND ph.TglPembelian BETWEEN '" + dtpFrom.Value.ToString("yyyy-MM-dd") + "' AND '" + dtpTo.Value.ToString("yyyy-MM-dd") + "'";
            }
            else
            {
                query = "SELECT ph.IDPembelian, ph.TglPembelian, p.IDPemasok, p.NamaPemasok, p.Alamat, p.Telepon, p.Email, ph.Total FROM PembelianHeader ph INNER JOIN Pemasok p ON ph.IDPemasok = p.IDPemasok WHERE p.NamaPemasok LIKE '%" + txtSearch.Text + "%' AND ph.TglPembelian BETWEEN '" + dtpFrom.Value.ToString("yyyy-MM-dd") + "' AND '" + dtpTo.Value.ToString("yyyy-MM-dd") + "'";
            }

            cmd = new SqlCommand(query, con);
            da = new SqlDataAdapter(cmd);
            da.Fill(ds, "JoinPhP");
            Tampildata();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            rdoIDPembelian.Checked = true;
            txtSearch.Clear();
            dtpFrom.Value = DateTime.Today;
            dtpTo.Value = DateTime.Today;
            Koneksi();
            LoadData();
            Tampildata();
        }
    }
}
