using System;
using System.Windows.Forms;
using FitnessClubApp.Reports.Services;
using Serilog;

namespace FitnessClubApp.Forms;

public partial class FormReportWord : Form
{
	private readonly ReferenceWordReportService _reportService;
	private readonly ILogger _logger;

	public FormReportWord(ReferenceWordReportService reportService, ILogger logger)
	{
		InitializeComponent();
		_reportService = reportService;
		_logger = logger;
	}

	private void buttonExport_Click(object? sender, EventArgs e)
	{
		if (!checkBoxTrainers.Checked && !checkBoxMembershipTypes.Checked && !checkBoxClasses.Checked)
		{
			MessageBox.Show("Выберите хотя бы один справочник.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			return;
		}

		using var dialog = new SaveFileDialog
		{
			Filter = "Документ Word (*.docx)|*.docx",
			FileName = $"Справочники_{DateTime.Now:yyyyMMdd}.docx"
		};

		if (dialog.ShowDialog() != DialogResult.OK) return;

		try
		{
			_reportService.Generate(
				dialog.FileName,
				checkBoxTrainers.Checked,
				checkBoxMembershipTypes.Checked,
				checkBoxClasses.Checked);

			MessageBox.Show("Отчет Word успешно сформирован.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
			Close();
		}
		catch (Exception ex)
		{
			_logger.Error(ex, "Ошибка в форме отчета Word");
			MessageBox.Show($"Не удалось создать отчет: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
	}
}