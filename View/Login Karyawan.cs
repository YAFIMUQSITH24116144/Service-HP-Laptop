using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Service_HP_Laptop.View
{
    public partial class Login_Karyawan : Form
    {
        public Login_Karyawan()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            // --- BAGIAN LOGIKA NAVIGASI ---

            // 1. Membuat instance (objek) dari form Dashboard
            Dashboard_Karyawan dashboard = new Dashboard_Karyawan();

            // 2. Menampilkan form Dashboard
            dashboard.Show();

            // 3. Menyembunyikan form Login (Opsional: agar tidak menumpuk)
            // Jika Anda ingin login form tertutup total, ganti .Hide() menjadi .Close()
            // Namun hati-hati, jika .Close() dipakai, aplikasi bisa keluar semua jika tidak diatur dengan benar.
            this.Hide();

            // --- SELESAI ---
        }

        private void BtnMasukLK_Click(object sender, EventArgs e)
        {
            // Contoh Validasi Sederhana
            if (txtUSNLK.Text == "admin" && txtpwLK.Text == "12345")
            {
                // Jika Login Berhasil
                Dashboard_Karyawan dashboard = new Dashboard_Karyawan();
                dashboard.Show();
                this.Hide();
            }
            else
            {
                // Jika Login Gagal
                MessageBox.Show("Username atau Password salah!");
            }
        }
    }
}
