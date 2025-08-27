

namespace WinFormsApp3
{
    internal class DataGridViewHelper
    {
        internal static DataGridViewColumn GetLinkColumn(string header, string title)
        {
            DataGridViewColumn col = new DataGridViewLinkColumn();
            col.Name = title;
            col.DataPropertyName = header;

            return col;
        }

        internal static DataGridViewColumn GetCoverColumn(string header, string title)
        {
            var col = new DataGridViewImageColumn();
            col.Name = title;
            col.DataPropertyName = header;
            //col.ImageLayout = DataGridViewImageCellLayout.Normal;
            col.Width = 220;

            return col;
        }

        internal static DataGridViewColumn GetColumn(string header, string title)
        {
            DataGridViewColumn col = new DataGridViewTextBoxColumn();
            col.Name = title;
            col.DataPropertyName = header;

            return col;
        }
    }
}
