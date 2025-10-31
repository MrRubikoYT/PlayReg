using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace PlayReg
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        Random Ron = new Random();
        Random Roon = new Random();
        Random Rooon = new Random();

        private void button1_Click(object sender, EventArgs e)
        {

            if (textLog.Text == "admin" && textPass.Text == "admin")
            {
                tabControl1.SelectedIndex = 1;
            }
            else
            {
                this.textLog.ForeColor = Color.Red;
                this.textPass.ForeColor = Color.Red;
                textLog.Text = "Неправельный логин или пароль";
                textPass.Text = "Неправельный логин или пароль";
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            label5.Text = "Бесконечное кол-во попыток \n" +
                "Разброс в 10 чисел";
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            label5.Text = "20 попыток \n" +
                "Разброс в 100 чисел";
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            label5.Text = "5 попыток \n" +
                "Разброс в 1000 чисел";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked == true)
            {
                tabControl1.SelectedTab = tabPage3;
            }
            if (radioButton2.Checked == true)
            {
                tabControl1.SelectedTab = tabPage4;
            }
            if (radioButton3.Checked == true)
            {
                tabControl1.SelectedTab = tabPage5;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            label6.ForeColor = Color.Black;
            label7.ForeColor = Color.Black;
            attempts++;
            
            if (attempts < 1000000000)
            {
                if (Convert.ToInt32(textBox1.Text) == Low)
                {
                    Convert.ToString(textBox1.Text);
                    MessageBox.Show ("Ты выйграл");
                    this.Close();
                }
                else if (Convert.ToInt32(textBox1.Text) > Low)
                {
                    this.label7.ForeColor = Color.Green;
                }
                else if (Convert.ToInt32(textBox1.Text) < Low)
                {
                    this.label6.ForeColor = Color.Green;
                }
            }
            else
            {
                MessageBox.Show("Ты проиграл");
                this.Close();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            label8.ForeColor = Color.Black;
            label9.ForeColor = Color.Black;
            attempts++;

            if (attempts < 20)
            {
                if (Convert.ToInt32(textBox2.Text) == Loow)
                {
                    Convert.ToString(textBox2.Text);
                    MessageBox.Show("Ты выйграл");
                    this.Close();
                }
                else if (Convert.ToInt32(textBox2.Text) > Loow)
                {
                    label8.ForeColor = Color.Green;
                }
                else if (Convert.ToInt32(textBox2.Text) < Loow)
                {
                    label9.ForeColor = Color.Green;
                }
            }
            else
            {
                MessageBox.Show("Ты проиграл");
                this.Close();
            }

        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.label11.ForeColor = Color.Black;
            this.label12.ForeColor = Color.Black;
            attempts++;
            
            if (attempts < 5)
            {
                if (Convert.ToInt32(textBox3.Text) == Looow)
                {
                    Convert.ToString(textBox3.Text);
                    MessageBox.Show("Ты выйграл");
                    this.Close();
                }
                else if (Convert.ToInt32(textBox3.Text) > Looow)
                {
                    this.label11.ForeColor = Color.Green;
                }
                else if (Convert.ToInt32(textBox3.Text) < Looow)
                {
                    this.label12.ForeColor = Color.Green;
                }
            }
            else
            {
                MessageBox.Show("Ты проиграл");
                this.Close();
            }

  
        }

        int Low = 0;
        int Loow = 0;
        int Looow = 0;

        int attempts = 0;
        private void Form1_Load(object sender, EventArgs e)
        {
            Low = Ron.Next(0, 10);
            Loow = Roon.Next(0, 100);
            Looow = Rooon.Next(0, 1000);
        }
    }
}
