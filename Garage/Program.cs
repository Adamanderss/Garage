using Microsoft.Extensions.DependencyInjection;
using Garage.Services.MenuService;

namespace Garage
{
	internal class Program
	{
		static void Main(string[] args)
		{
			// Konfigurera DI
			var services = new ServiceCollection();
			ConfigureServices(services);

			// Bygg ServiceProvider
			var serviceProvider = services.BuildServiceProvider();

			// Kör programmet
			var app = serviceProvider.GetRequiredService<Main>();
			app.Run();
		}

		private static void ConfigureServices(ServiceCollection services)
		{
			// Registrera services
			services.AddSingleton<MenuService>();

			// Registrera Main
			services.AddSingleton<Main>();
		}
	}

	public class Main
	{
		private readonly MenuService _menuService;

		public Main(MenuService menuService)
		{
			_menuService = menuService;
		}

		public void Run()
		{
			_menuService.PrintMainMenu();
		}
	}
}