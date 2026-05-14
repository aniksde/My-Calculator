using System;
using System.Windows.Forms;

namespace My_Calculator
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

        // Button 0 Click Event
        private void btn0_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "0";
        }
    }
}