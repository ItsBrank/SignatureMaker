using System;
using System.Diagnostics;
using System.Windows.Forms;
using SignatureMaker.Framework;

namespace SignatureMaker
{
    public partial class AboutFrm : Form
    {
        public AboutFrm()
        {
            InitializeComponent();
        }

        private void AboutFrm_Load(object sender, EventArgs e)
        {
            this.Text = (Assembly.GetTitle() + " | About");
            ArchetypeLbl.Text = (Assembly.Is64Bit() ? "x64" : "x86");
            VersionLbl.Text = ("v" + Assembly.GetVersion());
            RepoLbl.Text = Assembly.GetRepo();
            IconsLbl.Text = Assembly.GetIcons();
        }

        private void RepoLbl_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo(Assembly.GetRepo()) { UseShellExecute = true });
        }

        private void IconsLbl_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo(Assembly.GetIcons()) { UseShellExecute = true });
        }
    }
}