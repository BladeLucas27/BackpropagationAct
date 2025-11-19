using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BackpropagationAct
{
    public partial class Form1 : Form
    {
        private ORGateNN orgateControl;
        private ANDGateNN andgateControl;
        public Form1()
        {
            InitializeComponent();

            orgateControl = new ORGateNN();
            andgateControl = new ANDGateNN();

            ShowPage(orgateControl);

            ORGateMenuItem.Click += (s, e) => ShowPage(orgateControl);
            ANDGateMenuItem.Click += (s, e) => ShowPage(andgateControl);
        }

        private void ShowPage(UserControl page)
        {
            panelMain.Controls.Clear();
            page.Dock = DockStyle.Fill;
            panelMain.Controls.Add(page);
        }
        private void inputANDGateToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
