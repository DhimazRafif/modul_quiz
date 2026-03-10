using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace modul3_GUI_quiz
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void ans1_Click(object sender, EventArgs e)
        {
            hasil.Text = "Jawaban anda benar";
        }

        private void ans2_Click(object sender, EventArgs e)
        {
            hasil.Text = "Jawaban anda salah";
        }

        private void ans3_Click(object sender, EventArgs e)
        {
            hasil.Text = "Jawaban anda salah";
        }

        private void ans4_Click(object sender, EventArgs e)
        {
            hasil.Text = "Jawaban anda salah";
        }
    }
}
