using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FerdiFealiyyet
{
    public partial class Odenis : Form
    {
        public Odenis()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            decimal mebleg = numericUpDown1.Value;
            int iller = (int)numericUpDown2.Value;

            const decimal faizDerecesi = 0.10m;

            decimal illikQazanc = mebleg * faizDerecesi;

            decimal umumiQazanc = illikQazanc * iller;

            decimal umumiOdenis = mebleg + umumiQazanc;

            label4.Text = $"İllik Qazanc: {illikQazanc} AZN (Faiz)";
            label5.Text = $"Ümumi Ödəniş: {umumiOdenis} AZN (Əsas + Faiz)";
            label6.Text = $"Ümumi Qazanc: {umumiQazanc} AZN (Yalnız Faiz)";

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Dashboard db = new();
            db.Show();
            this.Hide();
        }
    }
}
