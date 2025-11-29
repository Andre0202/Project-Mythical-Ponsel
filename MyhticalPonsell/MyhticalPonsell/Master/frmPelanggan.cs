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
    public partial class frmPelanggan : Form
    {
        public frmPelanggan()
        {
            InitializeComponent();
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            Master.frmCariPelanggan masterCariPelanggan = new Master.frmCariPelanggan(this);
            masterCariPelanggan.Tag = this;
            masterCariPelanggan.ShowDialog();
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

        private void frmPelanggan_Load(object sender, EventArgs e)
        {
            Koneksi();
            txtIDPelanggan.MaxLength = 6;
            txtTelepon.MaxLength = 13;
        }

        private void LoadData()
        {
            ds = new DataSet();
            query = "SELECT * FROM Pelanggan";
            cmd = new SqlCommand(query, con);
            da = new SqlDataAdapter(cmd);
            da.Fill(ds, "Pelanggan");
            dc[0] = ds.Tables["Pelanggan"].Columns[0];
            ds.Tables["Pelanggan"].PrimaryKey = dc;
        }

        private void UpdateData()
        {
            cb = new SqlCommandBuilder(da);
            da = cb.DataAdapter;
            da.Update(ds.Tables["Pelanggan"]);
        }

        private void Kosong()
        {
            txtIDPelanggan.Clear();
            txtNamaPelanggan.Clear();
            txtAlamat.Clear();
            txtTelepon.Clear();
            rdoActive.Checked = false;
            rdoNonActive.Checked = false;
            txtIDPelanggan.Focus();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            LoadData();
            dr = ds.Tables["Pelanggan"].Rows.Find(txtIDPelanggan.Text);
            if (dr == null)
            {
                dr = ds.Tables["Pelanggan"].NewRow();
                dr[0] = txtIDPelanggan.Text;
                dr[1] = txtNamaPelanggan.Text;
                dr[2] = txtAlamat.Text;
                dr[3] = txtTelepon.Text;
                if (rdoActive.Checked)
                {
                    dr[4] = true;
                }
                else if (rdoNonActive.Checked)
                {
                    dr[4] = false;
                }
                ds.Tables["Pelanggan"].Rows.Add(dr);
                UpdateData();
                MessageBox.Show("ID Pelanggan " + txtIDPelanggan.Text + " Berhasil Ditambahkan.", "Tambah Pelanggan", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Kosong();
            }
            else
            {
                MessageBox.Show("ID Pelanggan " + txtIDPelanggan.Text + " sudah ada di database.", "Tambah Pelanggan", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            LoadData();

            dr = ds.Tables["Pelanggan"].Rows.Find(txtIDPelanggan.Text);
            if (dr != null)
            {
                dr[1] = txtNamaPelanggan.Text;
                dr[2] = txtAlamat.Text;
                dr[3] = txtTelepon.Text;
                if (rdoActive.Checked)
                {
                    dr[4] = true;
                }
                else if (rdoNonActive.Checked)
                {
                    dr[4] = false;
                }
                UpdateData();
                MessageBox.Show("ID Pelanggan " + txtIDPelanggan.Text + " Berhasil diubah.", "Edit Pelanggan", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Kosong();
            }
            else
            {
                MessageBox.Show("ID Pelanggan " + txtIDPelanggan.Text + " tidak ada di database.", "Edit Pelanggan", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            LoadData();

            dr = ds.Tables["Pelanggan"].Rows.Find(txtIDPelanggan.Text);
            if (dr != null)
            {
                dr.Delete();
                UpdateData();
                MessageBox.Show("ID Pelanggan " + txtIDPelanggan.Text + " Berhasil Dihapus.", "Hapus Pelanggan", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Kosong();
            }
            else //Jika data baris berdasarkan txtVendorID tidak ada
            {
                MessageBox.Show("ID Pelanggan " + txtIDPelanggan.Text + " tidak ada di database.", "Hapus Pelanggan", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void rdoActive_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void txtTelepon_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
