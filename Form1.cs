using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace TP_MODUL3_103022400072
{
    public partial class Form1 : Form
    {
        private List<string> numbers = new List<string>();
        private bool operatorPressed = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void angkaClick(string angka)
        {
            if (label1.Text == "Label Output" || operatorPressed)
            {
                label1.Text = angka;
                operatorPressed = false;
            }
            else
            {
                label1.Text += angka;
            }
        }

        private void button1_Click(object sender, EventArgs e) { angkaClick("1"); }
        private void button2_Click(object sender, EventArgs e) { angkaClick("2"); }
        private void button3_Click(object sender, EventArgs e) { angkaClick("3"); }
        private void button4_Click(object sender, EventArgs e) { angkaClick("4"); }
        private void button5_Click(object sender, EventArgs e) { angkaClick("5"); }
        private void button6_Click(object sender, EventArgs e) { angkaClick("6"); }
        private void button7_Click(object sender, EventArgs e) { angkaClick("7"); }
        private void button8_Click(object sender, EventArgs e) { angkaClick("8"); }
        private void button9_Click(object sender, EventArgs e) { angkaClick("9"); }
        private void button11_Click(object sender, EventArgs e) { angkaClick("0"); }

        private void button10_Click(object sender, EventArgs e) // tombol +
        {
            if (label1.Text != "" && label1.Text != "Label Output")
            {
                numbers.Add(label1.Text);
                operatorPressed = true;
            }
        }

        private void button12_Click(object sender, EventArgs e) // tombol =
        {
            if (label1.Text != "" && label1.Text != "Label Output")
            {
                numbers.Add(label1.Text);
                double total = 0;
                foreach (string n in numbers)
                    total += double.Parse(n);
                label1.Text = total.ToString();
                numbers.Clear();
                operatorPressed = false;
            }
        }
    }
}