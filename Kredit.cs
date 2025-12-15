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
    public partial class KreditForm : Form
    {
        public KreditForm()
        {
            InitializeComponent();
        }

        private void KreditForm_Load(object sender, EventArgs e)
        {
            numericUpDown1.Select(0, numericUpDown1.Text.Length);

            numericUpDown2.Select(0, numericUpDown2.Text.Length);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Dashboard db = new();
            db.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            decimal mebleg = numericUpDown1.Value;
            int iller = (int)numericUpDown2.Value;

            bool isValid = true;
            
            if (mebleg <= 0)
            {
                errorProvider1.SetError(numericUpDown1, "Məbləğ sıfırdan böyük olmalıdır.");
                isValid = false;
            }

            if (iller <= 0)
            {
                errorProvider1.SetError(numericUpDown2, "İllərin sayı sıfırdan böyük olmalıdır.");
                isValid = false;
            }

            decimal illikFaizDerecesi = 0.10m;

            decimal umumiFaiz = mebleg * illikFaizDerecesi * iller;

            decimal umumiOdenis = mebleg + umumiFaiz;

            int umumiAySayi = iller * 12;

            decimal ayliqOdenis = 0m;
            if (umumiAySayi > 0)
            {
                ayliqOdenis = umumiOdenis / umumiAySayi;
            }
            if (isValid)
            {
                label4.Text = $"Kredit Məbləği: {mebleg:F2} AZN";
                label5.Text = $"Ümumi Ödəniş ({iller} il üçün): {umumiOdenis:F2} AZN";
                label6.Text = $"Aylıq Ödəniş: {ayliqOdenis:F2} AZN";
            }

            
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
