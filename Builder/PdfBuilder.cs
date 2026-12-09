using System.Collections.Generic;
using System.Linq;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;
using MigraUnit = MigraDoc.DocumentObjectModel.Unit;

namespace FitnessClubApp.Reports.Builders;

public class PdfBuilder
{
	private Document? _document;
	private Section? _section;

	public void Create(string fontName = "Times New Roman")
	{
		_document = new Document();

		var normal = _document.Styles["Normal"]!;
		normal.Font.Name = fontName;
		normal.Font.Size = 12;

		var heading = _document.Styles.AddStyle("ReportHeading", "Normal");
		heading.Font.Name = fontName;
		heading.Font.Size = 16;
		heading.Font.Bold = true;

		_section = _document.AddSection();
	}

	public void AddTitle(string text)
	{
		if (_section == null) return;
		var p = _section.AddParagraph(text, "ReportHeading");
		p.Format.SpaceAfter = MigraUnit.FromMillimeter(4);
	}

	public void AddText(string text)
	{
		if (_section == null) return;
		var p = _section.AddParagraph(text, "Normal");
		p.Format.SpaceAfter = MigraUnit.FromMillimeter(4);
	}

	public void AddPieChart(string chartTitle, IEnumerable<(string Label, double Value)> slices)
	{
		if (_section == null) return;

		var items = slices.ToList();
		if (items.Count == 0) return;

		var chart = new Chart(ChartType.Pie2D)
		{
			Width = MigraUnit.FromCentimeter(16),
			Height = MigraUnit.FromCentimeter(10)
		};
		chart.TopArea.AddParagraph(chartTitle);

		var series = chart.SeriesCollection.AddSeries();
		series.Add(items.Select(x => x.Value).ToArray());
		series.HasDataLabel = true;

		var xSeries = chart.XValues.AddXSeries();
		xSeries.Add(items.Select(x => x.Label).ToArray());

		chart.DataLabel.Type = DataLabelType.Value;
		chart.RightArea.AddLegend();

		_section.Add(chart);
	}

	public void Save(string filePath)
	{
		if (_document == null) return;

		var renderer = new PdfDocumentRenderer
		{
			Document = _document
		};
		renderer.RenderDocument();
		renderer.PdfDocument.Save(filePath);
	}
}