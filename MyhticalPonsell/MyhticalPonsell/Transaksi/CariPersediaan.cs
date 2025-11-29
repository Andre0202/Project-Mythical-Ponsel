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
    public partial class CariPersediaan : Form
    {
        public CariPersediaan()
        {
            InitializeComponent();
        }
        Transaksi.frmPersediaan TransaksiPersediaan;
        public CariPersediaan(Transaksi.frmPersediaan TransaksiPersediaan)
        {
            InitializeComponent();
            this.TransaksiPersediaan = TransaksiPersediaan;
        }
        SqlConnection con;
        string constr;
        SqlDataAdapter da;
        SqlCommand cmd;
        string query;
        DataSet ds;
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
            query = "SELECT p.IDBarang, b.NamaBarang, p.Kuantitas, b.Unit FROM Persediaan p INNER JOIN Barang b ON p.IDBarang = b.IDBarang";
            cmd = new SqlCommand(query, con);
            da = new SqlDataAdapter(cmd);
            da.Fill(ds, "JoinPB");
        }

        private void TampilData()
        {
            dgvData.DataSource = ds.Tables["JoinPB"];
            dgvData.Columns[0].HeaderText = "ID Barang";
            dgvData.Columns[1].HeaderText = "Nama Barang";
            dgvData.Columns[2].HeaderText = "Kuantitas";
            dgvData.Columns[3].HeaderText = "Unit";
            dgvData.AllowUserToAddRows = false;
            dgvData.ReadOnly = true;
        }

        private void CariPersediaan_Load(object sender, EventArgs e)
        {
            Koneksi();
            LoadData();
            TampilData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            Koneksi();
            LoadData();
            TampilData();
            txtSearch.Clear();
            txtSearch.Focus();
        }

        private void dgvData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int baris = dgvData.CurrentCell.RowIndex;
            TransaksiPersediaan.lblIDBarang.Text = dgvData[0, baris].Value.ToString();
            TransaksiPersediaan.lblNamaBarang.Text = dgvData[1, baris].Value.ToString();
            TransaksiPersediaan.nudQty.Value = int.Parse(dgvData[2, baris].Value.ToString());
            TransaksiPersediaan.lblUnit.Text = dgvData[3, baris].Value.ToString();
            this.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ds = new DataSet();
            if (rdoIDBarang.Checked)
            {
                query = "SELECT p.IDBarang, b.NamaBarang, p.Kuantitas, b.Unit FROM Persediaan p INNER JOIN Barang b ON p.IDBarang = b.IDBarang WHERE p.IDBarang LIKE '%" + txtSearch.Text + "%'";
            }
            else if (rdoNamaBarang.Checked)
            {
                query = "SELECT p.IDBarang, b.NamaBarang, p.Kuantitas, b.Unit FROM Persediaan p INNER JOIN Barang b ON p.IDBarang = b.IDBarang WHERE b.NamaBarang LIKE '%" + txtSearch.Text + "%'";
            }
            cmd = new SqlCommand(query, con);
            da = new SqlDataAdapter(cmd);
            da.Fill(ds, "JoinPB");

            TampilData();
        }
    }
}
