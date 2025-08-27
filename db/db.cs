using books.entities;

using DuckDB.NET.Data;

namespace db
{
    public static class Db
    {
        public static List<BookInfo> GetAll()
        {
            using (var connection = new DuckDBConnection("Data Source=books.ddb"))
            {
                connection.Open();

                return GetData<BookInfo>(connection);
            }
        }

        public static BookInfo Get(int id)
        {
            using (var connection = new DuckDBConnection("Data Source=books.ddb"))
            {
                connection.Open();

                var books = GetData<BookInfo>(connection, id);
                var book = books.FirstOrDefault();
                //book.Annotations = GetData<Annotation>(connection, id);
                //book.Tags = GetData<Tag>(connection, id);
                //book.Statistics = GetData<StatisticItem>(connection, id);

                return book;
            }
        }

        public static List<BookAction> GetStatisticsAndActionsForBook(int id)
        {
            var actions = GetActionsForBook(id);

            var stat = GetStatisticsForBook(id);
            var tag = GetTagsForBook(id);

            actions.AddRange(stat.Select(BookAction.FromStatistic));

            actions.AddRange(tag.Select(BookAction.FromTags));

            return actions;
        }

        public static void AddActionToBook(BookAction action, DuckDBConnection connection = null) 
        {
            var sql = action.GetInsertSql(action.BookId);

            if (connection == null) 
            {
                connection = new DuckDBConnection("Data Source=books.ddb");
                connection.Open();
            }

            using (connection)
            {
                var command = connection.CreateCommand();
                command.CommandText = sql;
                command.ExecuteNonQuery();
            }
        }


        public static void AddActionToBook(int bookId, string action, DuckDBConnection connection = null, DateTime? date = null, ActionTypeEnum actionType = ActionTypeEnum.Action)
        {
            date ??= DateTime.Now;

            var ba = new BookAction
            {
                BookId = bookId,
                ActionTitle = action,
                Date = date.Value,
                ActionType = actionType
            };

            AddActionToBook(ba, connection);
        }

        private static List<Tag> GetTagsForBook(int id)
        {
            using (var connection = new DuckDBConnection("Data Source=books.ddb"))
            {
                connection.Open();
                return GetData<Tag>(connection, id);
            }
        }

        private static List<StatisticItem> GetStatisticsForBook(int id)
        {
            using (var connection = new DuckDBConnection("Data Source=books.ddb"))
            {
                connection.Open();
                return GetData<StatisticItem>(connection, id);
            }
        }

        public static List<BookAction> GetActionsForBook(int id)
        {
            using (var connection = new DuckDBConnection("Data Source=books.ddb"))
            {
                connection.Open();

                return GetData<BookAction>(connection, id);
            }
        }

        public static void AddStatisticToBook(int bookId, StatisticItem statisticItem)
        {
            using (var connection = new DuckDBConnection("Data Source=books.ddb"))
            {
                connection.Open();

                var c2 = connection.CreateCommand();
                c2.CommandText = statisticItem.GetInsertSql(bookId);
                var i = (int)c2.ExecuteScalar();
            }
        }

        public static void AddTagsToBook(int bookId, List<Tag> tags)
        {
            using (var connection = new DuckDBConnection("Data Source=books.ddb"))
            {
                connection.Open();

                foreach (var a in tags)
                {
                    var c2 = connection.CreateCommand();
                    c2.CommandText = a.GetInsertSql(bookId);
                    var i = (int)c2.ExecuteScalar();
                    a.Id = i;
                }
            }
        }

        private static List<T> GetData<T>(DuckDBConnection con, int id = 0) where T : IDbTable, new()
        {
            var o = new T();

            var command = con.CreateCommand();
            command.CommandText = o.GetSql();

            if (id != 0)
            {
                command.CommandText = command.CommandText.Replace("$id", id.ToString());
                //command.Parameters.Add(new DuckDBParameter("$id", id));
                //command.Parameters.AddWithValue("$id", id);
            }
            else
            {
                command.CommandText = command.CommandText.Replace("$id", "id");
            }

            List<T> list = new List<T>();

            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);

                    list.Add(o.ParseData<T>(values));
                }
            }
            return list;
        }

        public static int Add(BookInfo info)
        {
            if (info.Id == 0)
            {
                return Insert(info);
            }
            else
            {
                return Update(info);
            }
        }

        private static int Insert(BookInfo info)
        {
            var sql = info.GetInsertSql(0);
            using (var connection = new DuckDBConnection("Data Source=books.ddb"))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = sql;

                var bookid = (int)command.ExecuteScalar();

                foreach (var a in info.Annotations)
                {
                    var c2 = connection.CreateCommand();
                    c2.CommandText = a.GetInsertSql(bookid);
                    var i2 = (int)c2.ExecuteScalar();
                    a.Id = i2;
                }

                foreach (var a in info.Tags)
                {
                    var c4 = connection.CreateCommand();
                    c4.CommandText = a.GetInsertSql(bookid);
                    var ii = (int)c4.ExecuteScalar();
                    a.Id = ii;
                }

                var c3 = connection.CreateCommand();
                c3.CommandText = info.Statistics.GetInsertSql(bookid);
                var i = (int)c3.ExecuteScalar();

                MemoryStream ms = new MemoryStream();
                info.Cover.Save(ms, info.Cover.RawFormat);

                var commandSaveCover = connection.CreateCommand();
                commandSaveCover.CommandText = "UPDATE books SET Cover = $cover where id="+ bookid.ToString();
                commandSaveCover.Parameters.Add(new DuckDBParameter()
                {
                    ParameterName = "cover",
                    Value = ms.ToArray(),
                    DbType = System.Data.DbType.Binary
                });
                commandSaveCover.ExecuteNonQuery();

                AddActionToBook(bookid, "Книга добавлена", connection);

                return bookid;
            }

        }

        public static void SetShortLink(int id, string shortLink)
        {
            using (var connection = new DuckDBConnection("Data Source=books.ddb"))
            {
                connection.Open();

                var command = connection.CreateCommand();
                command.CommandText = "UPDATE books SET ShortLink = '" + shortLink + "' where id=" + id.ToString();
                command.ExecuteNonQuery();

                AddActionToBook(id, "Добавлена короткая ссылка: " + shortLink, connection);
            }
        }

        private static int Update(BookInfo info)
        {
            return info.Id;
        }

        public static void Delete(BookInfo info)
        {
            DeleteRentInfo(info.Id);

            using (var connection = new DuckDBConnection("Data Source=books.ddb"))
            {
                connection.Open();

                var c2 = connection.CreateCommand();
                c2.CommandText = new Annotation().GetDeleteSql(info.Id);
                c2.ExecuteNonQuery();
               
                var c3 = connection.CreateCommand();
                c3.CommandText = new Tag().GetDeleteSql(info.Id);
                c3.ExecuteNonQuery();

                var c4 = connection.CreateCommand();
                c4.CommandText = new StatisticItem().GetDeleteSql(info.Id);
                c4.ExecuteNonQuery();

                var c5 = connection.CreateCommand();
                c5.CommandText = new BookAction().GetDeleteSql(info.Id);
                c5.ExecuteNonQuery();

                var sql = info.GetDeleteSql(info.Id);
                var command = connection.CreateCommand();
                command.CommandText = sql;
                command.ExecuteNonQuery();
            }
        }

        public static void ReleaseBook(int id, DateTime selectedDate)
        {
            using (var connection = new DuckDBConnection("Data Source=books.ddb"))
            {
                connection.Open();

                var command = connection.CreateCommand();
                command.CommandText = "UPDATE books SET ReleaseDate = '" + selectedDate.ToString("dd.MM.yyyy HH:mm") + "' where id=" + id.ToString();
                command.ExecuteNonQuery();

                AddActionToBook(id, "Книга завершенна: " + selectedDate.ToString("dd.MM.yyyy HH:mm"), connection, selectedDate, ActionTypeEnum.Release);
            }
        }

        public static void StartBookRent(int id, DateTime selectedDate)
        {
            BookRentAction(id, true, selectedDate);
        }

        public static void EndBookRent(int id, DateTime selectedDate)
        {
            BookRentAction(id, false, selectedDate);
        }

        private static void BookRentAction(int id, bool act, DateTime selectedDate)
        {
            using (var connection = new DuckDBConnection("Data Source=books.ddb"))
            {
                connection.Open();

                var command = connection.CreateCommand();
                command.CommandText = "INSERT INTO rents (BookID, Action, Date) Values (" + id + ", " + (act ? 1 : 0)  + " , '" + selectedDate.ToString("dd.MM.yyyy HH:mm") + "')";
                command.ExecuteNonQuery();

                string ac = act ? "Начат" : "Завершен";

                AddActionToBook(id, ac + " прокат книги: " + selectedDate.ToString("dd.MM.yyyy HH:mm"), connection, selectedDate, act ? ActionTypeEnum.StartRent : ActionTypeEnum.EndRent );
            }
        }

        private static void DeleteRentInfo(int id)
        {
            using (var connection = new DuckDBConnection("Data Source=books.ddb"))
            {
                connection.Open();

                var command = connection.CreateCommand();
                command.CommandText = "DELETE FROM rents WHERE BookID = " + id;
                command.ExecuteNonQuery();
            }
        }

    }
}
