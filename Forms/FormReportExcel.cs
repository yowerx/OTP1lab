using System;
using System.Windows.Forms;
using FitnessClubApp.Reports.Services;
using Serilog;

namespace FitnessClubApp.Forms;

public partial class FormReportExcel : Form
{
	private readonly OperationsExcelReportService _reportService;
	private readonly ILogger _logger;

	public FormReportExcel(OperationsExcelReportService reportService, ILogger logger)
	{
		InitializeComponent();
		_reportService = reportService;
		_logger = logger;
		dateTimePickerFrom.Value = DateTime.Today.AddMonths(-1);
		dateTimePickerTo.Value = DateTime.Today;
	}

	private void buttonExport_Click(object? sender, EventArgs e)
	{
		if (dateTimePickerFrom.Value.Date > dateTimePickerTo.Value.Date)
		{
			MessageBox.Show("Дата начала не может быть позже даты окончания.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			return;
		}

		using var dialog = new SaveFileDialog
		{
			Filter = "Таблица Excel (*.xlsx)|*.xlsx",
			FileName = $"Операции_{dateTimePickerFrom.Value:yyyyMMdd}_{dateTimePickerTo.Value:yyyyMMdd}.xlsx"
		};

		if (dialog.ShowDialog() != DialogResult.OK) return;

		try
		{
			_reportService.Generate(dialog.FileName, dateTimePickerFrom.Value, dateTimePickerTo.Value);
			MessageBox.Show("Отчет Excel успешно сформирован.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
			Close();
		}
		catch (Exception ex)
		{
			_logger.Error(ex, "Ошибка в форме отчета Excel");
			MessageBox.Show($"Не удалось создать отчет: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
	}
}