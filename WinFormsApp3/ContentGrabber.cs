

using System.Net.Http.Headers;

namespace WinFormsApp3
{
    internal static class ContentGrabber
    {
        internal static string GetHtml(string text)
        {
            var client = new HttpClient();
            client.DefaultRequestHeaders.Add("user-agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/132.0.0.0 Safari/537.36");
            client.DefaultRequestHeaders.Add("accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.7");
            //client.DefaultRequestHeaders.Add("accept-encoding", "gzip, deflate, br, zstd");
            client.DefaultRequestHeaders.Add("accept-language", "en-US,en;q=0.9,ru;q=0.8,bs;q=0.7,hr;q=0.6");
            //client.DefaultRequestHeaders.Add("", "");
           
            var response = client.GetAsync(text).Result;

            var b = response.Content.ReadAsStringAsync().Result;

            return b;
        }

        internal static Bitmap GetCover(string link)
        {
            var client = new HttpClient();
            var response = client.GetAsync(link).Result;
            var stream = response.Content.ReadAsStream();

            return (Bitmap)Image.FromStream(stream);
        }
    }
}
