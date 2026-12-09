using System;
using System.Linq;
using FitnessClubApp.Reports.Builders;
using FitnessClubApp.Repositories;
using Serilog;

namespace FitnessClubApp.Reports.Services;

public class OperationsExcelReportService
{
	private readonly IClientRepository _clientRepo;
	private readonly IMembershipRepository _membershipRepo;
	private readonly IVisitRepository _visitRepo;
	private readonly ILogger _logger;

	public OperationsExcelReportService(
		IClientRepository clientRepo,
		IMembershipRepository membershipRepo,
		IVisitRepository visitRepo,
		ILogger logger)
	{
		_clientRepo = clientRepo;
		_membershipRepo = membershipRepo;
		_visitRepo = visitRepo;
		_logger = logger;
	}

	public void Generate(string filePath, DateTime dateFrom, DateTime dateTo)
	{
		var start = dateFrom.Date;
		var end = dateTo.Date.AddDays(1).AddTicks(-1);

		_logger.Information(
			"Формирование Excel-отчета. Файл: {FilePath}, Период: {From:dd.MM.yyyy} - {To:dd.MM.yyyy}",
			filePath, start, end);

		try
		{
			var clients = _clientRepo.ReadClients();

			var membershipsByClient = _membershipRepo.ReadMemberships()
				.Where(m => m.StartDate >= start && m.StartDate <= end)
				.GroupBy(m => m.ClientId)
				.ToDictionary(g => g.Key, g => g.Count());

			var visitsByClient = _visitRepo.ReadVisits()
				.Where(v => v.VisitDate >= start && v.VisitDate <= end)
				.GroupBy(v => v.ClientId)
				.ToDictionary(g => g.Key, g => g.Count());

			var reportItems = clients
				.Select(c => new
				{
					ClientName = c.FullName,
					MembershipsCount = membershipsByClient.GetValueOrDefault(c.Id, 0),
					VisitsCount = visitsByClient.GetValueOrDefault(c.Id, 0)
				})
				.Where(x => x.MembershipsCount > 0 || x.VisitsCount > 0)
				.OrderBy(x => x.ClientName)
				.ToList();

			decimal totalMemberships = reportItems.Sum(x => x.MembershipsCount);
			decimal totalVisits = reportItems.Sum(x => x.VisitsCount);

			var builder = new ExcelBuilder();
			builder.Create(filePath, "Активность клиентов");
			builder.AddTitle($"Активность клиентов за период {start:dd.MM.yyyy} — {dateTo.Date:dd.MM.yyyy}");
			builder.AddText($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");

			builder.AddTable(
				headers: new[] { "Клиент", "Оформлено абонементов", "Количество посещений" },
				rows: reportItems.Select(x => new object[] { x.ClientName, x.MembershipsCount, x.VisitsCount }),
				totals: new[] { 0m, totalMemberships, totalVisits }
			);

			builder.SaveAndClose();
			_logger.Information("Excel-отчет успешно сохранен: {FilePath}", filePath);
		}
		catch (Exception ex)
		{
			_logger.Error(ex, "Ошибка формирования Excel-отчета: {FilePath}", filePath);
			throw;
		}
	}
}