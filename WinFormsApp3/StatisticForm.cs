

using books.entities;
using Microsoft.Toolkit.Uwp.Notifications;

namespace WinFormsApp3
{
    public partial class StatisticForm : Form
    {
        public List<BookAction> Actions = [];
        private List<BookAction> _savedActions = [];

        public StatisticForm()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            Actions= [.._savedActions];

            if (checkBox1.Checked)
            {
                var ll = Actions.Where(a=>a.ActionType == ActionTypeEnum.Statistics).ToList();

                ll.Reverse();

                var l = new List<BookAction>
                {
                    ll[0]
                };

                DateTime dt = l[0].Date;

                for (int i = 1; i < ll.Count; i++)
                {
                    if (ll[i].Date.Date != dt.Date)
                    {
                        l.Add(ll[i]);
                        dt = ll[i].Date;
                    }
                }

                l.Reverse();

                Actions.RemoveAll(x=>x.ActionType == ActionTypeEnum.Statistics);

                Actions.AddRange(l);


                var kk = Actions.Where(a => a.ActionType == ActionTypeEnum.Tag).ToList();

                kk.Reverse();

                var k = new List<BookAction>();

                var groups = kk.GroupBy(k => (k.ActionObject as Tag).Name);

                foreach (var nameGroup in groups)
                {
                    var list = nameGroup.ToList();

                    k.Add(list[0]);
                    dt = list[0].Date;

                    for (int i = 1; i < list.Count; i++)
                    {
                        if (list[i].Date.Date == dt.Date) continue;

                        k.Add(list[i]);
                        dt = list[i].Date;
                    }
                }
                k.Reverse();


                Actions.RemoveAll(x => x.ActionType == ActionTypeEnum.Tag);

                Actions.AddRange(k);
            }

            dataGridView1.DataSource = Actions.OrderBy(x => x.Date).ToList();
            dataGridView1.Refresh();
        }

        private void StatisticForm_Shown(object sender, EventArgs e)
        {
            _savedActions = [..Actions];

            var col = DataGridViewHelper.GetColumn("Date", "Дата");
            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;

            var col2 = DataGridViewHelper.GetColumn("ActionType", "ActionType");
            col2.Visible = false;

            var col3 = DataGridViewHelper.GetColumn("BeautyActionTitle", "Событие");
            col3.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dataGridView1.Columns.Add(col);
            dataGridView1.Columns.Add(col2);
            dataGridView1.Columns.Add(col3);

            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = Actions.OrderBy(x=>x.Date).ToList();
            dataGridView1.Refresh();

            new ToastContentBuilder()
    .AddArgument("action", "bookReadyForLease")
    .AddArgument("bookID", 9813)
    .AddText("Книга ааа готова к прокату")
    .AddText("ура!").Show();

            
        }
    }
}
