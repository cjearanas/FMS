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
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            btnM.Image = new Bitmap(btnM.Image, new Size(80, 80));
            btnGC.Image = new Bitmap(btnGC.Image, new Size(80, 80));
            btnWL.Image = new Bitmap(btnWL.Image, new Size(80, 80));
        }

        private void btnGC_Click(object sender, EventArgs e)
        {
            GateControl frm = new GateControl(); 
            this.Hide();
            frm.Show();

        }

        private void btnM_Click(object sender, EventArgs e)
        {
            Message frm = new Message();
            this.Hide();
            frm.Show();
        }

        private void btnWL_Click(object sender, EventArgs e)
        {
            WaterLevel frm = new WaterLevel();
            this.Hide();
            frm.Show();
        }

        private void Dashboard_FormClosing(object sender, FormClosingEventArgs e)
        {
            Form1 frm = new Form1();
            frm.Show();
        }
    }
}
