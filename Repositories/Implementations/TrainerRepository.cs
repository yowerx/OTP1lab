using FitnessClubApp.Data;
using FitnessClubApp.Entities;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace FitnessClubApp.Repositories.Implementations
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly DataContext _context;
        private readonly ILogger _logger;

        public TrainerRepository(DataContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public IEnumerable<Trainer> ReadTrainers()
        {
            _logger.Information("Чтение списка тренеров");
            return _context.Trainers.AsNoTracking().ToList();
        }

        public Trainer ReadTrainerById(int id)
        {
            _logger.Information("Поиск тренера по Id={Id}", id);
            return _context.Trainers.FirstOrDefault(t => t.Id == id)
                ?? throw new KeyNotFoundException($"Тренер с Id={id} не найден.");
        }

        public void CreateTrainer(Trainer trainer)
        {
            _logger.Information("Создание тренера: {@Trainer}", trainer);
            _context.Trainers.Add(trainer);
            _context.SaveChanges();
            _logger.Information("Тренер создан с Id={Id}", trainer.Id);
        }

        public void UpdateTrainer(Trainer trainer)
        {
            _logger.Information("Обновление тренера: {@Trainer}", trainer);
            var existing = _context.Trainers.FirstOrDefault(t => t.Id == trainer.Id);
            if (existing == null) return;

            existing.FullName = trainer.FullName;
            _context.SaveChanges();
            _logger.Information("Тренер Id={Id} обновлён", trainer.Id);
        }

        public void DeleteTrainer(int id)
        {
            _logger.Information("Удаление тренера Id={Id}", id);
            var existing = _context.Trainers.FirstOrDefault(t => t.Id == id);
            if (existing == null) return;

            _context.Trainers.Remove(existing);
            _context.SaveChanges();
            _logger.Information("Тренер Id={Id} удалён", id);
        }
    }
}