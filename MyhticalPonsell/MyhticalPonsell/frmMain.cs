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

namespace MyhticalPonsell
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        frmLogin login;
        public frmMain(frmLogin login)
        {
            InitializeComponent();
            this.login = login;
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            this.IsMdiContainer = true;
            stbWaktu.Text = DateTime.Now.ToString();
            timWaktu.Interval = 1000;
            timWaktu.Enabled = true;
            picMain.Image = Properties.Resources.MYTHICALPONSEL;
            picMain.SizeMode = PictureBoxSizeMode.Zoom;
        }
        private void mnuMaster_Click(object sender, EventArgs e)
        {
            UserInterface.frmMainMaster menuMaster = new UserInterface.frmMainMaster();
            menuMaster.MdiParent = this;
            menuMaster.Show();
            menuMaster.Dock = DockStyle.Fill;
        }

        private void mnuTransaksi_Click(object sender, EventArgs e)
        {
            UserInterface.frmMainTransaksi menuTransaksi = new UserInterface.frmMainTransaksi();
            menuTransaksi.MdiParent = this;
            menuTransaksi.Dock = DockStyle.Fill;
            menuTransaksi.Show();
        }

        private void mnuLaporan_Click(object sender, EventArgs e)
        {
            UserInterface.frmMainLaporan menuLaporan = new UserInterface.frmMainLaporan();
            menuLaporan.MdiParent = this;
            menuLaporan.Dock = DockStyle.Fill;
            menuLaporan.Show();
        }

        private void mnuInformasi_Click(object sender, EventArgs e)
        {
            UserInterface.frmMainTentang menuTentang = new UserInterface.frmMainTentang();
            menuTentang.MdiParent = this;
            menuTentang.Dock = DockStyle.Fill;
            menuTentang.Show();
        }

        private void mnuInformasiTop_Click(object sender, EventArgs e)
        {
            UserInterface.frmMainTentang menuTentang = new UserInterface.frmMainTentang();
            menuTentang.MdiParent = this;
            menuTentang.Dock = DockStyle.Fill;
            menuTentang.Show();
        }

        private void mnuBarang_Click(object sender, EventArgs e)
        {
            Master.frmBarang masterBarang = new Master.frmBarang();
            masterBarang.ShowDialog();
        }

        private void mnuPemasok_Click(object sender, EventArgs e)
        {
            Master.frmPemasok masterPemasok = new Master.frmPemasok();
            masterPemasok.ShowDialog();
        }

        private void mnuPelanggan_Click(object sender, EventArgs e)
        {
            Master.frmPelanggan masterPelanggan = new Master.frmPelanggan();
            masterPelanggan.ShowDialog();
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            login.Close();
        }

        private void mnuPembelian_Click(object sender, EventArgs e)
        {
            Transaksi.frmPembelian TransaksiPembelian = new Transaksi.frmPembelian();
            TransaksiPembelian.ShowDialog();
        }
        
        private void mnuPenjualan_Click(object sender, EventArgs e)
        {
            Transaksi.frmPenjualan TransaksiPenjualan = new Transaksi.frmPenjualan();
            TransaksiPenjualan.ShowDialog();
        }

        private void mnuPersediaan_Click(object sender, EventArgs e)
        {
            Transaksi.frmPersediaan TransaksiPersediaan = new Transaksi.frmPersediaan();
            TransaksiPersediaan.ShowDialog();
        }

        private void mnuKeluar_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void mnuDaftarBarang_Click(object sender, EventArgs e)
        {
            Laporan.frmLaporanDaftarBarang laporanDaftarBarang = new Laporan.frmLaporanDaftarBarang();
            laporanDaftarBarang.ShowDialog();
        }

        private void mnuDaftarPemasok_Click(object sender, EventArgs e)
        {
            Laporan.frmLaporanDaftarPemasok laporanDaftarPemasok = new Laporan.frmLaporanDaftarPemasok();
            laporanDaftarPemasok.ShowDialog();
        }

        private void mnuDaftarPelanggan_Click(object sender, EventArgs e)
        {
            Laporan.frmLaporanDaftarPelanggan laporanDaftarPelanggan = new Laporan.frmLaporanDaftarPelanggan();
            laporanDaftarPelanggan.ShowDialog();
        }

        private void mnuLaporanPembelian_Click(object sender, EventArgs e)
        {
            Laporan.frmLaporanPembelian LaporanPembelian = new Laporan.frmLaporanPembelian();
            LaporanPembelian.ShowDialog();
        }

        private void mnuLaporanPenjualan_Click(object sender, EventArgs e)
        {
            Laporan.frmLaporanPenjualan LaporanPenjualan = new Laporan.frmLaporanPenjualan();
            LaporanPenjualan.ShowDialog();
        }

        private void mnuLaporanPersediaan_Click(object sender, EventArgs e)
        {
            Laporan.frmLaporanPersediaan LaporanPersediaan = new Laporan.frmLaporanPersediaan();
            LaporanPersediaan.ShowDialog();
        }

        private void picMain_Click(object sender, EventArgs e)
        {

        }

        private void stbMain_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void timWaktu_Tick(object sender, EventArgs e)
        {

        }
    }
}
