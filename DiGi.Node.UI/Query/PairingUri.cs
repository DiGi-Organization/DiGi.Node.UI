using DiGi.Node.UI.Constants;
using System;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Builds the address the browser opens to approve a pairing: the verification address of the server with the user code in the query. A verification address without a path gets the pairing page of the web application.
        /// </summary>
        /// <param name="verificationUri">The verification address the server answered; only an absolute https address of the DiGi web application (its host and default port) without user information passes, because the browser is started through the shell.</param>
        /// <param name="userCode">The code the user approves.</param>
        /// <returns>The address to open, or null when an argument is missing or the address does not pass.</returns>
        public static Uri? PairingUri(string? verificationUri, string? userCode)
        {
            if (string.IsNullOrWhiteSpace(userCode) || !Uri.TryCreate(verificationUri, UriKind.Absolute, out Uri? uri))
            {
                return null;
            }

            // The page is opened without a question, so a server cannot send the user to another site.
            if (!string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal) || !string.Equals(uri.Host, new Uri(DiGi.Node.Constants.Default.PairingVerificationUri).Host, StringComparison.OrdinalIgnoreCase) || !uri.IsDefaultPort || uri.UserInfo.Length != 0)
            {
                return null;
            }

            UriBuilder uriBuilder = new(uri);
            if (string.Equals(uriBuilder.Path, "/", StringComparison.Ordinal))
            {
                uriBuilder.Path = Address.PairingPath;
            }

            string query = "code=" + Uri.EscapeDataString(userCode);
            uriBuilder.Query = uri.Query.Length > 1 ? string.Concat(uri.Query.AsSpan(1), "&", query) : query;

            return uriBuilder.Uri;
        }
    }
}
