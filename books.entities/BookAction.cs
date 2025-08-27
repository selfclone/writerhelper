using System.Globalization;

namespace books.entities
{
    public class BookAction : IDbTable
    {
        public int BookId { get; set; }

        public ActionTypeEnum ActionType { get; set; }

        public object ActionObject { get; set; }

        public string ActionTitle { get; set; }

        public DateTime Date { get; set; }

        public string BeautyActionTitle
        {
            get
            {
                switch (ActionType)
                {
                    case ActionTypeEnum.Action:
                    case ActionTypeEnum.Release:
                    case ActionTypeEnum.StartRent:
                    case ActionTypeEnum.EndRent:
                        return ActionTitle;
                        break;
                    case ActionTypeEnum.Tag:
                        var tag = ActionObject as Tag;
                        return $"{tag.Name} : {tag.Val}";
                        break;
                    case ActionTypeEnum.Statistics:
                        var stItem = ActionObject as StatisticItem;
                        return $"Библиотеки: {stItem.Bibl} Просмотры: {stItem.Hits} Звезды: {stItem.Stars}";
                        break;
                }

                return base.ToString();
            }
        }

        public static BookAction FromStatistic(StatisticItem item)
        {
            var action = new BookAction
            {
                ActionType = ActionTypeEnum.Statistics,
                ActionObject = item,
                Date = item.Date,
                ActionTitle = "Статистика"
            };

            return action;
        }

        public static BookAction FromTags(Tag item)
        {
            var action = new BookAction
            {
                ActionType = ActionTypeEnum.Tag,
                ActionObject = item,
                Date = item.Date,
                ActionTitle = "Статистика"
            };

            return action;
        }

        #region IDBTable

        public string GetDeleteSql(int id)
        {
            return "DELETE FROM actions WHERE BookID = " + id;
        }

        public string GetInsertSql(int bookid)
        {
            return
                $"INSERT INTO actions(Date, ActionTitle, Action, BookID) VALUES('{Date:dd.MM.yyyy HH:mm}','{ActionTitle}', {(int)ActionType}, {bookid})";
        }

        public string GetSql()
        {
            return "SELECT Date, ActionTitle, Action FROM actions WHERE BookID = $id";
        }

        public string GetUpdateSql(int id)
        {
            throw new NotImplementedException();
        }

        public T ParseData<T>(object[] values) where T : IDbTable, new()
        {
            var o = new T();

            var tag = o as BookAction;

            tag.Date = DateTime.ParseExact((string)values[0], "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture);
            tag.ActionTitle = (string)values[1];
            tag.ActionType = (ActionTypeEnum) Enum.Parse(typeof(ActionTypeEnum), ((int)values[2]).ToString());

            return o;
        }

        #endregion
    }

    public enum ActionTypeEnum
    {
        Action = 1,
        Statistics = 2,
        Tag = 3,
        Release = 4,
        StartRent = 5,
        EndRent = 6,
    }
}
