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
    public partial class frmPersediaan : Form
    {
        public frmPersediaan()
        {
            InitializeComponent();
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            Transaksi.CariPersediaan cariPersediaan = new Transaksi.CariPersediaan(this);
            cariPersediaan.Tag = this;
            cariPersediaan.ShowDialog();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            Master.frmCariBarang masterCariBarang = new Master.frmCariBarang(this);
            masterCariBarang.Tag = this;
            masterCariBarang.ShowDialog();
        }
        SqlConnection con;
        string constr;
        SqlDataAdapter da;
        SqlCommand cmd;
        string query;
        DataSet ds;
        DataRow dr;
        DataColumn[] dc = new DataColumn[1];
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

        private void frmPersediaan_Load(object sender, EventArgs e)
        {
            Koneksi();
        }
        private void LoadData()
        {
            ds = new DataSet();
            query = "SELECT * FROM Persediaan";
            cmd = new SqlCommand(query, con);
            da = new SqlDataAdapter(cmd);
            da.Fill(ds, "Persediaan");
            dc[0] = ds.Tables["Persediaan"].Columns[0];
            ds.Tables["Persediaan"].PrimaryKey = dc;
        }

        private void UpdateData()
        {
            cb = new SqlCommandBuilder(da);
            da = cb.DataAdapter;
            da.Update(ds.Tables["Persediaan"]);
        }

        private void Kosong()
        {
            lblIDBarang.Text ="";
            lblNamaBarang.Text = "";
            nudQty.Value = 0;
            lblUnit.Text = "";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            LoadData();
            dr = ds.Tables["Persediaan"].Rows.Find(lblIDBarang.Text);
            if (dr == null)
            {
                dr = ds.Tables["Persediaan"].NewRow();
                dr[0] = lblIDBarang.Text;
                dr[1] = nudQty.Value;
                ds.Tables["Persediaan"].Rows.Add(dr);
                UpdateData();
                MessageBox.Show("ID Barang " + lblIDBarang.Text + " Berhasil Ditambahkan di Persediaan.", "Tambah Persediaan", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Kosong();
            }
            else
            {
                MessageBox.Show("ID Barang " + lblIDBarang.Text + " sudah Ditambahkan di Persediaan.", "Tambah Persediaan", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            LoadData();
            dr = ds.Tables["Persediaan"].Rows.Find(lblIDBarang.Text);
            if (dr != null)
            {
                dr[1] = nudQty.Value;
                UpdateData();
                MessageBox.Show("ID Barang " + lblIDBarang.Text + " Berhasil diubah di Persediaan.", "Ubah Persediaan", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Kosong();
            }
            else
            {
                MessageBox.Show("ID Barang " + lblIDBarang.Text + " gagal diubah di Persediaan.", "Ubah Persediaan", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            LoadData();
            dr = ds.Tables["Persediaan"].Rows.Find(lblIDBarang.Text);
            if (dr != null)
            {
                dr.Delete();
                UpdateData();
                MessageBox.Show("ID Barang " + lblIDBarang.Text + " Berhasil dihapus di Persediaan.", "Hapus Persediaan", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Kosong();
            }
            else
            {
                MessageBox.Show("ID Barang " + lblIDBarang.Text + " gagal dihapus di Persediaan.", "Hapus Persediaan", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
