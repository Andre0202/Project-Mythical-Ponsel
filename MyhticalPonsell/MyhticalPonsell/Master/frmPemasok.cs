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
    public partial class frmPemasok : Form
    {
        public frmPemasok()
        {
            InitializeComponent();
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            Master.frmCariPemasok masterCariPemasok = new Master.frmCariPemasok(this);
            masterCariPemasok.Tag = this;
            masterCariPemasok.ShowDialog();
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

        private void frmPemasok_Load(object sender, EventArgs e)
        {
            Koneksi();
            txtPemasok.MaxLength = 6;
            txtTelepon.MaxLength = 13;
        }
        private void LoadData()
        {
            ds = new DataSet();
            query = "SELECT * FROM Pemasok";
            cmd = new SqlCommand(query, con);
            da = new SqlDataAdapter(cmd);
            da.Fill(ds, "Pemasok");
            dc[0] = ds.Tables["Pemasok"].Columns[0];
            ds.Tables["Pemasok"].PrimaryKey = dc;
        }

        private void UpdateData()
        {
            cb = new SqlCommandBuilder(da);
            da = cb.DataAdapter;
            da.Update(ds.Tables["Pemasok"]);
        }

        private void Kosong()
        {
            txtPemasok.Clear();
            txtNamaPemasok.Clear();
            txtAlamat.Clear();
            txtTelepon.Clear();
            txtEmail.Clear();
            rdoActive.Checked = false;
            rdoNonActive.Checked = false;
            txtPemasok.Focus();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            LoadData();
            dr = ds.Tables["Pemasok"].Rows.Find(txtPemasok.Text);
            if (dr == null)
            {
                dr = ds.Tables["Pemasok"].NewRow(); 
                dr[0] = txtPemasok.Text;
                dr[1] = txtNamaPemasok.Text;
                dr[2] = txtAlamat.Text;
                dr[3] = txtTelepon.Text;
                dr[4] = txtEmail.Text;
                if (rdoActive.Checked)
                {
                    dr[5] = true;
                }
                else if (rdoNonActive.Checked)
                {
                    dr[5] = false;
                }
                ds.Tables["Pemasok"].Rows.Add(dr);
                UpdateData();
                MessageBox.Show("ID Pemasok " + txtPemasok.Text + " Berhasil Ditambahkan.", "Tambah Pemasok", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Kosong();
            }
            else
            {
                MessageBox.Show("ID Pemasok " + txtPemasok.Text + " sudah ada di database.", "Tambah Pemasok", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            LoadData();

            dr = ds.Tables["Pemasok"].Rows.Find(txtPemasok.Text);
            if (dr != null) 
            { 
                dr[1] = txtNamaPemasok.Text;
                dr[2] = txtAlamat.Text;
                dr[3] = txtTelepon.Text;
                dr[4] = txtEmail.Text;
                if (rdoActive.Checked)
                {
                    dr[5] = true;
                }
                else if (rdoNonActive.Checked)
                {
                    dr[5] = false;
                }
                UpdateData();
                MessageBox.Show("ID Pemasok " + txtPemasok.Text + " Berhasil diubah.", "Edit Pemasok", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Kosong();
            }
            else
            {
                MessageBox.Show("ID Pemasok " + txtPemasok.Text + " tidak ada di database.", "Edit Pemasok", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            LoadData();

            dr = ds.Tables["Pemasok"].Rows.Find(txtPemasok.Text);
            if (dr != null)
            {
                dr.Delete();
                UpdateData();
                MessageBox.Show("ID Pemasok " + txtPemasok.Text + " Berhasil Dihapus.", "Hapus Pemasok", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Kosong();
            }
            else //Jika data baris berdasarkan txtVendorID tidak ada
            {
                MessageBox.Show("ID Pemasok " + txtPemasok.Text + " tidak ada di database.", "Hapus Pemasok", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
