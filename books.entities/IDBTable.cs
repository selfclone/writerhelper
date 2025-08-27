

namespace books.entities
{
    public interface IDbTable
    {
        string GetSql();
        T ParseData<T>(object[] values) where T : IDbTable, new();

        string GetInsertSql(int bookid);
        string GetUpdateSql(int id);

        string GetDeleteSql(int id);
    }
}
