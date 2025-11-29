
namespace MyhticalPonsell.UserInterface
{
    partial class frmMainTransaksi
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
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnMenuPersediaan = new System.Windows.Forms.Button();
            this.btnMenuPembelian = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.btnMenuPenjualan = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.OrangeRed;
            this.label3.Font = new System.Drawing.Font("Courier New", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(361, 158);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 23);
            this.label3.TabIndex = 18;
            this.label3.Text = "PERSEDIAAN";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.OrangeRed;
            this.label2.Font = new System.Drawing.Font("Courier New", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(198, 158);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 23);
            this.label2.TabIndex = 17;
            this.label2.Text = "PENJUALAN";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.OrangeRed;
            this.label1.Font = new System.Drawing.Font("Courier New", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(35, 158);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 23);
            this.label1.TabIndex = 13;
            this.label1.Text = "PEMBELIAN";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnMenuPersediaan
            // 
            this.btnMenuPersediaan.BackColor = System.Drawing.Color.White;
            this.btnMenuPersediaan.BackgroundImage = global::MyhticalPonsell.Properties.Resources.Persediaan;
            this.btnMenuPersediaan.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnMenuPersediaan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuPersediaan.Location = new System.Drawing.Point(361, 55);
            this.btnMenuPersediaan.Name = "btnMenuPersediaan";
            this.btnMenuPersediaan.Size = new System.Drawing.Size(100, 100);
            this.btnMenuPersediaan.TabIndex = 16;
            this.btnMenuPersediaan.UseVisualStyleBackColor = false;
            this.btnMenuPersediaan.Click += new System.EventHandler(this.btnMenuPersediaan_Click);
            // 
            // btnMenuPembelian
            // 
            this.btnMenuPembelian.BackColor = System.Drawing.Color.White;
            this.btnMenuPembelian.BackgroundImage = global::MyhticalPonsell.Properties.Resources.Pembelian;
            this.btnMenuPembelian.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnMenuPembelian.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuPembelian.Location = new System.Drawing.Point(35, 55);
            this.btnMenuPembelian.Name = "btnMenuPembelian";
            this.btnMenuPembelian.Size = new System.Drawing.Size(100, 100);
            this.btnMenuPembelian.TabIndex = 14;
            this.btnMenuPembelian.UseVisualStyleBackColor = false;
            this.btnMenuPembelian.Click += new System.EventHandler(this.btnMenuPembelian_Click);
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.OrangeRed;
            this.label7.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(35, 20);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(426, 20);
            this.label7.TabIndex = 29;
            this.label7.Text = "TRANSAKSI";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnMenuPenjualan
            // 
            this.btnMenuPenjualan.BackColor = System.Drawing.Color.White;
            this.btnMenuPenjualan.BackgroundImage = global::MyhticalPonsell.Properties.Resources.Penjualan;
            this.btnMenuPenjualan.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnMenuPenjualan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuPenjualan.Location = new System.Drawing.Point(198, 55);
            this.btnMenuPenjualan.Name = "btnMenuPenjualan";
            this.btnMenuPenjualan.Size = new System.Drawing.Size(100, 100);
            this.btnMenuPenjualan.TabIndex = 30;
            this.btnMenuPenjualan.UseVisualStyleBackColor = false;
            this.btnMenuPenjualan.Click += new System.EventHandler(this.btnMenuPenjualan_Click);
            // 
            // frmMainTransaksi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnMenuPenjualan);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnMenuPersediaan);
            this.Controls.Add(this.btnMenuPembelian);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmMainTransaksi";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnMenuPersediaan;
        private System.Windows.Forms.Button btnMenuPembelian;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnMenuPenjualan;
    }
}