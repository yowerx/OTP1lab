using System;
using System.Windows.Forms;
using FitnessClubApp.Reports.Services;
using Serilog;

namespace FitnessClubApp.Forms;

public partial class FormReportPdf : Form
{
	private readonly VisitsPiePdfReportService _reportService;
	private readonly ILogger _logger;

	public FormReportPdf(VisitsPiePdfReportService reportService, ILogger logger)
	{
		InitializeComponent();
		_reportService = reportService;
		_logger = logger;
		dateTimePickerDate.Value = DateTime.Today;
	}

	private void buttonExport_Click(object? sender, EventArgs e)
	{
		using var dialog = new SaveFileDialog
		{
			Filter = "Документ PDF (*.pdf)|*.pdf",
			FileName = $"Посещения_{dateTimePickerDate.Value:yyyyMMdd}.pdf"
		};

		if (dialog.ShowDialog() != DialogResult.OK) return;

		try
		{
			_reportService.Generate(dialog.FileName, dateTimePickerDate.Value);
			MessageBox.Show("Отчет PDF успешно сформирован.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
			Close();
		}
		catch (Exception ex)
		{
			_logger.Error(ex, "Ошибка в форме отчета PDF");
			MessageBox.Show($"Не удалось создать отчет: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
	}
}