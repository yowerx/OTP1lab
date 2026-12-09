using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using XmlColor = DocumentFormat.OpenXml.Spreadsheet.Color;
using XmlFont = DocumentFormat.OpenXml.Spreadsheet.Font;

namespace FitnessClubApp.Reports.Builders;

public class ExcelBuilder
{
	private SpreadsheetDocument? _spreadsheet;
	private WorksheetPart? _worksheetPart;
	private SheetData? _sheetData;
	private uint _rowIndex = 1;

	public void Create(string filePath, string sheetName = "Отчет")
	{
		_rowIndex = 1;
		_spreadsheet = SpreadsheetDocument.Create(filePath, SpreadsheetDocumentType.Workbook);

		var workbookPart = _spreadsheet.AddWorkbookPart();
		BuildStyles(workbookPart);
		workbookPart.Workbook = new Workbook();

		_worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
		_sheetData = new SheetData();
		_worksheetPart.Worksheet = new Worksheet(_sheetData);

		var sheets = workbookPart.Workbook.AppendChild(new Sheets());
		sheets.AppendChild(new Sheet
		{
			Id = workbookPart.GetIdOfPart(_worksheetPart),
			SheetId = 1,
			Name = sheetName
		});
	}

	public void AddTitle(string text)
	{
		if (_sheetData == null) return;
		var row = new Row { RowIndex = _rowIndex++, Height = 24, CustomHeight = true };
		row.AppendChild(MakeTextCell($"A{row.RowIndex}", text, 1));
		_sheetData.AppendChild(row);
	}

	public void AddText(string text)
	{
		if (_sheetData == null) return;
		var row = new Row { RowIndex = _rowIndex++, Height = 20, CustomHeight = true };
		row.AppendChild(MakeTextCell($"A{row.RowIndex}", text, 0));
		_sheetData.AppendChild(row);
	}

	public void AddTable(string[] headers, IEnumerable<object[]> rows, decimal[]? totals)
	{
		if (_sheetData == null) return;

		if (headers == null || headers.Length == 0)
			throw new ArgumentException("Не заданы колонки таблицы.", nameof(headers));

		var rowList = rows.ToList();
		if (rowList.Any(r => r.Length != headers.Length))
			throw new ArgumentException("Число ячеек в строке не совпадает с числом колонок заголовка.");

		SetColumnWidths(headers.Length);

		var headerRow = new Row { RowIndex = _rowIndex++, Height = 22, CustomHeight = true };
		for (int i = 0; i < headers.Length; i++)
		{
			headerRow.AppendChild(MakeTextCell($"{ColumnLetter(i)}{headerRow.RowIndex}", headers[i], 1));
		}
		_sheetData.AppendChild(headerRow);

		foreach (var r in rowList)
		{
			var row = new Row { RowIndex = _rowIndex++, Height = 20, CustomHeight = true };
			for (int c = 0; c < r.Length; c++)
			{
				string cellRef = $"{ColumnLetter(c)}{row.RowIndex}";
				object v = r[c];
				if (v is int or long or decimal or double or float)
				{
					row.AppendChild(MakeNumberCell(cellRef, Convert.ToDecimal(v).ToString(CultureInfo.InvariantCulture), 2));
				}
				else
				{
					row.AppendChild(MakeTextCell(cellRef, v?.ToString() ?? string.Empty, 2));
				}
			}
			_sheetData.AppendChild(row);
		}

		var totalRow = new Row { RowIndex = _rowIndex++, Height = 22, CustomHeight = true };
		totalRow.AppendChild(MakeTextCell($"A{totalRow.RowIndex}", "Итого", 3));

		for (int c = 1; c < headers.Length; c++)
		{
			string cellRef = $"{ColumnLetter(c)}{totalRow.RowIndex}";
			if (totals != null && c < totals.Length)
			{
				totalRow.AppendChild(MakeNumberCell(cellRef, totals[c].ToString(CultureInfo.InvariantCulture), 3));
			}
			else
			{
				totalRow.AppendChild(MakeTextCell(cellRef, string.Empty, 3));
			}
		}
		_sheetData.AppendChild(totalRow);
	}

	private void SetColumnWidths(int colCount)
	{
		if (_worksheetPart == null) return;
		var cols = new Columns();
		for (uint i = 1; i <= colCount; i++)
		{
			cols.AppendChild(new Column { Min = i, Max = i, Width = 25, CustomWidth = true });
		}
		_worksheetPart.Worksheet.InsertAt(cols, 0);
	}

	private static Cell MakeTextCell(string cellRef, string text, uint styleIndex) =>
		new()
		{
			CellReference = cellRef,
			DataType = CellValues.InlineString,
			StyleIndex = styleIndex,
			InlineString = new InlineString(new Text(text) { Space = SpaceProcessingModeValues.Preserve })
		};

	private static Cell MakeNumberCell(string cellRef, string number, uint styleIndex) =>
		new()
		{
			CellReference = cellRef,
			DataType = CellValues.Number,
			StyleIndex = styleIndex,
			CellValue = new CellValue(number)
		};

	private static void BuildStyles(WorkbookPart workbookPart)
	{
		var stylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();

		var fonts = new Fonts(
			new XmlFont(new FontName { Val = "Times New Roman" }, new FontSize { Val = 12 }, new FontCharSet { Val = 204 }),
			new XmlFont(new Bold(), new FontName { Val = "Times New Roman" }, new FontSize { Val = 12 }, new FontCharSet { Val = 204 })
		)
		{ Count = 2, KnownFonts = true };

		var fills = new Fills(
			new Fill(new PatternFill { PatternType = PatternValues.None }),
			new Fill(new PatternFill { PatternType = PatternValues.Gray125 })
		)
		{ Count = 2 };

		var borderThin = new Border(
			new LeftBorder(new XmlColor { Auto = true }) { Style = BorderStyleValues.Thin },
			new RightBorder(new XmlColor { Auto = true }) { Style = BorderStyleValues.Thin },
			new TopBorder(new XmlColor { Auto = true }) { Style = BorderStyleValues.Thin },
			new BottomBorder(new XmlColor { Auto = true }) { Style = BorderStyleValues.Thin },
			new DiagonalBorder()
		);

		var borders = new Borders(
			new Border(new LeftBorder(), new RightBorder(), new TopBorder(), new BottomBorder(), new DiagonalBorder()),
			borderThin
		)
		{ Count = 2 };

		var cellFormats = new CellFormats(
			new CellFormat { FontId = 0, FillId = 0, BorderId = 0, ApplyFont = true },
			new CellFormat
			{
				FontId = 1,
				FillId = 0,
				BorderId = 1,
				ApplyFont = true,
				ApplyBorder = true,
				ApplyAlignment = true,
				Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Center }
			},
			new CellFormat
			{
				FontId = 0,
				FillId = 0,
				BorderId = 1,
				ApplyFont = true,
				ApplyBorder = true,
				ApplyAlignment = true,
				Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Left, Vertical = VerticalAlignmentValues.Center }
			},
			new CellFormat
			{
				FontId = 1,
				FillId = 0,
				BorderId = 1,
				ApplyFont = true,
				ApplyBorder = true,
				ApplyAlignment = true,
				Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Right, Vertical = VerticalAlignmentValues.Center }
			}
		)
		{ Count = 4 };

		stylesPart.Stylesheet = new Stylesheet(fonts, fills, borders, cellFormats);
		stylesPart.Stylesheet.Save();
	}

	private static string ColumnLetter(int index)
	{
		string name = string.Empty;
		int current = index;
		do
		{
			name = (char)('A' + (current % 26)) + name;
			current = (current / 26) - 1;
		} while (current >= 0);
		return name;
	}

	public void SaveAndClose()
	{
		if (_spreadsheet == null) return;
		_worksheetPart?.Worksheet.Save();
		_spreadsheet.WorkbookPart?.Workbook.Save();
		_spreadsheet.Dispose();
		_spreadsheet = null;
		_worksheetPart = null;
		_sheetData = null;
	}
}