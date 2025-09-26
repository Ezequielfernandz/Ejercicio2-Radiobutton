using System;
using System.Windows.Forms;

namespace IndumentariaApp
{
    public partial class frm1 : Form
    {
        public frm1()
        {
            InitializeComponent();
        }


        private void buttonCalcular_Click(object sender, EventArgs e)
        {
            int total = 0;

            if (chkCamisa.Checked) total += 30000;
            if (chkRemera.Checked) total += 10000;
            if (chkPantalon.Checked) total += 15000;
            if (chkCampera.Checked) total += 50000;
            if (chkZapatillas.Checked) total += 20000;

            txtTotal.Text = "$" + total.ToString();
        }
    }
}
