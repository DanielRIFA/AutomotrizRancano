using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AutomotrizRancaño1
{
    public partial class Splash : Form
    {
        public Splash()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void pbSplash_Click(object sender, EventArgs e)
        {
            pbSplash.Minimum = 1;
            pbSplash.Maximum = 100;
            pbSplash.Step = 3;
        }

        private void tmrSplash_Tick(object sender, EventArgs e)
        {
            if (pbSplash.Value == pbSplash.Maximum)
            {
                pbSplash.Value = pbSplash.Minimum;
            }
            pbSplash.PerformStep();
            if (pbSplash.Value == 100)
            {
                this.Close();
            }
        }
    }
}
