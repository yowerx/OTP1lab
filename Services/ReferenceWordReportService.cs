using System;
using System.Linq;
using FitnessClubApp.Reports.Builders;
using FitnessClubApp.Repositories;
using Serilog;

namespace FitnessClubApp.Reports.Services;

public class ReferenceWordReportService
{
	private readonly ITrainerRepository _trainerRepo;
	private readonly IMembershipTypeRepository _membershipTypeRepo;
	private readonly IClassRepository _classRepo;
	private readonly ILogger _logger;

	public ReferenceWordReportService(
		ITrainerRepository trainerRepo,
		IMembershipTypeRepository membershipTypeRepo,
		IClassRepository classRepo,
		ILogger logger)
	{
		_trainerRepo = trainerRepo;
		_membershipTypeRepo = membershipTypeRepo;
		_classRepo = classRepo;
		_logger = logger;
	}

	public void Generate(string filePath, bool includeTrainers, bool includeMembershipTypes, bool includeClasses)
	{
		_logger.Information(
			"Формирование Word-отчета. Файл: {FilePath}, Тренеры={Trainers}, ВидыАбонементов={Types}, Занятия={Classes}",
			filePath, includeTrainers, includeMembershipTypes, includeClasses);

		try
		{
			var builder = new WordBuilder();
			builder.Create(filePath);
			builder.AddBoldTitle("Справочники фитнес-клуба");
			builder.AddText($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");

			if (includeTrainers)
			{
				var rows = _trainerRepo.ReadTrainers()
					.OrderBy(t => t.FullName)
					.Select(t => new[] { t.Id.ToString(), t.FullName })
					.ToArray();

				builder.AddBoldTitle("Тренеры");
				builder.AddTable(new[] { "ID", "ФИО тренера" }, rows, new[] { 1500, 7500 });
			}

			if (includeMembershipTypes)
			{
				var rows = _membershipTypeRepo.ReadMembershipTypes()
					.OrderBy(m => m.Name)
					.Select(m => new[] { m.Id.ToString(), m.Name, m.Price.ToString("N2") })
					.ToArray();

				builder.AddBoldTitle("Виды абонементов");
				builder.AddTable(new[] { "ID", "Название", "Цена" }, rows, new[] { 1200, 5300, 2500 });
			}

			if (includeClasses)
			{
				var rows = _classRepo.ReadClasses()
					.OrderBy(c => c.Id)
					.Select(c => new[] { c.Id.ToString(), c.Zone.ToString(), c.Trainer?.FullName ?? "-" })
					.ToArray();

				builder.AddBoldTitle("Занятия");
				builder.AddTable(new[] { "ID", "Зона клуба", "Тренер" }, rows, new[] { 1200, 3500, 4300 });
			}

			builder.SaveAndClose();
			_logger.Information("Word-отчет успешно сохранен: {FilePath}", filePath);
		}
		catch (Exception ex)
		{
			_logger.Error(ex, "Ошибка формирования Word-отчета: {FilePath}", filePath);
			throw;
		}
	}
}