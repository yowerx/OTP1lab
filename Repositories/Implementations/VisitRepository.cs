using FitnessClubApp.Data;
using FitnessClubApp.Entities;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace FitnessClubApp.Repositories.Implementations
{
    public class VisitRepository : IVisitRepository
    {
        private readonly DataContext _context;
        private readonly ILogger _logger;

        public VisitRepository(DataContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public IEnumerable<Visit> ReadVisits()
        {
            _logger.Information("Чтение списка посещений");
            return _context.Visits
                .AsNoTracking()
                .Include(m => m.Client)
                .Include(m => m.Class)
                .Include(m => m.Trainer)
                .ToList();
        }

        public void CreateVisit(Visit visit)
        {
            _logger.Information("Регистрация посещения: {@Visit}", visit);
            _context.Visits.Add(visit);
            _context.SaveChanges();
            _logger.Information("Посещение зарегистрировано с Id={Id}", visit.Id);
        }
    }
}