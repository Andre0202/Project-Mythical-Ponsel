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
    public partial class frmCariBarang : Form
    {
        public frmCariBarang()
        {
            InitializeComponent();
        }
        Master.frmBarang frmBarang;
        public frmCariBarang(Master.frmBarang frmBarang)
        {
            InitializeComponent();
            this.frmBarang = frmBarang;
        }
        Transaksi.frmPembelian TransaksiPembelian;
        public frmCariBarang(Transaksi.frmPembelian TransaksiPembelian)
        {
            InitializeComponent();
            this.TransaksiPembelian = TransaksiPembelian;
        }
        Transaksi.frmPenjualan transaksiPenjualan;
        public frmCariBarang(Transaksi.frmPenjualan transaksiPenjualan)
        {
            InitializeComponent();
            this.transaksiPenjualan = transaksiPenjualan;
        }
        Transaksi.frmPersediaan transaksiPersediaan;
        public frmCariBarang(Transaksi.frmPersediaan transaksiPersediaan)
        {
            InitializeComponent();
            this.transaksiPersediaan = transaksiPersediaan;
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
            if (this.Tag == frmBarang)
            {
                query = "SELECT * FROM Barang";
            }
            else
            {
                query = "SELECT * FROM Barang WHERE Status = 'true'";
            }
            cmd = new SqlCommand(query, con);
            da = new SqlDataAdapter(cmd);
            da.Fill(ds, "Barang");
            dc[0] = ds.Tables["Barang"].Columns[0];
            ds.Tables["Barang"].PrimaryKey = dc;
        }

        private void TampilData()
        {
            dgvData.DataSource = ds.Tables["Barang"]; 
            dgvData.Columns[0].HeaderText = "ID Barang";
            dgvData.Columns[1].HeaderText = "Nama Barang";
            dgvData.Columns[2].HeaderText = "Unit";
            dgvData.Columns[3].HeaderText = "Harga Beli";
            dgvData.Columns[4].HeaderText = "Status";
            dgvData.AllowUserToAddRows = false; 
            dgvData.ReadOnly = true;
            lblCount.Text = dgvData.RowCount.ToString(); 
        }

        private void frmCariBarang_Load(object sender, EventArgs e)
        {
            Koneksi();
            LoadData();
            TampilData();
            if (this.Tag == frmBarang)
            {
                
                chkActive.Checked = false;
                chkActive.Enabled = true;
            }
            else if (this.Tag == TransaksiPembelian)
            {
                chkActive.Checked = true;
                chkActive.Enabled = false;
            }
            else if (this.Tag == transaksiPenjualan)
            {
                chkActive.Checked = true;
                chkActive.Enabled = false;
            }
            else if (this.Tag == transaksiPersediaan)
            {
                chkActive.Checked = true;
                chkActive.Enabled = false;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ds = new DataSet();
            if (this.Tag == frmBarang)
            {
                if (chkActive.Checked)
                {
                    if (rdoIDBarang.Checked)
                    {
                        query = "SELECT * FROM Barang WHERE Status = 'true' AND IDBarang LIKE '%" + txtSearch.Text + "%'";
                    }
                    else if (rdoNamaBarang.Checked)
                    {
                        query = "SELECT * FROM Barang WHERE Status = 'true' AND NamaBarang LIKE '%" + txtSearch.Text + "%'";
                    }
                }
                else 
                {
                    if (rdoIDBarang.Checked)
                    {
                        query = "SELECT * FROM Barang WHERE IDBarang LIKE '%" + txtSearch.Text + "%'";
                    }
                    else if (rdoNamaBarang.Checked)
                    {
                        query = "SELECT * FROM Barang WHERE NamaBarang LIKE '%" + txtSearch.Text + "%'";
                    }
                }
            }
            else if (this.Tag == TransaksiPembelian)
            {
                if (rdoIDBarang.Checked)
                {
                    query = "SELECT * FROM Barang WHERE Status = 'true' AND IDBarang LIKE '%" + txtSearch.Text + "%'";
                }
                else if (rdoNamaBarang.Checked)
                {
                    query = "SELECT * FROM Barang WHERE Status = 'true' AND NamaBarang LIKE '%" + txtSearch.Text + "%'";
                }
            }
            else if (this.Tag == transaksiPenjualan)
            {
                if (rdoIDBarang.Checked)
                {
                    query = "SELECT * FROM Barang WHERE Status = 'true' AND IDBarang LIKE '%" + txtSearch.Text + "%'";
                }
                else if (rdoNamaBarang.Checked)
                {
                    query = "SELECT * FROM Barang WHERE Status = 'true' AND NamaBarang LIKE '%" + txtSearch.Text + "%'";
                }
            }
            else if (this.Tag == transaksiPersediaan)
            {
                if (rdoIDBarang.Checked)
                {
                    query = "SELECT * FROM Barang WHERE Status = 'true' AND IDBarang LIKE '%" + txtSearch.Text + "%'";
                }
                else if (rdoNamaBarang.Checked)
                {
                    query = "SELECT * FROM Barang WHERE Status = 'true' AND NamaBarang LIKE '%" + txtSearch.Text + "%'";
                }
            }
            cmd = new SqlCommand(query, con);
            da = new SqlDataAdapter(cmd);
            da.Fill(ds, "Barang");
            dc[0] = ds.Tables["Barang"].Columns[0];
            ds.Tables["Barang"].PrimaryKey = dc;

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
            if (this.Tag == frmBarang)
            {
                frmBarang.txtIDBarang.Text = dgvData[0, baris].Value.ToString();
                frmBarang.txtNamaBarang.Text = dgvData[1, baris].Value.ToString();
                frmBarang.cboUnit.SelectedItem = dgvData[2, baris].Value.ToString();
                frmBarang.nudHargaBeli.Value = int.Parse(dgvData[3, baris].Value.ToString());
                if (bool.Parse(dgvData[4, baris].Value.ToString()) == true) 
                {
                    frmBarang.rdoActive.Checked = true;
                }
                else
                {
                    frmBarang.rdoNonActive.Checked = true;
                }
            }
            else if(this.Tag == TransaksiPembelian)
            {
                TransaksiPembelian.lblIDBarang.Text = dgvData[0, baris].Value.ToString();
                TransaksiPembelian.lblNamaBarang.Text = dgvData[1, baris].Value.ToString();
                TransaksiPembelian.lblUnit.Text = dgvData[2, baris].Value.ToString();
                TransaksiPembelian.lblHargaPembelian.Text = dgvData[3, baris].Value.ToString();
            }
            else if (this.Tag == transaksiPenjualan)
            {
                transaksiPenjualan.lblIDBarang.Text = dgvData[0, baris].Value.ToString();
                transaksiPenjualan.lblNamaBarang.Text = dgvData[1, baris].Value.ToString();
                transaksiPenjualan.lblUnit.Text = dgvData[2, baris].Value.ToString();
                transaksiPenjualan.lblHargaPenjualan.Text = dgvData[3, baris].Value.ToString();
            }
            else if (this.Tag == transaksiPersediaan)
            {
                transaksiPersediaan.lblIDBarang.Text = dgvData[0, baris].Value.ToString();
                transaksiPersediaan.lblNamaBarang.Text = dgvData[1, baris].Value.ToString();
                transaksiPersediaan.lblUnit.Text = dgvData[2, baris].Value.ToString();
            }
            this.Close();
        }
    }
}
