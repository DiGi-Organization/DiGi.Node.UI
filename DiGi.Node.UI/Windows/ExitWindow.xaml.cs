using DiGi.Node.UI.Enums;
using System.Windows;

namespace DiGi.Node.UI.Windows
{
    /// <summary>
    /// Asks what happens to the running jobs when the user exits DiGi Node (16 §6.3).
    /// </summary>
    public partial class ExitWindow : Window
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ExitWindow"/> class.
        /// </summary>
        /// <param name="isAnyLost">Whether a running job cannot be started again.</param>
        public ExitWindow(bool isAnyLost = false)
        {
            InitializeComponent();
            this.ApplyHighContrast();

            TextBlock_Lost.Visibility = isAnyLost ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>
        /// Gets what the user chose; Undefined keeps DiGi Node running.
        /// </summary>
        public NodeExitChoice NodeExitChoice { get; private set; }

        private void Button_CancelJob_Click(object sender, RoutedEventArgs e)
        {
            Choose(NodeExitChoice.Cancel);
        }

        private void Button_HandBack_Click(object sender, RoutedEventArgs e)
        {
            Choose(NodeExitChoice.HandBack);
        }

        private void Choose(NodeExitChoice nodeExitChoice)
        {
            NodeExitChoice = nodeExitChoice;
            Close();
        }
    }
}
