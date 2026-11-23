namespace Medical_Device_Safety_Recall.ViewModels
{
    // One bar / slice for a chart (for example Label = "Class I", Value = 4)
    public class ChartItem
    {
        public string Label { get; set; }
        public int Value { get; set; }
    }

    // The data of one chart: the names and the numbers (Chart.js needs two lists)
    public class ChartSeries
    {
        public List<string> Labels { get; set; } = new List<string>();
        public List<int> Values { get; set; } = new List<int>();

        // Turn a list of ChartItem into a ChartSeries
        public static ChartSeries From(List<ChartItem> items)
        {
            ChartSeries series = new ChartSeries();
            foreach (ChartItem item in items)
            {
                series.Labels.Add(item.Label ?? "Unknown");
                series.Values.Add(item.Value);
            }
            return series;
        }
    }
}
