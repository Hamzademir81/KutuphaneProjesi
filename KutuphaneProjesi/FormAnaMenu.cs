using System;
using System.Windows.Forms;

namespace KutuphaneProjesi
{
    public partial class FormAnaMenu : Form
    {
        public FormAnaMenu() { InitializeComponent(); }

        private void btnKitapGit_Click(object sender, EventArgs e) { new FormKitap().ShowDialog(); }
        private void btnUyeGit_Click(object sender, EventArgs e) { new FormUye().ShowDialog(); }
        private void btnEmanetGit_Click(object sender, EventArgs e) { new FormEmanet().ShowDialog(); }

        private void btnKitapGit_Click_1(object sender, EventArgs e)
        {
            FormKitap frm = new FormKitap();
            frm.ShowDialog();
        }

        private void btnUyeGit_Click_1(object sender, EventArgs e)
        {
            FormUye frm = new FormUye();
            frm.ShowDialog();
        }

        private void btnEmanetGit_Click_1(object sender, EventArgs e)
        {
            FormEmanet frm = new FormEmanet();
            frm.ShowDialog();
        }
    }
}