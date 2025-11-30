using Garage.Interfaces;
using Garage.Models;
using System;
using System.Collections.Generic;

namespace Garage.Handlers
{
	public class GarageHandler
	{
		private Garage<IVehicle> _garage;

		public void CreateGarage(int capacity)
		{
			_garage = new Garage<IVehicle>(capacity);
		}

		public bool AddVehicle(IVehicle vehicle)
		{
			try
			{
				_garage.Add(vehicle);
				return true;
			}
			catch
			{
				return false;
			}
		}

		public bool RemoveVehicle(string regNumber)
		{
			return _garage.Remove(regNumber);
		}

		public IVehicle FindVehicle(string regNumber)
		{
			return _garage.Find(regNumber);
		}

		public IEnumerable<IVehicle> GetAllVehicles()
		{
			return _garage?.ToList() ?? new List<IVehicle>();
		}

		public IEnumerable<IVehicle> SearchVehicles(string color = null,
													 int? numberOfWheels = null,
													 string fuelType = null,
													 int? numberOfSeats = null,
													 Type vehicleType = null)
		{
			return _garage?.Search(color, numberOfWheels, fuelType, numberOfSeats, vehicleType) ?? new List<IVehicle>();
		}

	}
}
