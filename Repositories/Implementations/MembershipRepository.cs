using FitnessClubApp.Data;
using FitnessClubApp.Entities;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace FitnessClubApp.Repositories.Implementations
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly DataContext _context;
        private readonly ILogger _logger;

        public MembershipRepository(DataContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public IEnumerable<Membership> ReadMemberships()
        {
            _logger.Information("Чтение списка оформленных абонементов");
            return _context.Memberships
                .AsNoTracking()
                .Include(m => m.Client)
                .Include(m => m.MembershipType)
                .ToList();
        }

        public void CreateMembership(Membership membership)
        {
            _logger.Information("Оформление абонемента: {@Membership}", membership);
            _context.Memberships.Add(membership);
            _context.SaveChanges();
            _logger.Information("Абонемент оформлен с Id={Id}", membership.Id);
        }
    }
}