using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows;

namespace DiGi.Node.UI.Windows
{
    /// <summary>
    /// The window of "Report problem" (08 §7.1): the user reads and trims the diagnostics, then the text is copied and the user's own e-mail program opens. Nothing is sent by the tray.
    /// </summary>
    public partial class ProblemReportWindow : Window
    {
        private readonly Func<Uri, bool> func_Open;

        private readonly Func<string, bool> func_Copy;

        private readonly string? address;

        private readonly Uri? uri;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProblemReportWindow"/> class.
        /// </summary>
        /// <param name="text">The diagnostics, already redacted.</param>
        /// <param name="address">The problem report address the server last said, or null.</param>
        /// <param name="subject">The subject of the e-mail.</param>
        /// <param name="func_Copy">Puts a text on the clipboard and says whether it worked, or null for the clipboard of Windows.</param>
        /// <param name="func_Open">Opens the mail address and says whether it worked, or null for the shell of Windows.</param>
        public ProblemReportWindow(string? text, string? address, string? subject, Func<string, bool>? func_Copy = null, Func<Uri, bool>? func_Open = null)
        {
            InitializeComponent();
            this.ApplyHighContrast();

            this.address = address;
            uri = Query.MailUri(address, subject);
            this.func_Copy = func_Copy ?? Copy;
            this.func_Open = func_Open ?? Open;

            MaxHeight = SystemParameters.WorkArea.Height;
            MaxWidth = SystemParameters.WorkArea.Width;
            TextBox_Text.Text = text ?? string.Empty;
            Button_Send.Content = uri is null ? "_Copy" : "_Copy and open e-mail";

            if (uri is null)
            {
                Show("DiGi has not said an address for reports yet, so the button only copies the text.");
            }

            static bool Copy(string value)
            {
                try
                {
                    Clipboard.SetText(value);
                    return true;
                }
                catch (ExternalException exception)
                {
                    Serilog.Modify.Log(exception, "{Type}: the clipboard could not be written", nameof(ProblemReportWindow));
                    return false;
                }
            }

            static bool Open(Uri value)
            {
                try
                {
                    using Process? process = Process.Start(new ProcessStartInfo(value.AbsoluteUri) { UseShellExecute = true });
                    return true;
                }
                catch (Exception exception) when (exception is Win32Exception or InvalidOperationException)
                {
                    Serilog.Modify.Log(exception, "{Type}: the e-mail program could not be opened", nameof(ProblemReportWindow));
                    return false;
                }
            }
        }

        /// <summary>
        /// Copies the text exactly as it stands in the window and, with an address, opens the e-mail program. The result is said in the window.
        /// </summary>
        /// <returns>true when the text was copied and, with an address, the e-mail program was opened.</returns>
        public bool CopyAndOpen()
        {
            string text = TextBox_Text.Text;
            if (text.Length == 0 || !func_Copy(text))
            {
                Show(text.Length == 0 ? "There is no text to copy." : "The text could not be copied. Select it and copy it yourself.");
                return false;
            }

            if (uri is null)
            {
                Show("Copied. There is no address for reports yet: paste the text into an e-mail yourself.");
                return true;
            }

            if (!func_Open(uri))
            {
                Show(string.Format(CultureInfo.CurrentCulture, "Copied. No e-mail program opened: write to {0} and paste the text.", address));
                return false;
            }

            Show("Copied. Paste the text into the e-mail and send it.");
            return true;
        }

        private void Button_Send_Click(object sender, RoutedEventArgs e)
        {
            CopyAndOpen();
        }

        private void Show(string text)
        {
            TextBlock_Result.Text = text;
            TextBlock_Result.Visibility = Visibility.Visible;
        }
    }
}
