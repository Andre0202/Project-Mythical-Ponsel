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
    public partial class frmPenjualan : Form
    {
        public frmPenjualan()
        {
            InitializeComponent();
        }

        private void btnBrowsePurchase_Click(object sender, EventArgs e)
        {
            Transaksi.CariPenjualan cariPenjualan = new Transaksi.CariPenjualan(this);
            cariPenjualan.Tag = this;
            cariPenjualan.ShowDialog();
            HitungSubtotal();
        }
        SqlConnection con;
        string constr;
        SqlDataAdapter da;
        SqlCommand cmd;
        string query;
        DataSet ds, dsInventory;
        DataRow dr;
        DataColumn[] dc1 = new DataColumn[1];
        DataColumn[] dc2 = new DataColumn[2];
        SqlCommandBuilder cb;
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
        private void LoadDataHeader()
        {
            ds = new DataSet();
            query = "SELECT * FROM PenjualanHeader";
            cmd = new SqlCommand(query, con);
            da = new SqlDataAdapter(cmd);
            da.Fill(ds, "PenjualanHeader");
            dc1[0] = ds.Tables["PenjualanHeader"].Columns[0];
            ds.Tables["PenjualanHeader"].PrimaryKey = dc1;
        }

        private void LoadDataDetail()
        {
            ds = new DataSet();
            query = "SELECT * FROM PenjualanDetail";
            cmd = new SqlCommand(query, con);
            da = new SqlDataAdapter(cmd);
            da.Fill(ds, "PenjualanDetail");
            dc2[0] = ds.Tables["PenjualanDetail"].Columns[0];
            dc2[1] = ds.Tables["PenjualanDetail"].Columns[1];
            ds.Tables["PenjualanDetail"].PrimaryKey = dc2;
        }

        private void LoadDataInventory()
        {
            dsInventory = new DataSet();
            query = "SELECT * FROM Persediaan";
            cmd = new SqlCommand(query, con);
            da = new SqlDataAdapter(cmd);
            da.Fill(dsInventory, "Persediaan");
            dc1[0] = dsInventory.Tables["Persediaan"].Columns[0];
            dsInventory.Tables["Persediaan"].PrimaryKey = dc1;
        }

        private void UpdateDataHeader()
        {
            cb = new SqlCommandBuilder(da);
            da = cb.DataAdapter;
            da.Update(ds.Tables["PenjualanHeader"]);
        }
        private void UpdateDataDetail()
        {
            cb = new SqlCommandBuilder(da);
            da = cb.DataAdapter;
            da.Update(ds.Tables["PenjualanDetail"]);
        }
        private void UpdateInventory()
        {
            cb = new SqlCommandBuilder(da);
            da = cb.DataAdapter;
            da.Update(dsInventory.Tables["Persediaan"]);
        }

        private void btnBrowseVendor_Click(object sender, EventArgs e)
        {
            Master.frmCariPelanggan masterCariPelanggan = new Master.frmCariPelanggan(this);
            masterCariPelanggan.Tag = this;
            masterCariPelanggan.ShowDialog();
        }

        private void btnBrowseProduct_Click(object sender, EventArgs e)
        {
            Master.frmCariBarang masterCariBarang = new Master.frmCariBarang(this);
            masterCariBarang.Tag = this;
            masterCariBarang.ShowDialog();
            HitungSubtotal();
        }
        private void KosongHeader()
        {
            txtIDPenjualan.Clear();
            dtpTanggalPenjualan.Value = DateTime.Today;
            lblIDPelanggan.Text = "";
            lblDeskPelanggan.Text = "";
            dgvData.Rows.Clear();
            lblTotal.Text = "";
            txtIDPenjualan.Focus();
        }
        private void HitungTotal()
        {
            int total = 0;
            for (int i = 0; i <= dgvData.Rows.Count - 1; i++)
            {
                total += int.Parse(dgvData.Rows[i].Cells[5].Value.ToString());
            }
            lblTotal.Text = total.ToString();
        }

        private void nudQty_ValueChanged(object sender, EventArgs e)
        {
            HitungSubtotal();
        }

        private void frmPenjualan_Load(object sender, EventArgs e)
        {
            Koneksi();
            dtpTanggalPenjualan.CustomFormat = "dd MMMM yyyy";
            dtpTanggalPenjualan.Format = DateTimePickerFormat.Custom;
            txtIDPenjualan.MaxLength = 6;
            dgvData.ColumnCount = 6;
            dgvData.Columns[0].HeaderText = "ID Barang";
            dgvData.Columns[1].HeaderText = "Nama Barang";
            dgvData.Columns[2].HeaderText = "Qty";
            dgvData.Columns[3].HeaderText = "Unit";
            dgvData.Columns[4].HeaderText = "Harga Beli";
            dgvData.Columns[5].HeaderText = "Subtotal";
            dgvData.AllowUserToAddRows = false;
            dgvData.ReadOnly = true;
        }
        private void KosongDetail()
        {
            lblIDBarang.Text = "";
            lblNamaBarang.Text = "";
            nudQty.Value = 0;
            lblUnit.Text = "";
            lblHargaPenjualan.Text = "";
            lblSubtotal.Text = "";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            bool cari = false;
            for (int i = 0; i <= dgvData.Rows.Count - 1; i++)
            {
                if (lblIDBarang.Text == dgvData.Rows[i].Cells[0].Value.ToString())
                {
                    cari = true;
                }
            }

            if (cari == false)
            {
                dgvData.Rows.Add(lblIDBarang.Text, lblNamaBarang.Text, nudQty.Value, lblUnit.Text, lblHargaPenjualan.Text, lblSubtotal.Text);

                HitungTotal();
            }
            else
            {
                MessageBox.Show("ID Barang " + lblIDBarang.Text + " sudah ada..", "Tambah Detail Penjualan.", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            KosongDetail();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            bool cari = false;
            for (int i = 0; i <= dgvData.Rows.Count - 1; i++)
            {
                if (lblIDBarang.Text == dgvData.Rows[i].Cells[0].Value.ToString())
                {
                    cari = true;
                    dgvData.Rows[i].Cells[1].Value = lblNamaBarang.Text;
                    dgvData.Rows[i].Cells[2].Value = nudQty.Value;
                    dgvData.Rows[i].Cells[3].Value = lblUnit.Text;
                    dgvData.Rows[i].Cells[4].Value = lblHargaPenjualan.Text;
                    dgvData.Rows[i].Cells[5].Value = lblSubtotal.Text;
                }
            }

            if (cari == true)
            {
                HitungTotal();
            }
            else
            {
                MessageBox.Show("ID Barang " + lblIDBarang.Text + " tidak ada.", "Ubah Detail Penjualan.", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            KosongDetail();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            bool cari = false;
            for (int i = 0; i <= dgvData.Rows.Count - 1; i++)
            {
                if (lblIDBarang.Text == dgvData.Rows[i].Cells[0].Value.ToString())
                {
                    cari = true;
                    dgvData.Rows.Remove(dgvData.Rows[i]);
                }
            }

            if (cari == true)
            {
                HitungTotal();
            }
            else
            {
                MessageBox.Show("ID Barang " + lblIDBarang.Text + " tidak ada.", "Hapus Detail Penjualan.", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            KosongDetail();
        }

        private void btnSaveHeader_Click(object sender, EventArgs e)
        {
            LoadDataHeader();
            dr = ds.Tables["PenjualanHeader"].Rows.Find(txtIDPenjualan.Text);
            if (dr == null)
            {
                dr = ds.Tables["PenjualanHeader"].NewRow();
                dr[0] = txtIDPenjualan.Text;
                dr[1] = lblIDPelanggan.Text;
                dr[2] = dtpTanggalPenjualan.Value.ToString();
                dr[3] = lblTotal.Text;
                ds.Tables["PenjualanHeader"].Rows.Add(dr);
                UpdateDataHeader();

                for (int i = 0; i <= dgvData.Rows.Count - 1; i++)
                {
                    LoadDataDetail();
                    dr = ds.Tables["PenjualanDetail"].NewRow();
                    dr[0] = txtIDPenjualan.Text;
                    dr[1] = dgvData.Rows[i].Cells[0].Value.ToString();
                    dr[2] = dgvData.Rows[i].Cells[2].Value.ToString();
                    ds.Tables["PenjualanDetail"].Rows.Add(dr);
                    UpdateDataDetail();

                    LoadDataInventory();
                    dr = dsInventory.Tables["Persediaan"].Rows.Find(dgvData.Rows[i].Cells[0].Value);
                    if (dr != null)
                    {
                        dr[1] = int.Parse(dr[1].ToString()) - int.Parse(dgvData.Rows[i].Cells[2].Value.ToString());
                    }
                    UpdateInventory();
                }
                MessageBox.Show("ID Penjualan " + txtIDPenjualan.Text + " berhasil disimpan.", "Simpan Data Penjualan", MessageBoxButtons.OK, MessageBoxIcon.Information);
                KosongHeader();
            }
            else
            {
                dr[1] = dtpTanggalPenjualan.Value;
                dr[2] = lblIDPelanggan.Text;
                dr[3] = lblTotal.Text;
                UpdateDataHeader();

                ds = new DataSet();
                query = "SELECT * FROM PenjualanDetail WHERE IDPenjualan = '" + txtIDPenjualan.Text + "'";
                cmd = new SqlCommand(query, con);
                da = new SqlDataAdapter(cmd);
                da.Fill(ds, "PenjualanDetail");

                foreach (DataRow baris in ds.Tables["PenjualanDetail"].Rows)
                {
                    string kode = baris[1].ToString();
                    int lama = int.Parse(baris[2].ToString());

                    LoadDataInventory();
                    dr = dsInventory.Tables["Persediaan"].Rows.Find(kode);
                    if (dr != null)
                    {
                        dr[1] = int.Parse(dr[1].ToString()) + lama;
                    }
                    UpdateInventory();
                }

                ds = new DataSet();
                query = "SELECT * FROM PenjualanDetail WHERE IDPenjualan = '" + txtIDPenjualan.Text + "'";
                cmd = new SqlCommand(query, con);
                da = new SqlDataAdapter(cmd);
                da.Fill(ds, "PenjualanDetail");

                foreach (DataRow baris in ds.Tables["PenjualanDetail"].Rows)
                {
                    baris.Delete(); //Hapus nilai
                }
                UpdateDataDetail();
                for (int i = 0; i <= dgvData.Rows.Count - 1; i++)
                {
                    LoadDataDetail();
                    dr = ds.Tables["PenjualanDetail"].NewRow();
                    dr[0] = txtIDPenjualan.Text;
                    dr[1] = dgvData.Rows[i].Cells[0].Value;
                    dr[2] = dgvData.Rows[i].Cells[2].Value;
                    ds.Tables["PenjualanDetail"].Rows.Add(dr);
                    UpdateDataDetail();
                    LoadDataInventory();
                    dr = dsInventory.Tables["Persediaan"].Rows.Find(dgvData.Rows[i].Cells[0].Value);
                    if (dr != null)
                    {
                        dr[1] = int.Parse(dr[1].ToString()) - int.Parse(dgvData.Rows[i].Cells[2].Value.ToString());
                    }
                    UpdateInventory();
                }
                MessageBox.Show("ID Penjualan " + txtIDPenjualan.Text + " Telah diubah", "Ubah Data Penjualan", MessageBoxButtons.OK, MessageBoxIcon.Information);
                KosongHeader();
            }
        }

        private void btnDeleteHeader_Click(object sender, EventArgs e)
        {
            LoadDataHeader();
            dr = ds.Tables["PenjualanHeader"].Rows.Find(txtIDPenjualan.Text);
            if (dr != null)
            {
                dr.Delete();
                UpdateDataHeader();

                //Hapus nilai lama
                ds = new DataSet();
                query = "SELECT * FROM PenjualanDetail WHERE IDPenjualan = '" + txtIDPenjualan.Text + "'";
                cmd = new SqlCommand(query, con);
                da = new SqlDataAdapter(cmd);
                da.Fill(ds, "PenjualanDetail");

                foreach (DataRow baris in ds.Tables["PenjualanDetail"].Rows)
                {
                    string kode = baris[1].ToString();
                    int lama = int.Parse(baris[2].ToString());

                    LoadDataInventory();
                    dr = dsInventory.Tables["Persediaan"].Rows.Find(kode);
                    if (dr != null)
                    {
                        dr[1] = int.Parse(dr[1].ToString()) - lama;
                    }
                    UpdateInventory();
                }

                ds = new DataSet();
                query = "SELECT * FROM PenjualanDetail WHERE IDPenjualan = '" + txtIDPenjualan.Text + "'";
                cmd = new SqlCommand(query, con);
                da = new SqlDataAdapter(cmd);
                da.Fill(ds, "PenjualanDetail");

                foreach (DataRow baris in ds.Tables["PenjualanDetail"].Rows)
                {
                    baris.Delete();
                }
                UpdateDataDetail();

                MessageBox.Show("ID Penjualan " + txtIDPenjualan.Text + " telah dihapus", "Hapus Data Penjualan", MessageBoxButtons.OK, MessageBoxIcon.Information);
                KosongHeader();
            }
            else //Jika dr tidak ada
            {
                MessageBox.Show("ID Penjualan " + txtIDPenjualan.Text + " tidak ada", "Hapus Data Penjualan", MessageBoxButtons.OK, MessageBoxIcon.Error);
                KosongHeader();
            }
        }

        private void dgvData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int baris = dgvData.CurrentCell.RowIndex;
            lblIDBarang.Text = dgvData.Rows[baris].Cells[0].Value.ToString();
            lblNamaBarang.Text = dgvData.Rows[baris].Cells[1].Value.ToString();
            nudQty.Value = int.Parse(dgvData.Rows[baris].Cells[2].Value.ToString());
            lblUnit.Text = dgvData.Rows[baris].Cells[3].Value.ToString();
            lblHargaPenjualan.Text = dgvData.Rows[baris].Cells[4].Value.ToString();
            lblSubtotal.Text = dgvData.Rows[baris].Cells[5].Value.ToString();
        }

        private void txtPurchaseID_TextChanged(object sender, EventArgs e)
        {
            LoadDataHeader();
            dr = ds.Tables["PenjualanHeader"].Rows.Find(txtIDPenjualan.Text);
            if (dr != null) //Jika dr ada
            {
                ds = new DataSet();
                query = "SELECT ph.IDPenjualan, ph.TglPenjualan, p.IDPelanggan, p.NamaPelanggan, p.Alamat, p.Telepon, ph.Total FROM PenjualanHeader ph INNER JOIN Pelanggan p ON ph.IDPelanggan = p.IDPelanggan WHERE ph.IDPenjualan = '" + txtIDPenjualan.Text + "'";
                cmd = new SqlCommand(query, con);
                da = new SqlDataAdapter(cmd);
                da.Fill(ds, "JoinPhP");
                dc1[0] = ds.Tables["JoinPhP"].Columns[0];
                ds.Tables["JoinPhP"].PrimaryKey = dc1;

                dr = ds.Tables["JoinPhP"].Rows.Find(txtIDPenjualan.Text);
                dtpTanggalPenjualan.Value = DateTime.Parse(dr[1].ToString());
                lblIDPelanggan.Text = dr[2].ToString();
                lblDeskPelanggan.Text = dr[3].ToString() + "\r\n" + dr[4].ToString() + "\r\n" + dr[5].ToString();
                lblTotal.Text = dr[6].ToString();

                ds = new DataSet();
                query = "SELECT pd.IDBarang, b.NamaBarang, pd.Kuantitas, b.Unit, b.HargaBeli, b.HargaBeli * pd.Kuantitas AS Subtotal FROM PenjualanDetail pd INNER JOIN Barang b ON pd.IDBarang = b.IDBarang WHERE pd.IDPenjualan = '" + txtIDPenjualan.Text + "'";
                cmd = new SqlCommand(query, con);
                da = new SqlDataAdapter(cmd);
                da.Fill(ds, "JoinPdB");

                dgvData.Rows.Clear();
                foreach (DataRow dr in ds.Tables["JoinPdB"].Rows)
                {
                    dgvData.Rows.Add(dr[0], dr[1], dr[2], dr[3], dr[4], dr[5]);
                }
            }
            else
            {
                dtpTanggalPenjualan.Value = DateTime.Today;
                lblIDPelanggan.Text = "";
                lblDeskPelanggan.Text = "";
                dgvData.Rows.Clear();
                lblTotal.Text = "";

                KosongDetail();
            }
        }

        private void HitungSubtotal()
        {
            decimal harga, subtotal;
            if (!string.IsNullOrWhiteSpace(lblHargaPenjualan.Text))
            {
                harga = decimal.Parse(lblHargaPenjualan.Text);
            }
            else
            {
                harga = 0;
            }
            subtotal = harga * nudQty.Value;
            lblSubtotal.Text = subtotal.ToString();
        }
    }
}
