using FitnessClubApp.Data;
using FitnessClubApp.Forms;
using FitnessClubApp.Repositories;
using FitnessClubApp.Repositories.Implementations;
using Microsoft.Extensions.Configuration;
using Serilog;
using Unity;
using Unity.Lifetime;

namespace FitnessClubApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(configuration)
                .CreateLogger();

            try
            {
                Log.Information("Запуск приложения FitnessClubApp");
                ApplicationConfiguration.Initialize();
                Application.Run(CreateContainer().Resolve<FormMain>());
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Критическая ошибка при работе приложения");
                throw;
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        private static IUnityContainer CreateContainer()
        {
            var container = new UnityContainer();
            container.RegisterInstance<ILogger>(Log.Logger);
            container.RegisterType<DataContext>(new TransientLifetimeManager());

            container.RegisterType<IClientRepository, ClientRepository>(new TransientLifetimeManager());
            container.RegisterType<ITrainerRepository, TrainerRepository>(new TransientLifetimeManager());
            container.RegisterType<IMembershipTypeRepository, MembershipTypeRepository>(new TransientLifetimeManager());
            container.RegisterType<IClassRepository, ClassRepository>(new TransientLifetimeManager());
            container.RegisterType<IMembershipRepository, MembershipRepository>(new TransientLifetimeManager());
            container.RegisterType<IVisitRepository, VisitRepository>(new TransientLifetimeManager());
            return container;
        }
    }
}