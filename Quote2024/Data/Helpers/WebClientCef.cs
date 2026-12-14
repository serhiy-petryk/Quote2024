using System;
using System.Threading.Tasks;
using CefSharp;
using CefSharp.OffScreen;

namespace Data.Helpers
{
    public static class WebClientCef
    {
        public static (string, Exception) GetToString(string url)
        {
            return Task.Run(() => GetRequestAsync(url)).GetAwaiter().GetResult();
        }

        private static async Task<(string, Exception)> GetRequestAsync(string url)
        {
            using (var browser = new ChromiumWebBrowser(url))
            {
                var response = await browser.WaitForInitialLoadAsync();

                if (response.Success)
                {
                    //var html = await browser.GetSourceAsync();
                    //Debug.Print($"{html.Length} {urlAndFile.Item1}");
                    // File.WriteAllText(fileName, html);

                    var html2 = await browser.GetTextAsync();
                    return (html2, null);
                }
                else
                {
                    return (null, new Exception($"Load failed: {response.ErrorCode} ({response.HttpStatusCode})"));
                }
            }
        }
    }
}
