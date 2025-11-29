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
    public partial class frmBarang : Form
    {
        public frmBarang()
        {
            InitializeComponent();
        }

        private void btnDisplay_Click(object sender, EventArgs e)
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

        private void frmBarang_Load(object sender, EventArgs e)
        {
            Koneksi();
            txtIDBarang.MaxLength = 6;
            cboUnit.DropDownStyle = ComboBoxStyle.DropDownList;
            cboUnit.Items.Add("New");
            cboUnit.Items.Add("Second");
            nudHargaBeli.Maximum = 1000000000;
            nudHargaBeli.Increment = 500; 
            nudHargaBeli.ThousandsSeparator = true;
        }
        private void LoadData()
        {
            ds = new DataSet();
            query = "SELECT * FROM Barang";
            cmd = new SqlCommand(query, con);
            da = new SqlDataAdapter(cmd);
            da.Fill(ds, "Barang");
            dc[0] = ds.Tables["Barang"].Columns[0];
            ds.Tables["Barang"].PrimaryKey = dc;
        }

        private void UpdateData()
        {
            cb = new SqlCommandBuilder(da);
            da = cb.DataAdapter;
            da.Update(ds.Tables["Barang"]);
        }

        private void Kosong()
        {
            txtIDBarang.Clear();
            txtNamaBarang.Clear();
            cboUnit.SelectedIndex = -1;
            nudHargaBeli.Value = 0;
            rdoActive.Checked = false;
            rdoNonActive.Checked = false;
            txtIDBarang.Focus();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            LoadData();

            dr = ds.Tables["Barang"].Rows.Find(txtIDBarang.Text);
            if (dr == null)
            {
                dr = ds.Tables["Barang"].NewRow();
                dr[0] = txtIDBarang.Text;
                dr[1] = txtNamaBarang.Text;
                dr[2] = cboUnit.SelectedItem.ToString();
                dr[3] = nudHargaBeli.Value.ToString();
                if (rdoActive.Checked)
                {
                    dr[4] = true; 
                }
                else if (rdoNonActive.Checked) 
                {
                    dr[4] = false; 
                }
                ds.Tables["Barang"].Rows.Add(dr); 
                UpdateData();
                MessageBox.Show("ID Barang " + txtIDBarang.Text + " Berhasil Ditambahkan.", "Tambah Barang", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Kosong(); 
            }
            else 
            {
                MessageBox.Show("ID Barang " + txtIDBarang.Text + " sudah ada di database.", "Tambah Product", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void btnEdit_Click(object sender, EventArgs e)
        {
            LoadData();

            dr = ds.Tables["Barang"].Rows.Find(txtIDBarang.Text); 
            if (dr != null) 
            {
                
                dr[1] = txtNamaBarang.Text;
                dr[2] = cboUnit.SelectedItem.ToString();
                dr[3] = nudHargaBeli.Value.ToString();
                if (rdoActive.Checked)
                {
                    dr[4] = true; 
                }
                else if (rdoNonActive.Checked)
                {
                    dr[4] = false;
                }
                UpdateData();
                MessageBox.Show("ID Barang " + txtIDBarang.Text + " Berhasil diubah.", "Edit Barang", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Kosong();
            }
            else 
            {
                MessageBox.Show("ID Barang " + txtIDBarang.Text + " tidak ada di database.", "Edit Barang", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            LoadData();

            dr = ds.Tables["Barang"].Rows.Find(txtIDBarang.Text);
            if (dr != null) 
            {
                dr.Delete(); 
                UpdateData();
                MessageBox.Show("ID Barang " + txtIDBarang.Text + " Berhasil Dihapus.", "Hapus Barang", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Kosong();
            }
            else 
            {
                MessageBox.Show("ID Barang " + txtIDBarang.Text + " tidak ada di database.", "Hapus Barang", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboUnit_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
