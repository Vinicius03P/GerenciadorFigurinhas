using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NeyWordCup
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void cadastrarFigurinhaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCadFigurinha frm = new frmCadFigurinha();
            frm.ShowDialog();
        }

        private void figurinhasCadastradasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListFigurinha frm = new frmListFigurinha();
            frm.ShowDialog();
        }
    }
}
