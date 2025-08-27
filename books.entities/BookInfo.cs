
using System.Drawing;
using System.Globalization;

namespace books.entities
{
    public class BookInfo : IDbTable
    {
        public int Id { get; set; }
        public string Author { get; set; }
        public string Title { get; set; }

        public string LinkToFirst { get; set; }

        public List<Annotation> Annotations;

        public List<Tag> Tags;

        public StatisticItem Statistics;

        public string ShortLink { get; set; }

        public BookStatus Status { get; set; }

        public DateTime PublicationDate { get; set; }
        public System.Drawing.Bitmap Cover { get; set; }
        public string Link { get; set; }

        public DateTime ReleaseDate { get; set; }

        public BookInfo() {
            Tags = new List<Tag>();
            Annotations = new List<Annotation>();
            Id = 0;
        }

        public string GetSql()
        {
            return "SELECT id, Author, Title, LinkToFirst, ShortLink, PublicationDate, Status, Link, Cover, ReleaseDate FROM books WHERE id = $id";
        }

        public T ParseData<T>(object[] values) where T : IDbTable, new()
        {
            var o = new T();

            var tag = o as BookInfo;

            tag.Id = (int)values[0];
            tag.Author = (string)values[1];
            tag.Title = (string)values[2];
            tag.LinkToFirst = (string)values[3];
            tag.ShortLink = (string)values[4];
            tag.PublicationDate = DateTime.ParseExact((string)values[5], "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture);
            tag.Status = (BookStatus)Enum.Parse(typeof(BookStatus), ((int)values[6]).ToString());
            tag.Link = (string)values[7];

            if (values[8] != DBNull.Value)
            {
                MemoryStream stream = new MemoryStream();
                ((UnmanagedMemoryStream)values[8]).CopyTo(stream);

                //byte[] data = (byte[])values[8];

                //MemoryStream ms = new MemoryStream(data);
                stream.Position = 0;

                if (stream.Length > 0)
                {
                    var btm = (Bitmap)Bitmap.FromStream(stream);
                    tag.Cover = new Bitmap(btm, 220, 320);
                    btm = null;
                }
                
                stream = null;
            }

            tag.ReleaseDate = values[9] != DBNull.Value && !string.IsNullOrEmpty((string)values[9])
                ? DateTime.ParseExact((string)values[9], "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture)
                : DateTime.MinValue;

            return o;

        }

        public string GetInsertSql(int bookid)
        {
            return string.Format("INSERT INTO books(Author, Title, LinkToFirst, ShortLink, PublicationDate, Status, Link, ReleaseDate) VALUES('{0}','{1}','{2}','{3}','{4}',{5}, '{6}', '') Returning id",
                Author, Title, LinkToFirst, ShortLink, PublicationDate.ToString("dd.MM.yyyy HH:mm"), (int)Status, Link);
        }

        public string GetUpdateSql(int id)
        {
            return string.Format("UPDATE books SET Author = '{0}', Title='{1}', LinkToFirst = '{2}', ShortLink = '{3}', PublicationDate = '{4}', Status = {5} WHERE id= {6}",
                Author, Title, LinkToFirst, ShortLink, PublicationDate.ToString("dd.MM.yyyy HH:mm"), (int)Status, id);
        }

        public string GetDeleteSql(int id)
        {
            return "DELETE FROM books WHERE ID = " + id;
        }
    }

    public enum BookStatus
    {
        None = 0,
        InProcess = 1,
        Complete = 2,
    }
}
