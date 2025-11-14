namespace Mini_Market
{
    partial class MiniMarket
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MiniMarket));
            picLogo = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            cbKategori = new ComboBox();
            cbNamaBarang = new ComboBox();
            chkMember = new CheckBox();
            txtHarga = new TextBox();
            txtJumlah = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            label6 = new Label();
            label7 = new Label();
            txtCari = new TextBox();
            btnCari = new Button();
            btnBatalCari = new Button();
            dataTransaksi = new GroupBox();
            listBox1 = new ListBox();
            btnBatal = new Button();
            btnSimpan = new Button();
            btnKeluar = new Button();
            label8 = new Label();
            label9 = new Label();
            txtTotal = new TextBox();
            label10 = new Label();
            rdCash = new RadioButton();
            rdQRIS = new RadioButton();
            lblBayar = new Label();
            lblKembali = new Label();
            txtBayar = new TextBox();
            txtKembali = new TextBox();
            pictureBoxQRIS = new PictureBox();
            btnTampil = new Button();
            txtStruk = new TextBox();
            label11 = new Label();
            btnTambah = new Button();
            btnHapus = new Button();
            lblTotalBelanja = new Label();
            listKeranjang = new ListBox();
            lblNama = new Label();
            txtNama = new TextBox();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            dataTransaksi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxQRIS).BeginInit();
            SuspendLayout();
            // 
            // picLogo
            // 
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(39, 12);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(100, 50);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.Transparent;
            label1.Location = new Point(39, 142);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 1;
            label1.Text = "Kategori";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.Transparent;
            label2.Location = new Point(39, 174);
            label2.Name = "label2";
            label2.Size = new Size(79, 15);
            label2.TabIndex = 2;
            label2.Text = "Nama Barang";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.Transparent;
            label3.Location = new Point(39, 204);
            label3.Name = "label3";
            label3.Size = new Size(81, 15);
            label3.TabIndex = 3;
            label3.Text = "Harga/Barang";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.Transparent;
            label4.Location = new Point(39, 240);
            label4.Name = "label4";
            label4.Size = new Size(45, 15);
            label4.TabIndex = 4;
            label4.Text = "Jumlah";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.Transparent;
            label5.Location = new Point(39, 273);
            label5.Name = "label5";
            label5.Size = new Size(48, 15);
            label5.TabIndex = 5;
            label5.Text = "Tanggal";
            // 
            // cbKategori
            // 
            cbKategori.FormattingEnabled = true;
            cbKategori.Location = new Point(164, 134);
            cbKategori.Name = "cbKategori";
            cbKategori.Size = new Size(121, 23);
            cbKategori.TabIndex = 6;
            cbKategori.Text = "---Pilih Menu---";
            cbKategori.SelectedIndexChanged += cbKategori_SelectedIndexChanged;
            // 
            // cbNamaBarang
            // 
            cbNamaBarang.FormattingEnabled = true;
            cbNamaBarang.Location = new Point(164, 166);
            cbNamaBarang.Name = "cbNamaBarang";
            cbNamaBarang.Size = new Size(121, 23);
            cbNamaBarang.TabIndex = 7;
            cbNamaBarang.SelectedIndexChanged += cbNamaBarang_SelectedIndexChanged;
            // 
            // chkMember
            // 
            chkMember.AutoSize = true;
            chkMember.ForeColor = Color.Transparent;
            chkMember.Location = new Point(49, 307);
            chkMember.Name = "chkMember";
            chkMember.Size = new Size(143, 19);
            chkMember.TabIndex = 8;
            chkMember.Text = "Member (Diskon 10%)";
            chkMember.UseVisualStyleBackColor = true;
            chkMember.CheckedChanged += chkMember_CheckedChanged;
            // 
            // txtHarga
            // 
            txtHarga.Location = new Point(164, 195);
            txtHarga.Name = "txtHarga";
            txtHarga.Size = new Size(100, 23);
            txtHarga.TabIndex = 9;
            txtHarga.TextChanged += textBoxHarga_TextChanged;
            // 
            // txtJumlah
            // 
            txtJumlah.Location = new Point(164, 232);
            txtJumlah.Name = "txtJumlah";
            txtJumlah.Size = new Size(100, 23);
            txtJumlah.TabIndex = 10;
            txtJumlah.TextChanged += txtJumlah_TextChanged;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(164, 273);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.AliceBlue;
            label6.Location = new Point(417, 12);
            label6.Name = "label6";
            label6.Size = new Size(131, 65);
            label6.TabIndex = 12;
            label6.Text = "Mini";
            label6.Click += label6_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.White;
            label7.Location = new Point(762, 104);
            label7.Name = "label7";
            label7.Size = new Size(78, 15);
            label7.TabIndex = 13;
            label7.Text = "Cari Transaksi";
            // 
            // txtCari
            // 
            txtCari.Location = new Point(859, 100);
            txtCari.Name = "txtCari";
            txtCari.Size = new Size(167, 23);
            txtCari.TabIndex = 14;
            // 
            // btnCari
            // 
            btnCari.Location = new Point(1032, 100);
            btnCari.Name = "btnCari";
            btnCari.Size = new Size(75, 23);
            btnCari.TabIndex = 15;
            btnCari.Text = "Cari";
            btnCari.UseVisualStyleBackColor = true;
            btnCari.Click += btnCari_Click;
            // 
            // btnBatalCari
            // 
            btnBatalCari.Location = new Point(1113, 100);
            btnBatalCari.Name = "btnBatalCari";
            btnBatalCari.Size = new Size(75, 23);
            btnBatalCari.TabIndex = 16;
            btnBatalCari.Text = "Batal Cari";
            btnBatalCari.UseVisualStyleBackColor = true;
            btnBatalCari.Click += btnBatalCari_Click;
            // 
            // dataTransaksi
            // 
            dataTransaksi.Controls.Add(listBox1);
            dataTransaksi.ForeColor = Color.White;
            dataTransaksi.Location = new Point(762, 127);
            dataTransaksi.Name = "dataTransaksi";
            dataTransaksi.Size = new Size(460, 154);
            dataTransaksi.TabIndex = 17;
            dataTransaksi.TabStop = false;
            dataTransaksi.Text = "Data Transaksi";
            // 
            // listBox1
            // 
            listBox1.BackColor = Color.DarkKhaki;
            listBox1.ForeColor = Color.White;
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(21, 32);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(419, 94);
            listBox1.TabIndex = 0;
            // 
            // btnBatal
            // 
            btnBatal.Location = new Point(859, 303);
            btnBatal.Name = "btnBatal";
            btnBatal.Size = new Size(75, 23);
            btnBatal.TabIndex = 19;
            btnBatal.Text = "Batal";
            btnBatal.UseVisualStyleBackColor = true;
            btnBatal.Click += btnBatal_Click;
            // 
            // btnSimpan
            // 
            btnSimpan.Location = new Point(398, 659);
            btnSimpan.Name = "btnSimpan";
            btnSimpan.Size = new Size(75, 23);
            btnSimpan.TabIndex = 20;
            btnSimpan.Text = "Simpan";
            btnSimpan.UseVisualStyleBackColor = true;
            btnSimpan.Click += btnSimpan_Click;
            // 
            // btnKeluar
            // 
            btnKeluar.Location = new Point(1041, 303);
            btnKeluar.Name = "btnKeluar";
            btnKeluar.Size = new Size(75, 23);
            btnKeluar.TabIndex = 21;
            btnKeluar.Text = "Keluar";
            btnKeluar.UseVisualStyleBackColor = true;
            btnKeluar.Click += btnKeluar_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.Gold;
            label8.Location = new Point(535, 12);
            label8.Name = "label8";
            label8.Size = new Size(190, 65);
            label8.TabIndex = 23;
            label8.Text = "Market";
            label8.Click += label8_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.ForeColor = Color.Transparent;
            label9.Location = new Point(39, 350);
            label9.Name = "label9";
            label9.Size = new Size(73, 15);
            label9.TabIndex = 24;
            label9.Text = "Total Belanja";
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(164, 344);
            txtTotal.Name = "txtTotal";
            txtTotal.Size = new Size(100, 23);
            txtTotal.TabIndex = 25;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.Transparent;
            label10.Location = new Point(39, 435);
            label10.Name = "label10";
            label10.Size = new Size(136, 17);
            label10.TabIndex = 26;
            label10.Text = "Metode Pembayaran";
            // 
            // rdCash
            // 
            rdCash.AutoSize = true;
            rdCash.ForeColor = Color.Transparent;
            rdCash.Location = new Point(61, 465);
            rdCash.Name = "rdCash";
            rdCash.Size = new Size(51, 19);
            rdCash.TabIndex = 27;
            rdCash.TabStop = true;
            rdCash.Text = "Cash";
            rdCash.UseVisualStyleBackColor = true;
            rdCash.CheckedChanged += rdCash_CheckedChanged;
            // 
            // rdQRIS
            // 
            rdQRIS.AutoSize = true;
            rdQRIS.ForeColor = Color.Transparent;
            rdQRIS.Location = new Point(62, 501);
            rdQRIS.Name = "rdQRIS";
            rdQRIS.Size = new Size(50, 19);
            rdQRIS.TabIndex = 28;
            rdQRIS.TabStop = true;
            rdQRIS.Text = "QRIS";
            rdQRIS.UseVisualStyleBackColor = true;
            rdQRIS.CheckedChanged += rdQRISH_CheckedChanged;
            // 
            // lblBayar
            // 
            lblBayar.AutoSize = true;
            lblBayar.ForeColor = Color.Transparent;
            lblBayar.Location = new Point(39, 539);
            lblBayar.Name = "lblBayar";
            lblBayar.Size = new Size(67, 15);
            lblBayar.TabIndex = 29;
            lblBayar.Text = "Uang Bayar";
            // 
            // lblKembali
            // 
            lblKembali.AutoSize = true;
            lblKembali.ForeColor = Color.Transparent;
            lblKembali.Location = new Point(43, 571);
            lblKembali.Name = "lblKembali";
            lblKembali.Size = new Size(81, 15);
            lblKembali.TabIndex = 30;
            lblKembali.Text = "Uang Kembali";
            // 
            // txtBayar
            // 
            txtBayar.Location = new Point(164, 539);
            txtBayar.Name = "txtBayar";
            txtBayar.Size = new Size(100, 23);
            txtBayar.TabIndex = 31;
            txtBayar.TextChanged += txtBayar_TextChanged_1;
            // 
            // txtKembali
            // 
            txtKembali.Location = new Point(164, 568);
            txtKembali.Name = "txtKembali";
            txtKembali.Size = new Size(100, 23);
            txtKembali.TabIndex = 32;
            txtKembali.TextChanged += txtKembali_TextChanged;
            // 
            // pictureBoxQRIS
            // 
            pictureBoxQRIS.Location = new Point(167, 455);
            pictureBoxQRIS.Name = "pictureBoxQRIS";
            pictureBoxQRIS.Size = new Size(72, 67);
            pictureBoxQRIS.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxQRIS.TabIndex = 33;
            pictureBoxQRIS.TabStop = false;
            pictureBoxQRIS.Visible = false;
            // 
            // btnTampil
            // 
            btnTampil.Location = new Point(167, 608);
            btnTampil.Name = "btnTampil";
            btnTampil.Size = new Size(75, 23);
            btnTampil.TabIndex = 35;
            btnTampil.Text = "Tampil";
            btnTampil.UseVisualStyleBackColor = true;
            btnTampil.Click += btnTampil_Click;
            // 
            // txtStruk
            // 
            txtStruk.Location = new Point(398, 333);
            txtStruk.Multiline = true;
            txtStruk.Name = "txtStruk";
            txtStruk.ScrollBars = ScrollBars.Vertical;
            txtStruk.Size = new Size(253, 320);
            txtStruk.TabIndex = 36;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.Transparent;
            label11.Location = new Point(487, 312);
            label11.Name = "label11";
            label11.Size = new Size(48, 18);
            label11.TabIndex = 37;
            label11.Text = "Struk";
            // 
            // btnTambah
            // 
            btnTambah.Location = new Point(442, 245);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(87, 23);
            btnTambah.TabIndex = 38;
            btnTambah.Text = "Tambah Item";
            btnTambah.UseVisualStyleBackColor = true;
            btnTambah.Click += btnTambah_Click;
            // 
            // btnHapus
            // 
            btnHapus.Location = new Point(568, 245);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new Size(83, 26);
            btnHapus.TabIndex = 39;
            btnHapus.Text = "Hapus Item";
            btnHapus.UseVisualStyleBackColor = true;
            btnHapus.Click += btnHapus_Click;
            // 
            // lblTotalBelanja
            // 
            lblTotalBelanja.AutoSize = true;
            lblTotalBelanja.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalBelanja.ForeColor = Color.Transparent;
            lblTotalBelanja.Location = new Point(49, 390);
            lblTotalBelanja.Name = "lblTotalBelanja";
            lblTotalBelanja.Size = new Size(156, 25);
            lblTotalBelanja.TabIndex = 41;
            lblTotalBelanja.Text = "Total Bayar: Rp0";
            // 
            // listKeranjang
            // 
            listKeranjang.FormattingEnabled = true;
            listKeranjang.ItemHeight = 15;
            listKeranjang.Location = new Point(384, 100);
            listKeranjang.Name = "listKeranjang";
            listKeranjang.Size = new Size(328, 139);
            listKeranjang.TabIndex = 0;
            listKeranjang.SelectedIndexChanged += listKeranjang_SelectedIndexChanged;
            // 
            // lblNama
            // 
            lblNama.AutoSize = true;
            lblNama.ForeColor = Color.Transparent;
            lblNama.Location = new Point(39, 108);
            lblNama.Name = "lblNama";
            lblNama.Size = new Size(85, 15);
            lblNama.TabIndex = 42;
            lblNama.Text = "Nama Pembeli";
            // 
            // txtNama
            // 
            txtNama.Location = new Point(164, 100);
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(121, 23);
            txtNama.TabIndex = 43;
            // 
            // MiniMarket
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkOliveGreen;
            ClientSize = new Size(1272, 726);
            Controls.Add(txtNama);
            Controls.Add(lblNama);
            Controls.Add(listKeranjang);
            Controls.Add(lblTotalBelanja);
            Controls.Add(btnHapus);
            Controls.Add(btnTambah);
            Controls.Add(label11);
            Controls.Add(txtStruk);
            Controls.Add(btnTampil);
            Controls.Add(pictureBoxQRIS);
            Controls.Add(txtKembali);
            Controls.Add(txtBayar);
            Controls.Add(lblKembali);
            Controls.Add(lblBayar);
            Controls.Add(rdQRIS);
            Controls.Add(rdCash);
            Controls.Add(label10);
            Controls.Add(txtTotal);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(btnKeluar);
            Controls.Add(btnSimpan);
            Controls.Add(btnBatal);
            Controls.Add(dataTransaksi);
            Controls.Add(btnBatalCari);
            Controls.Add(btnCari);
            Controls.Add(txtCari);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(dateTimePicker1);
            Controls.Add(txtJumlah);
            Controls.Add(txtHarga);
            Controls.Add(chkMember);
            Controls.Add(cbNamaBarang);
            Controls.Add(cbKategori);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(picLogo);
            Name = "MiniMarket";
            Text = "0";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            dataTransaksi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxQRIS).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picLogo;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private ComboBox cbKategori;
        private ComboBox cbNamaBarang;
        private CheckBox chkMember;
        private TextBox txtHarga;
        private TextBox txtJumlah;
        private DateTimePicker dateTimePicker1;
        private Label label6;
        private Label label7;
        private TextBox txtCari;
        private Button btnCari;
        private Button btnBatalCari;
        private GroupBox dataTransaksi;
        private ListBox listBox1;
        private Button btnBatal;
        private Button btnSimpan;
        private Button btnKeluar;
        private Label label8;
        private Label label9;
        private TextBox txtTotal;
        private Label label10;
        private RadioButton rdCash;
        private RadioButton rdQRIS;
        private Label lblBayar;
        private Label lblKembali;
        private TextBox txtBayar;
        private TextBox txtKembali;
        private PictureBox pictureBoxQRIS;
        private Button btnTampil;
        private TextBox txtStruk;
        private Label label11;
        private Button btnTambah;
        private Button btnHapus;
        private Label lblTotalBelanja;
        private ListBox listKeranjang;
        private Label lblNama;
        private TextBox txtNama;
    }
}
