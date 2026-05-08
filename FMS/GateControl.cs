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
    public partial class GateControl : Form
    {
        public GateControl()
        {
            InitializeComponent();
        }

        private void GateControl_FormClosing(object sender, FormClosingEventArgs e)
        {
            Dashboard frm = new Dashboard();
            frm.Show();
        }
    }
}
