
namespace MyhticalPonsell.UserInterface
{
    partial class frmMainMaster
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnMenuPelanggan = new System.Windows.Forms.Button();
            this.btnMenuPemasok = new System.Windows.Forms.Button();
            this.btnMenuBarang = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.OrangeRed;
            this.label1.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(35, 158);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 23);
            this.label1.TabIndex = 2;
            this.label1.Text = "BARANG";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.OrangeRed;
            this.label2.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(198, 158);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 23);
            this.label2.TabIndex = 11;
            this.label2.Text = "PEMASOK";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.OrangeRed;
            this.label3.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(361, 158);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 23);
            this.label3.TabIndex = 12;
            this.label3.Text = "PELANGGAN";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnMenuPelanggan
            // 
            this.btnMenuPelanggan.BackColor = System.Drawing.Color.White;
            this.btnMenuPelanggan.BackgroundImage = global::MyhticalPonsell.Properties.Resources.Pelanggan;
            this.btnMenuPelanggan.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnMenuPelanggan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuPelanggan.Location = new System.Drawing.Point(361, 55);
            this.btnMenuPelanggan.Name = "btnMenuPelanggan";
            this.btnMenuPelanggan.Size = new System.Drawing.Size(100, 100);
            this.btnMenuPelanggan.TabIndex = 10;
            this.btnMenuPelanggan.UseVisualStyleBackColor = false;
            this.btnMenuPelanggan.Click += new System.EventHandler(this.btnMenuPelanggan_Click);
            // 
            // btnMenuPemasok
            // 
            this.btnMenuPemasok.BackColor = System.Drawing.Color.White;
            this.btnMenuPemasok.BackgroundImage = global::MyhticalPonsell.Properties.Resources.Vendor;
            this.btnMenuPemasok.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnMenuPemasok.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuPemasok.Location = new System.Drawing.Point(198, 55);
            this.btnMenuPemasok.Name = "btnMenuPemasok";
            this.btnMenuPemasok.Size = new System.Drawing.Size(100, 100);
            this.btnMenuPemasok.TabIndex = 9;
            this.btnMenuPemasok.UseVisualStyleBackColor = false;
            this.btnMenuPemasok.Click += new System.EventHandler(this.btnMenuPemasok_Click);
            // 
            // btnMenuBarang
            // 
            this.btnMenuBarang.BackColor = System.Drawing.Color.White;
            this.btnMenuBarang.BackgroundImage = global::MyhticalPonsell.Properties.Resources.Barang;
            this.btnMenuBarang.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnMenuBarang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuBarang.Location = new System.Drawing.Point(35, 55);
            this.btnMenuBarang.Name = "btnMenuBarang";
            this.btnMenuBarang.Size = new System.Drawing.Size(100, 100);
            this.btnMenuBarang.TabIndex = 8;
            this.btnMenuBarang.UseVisualStyleBackColor = false;
            this.btnMenuBarang.Click += new System.EventHandler(this.btnMenuBarang_Click);
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.OrangeRed;
            this.label4.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(35, 20);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(426, 23);
            this.label4.TabIndex = 13;
            this.label4.Text = "MASTER";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // frmMainMaster
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnMenuPelanggan);
            this.Controls.Add(this.btnMenuPemasok);
            this.Controls.Add(this.btnMenuBarang);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmMainMaster";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.Label label1;
        public System.Windows.Forms.Button btnMenuBarang;
        public System.Windows.Forms.Button btnMenuPemasok;
        public System.Windows.Forms.Button btnMenuPelanggan;
        public System.Windows.Forms.Label label2;
        public System.Windows.Forms.Label label3;
        public System.Windows.Forms.Label label4;
    }
}