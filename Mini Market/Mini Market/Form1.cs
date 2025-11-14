using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
namespace Mini_Market
{
    public partial class MiniMarket : Form
    {
        Dictionary<string, double> daftarHarga = new Dictionary<string, double>();
        List<string> daftarTransaksi = new List<string>();
        List<string> keranjang = new List<string>();
        decimal totalKeseluruhan = 0;



        public MiniMarket()
        {
            InitializeComponent();

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

            cbKategori.Items.Add("Makanan");
            cbKategori.Items.Add("Minuman");
            cbKategori.Items.Add("Alat Rumah Tangga");

            cbNamaBarang.Items.Clear();

            pictureBoxQRIS.Visible = false;
            lblTotalBelanja.Text = "Total Bayar: Rp0";
            listKeranjang.Items.Clear();

        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (listKeranjang.Items.Count == 0)
            {
                MessageBox.Show("Keranjang masih kosong! Tambahkan barang terlebih dahulu.",
                    "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tanggal = DateTime.Now.ToString("dddd, dd MMMM yyyy  HH:mm");
            daftarTransaksi.Add("=== TRANSAKSI BARU ===");
            daftarTransaksi.Add("Tanggal Beli: " + tanggal);
            listBox1.Items.Add("=== TRANSAKSI BARU ===");
            listBox1.Items.Add("Tanggal Beli: " + tanggal);

            foreach (var item in listKeranjang.Items)
            {
                string data = item.ToString();
                daftarTransaksi.Add(data);
                listBox1.Items.Add(data);
            }

            daftarTransaksi.Add("----------------------------------");
            listBox1.Items.Add("----------------------------------");
            string namaPembeli = txtNama.Text.Trim();
            daftarTransaksi.Add("Nama Pembeli: " + namaPembeli);
            listBox1.Items.Add("Nama Pembeli: " + namaPembeli);

            daftarTransaksi.Add(lblTotalBelanja.Text);
            listBox1.Items.Add(lblTotalBelanja.Text);
            daftarTransaksi.Add("");
            listBox1.Items.Add("");

            txtNama.Clear();
            listKeranjang.Items.Clear();
            txtTotal.Clear();
            txtBayar.Clear();
            chkMember.Checked = false;
            rdCash.Checked = false;
            rdQRIS.Checked = false;
            pictureBoxQRIS.Visible = false;
            txtKembali.Clear();
            txtStruk.Clear();
            lblTotalBelanja.Text = "Total Bayar: Rp0";
            totalKeseluruhan = 0;
            keranjang.Clear();

            MessageBox.Show("Transaksi berhasil disimpan! Pelanggan baru siap dilayani.",
                "Mini Market", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void rdCash_CheckedChanged(object sender, EventArgs e)
        {
            if (rdCash.Checked)
            {
                pictureBoxQRIS.Visible = false;
                txtBayar.Enabled = true;
            }
        }

        private void rdQRISH_CheckedChanged(object sender, EventArgs e)
        {
            if (rdQRIS.Checked)
            {
                pictureBoxQRIS.Visible = true;
                pictureBoxQRIS.Image = Properties.Resources.qris;

                string teksLabel = lblTotalBelanja.Text;
                string hanyaAngka = new string(teksLabel.Where(char.IsDigit).ToArray());

                if (decimal.TryParse(hanyaAngka, out decimal totalBelanja))
                {
                    txtBayar.Text = totalBelanja.ToString("N0");
                    txtKembali.Text = "0";
                    totalKeseluruhan = totalBelanja;
                    txtBayar.ReadOnly = true;
                    txtBayar.Enabled = false;
                    HitungKembalian();
                }
                else
                {
                    MessageBox.Show("Tidak bisa membaca total belanja dari label!",
                        "QRIS Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void textBoxHarga_TextChanged(object sender, EventArgs e)
        {
            HitungTotal();
        }

        private void btnHitung_Click(object sender, EventArgs e)
        {
            HitungTotal();
            HitungKembalian();
        }

        private void HitungTotal()
        {
            double harga = 0, total = 0;
            int jumlah = 0;

            double.TryParse(txtHarga.Text, out harga);
            int.TryParse(txtJumlah.Text, out jumlah);

            total = harga * jumlah;

            if (chkMember.Checked)
            {
                total *= 0.9;
            }

            txtTotal.Text = total.ToString("N0");
        }

        private void HitungKembalian()
        {
            if (decimal.TryParse(txtBayar.Text, out decimal bayar))
            {
                decimal kembali = bayar - totalKeseluruhan;
                if (kembali < 0) kembali = 0;
                txtKembali.Text = kembali.ToString("N0");
            }
        }

        private void txtKembali_TextChanged(object sender, EventArgs e)
        {
            decimal bayar = 0, kembali = 0;
            decimal.TryParse(txtBayar.Text, out bayar);
            kembali = bayar - totalKeseluruhan;

            if (kembali < 0)
                kembali = 0;

            txtKembali.Text = kembali.ToString("N0");
        }

        private void txtBayar_TextChanged(object sender, EventArgs e)
        {
            HitungKembalian();
        }

        private void cbNamaBarang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (daftarHarga.ContainsKey(cbNamaBarang.Text))
                txtHarga.Text = daftarHarga[cbNamaBarang.Text].ToString("N0");

            HitungTotal();
        }

        private void cbKategori_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbNamaBarang.Items.Clear();
            daftarHarga.Clear();

            if (cbKategori.Text == "Makanan")
            {
                cbNamaBarang.Items.Add("Roti");
                cbNamaBarang.Items.Add("Snack");
                cbNamaBarang.Items.Add("Mie Instan");
                cbNamaBarang.Items.Add("Sosis");
                cbNamaBarang.Items.Add("Keripik");

                daftarHarga["Roti"] = 10000;
                daftarHarga["Snack"] = 8000;
                daftarHarga["Mie Instan"] = 5000;
                daftarHarga["Sosis"] = 12000;
                daftarHarga["Keripik"] = 9000;
            }
            else if (cbKategori.Text == "Minuman")
            {
                cbNamaBarang.Items.Add("Air Mineral");
                cbNamaBarang.Items.Add("Teh Botol");
                cbNamaBarang.Items.Add("Kopi");
                cbNamaBarang.Items.Add("Susu");
                cbNamaBarang.Items.Add("Jus");

                daftarHarga["Air Mineral"] = 4000;
                daftarHarga["Teh Botol"] = 7000;
                daftarHarga["Kopi"] = 9000;
                daftarHarga["Susu"] = 11000;
                daftarHarga["Jus"] = 10000;
            }
            else if (cbKategori.Text == "Alat Rumah Tangga")
            {
                cbNamaBarang.Items.Add("Sabun");
                cbNamaBarang.Items.Add("Sapu");
                cbNamaBarang.Items.Add("Pel");
                cbNamaBarang.Items.Add("Tisu");
                cbNamaBarang.Items.Add("Detergen");

                daftarHarga["Sabun"] = 6000;
                daftarHarga["Sapu"] = 15000;
                daftarHarga["Pel"] = 20000;
                daftarHarga["Tisu"] = 10000;
                daftarHarga["Detergen"] = 18000;
            }

            if (cbNamaBarang.Items.Count > 0)
                cbNamaBarang.SelectedIndex = 0;
        }

        private void txtJumlah_TextChanged(object sender, EventArgs e)
        {
            HitungTotal();
        }

        private void chkMember_CheckedChanged(object sender, EventArgs e)
        {
            HitungTotal();
        }

        private void btnCari_Click(object sender, EventArgs e)
        {
            string keyword = txtCari.Text.ToLower().Trim();
            listBox1.Items.Clear();

            if (string.IsNullOrEmpty(keyword))
            {
                MessageBox.Show("Masukkan nama pembeli terlebih dahulu!", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool ditemukan = false;
            for (int i = 0; i < daftarTransaksi.Count; i++)
            {
                string baris = daftarTransaksi[i].ToLower();

                if (baris.Contains(keyword))
                {
                    ditemukan = true;

                    int start = i;
                    while (start > 0 && !daftarTransaksi[start].Contains("=== TRANSAKSI BARU ==="))
                        start--;

                    for (int j = start; j < daftarTransaksi.Count; j++)
                    {
                        listBox1.Items.Add(daftarTransaksi[j]);
                        if (j + 1 < daftarTransaksi.Count && daftarTransaksi[j + 1].Contains("=== TRANSAKSI BARU ==="))
                            break;
                    }

                    listBox1.Items.Add("");
                }
            }

            if (!ditemukan)
            {
                listBox1.Items.Add("⚠ Nama pembeli tidak ditemukan atau belum pernah bertransaksi.");
            }
        }

        private void btnBatalCari_Click(object sender, EventArgs e)
        {
            txtCari.Clear();
            listBox1.Items.Clear();

            foreach (string item in daftarTransaksi)
            {
                listBox1.Items.Add(item);
            }
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            cbKategori.SelectedIndex = -1;
            cbNamaBarang.Items.Clear();
            txtHarga.Clear();
            txtJumlah.Clear();
            txtBayar.Clear();
            txtKembali.Clear();
            txtTotal.Clear();
            chkMember.Checked = false;
            rdCash.Checked = false;
            rdQRIS.Checked = false;
            pictureBoxQRIS.Visible = false;

            listBox1.Items.Clear();
            keranjang.Clear();
            totalKeseluruhan = 0;
            txtStruk.Clear();
            listKeranjang.Items.Clear();
            UpdateTotalKeseluruhan();



            MessageBox.Show("Form berhasil direset!", "Mini Market",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnTampil_Click(object sender, EventArgs e)
        {
            if (keranjang.Count == 0)
            {
                MessageBox.Show("Belum ada item di keranjang!", "Mini Market");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNama.Text))
            {
                MessageBox.Show("Masukkan nama pembeli terlebih dahulu!", "Mini Market");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtBayar.Text))
            {
                MessageBox.Show("Masukkan jumlah pembayaran terlebih dahulu!", "Mini Market");
                return;
            }

            if (!decimal.TryParse(txtBayar.Text, out decimal bayar))
            {
                MessageBox.Show("Masukkan nilai pembayaran yang valid!", "Mini Market");
                return;
            }

            decimal kembali = bayar - totalKeseluruhan;
            if (kembali < 0)
            {
                MessageBox.Show("Uang yang dibayarkan kurang!", "Mini Market");
                return;
            }

            txtKembali.Text = kembali.ToString("N0");

            string tanggal = DateTime.Now.ToString("dddd, dd MMMM yyyy  HH:mm");
            string metode = rdCash.Checked ? "Cash" : "QRIS";
            bool member = chkMember.Checked;
            string namaPembeli = txtNama.Text.Trim();

            string struk = "==============================\r\n";
            struk += "        MINI MARKET\r\n";
            struk += "==============================\r\n";
            struk += $"Nama Pembeli : {namaPembeli}\r\n";
            struk += $"Tanggal      : {tanggal}\r\n\n";

            foreach (string item in keranjang)
            {
                struk += item + "\r\n";
            }

            struk += "------------------------------\r\n";
            struk += $"Total   : Rp {totalKeseluruhan:N0}\r\n";
            struk += $"Bayar   : Rp {bayar:N0}\r\n";
            struk += $"Kembali : Rp {kembali:N0}\r\n";
            struk += $"Metode  : {metode}\r\n";
            if (member)
                struk += "(Member diskon 10%)\r\n";
            struk += "==============================\r\n";
            struk += "   Terima kasih sudah belanja!\r\n";
            struk += "==============================\r\n";

            txtStruk.Text = struk;
            MessageBox.Show("Struk berhasil dibuat!", "Mini Market");
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            string kategori = cbKategori.Text;
            string namaBarang = cbNamaBarang.Text;
            string hargaText = txtHarga.Text;
            string jumlahText = txtJumlah.Text;

            if (string.IsNullOrWhiteSpace(kategori) ||
                string.IsNullOrWhiteSpace(namaBarang) ||
                string.IsNullOrWhiteSpace(hargaText) ||
                string.IsNullOrWhiteSpace(jumlahText))
            {
                MessageBox.Show("Lengkapi semua data barang terlebih dahulu!", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal harga = decimal.Parse(hargaText);
            int jumlah = int.Parse(jumlahText);
            decimal totalItem = harga * jumlah;

            if (chkMember.Checked)
            {
                totalItem *= 0.9m;
            }

            string data = $"{kategori} | {namaBarang} | {jumlah} x Rp{harga:N0} = Rp{totalItem:N0}";
            keranjang.Add(data);
            listKeranjang.Items.Add(data);

            totalKeseluruhan += totalItem;
            txtTotal.Text = totalKeseluruhan.ToString("N0");
            UpdateTotalKeseluruhan();
            HitungKembalian();

            cbNamaBarang.SelectedIndex = -1;
            txtHarga.Clear();
            txtJumlah.Clear();

        }
        private void UpdateStruk()
        {
            decimal bayar = 0, kembali = 0;
            decimal.TryParse(txtBayar.Text, out bayar);
            kembali = bayar - totalKeseluruhan;
            if (kembali < 0) kembali = 0;
            txtKembali.Text = kembali.ToString("N0");

            string tanggal = DateTime.Now.ToString("dddd, dd MMMM yyyy  HH:mm");
            string metode = rdCash.Checked ? "Cash" : "QRIS";
            bool member = chkMember.Checked;

            string struk = "==============================\r\n";
            struk += "        MINI MARKET\r\n";
            struk += "==============================\r\n";
            struk += $"Tanggal : {tanggal}\r\n\n";

            foreach (string item in keranjang)
            {
                struk += item + "\r\n";
            }

            struk += "------------------------------\r\n";
            struk += $"Total   : Rp {totalKeseluruhan:N0}\r\n";
            struk += $"Bayar   : Rp {bayar:N0}\r\n";
            struk += $"Kembali : Rp {kembali:N0}\r\n";
            struk += $"Metode  : {metode}\r\n";
            if (member)
                struk += "(Member diskon 10%)\r\n";
            struk += "==============================\r\n";
            struk += "   Terima kasih sudah belanja!\r\n";
            struk += "==============================\r\n";

            txtStruk.Text = struk;
        }

        private void UpdateTotalKeseluruhan()
        {
            lblTotalBelanja.Text = "Total Bayar: Rp " + totalKeseluruhan.ToString("N0");
        }


        private void btnKeluar_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
        "Apakah Anda yakin ingin keluar dari aplikasi?",
        "Konfirmasi Keluar",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    );

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (listKeranjang.SelectedIndex == -1)
            {
                MessageBox.Show("Pilih item yang ingin dihapus dari keranjang!", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Ambil item yang dipilih
            string data = listKeranjang.SelectedItem.ToString();
            int posRp = data.LastIndexOf("Rp");
            if (posRp > 0)
            {
                string nominal = data.Substring(posRp + 2)
                    .Replace(".", "")
                    .Replace(",", "")
                    .Trim()
                    .Replace("=", "")
                    .Trim();

                if (decimal.TryParse(nominal, out decimal nilai))
                {
                    totalKeseluruhan -= nilai;
                    if (totalKeseluruhan < 0) totalKeseluruhan = 0;
                    txtTotal.Text = totalKeseluruhan.ToString("N0");
                }
            }

            int index = listKeranjang.SelectedIndex;
            keranjang.RemoveAt(index);
            listKeranjang.Items.RemoveAt(index);

            UpdateTotalKeseluruhan();
            HitungKembalian();

            MessageBox.Show("Item berhasil dihapus dari keranjang!", "Mini Market");
        }

        private void listKeranjang_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void txtBayar_TextChanged_1(object sender, EventArgs e)
        {

        }
    }
}

