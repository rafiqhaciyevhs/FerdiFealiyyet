using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FerdiFealiyyet
{
    public partial class Form4 : Form
    {
        public Form4()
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

            if (numericUpDown1.Value > 1000)
            {
                errorProvider1.SetError(numericUpDown1, "Yalnlız 1000 manata qədər nağdlaşdırma mümkündür!");
                label2.Text = "";
            }
            if (numericUpDown1.Value == 0)
            {
                errorProvider1.SetError(numericUpDown1, "Zəhmət olmasa dəyər daxil edin!");
                label2.Text = ""; 
            }
            else if (numericUpDown1.Value > 1000)
            {
                MessageBox.Show("Yalnlız 1000 manata qədər nağdlaşdırma mümkündür!", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                label2.Text = "";
            }
            else
            {
                label2.Text = "Uğurlu əməliyyat!";
            }

        }
    }
}
