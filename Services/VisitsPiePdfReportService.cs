using System;
using System.Linq;
using FitnessClubApp.Reports.Builders;
using FitnessClubApp.Repositories;
using Serilog;

namespace FitnessClubApp.Reports.Services;

public class VisitsPiePdfReportService
{
	private readonly IVisitRepository _visitRepo;
	private readonly ILogger _logger;

	public VisitsPiePdfReportService(IVisitRepository visitRepo, ILogger logger)
	{
		_visitRepo = visitRepo;
		_logger = logger;
	}

	public void Generate(string filePath, DateTime targetDate)
	{
		var dayStart = targetDate.Date;
		var dayEnd = dayStart.AddDays(1);

		_logger.Information(
			"Формирование PDF-отчета. Файл: {FilePath}, Дата: {Date:dd.MM.yyyy}",
			filePath, dayStart);

		try
		{
			var slices = _visitRepo.ReadVisits()
				.Where(v => v.VisitDate >= dayStart && v.VisitDate < dayEnd)
				.GroupBy(v => v.Class != null ? v.Class.Zone.ToString() : "Без зоны")
				.Select(g => (Label: g.Key, Value: (double)g.Count()))
				.ToList();

			var builder = new PdfBuilder();
			builder.Create();
			builder.AddTitle("Распределение посещений по зонам клуба");
			builder.AddText($"Выбранная дата: {dayStart:dd.MM.yyyy}");

			if (slices.Count == 0)
			{
				builder.AddText("За выбранную дату посещений не найдено.");
			}
			else
			{
				builder.AddPieChart($"Посещения за {dayStart:dd.MM.yyyy}", slices);
			}

			builder.Save(filePath);
			_logger.Information("PDF-отчет успешно сохранен: {FilePath}", filePath);
		}
		catch (Exception ex)
		{
			_logger.Error(ex, "Ошибка формирования PDF-отчета: {FilePath}", filePath);
			throw;
		}
	}
}