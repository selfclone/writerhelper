
namespace WinFormsApp3
{
    public partial class DateForm : Form
    {
        public DateTime SelectedDate = DateTime.Now;

        public DateForm()
        {
            InitializeComponent();
        }

        public DateForm(string caption) : this()
        {
            this.Text = caption;
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            SelectedDate = monthCalendar1.SelectionRange.Start;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void DateForm_Shown(object sender, EventArgs e)
        {
            monthCalendar1.SetDate(SelectedDate);
        }
    }
}
