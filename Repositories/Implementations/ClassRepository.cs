using FitnessClubApp.Data;
using FitnessClubApp.Entities;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace FitnessClubApp.Repositories.Implementations
{
    public class ClassRepository : IClassRepository
    {
        private readonly DataContext _context;
        private readonly ILogger _logger;

        public ClassRepository(DataContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public IEnumerable<Class> ReadClasses()
        {
            _logger.Information("Чтение списка занятий");
            return _context.Classes
                .AsNoTracking()
                .Include(m => m.Trainer)
                .ToList();
        }

        public Class ReadClassById(int id)
        {
            _logger.Information("Поиск занятия по Id={Id}", id);
            return _context.Classes
                .Include(c => c.Trainer)
                .Include(c => c.ClientClasses)
                .FirstOrDefault(c => c.Id == id)
                ?? throw new KeyNotFoundException($"Занятие с Id={id} не найдено.");
        }

        public void CreateClass(Class fitnessClass)
        {
            _logger.Information("Создание занятия: {@Class}", fitnessClass);
            _context.Classes.Add(fitnessClass);
            _context.SaveChanges();
            _logger.Information("Занятие создано с Id={Id}", fitnessClass.Id);
        }

        public void UpdateClass(Class fitnessClass)
        {
            _logger.Information("Обновление занятия: {@Class}", fitnessClass);
            var existing = _context.Classes.FirstOrDefault(c => c.Id == fitnessClass.Id);
            if (existing == null) return;

            existing.MaxParticipants = fitnessClass.MaxParticipants;
            existing.TrainerId = fitnessClass.TrainerId;
            existing.Zone = fitnessClass.Zone;
            _context.SaveChanges();
            _logger.Information("Занятие Id={Id} обновлено", fitnessClass.Id);
        }

        public void DeleteClass(int id)
        {
            _logger.Information("Удаление занятия Id={Id}", id);
            var existing = _context.Classes.FirstOrDefault(c => c.Id == id);
            if (existing == null) return;

            _context.Classes.Remove(existing);
            _context.SaveChanges();
            _logger.Information("Занятие Id={Id} удалено", id);
        }

        // транзакции
        public void EnrollClientsToClass(int classId, IEnumerable<int> clientIds)
        {
            _logger.Information("Транзакционная запись клиентов {@ClientIds} на занятие Id={ClassId}", clientIds, classId);

            using var transaction = _context.Database.BeginTransaction();
            try
            {
                var fitnessClass = _context.Classes.FirstOrDefault(c => c.Id == classId)
                    ?? throw new KeyNotFoundException($"Занятие Id={classId} не найдено.");

                var uniqueIds = clientIds.Distinct().ToList();
                if (uniqueIds.Count > fitnessClass.MaxParticipants)
                    throw new InvalidOperationException($"Превышен лимит участников ({fitnessClass.MaxParticipants}).");

                var oldEnrollments = _context.ClientClasses.Where(cc => cc.ClassId == classId).ToList();
                _context.ClientClasses.RemoveRange(oldEnrollments);
                _context.SaveChanges();

                foreach (var clientId in uniqueIds)
                {
                    _context.ClientClasses.Add(ClientClass.Create(clientId, classId));
                }

                _context.SaveChanges();
                transaction.Commit();
                _logger.Information("Транзакция записи клиентов на занятие Id={ClassId} завершена успешно", classId);
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                _logger.Error(ex, "Ошибка транзакции при записи клиентов на занятие Id={ClassId}. Выполнен откат", classId);
                throw;
            }
        }
    }
}