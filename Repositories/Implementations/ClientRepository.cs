using FitnessClubApp.Data;
using FitnessClubApp.Entities;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace FitnessClubApp.Repositories.Implementations
{
    public class ClientRepository : IClientRepository
    {
        private readonly DataContext _context;
        private readonly ILogger _logger;

        public ClientRepository(DataContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public IEnumerable<Client> ReadClients()
        {
            _logger.Information("Чтение списка клиентов");
            return _context.Clients.AsNoTracking().ToList();
        }

        public Client ReadClientById(int id)
        {
            _logger.Information("Поиск клиента по Id={Id}", id);
            return _context.Clients.FirstOrDefault(c => c.Id == id)
                ?? throw new KeyNotFoundException($"Клиент с Id={id} не найден.");
        }

        public void CreateClient(Client client)
        {
            _logger.Information("Создание клиента: {@Client}", client);
            _context.Clients.Add(client);
            _context.SaveChanges();
            _logger.Information("Клиент создан с Id={Id}", client.Id);
        }

        public void UpdateClient(Client client)
        {
            _logger.Information("Обновление клиента: {@Client}", client);
            var existing = _context.Clients.FirstOrDefault(c => c.Id == client.Id);
            if (existing == null) return;

            existing.FullName = client.FullName;
            _context.SaveChanges();
            _logger.Information("Клиент Id={Id} обновлён", client.Id);
        }

        public void DeleteClient(int id)
        {
            _logger.Information("Удаление клиента Id={Id}", id);
            var existing = _context.Clients.FirstOrDefault(c => c.Id == id);
            if (existing == null) return;

            _context.Clients.Remove(existing);
            _context.SaveChanges();
            _logger.Information("Клиент Id={Id} удалён", id);
        }
    }
}