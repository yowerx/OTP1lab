using FitnessClubApp.Data;
using FitnessClubApp.Entities;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace FitnessClubApp.Repositories.Implementations
{
    public class MembershipTypeRepository : IMembershipTypeRepository
    {
        private readonly DataContext _context;
        private readonly ILogger _logger;

        public MembershipTypeRepository(DataContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public IEnumerable<MembershipType> ReadMembershipTypes()
        {
            _logger.Information("Чтение списка типов абонементов");
            return _context.MembershipTypes.AsNoTracking().ToList();
        }

        public MembershipType ReadMembershipTypeById(int id)
        {
            _logger.Information("Поиск типа абонемента по Id={Id}", id);
            return _context.MembershipTypes.FirstOrDefault(mt => mt.Id == id)
                ?? throw new KeyNotFoundException($"Тип абонемента с Id={id} не найден.");
        }

        public void CreateMembershipType(MembershipType membershipType)
        {
            _logger.Information("Создание типа абонемента: {@MembershipType}", membershipType);
            _context.MembershipTypes.Add(membershipType);
            _context.SaveChanges();
            _logger.Information("Тип абонемента создан с Id={Id}", membershipType.Id);
        }

        public void UpdateMembershipType(MembershipType membershipType)
        {
            _logger.Information("Обновление типа абонемента: {@MembershipType}", membershipType);
            var existing = _context.MembershipTypes.FirstOrDefault(mt => mt.Id == membershipType.Id);
            if (existing == null) return;

            existing.Name = membershipType.Name;
            existing.Price = membershipType.Price;
            existing.Period = membershipType.Period;
            existing.AvailableZones = membershipType.AvailableZones;
            _context.SaveChanges();
            _logger.Information("Тип абонемента Id={Id} обновлён", membershipType.Id);
        }

        public void DeleteMembershipType(int id)
        {
            _logger.Information("Удаление типа абонемента Id={Id}", id);
            var existing = _context.MembershipTypes.FirstOrDefault(mt => mt.Id == id);
            if (existing == null) return;

            _context.MembershipTypes.Remove(existing);
            _context.SaveChanges();
            _logger.Information("Тип абонемента Id={Id} удалён", id);
        }
    }
}