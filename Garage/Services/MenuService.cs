
using Garage.Handlers;
using Garage.Interfaces;
using Garage.Models;
using System.Net.Http.Headers;
using System.Transactions;

namespace Garage.Services.MenuService
{
	public class MenuService
	{
		private GarageHandler _garageHandler = new GarageHandler();

		// Huvudmeny
		public void PrintMainMenu()
		{
			var isRunning = true;

			while (isRunning)
			{
				Console.Clear();
				PrintHeader();

				Console.WriteLine("1. Create garage");
				Console.WriteLine("2. List all vehicles");
				Console.WriteLine("3. Add vehicle");
				Console.WriteLine("4. Remove vehicle");
				Console.WriteLine("5. Find vehicle by registration number");
				Console.WriteLine("6. Search vehicles by properties");
				Console.WriteLine("0. Exit");

				Console.WriteLine("-------------------------------");
				Console.Write("Choose an option: ");

				var input = Console.ReadLine();

				switch (input)
				{
					case "0":
						Environment.Exit(0);
						break;
					case "1":
						CreateGarage();
						break;
					case "2":
						ListAllVehicles();
						break;
					case "3":
						AddVehicle();
						break;
					case "4":
						RemoveVehicle();
						break;
					case "5":
						FindVehicleMenu();
						break;
					case "6":
						SearchVehiclesMenu();
						break;
					default:
						break;
				}
			}
		}

		private void SearchVehiclesMenu()
		{
			var allVehicles = _garageHandler.GetAllVehicles();
			if (allVehicles == null)
			{
				Console.WriteLine("The garage is empty.");
				PrintReturnMessage();
				return;
			}
				Console.Clear();
			PrintHeader();

			Console.WriteLine("Leave fields empty to ignore that filter.");
			Console.WriteLine();

			Console.Write("Color: ");
			var color = Console.ReadLine();
			color = string.IsNullOrWhiteSpace(color) ? null : color;

			Console.Write("Number of wheels: ");
			int? wheels = null;
			if (int.TryParse(Console.ReadLine(), out int w))
				wheels = w;

			Console.Write("Fuel type: ");
			var fuel = Console.ReadLine();
			fuel = string.IsNullOrWhiteSpace(fuel) ? null : fuel;

			Console.Write("Number of seats: ");
			int? seats = null;
			if (int.TryParse(Console.ReadLine(), out int s))
				seats = s;

			Console.WriteLine("\nSelect vehicle type (optional):");
			Console.WriteLine("1. Any");
			Console.WriteLine("2. Car");
			Console.WriteLine("3. Motorcycle");
			Console.WriteLine("4. Bus");
			Console.WriteLine("5. Boat");
			Console.WriteLine("6. Airplane");

			Type typeFilter = null;
			var typeInput = Console.ReadLine();

			switch (typeInput)
			{
				case "2": typeFilter = typeof(Car); break;
				case "3": typeFilter = typeof(Motorcycle); break;
				case "4": typeFilter = typeof(Bus); break;
				case "5": typeFilter = typeof(Boat); break;
				case "6": typeFilter = typeof(Airplane); break;
			}

			var results = _garageHandler.SearchVehicles(
				color: color,
				numberOfWheels: wheels,
				fuelType: fuel,
				numberOfSeats: seats,
				vehicleType: typeFilter
			);

			Console.Clear();
			PrintHeader();

			if (!results.Any())
			{
				Console.WriteLine("No vehicles matched your search.");
				PrintReturnMessage();
				return;
			}

			Console.WriteLine("Matching vehicles:\n");

			foreach (var vehicle in results)
			{
				Console.WriteLine($"{vehicle.GetType().Name}");

				foreach (var prop in vehicle.GetType().GetProperties())
				{
					Console.WriteLine($"{prop.Name}: {prop.GetValue(vehicle)}");
				}

				Console.WriteLine("-----------------------");
			}

			PrintReturnMessage();
		}


		private void FindVehicleMenu()
		{
			Console.Clear();
			PrintHeader();

			Console.Write("Enter registration number to search: ");
			var input = Console.ReadLine().ToUpper();

			var vehicle = _garageHandler.FindVehicle(input);

			if (vehicle == null)
			{
				Console.WriteLine("No vehicle found with that registration number.");
				PrintReturnMessage();
				return;
			}

			Console.WriteLine($"\nVehicle found: {vehicle.GetType().Name}\n");

			// Skriv ut alla properties
			foreach (var prop in vehicle.GetType().GetProperties())
			{
				Console.WriteLine($"{prop.Name}: {prop.GetValue(vehicle)}");
			}

			PrintReturnMessage();
		}


		private void CreateGarage()
		{
			Console.WriteLine("How many parking spaces would you like for the garage?");
			var isNumber = int.TryParse(Console.ReadLine(), out int input);

			// Sätt Capacity för garaget
			_garageHandler.CreateGarage(input);

			Console.WriteLine($"A new garage has been created, containing {input} parking spaces.");
			PrintReturnMessage();
		}

		private void ListAllVehicles()
		{
			var allVehicles = _garageHandler.GetAllVehicles();
			if (allVehicles != null && allVehicles.Any())
			{
				foreach (var vehicle in allVehicles)
				{
					Console.WriteLine($"{vehicle.GetType().Name}\n");

					foreach (var property in vehicle.GetType().GetProperties())
					{
						Console.WriteLine($"{property.Name}: {property.GetValue(vehicle)}");
					}
				}
			}
			else
			{
				Console.WriteLine("The garage is empty.");
			}

			PrintReturnMessage();
		}

		private void AddVehicle()
		{
			var vehicle = new Vehicle();
			Console.WriteLine("What type of vehicle would you like to add?");
			Console.WriteLine($"{Car.Id}. {Car.Name}");
			Console.WriteLine($"{Motorcycle.Id}. {Motorcycle.Name}");
			Console.WriteLine($"{Bus.Id}. {Bus.Name}");
			Console.WriteLine($"{Boat.Id}. {Boat.Name}");
			Console.WriteLine($"{Airplane.Id}. {Airplane.Name}");

			var isNumber = int.TryParse(Console.ReadLine(), out int input);

			if (input == Car.Id)
			{
				var car = new Car();
				Console.WriteLine("Does the car have a trunk?");
				Console.WriteLine("1. Yes");
				Console.WriteLine("2. No");

				var trunkInputIsNumber = int.TryParse(Console.ReadLine(), out int trunkInput);

				switch (trunkInput)
				{
					case 1:
						car.HasTrunk = true;
						break;
					case 2:
						car.HasTrunk = false;
						break;
					default:
						break;
				}

				vehicle = AskForGenericProperties(car);
			}

			if (input == Motorcycle.Id)
			{
				var motorcycle = new Motorcycle();
				Console.WriteLine("Is the motorcycle license required?");
				Console.WriteLine("1. Yes");
				Console.WriteLine("2. No");

				var licenseInputIsNumber = int.TryParse(Console.ReadLine(), out int licenseInput);

				switch (licenseInput)
				{
					case 1:
						motorcycle.IsMotorcycleLicenseRequired = true;
						break;
					case 2:
						motorcycle.IsMotorcycleLicenseRequired = false;
						break;
					default:
						break;
				}

				vehicle = AskForGenericProperties(motorcycle);
			}

			if (input == Bus.Id)
			{
				var bus = new Bus();
				var isRunning = true;

				while (isRunning)
				{
					Console.WriteLine("What is the bus's passenger capacity?");
					var capacityInputIsNumber = int.TryParse(Console.ReadLine(), out int capacityInput);

					if (capacityInputIsNumber)
					{
						bus.PassengerCapacity = capacityInput;
						isRunning = false;
					}
					else
					{
						Console.WriteLine("Enter a number.");
						continue;
					}
				}

				vehicle = AskForGenericProperties(bus);
			}

			if (input == Boat.Id)
			{
				var boat = new Boat();
				var isRunning = true;

				while (isRunning)
				{
					Console.WriteLine("What is the boat's bouancy?");
					var buoancyInputIsNumber = int.TryParse(Console.ReadLine(), out int buoancyInput);

					if (buoancyInputIsNumber)
					{
						boat.Buoyancy = buoancyInput;
						isRunning = false;
					}
					else
					{
						Console.WriteLine("Enter a number.");
						continue;
					}
				}

				vehicle = AskForGenericProperties(boat);
			}

			if (input == Airplane.Id)
			{
				var airplane = new Airplane();
				var isRunning = true;

				while (isRunning)
				{
					Console.WriteLine("How many engines does the airplane have?");
					var numberOfEnginesInputIsNumber = int.TryParse(Console.ReadLine(), out int numberOfEnginesInput);

					if (numberOfEnginesInputIsNumber)
					{
						airplane.NumberOfEngines = numberOfEnginesInput;
						isRunning = false;
					}
					else
					{
						Console.WriteLine("Enter a number.");
						continue;
					}
				}

				vehicle = AskForGenericProperties(airplane);
			}

			Console.WriteLine($"The {vehicle.GetType().Name} has been added to the garage.");
			_garageHandler.AddVehicle(vehicle);
			PrintReturnMessage();
		}

		private Vehicle AskForGenericProperties(Vehicle vehicle)
		{
			Console.Write("Registration number: ");
			vehicle.RegistrationNumber = Console.ReadLine().ToUpper();

			Console.Write("Color: ");
			vehicle.Color = Console.ReadLine();

			Console.Write("Fuel type: ");
			vehicle.FuelType = Console.ReadLine();

			var isRunning = true;

			while (isRunning)
			{
				Console.Write("Number of wheels: ");
				var numberOfWheelsInputIsNumber = int.TryParse(Console.ReadLine(), out int numberOfWheelsInput);

				if (numberOfWheelsInputIsNumber)
				{
					vehicle.NumberOfWheels = numberOfWheelsInput;
					isRunning = false;
				}
				else
				{
					Console.WriteLine("Enter a number.");
					continue;
				}
			}

			isRunning = true;

			while (isRunning)
			{
				Console.Write("Number of seats: ");
				var numberOfSeatsInputIsNumber = int.TryParse(Console.ReadLine(), out int numberOfSeats);

				if (numberOfSeatsInputIsNumber)
				{
					vehicle.NumberOfSeats = numberOfSeats;
					isRunning = false;
				}
				else
				{
					Console.WriteLine("Enter a number.");
					continue;
				}
			}

			return vehicle;
		}

		public void RemoveVehicle()
		{
			Console.Clear();
			PrintHeader();

			Console.Write("Enter the registration number of the vehicle to remove: ");
			var regNumber = Console.ReadLine().ToUpper();

			var success = _garageHandler.RemoveVehicle(regNumber);

			if (success)
			{
				Console.WriteLine($"\nVehicle with registration number {regNumber} has been removed.");
			}
			else
			{
				Console.WriteLine($"\nNo vehicle was found with registration number {regNumber}.");
			}

			PrintReturnMessage();
		}



		public void PrintReturnMessage()
		{
			Console.WriteLine($"\nPress any key to return to menu");
			Console.ReadKey();
			Console.Clear();
		}

		public void PrintHeader()
		{
			Console.WriteLine("========== GARAGE ==========");
			Console.WriteLine("");
		}
	}
}