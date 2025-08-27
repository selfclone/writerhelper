using System.Globalization;
using System.Xml.Linq;

namespace books.entities
{
    public class StatisticItem : IDbTable
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public int Bibl {  get; set; }
        public int Hits { get; set; }
        public int Stars { get; set; }

        public string GetInsertSql(int bookid)
        {
            return string.Format("INSERT INTO statistics(Date, bibl, hits, stars, BookID) VALUES('{0}',{1}, {2}, {3}, {4}) Returning id", Date.ToString("dd.MM.yyyy HH:mm"), Bibl, Hits, Stars, bookid);
        }

        public string GetSql()
        {
            return "SELECT id, Date, bibl, hits, stars FROM statistics WHERE BookID = $id";
        }

        public string GetDeleteSql(int id)
        {
            return "DELETE FROM statistics WHERE BookID = " + id;
        }

        public string GetUpdateSql(int id)
        {
            return "";
        }

        public T ParseData<T>(object[] values) where T : IDbTable, new()
        {
            var o = new T();

            var tag = o as StatisticItem;

            tag.Id = (int)values[0];
            tag.Date = DateTime.ParseExact((string)values[1], "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture);
            tag.Bibl = (int)values[2];
            tag.Hits = (int)values[3];
            tag.Stars = (int)values[4];

            return o;
        }
    }
}
