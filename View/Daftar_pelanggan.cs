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
    public partial class Daftar_pelanggan : Form
    {
        public Daftar_pelanggan()
        {
            InitializeComponent();
        }

        private void BtnMasukDP_Click(object sender, EventArgs e)
        {
            new Daftar_pelanggan().Show();
            this.Close();
        }
    }
}
