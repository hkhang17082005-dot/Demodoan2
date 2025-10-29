using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyQuanAn
{
    public partial class fManHinhChinh : Form
    {
        public fManHinhChinh()
        {
            InitializeComponent();
        }

        private void adminToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fFoodio f = new fFoodio();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void thôngTinToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
