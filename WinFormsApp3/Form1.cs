
using books.entities;

namespace WinFormsApp3
{
    public partial class Form1 : Form
    {
        List<BookInfo> _books;

        bool _showCovers = true;

        System.Threading.Timer _t;
        AutoResetEvent _autoEvent;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            FillMainViewColumns(dataGridView1);

            RefreshGrid();
            StartCrawler();
        }

        private void StartCrawler()
        {
            _autoEvent = new AutoResetEvent(false);

            _t = new System.Threading.Timer(UpdateStatisticsForAllBooks, _autoEvent, 0, 900);
        }

        private void UpdateStatisticsForAllBooks(Object stateInfo)
        {
            foreach (BookInfo book in _books)
            {
                var data = ContentGrabber.GetHtml(book.Link);
                var b = Parser.ParseData(data);

                db.Db.AddTagsToBook(book.Id, b.Tags);

                db.Db.AddStatisticToBook(book.Id, b.Statistics);
            }
        }

        private void RefreshGrid()
        {
            _books = db.Db.GetAll();
            dataGridView1.DataSource = _books;

            if (!_showCovers)
            {
                dataGridView1.Columns[0].Visible = false;

                foreach (DataGridViewRow col in dataGridView1.Rows)
                { col.Height = 30; }
            }
            else
            {
                dataGridView1.Columns[0].Visible = true;
                foreach (DataGridViewRow col in dataGridView1.Rows)
                { col.Height = 320; }
            }

            dataGridView1.Refresh();
        }

        private void FillMainViewColumns(DataGridView dgv)
        {
            dgv.Columns.Add(DataGridViewHelper.GetCoverColumn("Cover", "Обложка"));
            dgv.Columns.Add(DataGridViewHelper.GetColumn("Author", "Автор"));
            dgv.Columns.Add(DataGridViewHelper.GetColumn("Title", "Книга"));
            dgv.Columns.Add(DataGridViewHelper.GetLinkColumn("ShortLink", "Короткая ссылка"));
            dgv.Columns.Add(DataGridViewHelper.GetLinkColumn("Link", "Ссылка"));
            dgv.Columns.Add(DataGridViewHelper.GetColumn("PublicationDate", "Дата публикации"));
            dgv.Columns.Add(DataGridViewHelper.GetColumn("Status", "Статус"));
            dgv.Columns.Add(DataGridViewHelper.GetColumn("Id", "ID"));
            dgv.Columns.Add(DataGridViewHelper.GetColumn("ReleaseDate", "Дата завершения"));

            dgv.RowTemplate.Height = 320;

            dgv.AutoGenerateColumns = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddBookForm addBookForm = new AddBookForm();

            addBookForm.SetCurrentBooks(_books.Select(x => x.Link).ToList());

            if (addBookForm.ShowDialog() == DialogResult.OK)
            {
                db.Db.Add(addBookForm.Book);
                RefreshGrid();
            }
        }

        private void cbCovers_CheckedChanged(object sender, EventArgs e)
        {
            _showCovers = cbCovers.Checked;

            RefreshGrid();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var bi = GetSelectedBook();
            if (bi != null)
            {
                var result = MessageBox.Show("Вы хотите удалить книгу: " + bi.Title, "Удалить книгу", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    db.Db.Delete(bi);
                    RefreshGrid();
                    return;
                }
            }
        }

        private void btnShortLink_Click(object sender, EventArgs e)
        {
            var bi = GetSelectedBook();

            if (bi != null)
            {
                ShortLinkForm shortLinkForm = new ShortLinkForm();
                shortLinkForm.ShortLink = bi.ShortLink;
                shortLinkForm.LinkToFirst = bi.LinkToFirst;

                if (shortLinkForm.ShowDialog() == DialogResult.OK)
                {
                    bi.ShortLink = shortLinkForm.ShortLink;
                    db.Db.SetShortLink(bi.Id, bi.ShortLink);
                    RefreshGrid();
                }
            }
        }

        private BookInfo? GetSelectedBook()
        {
            var selected = dataGridView1.SelectedRows;

            return selected.Cast<DataGridViewRow>().Select(row => (int)row.Cells["ID"].Value).SelectMany(id => _books.Where(bi => bi.Id == id)).FirstOrDefault();
        }

        private BookInfo GetSelectedBookByCell()
        {
            if (dataGridView1.SelectedCells.Count <= 0) return null;

            var index = dataGridView1.SelectedCells[0].RowIndex;
            var row = dataGridView1.Rows[index];

            var id = (int)row.Cells["ID"].Value;

            return _books.FirstOrDefault(bi => bi.Id == id);
        }

        private void btnAddAnnotations_Click(object sender, EventArgs e)
        {

        }

        private void btnStatistics_Click(object sender, EventArgs e)
        {
            var book = GetSelectedBook();

            if (book == null) return;

            var statisticForm = new StatisticForm();
            statisticForm.Actions = db.Db.GetStatisticsAndActionsForBook(book.Id);
            statisticForm.ShowDialog();
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            bool mouseoverwindow = Screen.GetWorkingArea(this).Contains(Cursor.Position);

            if (this.WindowState == FormWindowState.Minimized && mouseoverwindow)
            {
                notifyIcon1.Visible = true;
                ShowInTaskbar = false;
            }
        }

        private void notifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            WindowState = FormWindowState.Normal;
            ShowInTaskbar = true;
            notifyIcon1.Visible = false;
            RefreshGrid();
        }

        private void btnRelease_Click(object sender, EventArgs e)
        {
            var book = GetSelectedBook();

            if (book != null)
            {
                DateForm dateForm = new DateForm("Дата завершения книги");
                dateForm.SelectedDate = book.ReleaseDate == DateTime.MinValue ? DateTime.Now : book.ReleaseDate;
                var dr = dateForm.ShowDialog();

                if (dr == DialogResult.OK)
                {
                    db.Db.ReleaseBook(book.Id, dateForm.SelectedDate);

                    RefreshGrid();
                }
            }
        }

        private void btnRent_Click(object sender, EventArgs e)
        {
            var book = GetSelectedBook();

            if (book != null)
            {
                var actions = db.Db.GetActionsForBook(book.Id);

                RentStatus status = GetRentAvailableStatus(book, actions);

                DateForm dateForm = new DateForm(status == RentStatus.AllowToRent ? "Поставить книгу в прокат" : "Остановить прокат книги");
                dateForm.SelectedDate = DateTime.Now;
                var dr = dateForm.ShowDialog();

                if (dr == DialogResult.OK)
                {
                    if (status == RentStatus.AllowToRent)
                    {
                        db.Db.StartBookRent(book.Id, dateForm.SelectedDate);
                    }
                    else
                    {
                        db.Db.EndBookRent(book.Id, dateForm.SelectedDate);
                    }

                    RefreshGrid();
                }
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            var book = GetSelectedBookByCell();

            if (book != null)
            {
                btnRelease.Enabled = book.ReleaseDate == DateTime.MinValue;

                var actions = db.Db.GetActionsForBook(book.Id);

                RentStatus status = GetRentAvailableStatus(book, actions);

                btnRent.Enabled = status == RentStatus.AllowToRent || status == RentStatus.InRentNow;

                if (status == RentStatus.AllowToRent)
                {
                    btnRent.Text = "Прокат";
                }

                if (status == RentStatus.InRentNow)
                {
                    btnRent.Text = "Завершить прокат";
                }

                if (status == RentStatus.NotAvailable)
                {
                    btnRent.Text = "Прокат невозможен";
                }
            }
        }

        private RentStatus GetRentAvailableStatus(BookInfo book, List<BookAction> actions)
        {
            if (book.ReleaseDate == DateTime.MinValue || book.ReleaseDate.AddDays(90) > DateTime.Now)
            {
                return RentStatus.NotAvailable;
            }

            var ll = actions.Where(x => x.ActionType == ActionTypeEnum.Release || x.ActionType == ActionTypeEnum.StartRent || x.ActionType == ActionTypeEnum.StartRent).OrderByDescending(x => x.Date).ToList();

            if (ll.Count == 0)
            {
                return RentStatus.NotAvailable;
            }

            if (ll[0].ActionType == ActionTypeEnum.Release)
            {
                return RentStatus.AllowToRent;
            }

            if (ll[0].ActionType == ActionTypeEnum.StartRent)
            {
                return RentStatus.InRentNow;
            }

            if (ll[0].ActionType == ActionTypeEnum.EndRent && ll[0].Date.AddDays(10) < DateTime.Now)
            {
                return RentStatus.AllowToRent;
            }

            return RentStatus.NotAvailable;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            _t.Dispose();
        }
    }
}
