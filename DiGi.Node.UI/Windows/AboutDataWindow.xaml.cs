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
            this.ApplyHighContrast();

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

                // One strip behind the cells of a row, so that no gap shows between two of them.
                System.Windows.Shapes.Rectangle rectangle = new();
                rectangle.SetResourceReference(System.Windows.Shapes.Shape.FillProperty, i == 0 ? "SolidColorBrush_Primary" : i % 2 == 0 ? "SolidColorBrush_Zebra" : "SolidColorBrush_Card");
                Grid.SetRow(rectangle, i);
                Grid.SetColumnSpan(rectangle, 4);
                Grid_Data.Children.Add(rectangle);

                string[] texts = [nodeDataRow.Information, nodeDataRow.Source, nodeDataRow.Visibility, nodeDataRow.Retention];
                for (int j = 0; j < texts.Length; j++)
                {
                    TextBlock textBlock = new() { Text = texts[j], TextWrapping = TextWrapping.Wrap, Padding = new Thickness(10, 8, 10, 8), FontWeight = i == 0 ? FontWeights.SemiBold : FontWeights.Normal };
                    textBlock.SetResourceReference(TextBlock.ForegroundProperty, i == 0 ? "SolidColorBrush_OnPrimary" : "SolidColorBrush_Text");

                    Border border = new() { BorderThickness = new Thickness(0, i < 2 ? 0 : 1, 0, 0), Child = textBlock };
                    border.SetResourceReference(Border.BorderBrushProperty, "SolidColorBrush_BorderLight");

                    Grid.SetRow(border, i);
                    Grid.SetColumn(border, j);
                    Grid_Data.Children.Add(border);
                }
            }
        }
    }
}
