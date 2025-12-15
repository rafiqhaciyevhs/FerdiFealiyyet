namespace FerdiFealiyyet
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }


        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text;
            string password = textBox2.Text;

            if (username == "Rafiq" && password == "rafiq1234")
            {
                MessageBox.Show("Xoş gəldiniz, " + username + "!");
                Dashboard db = new();
                db.Show();
                this.Hide();
            }
            else if (textBox1.Text == "" || textBox2.Text == "")
            {
                errorProvider1.SetError(textBox1, "Zəhmət olmasa istifadəçi adını daxil edin!");
                errorProvider1.SetError(textBox2, "Zəhmət olmasa şifrəni daxil edin!");
            }

            else
            {
                MessageBox.Show("İstifadəçi adı və ya şifrə səhvdir!", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }





        }

        private void button2_Click(object sender, EventArgs e)
        {
            Odenis odenisForm = new Odenis();
            odenisForm.Show();

        }


        private void Form1_Load_1(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

