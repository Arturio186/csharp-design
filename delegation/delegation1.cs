using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Delegates.Reports
{
	public interface ITemplateGenerator
	{
		string MakeCaption(string caption);
		string BeginList();
		string MakeItem(string valueType, string entry);
		string EndList();
	}

    public class HTMLGenerator : ITemplateGenerator
    {
		public string MakeCaption(string caption)
        {
			return $"<h1>{caption}</h1>";
		}

		public string BeginList()
        {
			return "<ul>";
        }

		public string MakeItem(string valueType, string entry)
        {
			return $"<li><b>{valueType}</b>: {entry}";
		}

		public string EndList()
        {
			return "</ul>";
        }
	}

    public class MarkdownGenerator : ITemplateGenerator
	{
		public string MakeCaption(string caption)
		{
			return $"## {caption}\n\n";
		}

		public string BeginList()
		{
			return "";
		}

		public string MakeItem(string valueType, string entry)
		{
			return $" * **{valueType}**: {entry}\n\n";
		}

		public string EndList()
		{
			return "";
		}
	}

	public class ReportMaker
    {
		public readonly string Caption;
		public readonly IEnumerable<Measurement> Measurements;
		public readonly Func<IEnumerable<double>, object> MakeStatistics;

		public ReportMaker(string caption, Func<IEnumerable<double>, object> makerRef, IEnumerable<Measurement> measurements)
        {
			Caption = caption;
			MakeStatistics = makerRef;
			Measurements = measurements;
        }

		public string Generate(ITemplateGenerator generator)
        {
			StringBuilder result = new StringBuilder();

			result.Append(generator.MakeCaption(Caption));
			result.Append(generator.BeginList());
			result.Append(generator.MakeItem("Temperature", MakeStatistics(Measurements.Select(z => z.Temperature)).ToString()));
			result.Append(generator.MakeItem("Humidity", MakeStatistics(Measurements.Select(z => z.Humidity)).ToString()));
			result.Append(generator.EndList());

			return result.ToString();
		}
    }

	public static class StatisticCalculator
    {
		public static object CalculateMeanAndStd(IEnumerable<double> _data)
        {
			var data = _data.ToList();
			var mean = data.Average();
			var std = Math.Sqrt(data.Select(z => Math.Pow(z - mean, 2)).Sum() / (data.Count - 1));

			return new MeanAndStd
			{
				Mean = mean,
				Std = std
			};
		}

		public static object CalculateMedian(IEnumerable<double> data)
        {
			var list = data.OrderBy(z => z).ToList();
			if (list.Count % 2 == 0)
				return (list[list.Count / 2] + list[list.Count / 2 - 1]) / 2;
			
			return list[list.Count / 2];
        }
    }


	public static class ReportMakerHelper
	{
		public static string MeanAndStdHtmlReport(IEnumerable<Measurement> data)
		{
			ReportMaker report = new ReportMaker("Mean and Std", StatisticCalculator.CalculateMeanAndStd, data);

			return report.Generate(new HTMLGenerator());
		}

		public static string MedianMarkdownReport(IEnumerable<Measurement> data)
		{
			ReportMaker report = new ReportMaker("Median", StatisticCalculator.CalculateMedian, data);

			return report.Generate(new MarkdownGenerator());
		}

		public static string MeanAndStdMarkdownReport(IEnumerable<Measurement> measurements)
		{
			ReportMaker report = new ReportMaker("Mean and Std", StatisticCalculator.CalculateMeanAndStd, measurements);

			return report.Generate(new MarkdownGenerator());
		}

		public static string MedianHtmlReport(IEnumerable<Measurement> measurements)
		{
			ReportMaker report = new ReportMaker("Median", StatisticCalculator.CalculateMedian, measurements);

			return report.Generate(new HTMLGenerator());
		}
	}
}