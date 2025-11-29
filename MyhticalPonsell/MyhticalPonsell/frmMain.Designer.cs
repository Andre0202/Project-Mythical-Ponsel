
namespace MyhticalPonsell
{
    partial class frmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            this.mnuMain = new System.Windows.Forms.MenuStrip();
            this.mnuMaster = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTransaksi = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLaporan = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuInformasi = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuKeluar = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMain2 = new System.Windows.Forms.MenuStrip();
            this.mnuMasterTop = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBarang = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPemasok = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPelanggan = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTransaksiTop = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPembelian = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPenjualan = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPersediaan = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLaporanTop = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDaftarBarang = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDaftarPemasok = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDaftarPelanggan = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLaporanPembelian = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLaporanPenjualan = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLaporanPersediaan = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuInformasiTop = new System.Windows.Forms.ToolStripMenuItem();
            this.stbMain = new System.Windows.Forms.StatusStrip();
            this.stbWaktu = new System.Windows.Forms.ToolStripStatusLabel();
            this.timWaktu = new System.Windows.Forms.Timer(this.components);
            this.picMain = new System.Windows.Forms.PictureBox();
            this.mnuMain.SuspendLayout();
            this.mnuMain2.SuspendLayout();
            this.stbMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picMain)).BeginInit();
            this.SuspendLayout();
            // 
            // mnuMain
            // 
            this.mnuMain.BackColor = System.Drawing.Color.OrangeRed;
            this.mnuMain.Dock = System.Windows.Forms.DockStyle.Left;
            this.mnuMain.GripMargin = new System.Windows.Forms.Padding(0, -5, 0, 0);
            this.mnuMain.GripStyle = System.Windows.Forms.ToolStripGripStyle.Visible;
            this.mnuMain.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.mnuMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuMaster,
            this.mnuTransaksi,
            this.mnuLaporan,
            this.mnuInformasi,
            this.mnuKeluar});
            this.mnuMain.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.VerticalStackWithOverflow;
            this.mnuMain.Location = new System.Drawing.Point(0, 29);
            this.mnuMain.Name = "mnuMain";
            this.mnuMain.Size = new System.Drawing.Size(95, 663);
            this.mnuMain.TabIndex = 0;
            this.mnuMain.Text = "menuStrip1";
            // 
            // mnuMaster
            // 
            this.mnuMaster.AutoSize = false;
            this.mnuMaster.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuMaster.ForeColor = System.Drawing.SystemColors.ControlText;
            this.mnuMaster.Image = global::MyhticalPonsell.Properties.Resources.Master;
            this.mnuMaster.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.mnuMaster.Name = "mnuMaster";
            this.mnuMaster.Size = new System.Drawing.Size(80, 80);
            this.mnuMaster.Text = "MASTER";
            this.mnuMaster.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.mnuMaster.Click += new System.EventHandler(this.mnuMaster_Click);
            // 
            // mnuTransaksi
            // 
            this.mnuTransaksi.AutoSize = false;
            this.mnuTransaksi.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuTransaksi.Image = global::MyhticalPonsell.Properties.Resources.Transaksi;
            this.mnuTransaksi.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.mnuTransaksi.Name = "mnuTransaksi";
            this.mnuTransaksi.Size = new System.Drawing.Size(80, 80);
            this.mnuTransaksi.Text = "TRANSAKSI";
            this.mnuTransaksi.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.mnuTransaksi.Click += new System.EventHandler(this.mnuTransaksi_Click);
            // 
            // mnuLaporan
            // 
            this.mnuLaporan.AutoSize = false;
            this.mnuLaporan.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuLaporan.Image = global::MyhticalPonsell.Properties.Resources.Report;
            this.mnuLaporan.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.mnuLaporan.Name = "mnuLaporan";
            this.mnuLaporan.Size = new System.Drawing.Size(80, 80);
            this.mnuLaporan.Text = "LAPORAN";
            this.mnuLaporan.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.mnuLaporan.Click += new System.EventHandler(this.mnuLaporan_Click);
            // 
            // mnuInformasi
            // 
            this.mnuInformasi.AutoSize = false;
            this.mnuInformasi.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuInformasi.Image = global::MyhticalPonsell.Properties.Resources.Information;
            this.mnuInformasi.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.mnuInformasi.Name = "mnuInformasi";
            this.mnuInformasi.Size = new System.Drawing.Size(80, 80);
            this.mnuInformasi.Text = "TENTANG";
            this.mnuInformasi.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.mnuInformasi.Click += new System.EventHandler(this.mnuInformasi_Click);
            // 
            // mnuKeluar
            // 
            this.mnuKeluar.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.mnuKeluar.BackColor = System.Drawing.Color.Red;
            this.mnuKeluar.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuKeluar.Name = "mnuKeluar";
            this.mnuKeluar.Size = new System.Drawing.Size(88, 25);
            this.mnuKeluar.Text = "Keluar";
            this.mnuKeluar.Click += new System.EventHandler(this.mnuKeluar_Click_1);
            // 
            // mnuMain2
            // 
            this.mnuMain2.BackColor = System.Drawing.Color.OrangeRed;
            this.mnuMain2.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.mnuMain2.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.mnuMain2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuMasterTop,
            this.mnuTransaksiTop,
            this.mnuLaporanTop,
            this.mnuInformasiTop});
            this.mnuMain2.Location = new System.Drawing.Point(0, 0);
            this.mnuMain2.Name = "mnuMain2";
            this.mnuMain2.Size = new System.Drawing.Size(1200, 29);
            this.mnuMain2.TabIndex = 2;
            this.mnuMain2.Text = "menuStrip1";
            // 
            // mnuMasterTop
            // 
            this.mnuMasterTop.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuBarang,
            this.mnuPemasok,
            this.mnuPelanggan});
            this.mnuMasterTop.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuMasterTop.Name = "mnuMasterTop";
            this.mnuMasterTop.Size = new System.Drawing.Size(92, 25);
            this.mnuMasterTop.Text = "Master";
            // 
            // mnuBarang
            // 
            this.mnuBarang.Name = "mnuBarang";
            this.mnuBarang.Size = new System.Drawing.Size(209, 34);
            this.mnuBarang.Text = "Barang";
            this.mnuBarang.Click += new System.EventHandler(this.mnuBarang_Click);
            // 
            // mnuPemasok
            // 
            this.mnuPemasok.Name = "mnuPemasok";
            this.mnuPemasok.Size = new System.Drawing.Size(209, 34);
            this.mnuPemasok.Text = "Pemasok";
            this.mnuPemasok.Click += new System.EventHandler(this.mnuPemasok_Click);
            // 
            // mnuPelanggan
            // 
            this.mnuPelanggan.Name = "mnuPelanggan";
            this.mnuPelanggan.Size = new System.Drawing.Size(209, 34);
            this.mnuPelanggan.Text = "Pelanggan";
            this.mnuPelanggan.Click += new System.EventHandler(this.mnuPelanggan_Click);
            // 
            // mnuTransaksiTop
            // 
            this.mnuTransaksiTop.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuPembelian,
            this.mnuPenjualan,
            this.mnuPersediaan});
            this.mnuTransaksiTop.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuTransaksiTop.Name = "mnuTransaksiTop";
            this.mnuTransaksiTop.Size = new System.Drawing.Size(125, 25);
            this.mnuTransaksiTop.Text = "Transaksi";
            // 
            // mnuPembelian
            // 
            this.mnuPembelian.Name = "mnuPembelian";
            this.mnuPembelian.Size = new System.Drawing.Size(220, 34);
            this.mnuPembelian.Text = "Pembelian";
            this.mnuPembelian.Click += new System.EventHandler(this.mnuPembelian_Click);
            // 
            // mnuPenjualan
            // 
            this.mnuPenjualan.Name = "mnuPenjualan";
            this.mnuPenjualan.Size = new System.Drawing.Size(220, 34);
            this.mnuPenjualan.Text = "Penjualan";
            this.mnuPenjualan.Click += new System.EventHandler(this.mnuPenjualan_Click);
            // 
            // mnuPersediaan
            // 
            this.mnuPersediaan.Name = "mnuPersediaan";
            this.mnuPersediaan.Size = new System.Drawing.Size(220, 34);
            this.mnuPersediaan.Text = "Persediaan";
            this.mnuPersediaan.Click += new System.EventHandler(this.mnuPersediaan_Click);
            // 
            // mnuLaporanTop
            // 
            this.mnuLaporanTop.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDaftarBarang,
            this.mnuDaftarPemasok,
            this.mnuDaftarPelanggan,
            this.mnuLaporanPembelian,
            this.mnuLaporanPenjualan,
            this.mnuLaporanPersediaan});
            this.mnuLaporanTop.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuLaporanTop.Name = "mnuLaporanTop";
            this.mnuLaporanTop.Size = new System.Drawing.Size(103, 25);
            this.mnuLaporanTop.Text = "Laporan";
            // 
            // mnuDaftarBarang
            // 
            this.mnuDaftarBarang.Name = "mnuDaftarBarang";
            this.mnuDaftarBarang.Size = new System.Drawing.Size(308, 34);
            this.mnuDaftarBarang.Text = "Daftar Barang";
            this.mnuDaftarBarang.Click += new System.EventHandler(this.mnuDaftarBarang_Click);
            // 
            // mnuDaftarPemasok
            // 
            this.mnuDaftarPemasok.Name = "mnuDaftarPemasok";
            this.mnuDaftarPemasok.Size = new System.Drawing.Size(308, 34);
            this.mnuDaftarPemasok.Text = "Daftar Pemasok";
            this.mnuDaftarPemasok.Click += new System.EventHandler(this.mnuDaftarPemasok_Click);
            // 
            // mnuDaftarPelanggan
            // 
            this.mnuDaftarPelanggan.Name = "mnuDaftarPelanggan";
            this.mnuDaftarPelanggan.Size = new System.Drawing.Size(308, 34);
            this.mnuDaftarPelanggan.Text = "Daftar Pelanggan";
            this.mnuDaftarPelanggan.Click += new System.EventHandler(this.mnuDaftarPelanggan_Click);
            // 
            // mnuLaporanPembelian
            // 
            this.mnuLaporanPembelian.Name = "mnuLaporanPembelian";
            this.mnuLaporanPembelian.Size = new System.Drawing.Size(308, 34);
            this.mnuLaporanPembelian.Text = "Laporan Pembelian";
            this.mnuLaporanPembelian.Click += new System.EventHandler(this.mnuLaporanPembelian_Click);
            // 
            // mnuLaporanPenjualan
            // 
            this.mnuLaporanPenjualan.Name = "mnuLaporanPenjualan";
            this.mnuLaporanPenjualan.Size = new System.Drawing.Size(308, 34);
            this.mnuLaporanPenjualan.Text = "Laporan Penjualan";
            this.mnuLaporanPenjualan.Click += new System.EventHandler(this.mnuLaporanPenjualan_Click);
            // 
            // mnuLaporanPersediaan
            // 
            this.mnuLaporanPersediaan.Name = "mnuLaporanPersediaan";
            this.mnuLaporanPersediaan.Size = new System.Drawing.Size(308, 34);
            this.mnuLaporanPersediaan.Text = "Laporan Persediaan";
            this.mnuLaporanPersediaan.Click += new System.EventHandler(this.mnuLaporanPersediaan_Click);
            // 
            // mnuInformasiTop
            // 
            this.mnuInformasiTop.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuInformasiTop.Name = "mnuInformasiTop";
            this.mnuInformasiTop.Size = new System.Drawing.Size(103, 25);
            this.mnuInformasiTop.Text = "Tentang";
            this.mnuInformasiTop.Click += new System.EventHandler(this.mnuInformasiTop_Click);
            // 
            // stbMain
            // 
            this.stbMain.AutoSize = false;
            this.stbMain.BackColor = System.Drawing.Color.OrangeRed;
            this.stbMain.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.stbMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.stbWaktu});
            this.stbMain.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
            this.stbMain.Location = new System.Drawing.Point(95, 658);
            this.stbMain.Name = "stbMain";
            this.stbMain.Padding = new System.Windows.Forms.Padding(21, 0, 2, 0);
            this.stbMain.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.stbMain.Size = new System.Drawing.Size(1105, 34);
            this.stbMain.TabIndex = 3;
            this.stbMain.Text = "statusStrip1";
            this.stbMain.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.stbMain_ItemClicked);
            // 
            // stbWaktu
            // 
            this.stbWaktu.AutoSize = false;
            this.stbWaktu.Name = "stbWaktu";
            this.stbWaktu.Size = new System.Drawing.Size(118, 17);
            this.stbWaktu.Text = "toolStripStatusLabel1";
            // 
            // timWaktu
            // 
            this.timWaktu.Tick += new System.EventHandler(this.timWaktu_Tick);
            // 
            // picMain
            // 
            this.picMain.BackColor = System.Drawing.Color.White;
            this.picMain.Dock = System.Windows.Forms.DockStyle.Top;
            this.picMain.Location = new System.Drawing.Point(95, 29);
            this.picMain.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.picMain.Name = "picMain";
            this.picMain.Size = new System.Drawing.Size(1105, 77);
            this.picMain.TabIndex = 1;
            this.picMain.TabStop = false;
            this.picMain.Click += new System.EventHandler(this.picMain_Click);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::MyhticalPonsell.Properties.Resources.Wallpaper;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1200, 692);
            this.Controls.Add(this.stbMain);
            this.Controls.Add(this.picMain);
            this.Controls.Add(this.mnuMain);
            this.Controls.Add(this.mnuMain2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.mnuMain;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "frmMain";
            this.Text = "Mythical Ponsel";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmMain_FormClosing);
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.mnuMain.ResumeLayout(false);
            this.mnuMain.PerformLayout();
            this.mnuMain2.ResumeLayout(false);
            this.mnuMain2.PerformLayout();
            this.stbMain.ResumeLayout(false);
            this.stbMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picMain)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip mnuMain;
        private System.Windows.Forms.ToolStripMenuItem mnuTransaksi;
        private System.Windows.Forms.ToolStripMenuItem mnuLaporan;
        private System.Windows.Forms.ToolStripMenuItem mnuInformasi;
        private System.Windows.Forms.ToolStripMenuItem mnuMaster;
        private System.Windows.Forms.PictureBox picMain;
        private System.Windows.Forms.MenuStrip mnuMain2;
        private System.Windows.Forms.ToolStripMenuItem mnuMasterTop;
        private System.Windows.Forms.ToolStripMenuItem mnuBarang;
        private System.Windows.Forms.ToolStripMenuItem mnuPemasok;
        private System.Windows.Forms.ToolStripMenuItem mnuPelanggan;
        private System.Windows.Forms.ToolStripMenuItem mnuTransaksiTop;
        private System.Windows.Forms.ToolStripMenuItem mnuLaporanTop;
        private System.Windows.Forms.ToolStripMenuItem mnuInformasiTop;
        private System.Windows.Forms.StatusStrip stbMain;
        private System.Windows.Forms.ToolStripStatusLabel stbWaktu;
        private System.Windows.Forms.Timer timWaktu;
        private System.Windows.Forms.ToolStripMenuItem mnuPembelian;
        private System.Windows.Forms.ToolStripMenuItem mnuPenjualan;
        private System.Windows.Forms.ToolStripMenuItem mnuPersediaan;
        private System.Windows.Forms.ToolStripMenuItem mnuDaftarBarang;
        private System.Windows.Forms.ToolStripMenuItem mnuDaftarPemasok;
        private System.Windows.Forms.ToolStripMenuItem mnuDaftarPelanggan;
        private System.Windows.Forms.ToolStripMenuItem mnuLaporanPembelian;
        private System.Windows.Forms.ToolStripMenuItem mnuLaporanPenjualan;
        private System.Windows.Forms.ToolStripMenuItem mnuLaporanPersediaan;
        private System.Windows.Forms.ToolStripMenuItem mnuKeluar;
    }
}