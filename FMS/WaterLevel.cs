using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FMS
{
    public partial class WaterLevel : Form
    {
        public WaterLevel()
        {
            InitializeComponent();
        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }

        private void WaterLevel_FormClosing(object sender, FormClosingEventArgs e)
        {
            Dashboard frm = new Dashboard();
            frm.Show();
        }
    }
}
