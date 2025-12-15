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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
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

            bool isValid = true;

            string kartNomresi = textBox1.Text.Trim();
            if (kartNomresi == "")
            {
                errorProvider1.SetError(textBox1, "Kart nömrəsi boş ola bilməz!");
                isValid = false;
            }
            else if (kartNomresi.Length != 16 || !kartNomresi.All(char.IsDigit))
            {
                errorProvider1.SetError(textBox1, "Kart nömrəsi 16 rəqəmli olmalıdır!");
                isValid = false;
            }
            

            if (numericUpDown1.Value == 0)
            {
                errorProvider1.SetError(numericUpDown1, "Zəhmət olmasa məbləğ daxil edin!");
                isValid = false;
            }
            else if (numericUpDown1.Value > 1000)
            {
                MessageBox.Show("Yalnlız 1000 manata qədər köçürmə mümkündür!", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                isValid = false;
            }

            if (isValid)
            {
                label3.Text = "Uğurlu əməliyyat!";
            }
            else
            {
                label3.Text = "";
            }

        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }
    }
}
