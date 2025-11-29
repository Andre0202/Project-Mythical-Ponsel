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

namespace MyhticalPonsell.Laporan
{
    public partial class frmLaporanPersediaan : Form
    {
        public frmLaporanPersediaan()
        {
            InitializeComponent();
        }
        SqlConnection con;
        string constr;
        SqlDataAdapter da;
        SqlCommand cmd;
        string query;
        DataSet ds;

        private void Koneksi()
        {
            constr = "Data Source = LocalHost; Initial Catalog = MythicalCell; Integrated Security = true";
            con = new SqlConnection(constr);
            con.Open();
        }
        private void LoadData()
        {
            ds = new DataSet();
            query = "SELECT * FROM Persediaan";
            cmd = new SqlCommand(query, con);
            da = new SqlDataAdapter(cmd);
            da.Fill(ds, "Persediaan");
        }

        private void LoadDataFilter()
        {
            ds = new DataSet();
            query = "SELECT * FROM Persediaan WHERE IDBarang BETWEEN '" + cboDari.Text + "' AND '" + cboSampaiDengan.Text + "'";
            cmd = new SqlCommand(query, con);
            da = new SqlDataAdapter(cmd);
            da.Fill(ds, "Persediaan");
        }

        private void frmLaporanPersediaan_Load(object sender, EventArgs e)
        {
            Koneksi();
            LoadData();
            foreach (DataRow dr in ds.Tables["Persediaan"].Rows)
            {
                cboDari.Items.Add(dr[0]);
                cboSampaiDengan.Items.Add(dr[0]);
            }
        }

        private void btnTampil_Click(object sender, EventArgs e)
        {
            Laporan.crLaporanPersediaan Cr = new Laporan.crLaporanPersediaan();
            Laporan.frmCRViewer viewer = new Laporan.frmCRViewer();
            LoadDataFilter();
            Cr.SetDataSource(ds);
            viewer.crystalReportViewer1.ReportSource = Cr;
            viewer.WindowState = FormWindowState.Maximized;
            viewer.Show();
        }

        private void btnTampilSemua_Click(object sender, EventArgs e)
        {
            Laporan.crLaporanPersediaan Cr = new Laporan.crLaporanPersediaan();
            Laporan.frmCRViewer viewer = new Laporan.frmCRViewer();
            LoadData();
            Cr.SetDataSource(ds);
            viewer.crystalReportViewer1.ReportSource = Cr;
            viewer.WindowState = FormWindowState.Maximized;
            viewer.Show();
        }
    }
}
