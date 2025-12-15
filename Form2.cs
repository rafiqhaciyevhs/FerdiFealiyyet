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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }


        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }



        private void label5_MouseEnter(object sender, EventArgs e)
        {
            label5.Text = "CVV: 123"; 
        }

        private void label5_MouseLeave(object sender, EventArgs e)
        {
            label5.Text = "***";
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            label5.Text = "***";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Dashboard db = new();
            db.Show();
            this.Hide();
        }
    }
}
