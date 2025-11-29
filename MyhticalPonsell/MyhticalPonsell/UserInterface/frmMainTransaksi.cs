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
    public partial class frmMainTransaksi : Form
    {
        public frmMainTransaksi()
        {
            InitializeComponent();
        }

        private void btnMenuPembelian_Click(object sender, EventArgs e)
        {
            Transaksi.frmPembelian TransaksiPembelian = new Transaksi.frmPembelian();
            TransaksiPembelian.ShowDialog();
        }

        private void btnMenuPenjualan_Click(object sender, EventArgs e)
        {
            Transaksi.frmPenjualan TransaksiPenjualan = new Transaksi.frmPenjualan();
            TransaksiPenjualan.ShowDialog();
        }

        private void btnMenuPersediaan_Click(object sender, EventArgs e)
        {
            Transaksi.frmPersediaan TransaksiPersediaan = new Transaksi.frmPersediaan();
            TransaksiPersediaan.ShowDialog();
        }
    }
}
