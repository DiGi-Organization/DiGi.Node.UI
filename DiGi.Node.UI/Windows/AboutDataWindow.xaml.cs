using DiGi.Node.UI.Classes;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace DiGi.Node.UI.Windows
{
    /// <summary>
    /// "About this machine's data" (17 §4.1): what this machine sends, who can see it and how long it is kept.
    /// </summary>
    public partial class AboutDataWindow : Window
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AboutDataWindow"/> class.
        /// </summary>
        public AboutDataWindow()
        {
            InitializeComponent();

            MaxHeight = SystemParameters.WorkArea.Height;
            MaxWidth = SystemParameters.WorkArea.Width;

            foreach (double width in new[] { 2.0, 1.0, 2.0, 1.2 })
            {
                Grid_Data.ColumnDefinitions.Add(new ColumnDefinition() { Width = new GridLength(width, GridUnitType.Star) });
            }

            List<NodeDataRow> nodeDataRows = Create.NodeDataRows();
            nodeDataRows.Insert(0, new NodeDataRow("Information", "Collected from", "Who can see it", "Kept"));

            for (int i = 0; i < nodeDataRows.Count; i++)
            {
                NodeDataRow nodeDataRow = nodeDataRows[i];
                Grid_Data.RowDefinitions.Add(new RowDefinition() { Height = GridLength.Auto });

                string[] texts = [nodeDataRow.Information, nodeDataRow.Source, nodeDataRow.Visibility, nodeDataRow.Retention];
                for (int j = 0; j < texts.Length; j++)
                {
                    TextBlock textBlock = new() { Text = texts[j], TextWrapping = TextWrapping.Wrap, Padding = new Thickness(4), FontWeight = i == 0 ? FontWeights.SemiBold : FontWeights.Normal };

                    Border border = new() { BorderThickness = new Thickness(0, 0, 0, 1), Child = textBlock };
                    border.SetResourceReference(Border.BorderBrushProperty, System.Windows.SystemColors.ActiveBorderBrushKey);

                    Grid.SetRow(border, i);
                    Grid.SetColumn(border, j);
                    Grid_Data.Children.Add(border);
                }
            }
        }
    }
}
