using DiGi.Node.UI.Enums;
using System.Windows;

namespace DiGi.Node.UI.Windows
{
    /// <summary>
    /// Asks what happens to the running jobs when the user wants an update (09 §5).
    /// </summary>
    public partial class UpdateWindow : Window
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateWindow"/> class.
        /// </summary>
        /// <param name="version">The version of the update.</param>
        public UpdateWindow(string? version)
        {
            InitializeComponent();
            this.ApplyHighContrast();

            TextBlock_Question.Text = "A job is running. Cancel it and update to " + version + " now, or update when it finishes?";
        }

        /// <summary>
        /// Gets what the user chose; Undefined means not now.
        /// </summary>
        public NodeUpdateChoice NodeUpdateChoice { get; private set; }

        private void Button_CancelJob_Click(object sender, RoutedEventArgs e)
        {
            Choose(NodeUpdateChoice.Cancel);
        }

        private void Button_WhenFinished_Click(object sender, RoutedEventArgs e)
        {
            Choose(NodeUpdateChoice.WhenFinished);
        }

        private void Choose(NodeUpdateChoice nodeUpdateChoice)
        {
            NodeUpdateChoice = nodeUpdateChoice;
            Close();
        }
    }
}
