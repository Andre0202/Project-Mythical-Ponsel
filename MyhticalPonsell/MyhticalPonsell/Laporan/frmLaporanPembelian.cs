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
    public partial class frmLaporanPembelian : Form
    {
        public frmLaporanPembelian()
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
            query = "SELECT * FROM PembelianHeader";
            cmd = new SqlCommand(query, con);
            da = new SqlDataAdapter(cmd);
            da.Fill(ds, "PembelianHeader");
        }

        private void LoadDataFilter()
        {
            ds = new DataSet();
            query = "SELECT * FROM PembelianHeader WHERE TglPembelian BETWEEN '" + dtpDari.Value + "' AND '" + dtpSampaiDengan.Value + "'";
            cmd = new SqlCommand(query, con);
            da = new SqlDataAdapter(cmd);
            da.Fill(ds, "PembelianHeader");
        }

        private void frmLaporanPembelian_Load(object sender, EventArgs e)
        {
            Koneksi();
            LoadData();
        }

        private void btnTampilSemua_Click(object sender, EventArgs e)
        {
            Laporan.crPembelian Cr = new Laporan.crPembelian();
            Laporan.frmCRViewer viewer = new Laporan.frmCRViewer();
            LoadData();
            Cr.SetDataSource(ds);
            viewer.crystalReportViewer1.ReportSource = Cr;
            viewer.WindowState = FormWindowState.Maximized;
            viewer.Show();
        }

        private void btnTampil_Click(object sender, EventArgs e)
        {
            Laporan.crPembelian Cr = new Laporan.crPembelian();
            Laporan.frmCRViewer viewer = new Laporan.frmCRViewer();
            LoadDataFilter();
            Cr.SetDataSource(ds);
            viewer.crystalReportViewer1.ReportSource = Cr;
            viewer.WindowState = FormWindowState.Maximized;
            viewer.Show();
        }
    }
}
