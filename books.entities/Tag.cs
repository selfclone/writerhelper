using System.Globalization;

namespace books.entities
{
    public class Tag : IDbTable
    {
        public int Id { get; set; }
        public int Val { get; set; }
        public DateTime Date { get; set; }

        public string Name { get; set; }

        public string GetDeleteSql(int id)
        {
            return "DELETE FROM tags WHERE BookID = " + id;
        }

        public string GetInsertSql(int bookid)
        {
            return string.Format("INSERT INTO tags(Date, Tag, Val, BookID) VALUES('{0}','{1}', {2}, {3}) Returning (Id)", Date.ToString("dd.MM.yyyy HH:mm"), Name, Val, bookid);
        }

        public string GetSql()
        {
            return "SELECT id, Date, Tag, Val FROM tags WHERE BookID = $id";
        }

        public string GetUpdateSql(int id)
        {
            return "";
        }

        public T ParseData<T>(object[] values) where T : IDbTable, new()
        {
            var o = new T();

            var tag = o as Tag;

            tag.Id = (int)values[0];
            tag.Date = DateTime.ParseExact((string)values[1], "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture);
            tag.Name = (string)values[2];
            tag.Val = (int)values[3];

            return o;
        }
    }
}
