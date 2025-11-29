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
    public partial class frmMainMaster : Form
    {
        public frmMainMaster()
        {
            InitializeComponent();
        }

        private void btnMenuBarang_Click(object sender, EventArgs e)
        {
            Master.frmBarang masterBarang = new Master.frmBarang();
            masterBarang.ShowDialog();
        }

        private void btnMenuPemasok_Click(object sender, EventArgs e)
        {
            Master.frmPemasok masterPemasok = new Master.frmPemasok();
            masterPemasok.ShowDialog();
        }

        private void btnMenuPelanggan_Click(object sender, EventArgs e)
        {
            Master.frmPelanggan masterPelanggan = new Master.frmPelanggan();
            masterPelanggan.ShowDialog();
        }
    }
}
