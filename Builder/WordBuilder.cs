using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace FitnessClubApp.Reports.Builders;

public class WordBuilder
{
	private WordprocessingDocument? _doc;
	private Body? _body;

	public void Create(string filePath)
	{
		_doc = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document);
		var mainPart = _doc.AddMainDocumentPart();
		mainPart.Document = new Document();
		_body = mainPart.Document.AppendChild(new Body());
	}

	public void AddBoldTitle(string text)
	{
		if (_body == null) return;

		var paragraph = new Paragraph(
			new ParagraphProperties(new SpacingBetweenLines { After = "160" }),
			new Run(
				new RunProperties(
					new RunFonts { Ascii = "Times New Roman", HighAnsi = "Times New Roman", ComplexScript = "Times New Roman" },
					new FontSize { Val = "32" },
					new Bold()
				),
				new Text(text) { Space = SpaceProcessingModeValues.Preserve }
			)
		);

		_body.AppendChild(paragraph);
	}

	public void AddText(string text)
	{
		if (_body == null) return;

		var paragraph = new Paragraph(
			new ParagraphProperties(new SpacingBetweenLines { After = "120" }),
			new Run(
				new RunProperties(
					new RunFonts { Ascii = "Times New Roman", HighAnsi = "Times New Roman", ComplexScript = "Times New Roman" },
					new FontSize { Val = "24" }
				),
				new Text(text) { Space = SpaceProcessingModeValues.Preserve }
			)
		);

		_body.AppendChild(paragraph);
	}

	public void AddTable(string[] headers, string[][] rows, int[] columnWidthsDxa)
	{
		if (_body == null || headers.Length == 0) return;

		var table = new Table();

		table.AppendChild(new TableProperties(
			new TableLayout { Type = TableLayoutValues.Fixed },
			new TableBorders(
				new TopBorder { Val = BorderValues.Single, Size = 4 },
				new BottomBorder { Val = BorderValues.Single, Size = 4 },
				new LeftBorder { Val = BorderValues.Single, Size = 4 },
				new RightBorder { Val = BorderValues.Single, Size = 4 },
				new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4 },
				new InsideVerticalBorder { Val = BorderValues.Single, Size = 4 }
			)
		));

		var gridCols = columnWidthsDxa
			.Select(w => (OpenXmlElement)new GridColumn { Width = w.ToString() })
			.ToArray();
		table.AppendChild(new TableGrid(gridCols));

		var firstHeader = BuildCell(headers.First(), columnWidthsDxa.First(), bold: true);
		var restHeaders = headers
			.Skip(1)
			.Select((h, i) => BuildCell(h, columnWidthsDxa.ElementAtOrDefault(i + 1), bold: true));
		table.AppendChild(new TableRow(new[] { firstHeader }.Concat(restHeaders)));

		var dataRows = rows.Select(r =>
		{
			var first = BuildCell(r.FirstOrDefault() ?? string.Empty, columnWidthsDxa.First(), bold: false);
			var rest = r.Skip(1).Select((v, i) => BuildCell(v ?? string.Empty, columnWidthsDxa.ElementAtOrDefault(i + 1), bold: false));
			return new TableRow(new[] { first }.Concat(rest));
		});

		foreach (var tr in dataRows)
		{
			table.AppendChild(tr);
		}

		_body.AppendChild(table);
		_body.AppendChild(new Paragraph(new ParagraphProperties(new SpacingBetweenLines { After = "200" })));
	}

	private static TableCell BuildCell(string text, int widthDxa, bool bold)
	{
		var runProps = new RunProperties(
			new RunFonts { Ascii = "Times New Roman", HighAnsi = "Times New Roman", ComplexScript = "Times New Roman" },
			new FontSize { Val = "22" }
		);
		if (bold)
		{
			runProps.AppendChild(new Bold());
		}

		return new TableCell(
			new TableCellProperties(new TableCellWidth { Width = widthDxa.ToString(), Type = TableWidthUnitValues.Dxa }),
			new Paragraph(
				new ParagraphProperties(new SpacingBetweenLines { Before = "60", After = "60" }),
				new Run(runProps, new Text(text) { Space = SpaceProcessingModeValues.Preserve })
			)
		);
	}

	public void SaveAndClose()
	{
		if (_doc == null) return;
		_doc.MainDocumentPart?.Document.Save();
		_doc.Dispose();
		_doc = null;
		_body = null;
	}
}