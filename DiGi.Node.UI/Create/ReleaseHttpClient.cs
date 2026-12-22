using System.Net;
using System.Net.Http;

namespace DiGi.Node.UI
{
    public static partial class Create
    {
        /// <summary>
        /// Creates a client of the release files (09 §4), whose base address is the folder with them.
        /// </summary>
        /// <returns>The client. The caller disposes it.</returns>
        internal static HttpClient ReleaseHttpClient()
        {
            // Apart from the control requests, so that a download never holds up a lease (16 §8.1). A redirect could lead anywhere, and a size counts the bytes as they were sent.
            return new HttpClient(new HttpClientHandler() { AllowAutoRedirect = false, UseCookies = false, AutomaticDecompression = DecompressionMethods.None }) { BaseAddress = Query.ReleaseFeedUri() };
        }
    }
}
