
namespace MyhticalPonsell.Transaksi
{
    partial class frmPembelian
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPembelian));
            this.picLogin = new System.Windows.Forms.PictureBox();
            this.btnDeleteHeader = new System.Windows.Forms.Button();
            this.btnSaveHeader = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.label17 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.lblDeskPemasok = new System.Windows.Forms.Label();
            this.btnBrowseVendor = new System.Windows.Forms.Button();
            this.lblHargaPembelian = new System.Windows.Forms.Label();
            this.lblUnit = new System.Windows.Forms.Label();
            this.lblNamaBarang = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblIDPemasok = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dtpTanggalPembelian = new System.Windows.Forms.DateTimePicker();
            this.btnBrowsePurchase = new System.Windows.Forms.Button();
            this.txtIDPembelian = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.nudQty = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnBrowseProduct = new System.Windows.Forms.Button();
            this.lblIDBarang = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.dgvData = new System.Windows.Forms.DataGridView();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label8 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picLogin)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // picLogin
            // 
            this.picLogin.BackColor = System.Drawing.Color.White;
            this.picLogin.Dock = System.Windows.Forms.DockStyle.Top;
            this.picLogin.Image = ((System.Drawing.Image)(resources.GetObject("picLogin.Image")));
            this.picLogin.Location = new System.Drawing.Point(0, 0);
            this.picLogin.Name = "picLogin";
            this.picLogin.Size = new System.Drawing.Size(784, 60);
            this.picLogin.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogin.TabIndex = 15;
            this.picLogin.TabStop = false;
            // 
            // btnDeleteHeader
            // 
            this.btnDeleteHeader.BackgroundImage = global::MyhticalPonsell.Properties.Resources.delete;
            this.btnDeleteHeader.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDeleteHeader.Location = new System.Drawing.Point(707, 84);
            this.btnDeleteHeader.Margin = new System.Windows.Forms.Padding(2);
            this.btnDeleteHeader.Name = "btnDeleteHeader";
            this.btnDeleteHeader.Size = new System.Drawing.Size(40, 40);
            this.btnDeleteHeader.TabIndex = 11;
            this.btnDeleteHeader.UseVisualStyleBackColor = true;
            this.btnDeleteHeader.Click += new System.EventHandler(this.btnDeleteHeader_Click);
            // 
            // btnSaveHeader
            // 
            this.btnSaveHeader.BackgroundImage = global::MyhticalPonsell.Properties.Resources.save2;
            this.btnSaveHeader.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSaveHeader.Location = new System.Drawing.Point(707, 30);
            this.btnSaveHeader.Margin = new System.Windows.Forms.Padding(2);
            this.btnSaveHeader.Name = "btnSaveHeader";
            this.btnSaveHeader.Size = new System.Drawing.Size(40, 40);
            this.btnSaveHeader.TabIndex = 10;
            this.btnSaveHeader.UseVisualStyleBackColor = true;
            this.btnSaveHeader.Click += new System.EventHandler(this.btnSaveHeader_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(17, 57);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(98, 14);
            this.label2.TabIndex = 1;
            this.label2.Text = "Tgl Pembelian";
            // 
            // btnDelete
            // 
            this.btnDelete.BackgroundImage = global::MyhticalPonsell.Properties.Resources.delete;
            this.btnDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDelete.Location = new System.Drawing.Point(330, 180);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(2);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(30, 30);
            this.btnDelete.TabIndex = 41;
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.BackgroundImage = global::MyhticalPonsell.Properties.Resources.edit;
            this.btnEdit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnEdit.Location = new System.Drawing.Point(300, 180);
            this.btnEdit.Margin = new System.Windows.Forms.Padding(2);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(30, 30);
            this.btnEdit.TabIndex = 40;
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.BackgroundImage = global::MyhticalPonsell.Properties.Resources.add;
            this.btnAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAdd.Location = new System.Drawing.Point(270, 180);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(2);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(30, 30);
            this.btnAdd.TabIndex = 39;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(17, 153);
            this.label17.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(63, 14);
            this.label17.TabIndex = 38;
            this.label17.Text = "Subtotal";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(17, 127);
            this.label16.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(112, 14);
            this.label16.TabIndex = 37;
            this.label16.Text = "Harga Pembelian";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(17, 105);
            this.label15.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(35, 14);
            this.label15.TabIndex = 36;
            this.label15.Text = "Unit";
            // 
            // lblSubtotal
            // 
            this.lblSubtotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblSubtotal.Location = new System.Drawing.Point(133, 152);
            this.lblSubtotal.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(227, 20);
            this.lblSubtotal.TabIndex = 35;
            // 
            // lblDeskPemasok
            // 
            this.lblDeskPemasok.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblDeskPemasok.Location = new System.Drawing.Point(472, 57);
            this.lblDeskPemasok.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeskPemasok.Name = "lblDeskPemasok";
            this.lblDeskPemasok.Size = new System.Drawing.Size(208, 67);
            this.lblDeskPemasok.TabIndex = 9;
            // 
            // btnBrowseVendor
            // 
            this.btnBrowseVendor.BackgroundImage = global::MyhticalPonsell.Properties.Resources.search;
            this.btnBrowseVendor.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnBrowseVendor.Location = new System.Drawing.Point(663, 30);
            this.btnBrowseVendor.Margin = new System.Windows.Forms.Padding(2);
            this.btnBrowseVendor.Name = "btnBrowseVendor";
            this.btnBrowseVendor.Size = new System.Drawing.Size(20, 20);
            this.btnBrowseVendor.TabIndex = 8;
            this.btnBrowseVendor.UseVisualStyleBackColor = true;
            this.btnBrowseVendor.Click += new System.EventHandler(this.btnBrowseVendor_Click);
            // 
            // lblHargaPembelian
            // 
            this.lblHargaPembelian.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblHargaPembelian.Location = new System.Drawing.Point(133, 127);
            this.lblHargaPembelian.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblHargaPembelian.Name = "lblHargaPembelian";
            this.lblHargaPembelian.Size = new System.Drawing.Size(227, 20);
            this.lblHargaPembelian.TabIndex = 34;
            // 
            // lblUnit
            // 
            this.lblUnit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblUnit.Location = new System.Drawing.Point(133, 104);
            this.lblUnit.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblUnit.Name = "lblUnit";
            this.lblUnit.Size = new System.Drawing.Size(227, 20);
            this.lblUnit.TabIndex = 32;
            // 
            // lblNamaBarang
            // 
            this.lblNamaBarang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblNamaBarang.Location = new System.Drawing.Point(133, 53);
            this.lblNamaBarang.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNamaBarang.Name = "lblNamaBarang";
            this.lblNamaBarang.Size = new System.Drawing.Size(227, 20);
            this.lblNamaBarang.TabIndex = 31;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(17, 83);
            this.label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(28, 14);
            this.label11.TabIndex = 30;
            this.label11.Text = "Qty";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.btnDeleteHeader);
            this.groupBox1.Controls.Add(this.btnSaveHeader);
            this.groupBox1.Controls.Add(this.lblDeskPemasok);
            this.groupBox1.Controls.Add(this.btnBrowseVendor);
            this.groupBox1.Controls.Add(this.lblIDPemasok);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.dtpTanggalPembelian);
            this.groupBox1.Controls.Add(this.btnBrowsePurchase);
            this.groupBox1.Controls.Add(this.txtIDPembelian);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(11, 65);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(762, 138);
            this.groupBox1.TabIndex = 31;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Header Pembelian";
            // 
            // lblIDPemasok
            // 
            this.lblIDPemasok.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblIDPemasok.Location = new System.Drawing.Point(569, 30);
            this.lblIDPemasok.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblIDPemasok.Name = "lblIDPemasok";
            this.lblIDPemasok.Size = new System.Drawing.Size(90, 20);
            this.lblIDPemasok.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(469, 30);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 14);
            this.label3.TabIndex = 6;
            this.label3.Text = "ID Pemasok";
            // 
            // dtpTanggalPembelian
            // 
            this.dtpTanggalPembelian.Location = new System.Drawing.Point(129, 53);
            this.dtpTanggalPembelian.Margin = new System.Windows.Forms.Padding(2);
            this.dtpTanggalPembelian.Name = "dtpTanggalPembelian";
            this.dtpTanggalPembelian.Size = new System.Drawing.Size(231, 20);
            this.dtpTanggalPembelian.TabIndex = 5;
            // 
            // btnBrowsePurchase
            // 
            this.btnBrowsePurchase.BackgroundImage = global::MyhticalPonsell.Properties.Resources.search;
            this.btnBrowsePurchase.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnBrowsePurchase.Location = new System.Drawing.Point(230, 28);
            this.btnBrowsePurchase.Margin = new System.Windows.Forms.Padding(2);
            this.btnBrowsePurchase.Name = "btnBrowsePurchase";
            this.btnBrowsePurchase.Size = new System.Drawing.Size(20, 20);
            this.btnBrowsePurchase.TabIndex = 4;
            this.btnBrowsePurchase.UseVisualStyleBackColor = true;
            this.btnBrowsePurchase.Click += new System.EventHandler(this.btnBrowsePurchase_Click);
            // 
            // txtIDPembelian
            // 
            this.txtIDPembelian.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIDPembelian.Location = new System.Drawing.Point(129, 28);
            this.txtIDPembelian.Margin = new System.Windows.Forms.Padding(2);
            this.txtIDPembelian.Name = "txtIDPembelian";
            this.txtIDPembelian.Size = new System.Drawing.Size(98, 20);
            this.txtIDPembelian.TabIndex = 2;
            this.txtIDPembelian.TextChanged += new System.EventHandler(this.txtPurchaseID_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(17, 30);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(91, 14);
            this.label1.TabIndex = 0;
            this.label1.Text = "ID Pembelian";
            // 
            // nudQty
            // 
            this.nudQty.Location = new System.Drawing.Point(133, 81);
            this.nudQty.Margin = new System.Windows.Forms.Padding(2);
            this.nudQty.Name = "nudQty";
            this.nudQty.Size = new System.Drawing.Size(97, 20);
            this.nudQty.TabIndex = 33;
            this.nudQty.ValueChanged += new System.EventHandler(this.nudQty_ValueChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(17, 56);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(84, 14);
            this.label9.TabIndex = 29;
            this.label9.Text = "Nama Barang";
            // 
            // lblTotal
            // 
            this.lblTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotal.Font = new System.Drawing.Font("Century Gothic", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.Location = new System.Drawing.Point(513, 393);
            this.lblTotal.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(260, 36);
            this.lblTotal.TabIndex = 35;
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnBrowseProduct
            // 
            this.btnBrowseProduct.BackgroundImage = global::MyhticalPonsell.Properties.Resources.search;
            this.btnBrowseProduct.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnBrowseProduct.Location = new System.Drawing.Point(297, 29);
            this.btnBrowseProduct.Margin = new System.Windows.Forms.Padding(2);
            this.btnBrowseProduct.Name = "btnBrowseProduct";
            this.btnBrowseProduct.Size = new System.Drawing.Size(20, 20);
            this.btnBrowseProduct.TabIndex = 28;
            this.btnBrowseProduct.UseVisualStyleBackColor = true;
            this.btnBrowseProduct.Click += new System.EventHandler(this.btnBrowseProduct_Click);
            // 
            // lblIDBarang
            // 
            this.lblIDBarang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblIDBarang.Location = new System.Drawing.Point(133, 29);
            this.lblIDBarang.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblIDBarang.Name = "lblIDBarang";
            this.lblIDBarang.Size = new System.Drawing.Size(156, 20);
            this.lblIDBarang.TabIndex = 27;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(17, 30);
            this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(70, 14);
            this.label10.TabIndex = 0;
            this.label10.Text = "ID Barang";
            // 
            // dgvData
            // 
            this.dgvData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvData.Location = new System.Drawing.Point(400, 208);
            this.dgvData.Margin = new System.Windows.Forms.Padding(2);
            this.dgvData.Name = "dgvData";
            this.dgvData.RowHeadersWidth = 51;
            this.dgvData.RowTemplate.Height = 24;
            this.dgvData.Size = new System.Drawing.Size(373, 172);
            this.dgvData.TabIndex = 33;
            this.dgvData.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvData_CellContentClick);
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.Transparent;
            this.groupBox2.Controls.Add(this.btnDelete);
            this.groupBox2.Controls.Add(this.btnEdit);
            this.groupBox2.Controls.Add(this.btnAdd);
            this.groupBox2.Controls.Add(this.label17);
            this.groupBox2.Controls.Add(this.label16);
            this.groupBox2.Controls.Add(this.label15);
            this.groupBox2.Controls.Add(this.lblSubtotal);
            this.groupBox2.Controls.Add(this.lblHargaPembelian);
            this.groupBox2.Controls.Add(this.lblUnit);
            this.groupBox2.Controls.Add(this.nudQty);
            this.groupBox2.Controls.Add(this.lblNamaBarang);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.btnBrowseProduct);
            this.groupBox2.Controls.Add(this.lblIDBarang);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Location = new System.Drawing.Point(11, 207);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox2.Size = new System.Drawing.Size(373, 222);
            this.groupBox2.TabIndex = 32;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Detail Pembelian";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Location = new System.Drawing.Point(414, 403);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(84, 14);
            this.label8.TabIndex = 34;
            this.label8.Text = "Grand Total";
            // 
            // frmPembelian
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::MyhticalPonsell.Properties.Resources.Wallpaper;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(784, 440);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.dgvData);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.picLogin);
            this.Font = new System.Drawing.Font("Courier New", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmPembelian";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pembelian";
            this.Load += new System.EventHandler(this.frmPembelian_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picLogin)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picLogin;
        public System.Windows.Forms.Button btnDeleteHeader;
        public System.Windows.Forms.Button btnSaveHeader;
        public System.Windows.Forms.Label label2;
        public System.Windows.Forms.Button btnDelete;
        public System.Windows.Forms.Button btnEdit;
        public System.Windows.Forms.Button btnAdd;
        public System.Windows.Forms.Label label17;
        public System.Windows.Forms.Label label16;
        public System.Windows.Forms.Label label15;
        public System.Windows.Forms.Label lblSubtotal;
        public System.Windows.Forms.Label lblDeskPemasok;
        public System.Windows.Forms.Button btnBrowseVendor;
        public System.Windows.Forms.Label lblHargaPembelian;
        public System.Windows.Forms.Label lblUnit;
        public System.Windows.Forms.Label lblNamaBarang;
        public System.Windows.Forms.Label label11;
        public System.Windows.Forms.GroupBox groupBox1;
        public System.Windows.Forms.Label lblIDPemasok;
        public System.Windows.Forms.Label label3;
        public System.Windows.Forms.DateTimePicker dtpTanggalPembelian;
        public System.Windows.Forms.Button btnBrowsePurchase;
        public System.Windows.Forms.TextBox txtIDPembelian;
        public System.Windows.Forms.Label label1;
        public System.Windows.Forms.NumericUpDown nudQty;
        public System.Windows.Forms.Label label9;
        public System.Windows.Forms.Label lblTotal;
        public System.Windows.Forms.Button btnBrowseProduct;
        public System.Windows.Forms.Label lblIDBarang;
        public System.Windows.Forms.Label label10;
        public System.Windows.Forms.DataGridView dgvData;
        public System.Windows.Forms.GroupBox groupBox2;
        public System.Windows.Forms.Label label8;
    }
}