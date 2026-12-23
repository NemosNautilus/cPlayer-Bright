using System;
using System.Windows.Forms;

namespace cPlayer
{
    public partial class ChangeLog : Form
    {
        private readonly string filePath;

        public ChangeLog(bool doCredits = false)
        {
            InitializeComponent();
            filePath = Application.StartupPath + "\\bin\\help\\";

            if (doCredits)
            {
                label1.Text = "Credits";
                label2.Visible = false;
                label3.Visible = false;
                label5.Visible = false;
                lblCopyright.Visible = false;
                rtbChangeLog.LoadFile(filePath + "credits", RichTextBoxStreamType.PlainText);
                return;
            }
            lblCopyright.Text = "© 2014 - " + DateTime.Now.Year;
            rtbChangeLog.LoadFile(filePath + "changelog.txt", RichTextBoxStreamType.PlainText);
        }
    }
}
