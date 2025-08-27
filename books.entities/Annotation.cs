namespace books.entities
{
    public class Annotation : IDbTable
    {
        public int Id { get; set; }
        public string Val { get; set; }

        public string GetInsertSql(int bookid)
        {
            return string.Format("INSERT INTO annotations(Annotation, BookID) VALUES('{0}',{1}) Returning id", Val, bookid);
        }

        public string GetSql()
        {
            return "SELECT id, Annotation FROM annotations WHERE BookID = $id";
        }

        public string GetDeleteSql(int id)
        {
            return "DELETE FROM annotations WHERE BookID = " + id;
        }
        public string GetUpdateSql(int id)
        {
            return string.Format("UPDATE annotations SET Annotation = '{0}' WHERE id= {1}", Val, id);
        }

        public T ParseData<T>(object[] values) where T : IDbTable, new()
        {
            var o = new T();

            var ann = o as Annotation;

            ann.Id = (int)values[0];
            ann.Val = (string)values[1];
            
            return o;
        }
    }
}
