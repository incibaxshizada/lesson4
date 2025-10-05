using System.Windows.Forms;

namespace Lesson4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            String Haradan = comboBox1.SelectedItem.ToString();
            String Haraya = comboBox2.SelectedItem.ToString();
            String Tarix = maskedTextBox1.Text;
            String Saat = maskedTextBox2.Text;
            String Yer = textBox1.Text;
            String Adsoyad = textBox2.Text;
            String Fin = textBox3.Text;
            String Email = textBox4.Text;
            String Telefon = maskedTextBox3.Text;
            String ticket = "Haradan:" + Haradan +
                "/n Haraya:" + Haraya +
                "/n Tarix:" + Tarix +
                "/n Saat:" + Saat +
                "/n Yer:" + Yer +
                "/n Ad və soyad:" + Adsoyad +
                "/n ŞV.seriya nom:" + Fin +
                "/n Email:" + Email +
                "/n Telefon" + Telefon;
            listBox1.Items.Add(ticket);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            listBox1.Items.Remove(listBox1.SelectedItem);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string temp = comboBox1.SelectedItem.ToString();
            comboBox1.Text = comboBox2.SelectedItem.ToString();
            comboBox2.Text = temp;
        }
    }
}
