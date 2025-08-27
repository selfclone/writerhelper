using books.entities;

namespace WinFormsApp3
{
    public partial class AddBookForm : Form
    {
        public BookInfo Book;
        List<string> _links = new List<string>();
        public AddBookForm()
        {
            InitializeComponent();
            //textBox1.Text = "https://litnet.com/ru/book/glavnaya-problema-rektora-kosmicheskoi-akademii-b509621";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;
            lblError2.Visible = false;

            if (_links.Contains(textBox1.Text))
            {
                lblError2.Visible = true;
                return;
            }

            string data = ContentGrabber.GetHtml(textBox1.Text);

            BookInfo info = Parser.ParseData(data);

            if (info == null) 
            {
                lblError.Visible = true;
                return;
            }

            var link = Parser.GetImageLink(data);

            var image = ContentGrabber.GetCover(link);
            info.Cover = image;

            pictureBox1.Image = image;

            lblAuthor.Text = info.Author;
            lblTitle.Text = info.Title;

            info.Link = textBox1.Text;

            Book = info;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        internal void SetCurrentBooks(List<string> booksLinks)
        {
            _links = booksLinks;
        }
    }
}
