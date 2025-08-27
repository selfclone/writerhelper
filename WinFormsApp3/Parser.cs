using books.entities;
using System.Globalization;
using System.Text.RegularExpressions;

namespace WinFormsApp3
{
    internal static class Parser
    {
        internal static string GetImageLink(string data)
        {
            //<span\sclass=""hidden\simg_soc"">(https://st.litnet.com/uploads/covers/\d/\d*_\d*.\w*)</span>
            var link = Parse(data, "<span\\sclass=\"hidden\\simg_soc\">(https://st.litnet.com/uploads/covers/\\d/\\d*_\\d*.\\w*)</span>");
            return link;
        }

        internal static BookInfo ParseData(string data)
        {
            try
            {
                var info = new BookInfo();

                //<a class="author" href="/ru/alisa-lind-u11945257">Алиса Линд</a>
                //<h1 class="roboto">Главная проблема ректора космической академии</h1>
                //<span class="count-favourites" data-toggle="tooltip" data-placement="bottom" title="Кол-во добавлений в библиотеку">470</span>
                //<span class="count-views" data-toggle="tooltip" data-placement="bottom" title="Кол-во прочтений">

                info.Author = Parse(data, "author.*>(.*)</a>");
                info.Title = Parse(data, "roboto\">(.*)</h1>");
                info.LinkToFirst = "https://litnet.com" + Parse(data, "ln_btn-brand\"\\shref=\"([a-zA-Z0-9-/]*)\">");
                info.PublicationDate = DateTime.ParseExact(Parse(data, "Публикация:</span>\\s*<span>\\s*(\\d{2}\\.\\d{2}\\.\\d{4})"), "dd.MM.yyyy", CultureInfo.InvariantCulture);

                var bibl = int.Parse(Parse(data, "добавлений в библиотеку\">(.*)</span>"));
                var view = int.Parse(Parse(data, "прочтений\">\\s*(\\d*)\\s*</span>"));
                var stars = int.Parse(Parse(data, "<span>(\\d*)\\s*<i class=\"glyphicon glyphicon-chevron-down"));

                info.Statistics = new StatisticItem() { Date = DateTime.Now, Bibl = bibl, Hits = view, Stars = stars };

                var annotation = Parse(data, "id=\"annotation\">([.\\s\\S]*?)</div>");
                info.Annotations.Add(new Annotation { Val = Regex.Replace(annotation, "<.*>|&\\w*;", "").Replace("  ", " ") });

                //Текущий рейтинг:</span><br>\s*(.*)</p>
                var rr = Parse(data, "рейтинг:</span><br\\s/>\\n\\s*(.*)", true);

                var ss = rr.Split("<br />", StringSplitOptions.RemoveEmptyEntries);

                foreach (var s in ss)
                {
                    //\#(\d*)\sв\s<a\shref=.*>(.*)</a>
                    var r = new Regex("\\#(\\d*)\\sв\\s<a\\shref=.*>(.*)</a>");
                    var m = r.Match(s);
                    if (m.Success)
                    {
                        info.Tags.Add(new Tag { Date = DateTime.Now, Name = m.Groups[2].Value, Val = int.Parse(m.Groups[1].Value) });
                    }
                }

                return info;
            }
            catch(Exception ex)
            {
                return null;
            }
        }

        private static string Parse(string data, string reg, bool multiline = false)
        {
            var r2 = new Regex(reg, multiline ? RegexOptions.Multiline : RegexOptions.None);
            var mRes2 = r2.Match(data);
            
            return mRes2.Success ? mRes2.Groups[1].Value : "";
        }
    }
}
