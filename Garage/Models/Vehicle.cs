using Garage.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Garage.Models
{
	public class Vehicle : IVehicle
	{
		public string RegistrationNumber { get; set; }
		public string Color { get; set; }
		public int NumberOfWheels { get; set; }
		public string FuelType { get; set; }
		public int NumberOfSeats { get; set; }
		public static int VehicleId { get; set; }
	}

	public class Car : Vehicle
	{
		public static int Id => 1;
		public static string Name => "Car";
		public bool HasTrunk { get; set; }
	}

	public class Motorcycle : Vehicle
	{
		public static int Id => 2;
		public static string Name => "Motorcycle";

		public bool IsMotorcycleLicenseRequired { get; set; }
	}

	public class Bus : Vehicle
	{
		public static int Id => 3;
		public static string Name => "Bus";

		public int PassengerCapacity { get; set; }
	}
	public class Boat : Vehicle
	{
		public static int Id => 4;
		public static string Name => "Boat";

		public double Buoyancy { get; set; }
	}

	public class Airplane : Vehicle
	{
		public static int Id => 5;
		public static string Name => "Airplane";

		public int NumberOfEngines { get; set; }
	}
}
