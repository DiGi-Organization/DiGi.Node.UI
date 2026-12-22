using DiGi.Node.UI.Classes;
using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;

namespace DiGi.Node.UI.Windows
{
    /// <summary>
    /// One held job in the window of DiGi Node: its name, whose it is, its sandbox, its progress and what can be done with it (08 §3).
    /// </summary>
    public partial class JobControl : UserControl
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="JobControl"/> class.
        /// </summary>
        public JobControl()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Occurs when the user cancels the job.
        /// </summary>
        public event EventHandler<Guid>? CancelRequested;

        /// <summary>
        /// Occurs when the user wants the job handed back.
        /// </summary>
        public event EventHandler<Guid>? HandBackRequested;

        /// <summary>
        /// Gets the job shown.
        /// </summary>
        public Guid JobId { get; private set; }

        /// <summary>
        /// Shows a job. The controls are updated in place, so that the focus and a click stay.
        /// </summary>
        /// <param name="nodeJobInfo">The job.</param>
        public void SetJob(NodeJobInfo nodeJobInfo)
        {
            JobId = nodeJobInfo.JobId;

            TextBlock_Name.Text = nodeJobInfo.Name;
            TextBlock_Name.ToolTip = nodeJobInfo.Name;
            Show(TextBlock_Owner, nodeJobInfo.OwnerText);
            Show(TextBlock_Sandbox, Query.SandboxText(nodeJobInfo.NodeSandboxMode));
            ProgressBar_Job.IsIndeterminate = nodeJobInfo.IsIndeterminate;
            ProgressBar_Job.Value = nodeJobInfo.PercentValue;
            Show(TextBlock_Progress, nodeJobInfo.ProgressText);
            Show(TextBlock_Status, nodeJobInfo.StatusText);

            Button_HandBack.IsEnabled = nodeJobInfo.CanHandBack;
            Button_HandBack.ToolTip = nodeJobInfo.CanHandBack ? "Another computer takes this job." : "This job cannot be handed back.";
            Button_Cancel.IsEnabled = !nodeJobInfo.IsStopping;

            AutomationProperties.SetName(ProgressBar_Job, "Progress of " + nodeJobInfo.Name);
            AutomationProperties.SetName(Button_HandBack, "Hand back " + nodeJobInfo.Name);
            AutomationProperties.SetName(Button_Cancel, "Cancel job " + nodeJobInfo.Name);
        }

        private static void Show(TextBlock textBlock, string? text)
        {
            textBlock.Text = text ?? string.Empty;
            textBlock.Visibility = string.IsNullOrEmpty(text) ? Visibility.Collapsed : Visibility.Visible;
        }

        private void Button_Cancel_Click(object sender, RoutedEventArgs e)
        {
            CancelRequested?.Invoke(this, JobId);
        }

        private void Button_HandBack_Click(object sender, RoutedEventArgs e)
        {
            HandBackRequested?.Invoke(this, JobId);
        }
    }
}
