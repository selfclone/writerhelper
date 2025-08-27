
using System.Configuration;

namespace WinFormsApp3
{
    public partial class ShortLinkForm : Form
    {
        public string ShortLink;
        public string LinkToFirst;

        public ShortLinkForm()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ShortLink = textBox1.Text;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void ShortLinkForm_Shown(object sender, EventArgs e)
        {
            this.textBox1.Text = ShortLink;
            this.lblLink.Text = LinkToFirst;
        }

        private void lblLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Clipboard.SetText(LinkToFirst);
        }
    }
}
