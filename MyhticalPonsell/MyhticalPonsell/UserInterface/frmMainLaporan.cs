using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyhticalPonsell.UserInterface
{
    public partial class frmMainLaporan : Form
    {
        public frmMainLaporan()
        {
            InitializeComponent();
        }

        private void btnMenuDftBarang_Click(object sender, EventArgs e)
        {
            Laporan.frmLaporanDaftarBarang laporanDaftarBarang = new Laporan.frmLaporanDaftarBarang();
            laporanDaftarBarang.ShowDialog();
        }

        private void btnDftPemasok_Click(object sender, EventArgs e)
        {
            Laporan.frmLaporanDaftarPemasok laporanDaftarPemasok = new Laporan.frmLaporanDaftarPemasok();
            laporanDaftarPemasok.ShowDialog();
        }

        private void btnDftPelanggan_Click(object sender, EventArgs e)
        {
            Laporan.frmLaporanDaftarPelanggan laporanDaftarPelanggan = new Laporan.frmLaporanDaftarPelanggan();
            laporanDaftarPelanggan.ShowDialog();
        }

        private void btnLapPembelian_Click(object sender, EventArgs e)
        {
            Laporan.frmLaporanPembelian LaporanPembelian = new Laporan.frmLaporanPembelian();
            LaporanPembelian.ShowDialog();
        }

        private void btnLapPenjualan_Click(object sender, EventArgs e)
        {
            Laporan.frmLaporanPenjualan LaporanPenjualan = new Laporan.frmLaporanPenjualan();
            LaporanPenjualan.ShowDialog();
        }

        private void btnLapPersediaan_Click(object sender, EventArgs e)
        {
            Laporan.frmLaporanPersediaan LaporanPersediaan = new Laporan.frmLaporanPersediaan();
            LaporanPersediaan.ShowDialog();
        }
    }
}
