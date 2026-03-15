using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace yasam_sayaci
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DateTime dogumTarihi = dateTimePicker1.Value;
            DateTime bugün = DateTime.Now;
            TimeSpan fark = bugün.Subtract(dogumTarihi);
            label2.Text = fark.ToString();

        }
    }
}
