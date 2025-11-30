using Garage.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Garage.Models
{
	public class Garage<T> : IEnumerable<T> where T : IVehicle
	{
		public int Capacity { get; private set; }
		public T[] Vehicles { get; private set; }

		public Garage(int capacity)
		{
			Capacity = capacity;
			Vehicles = new T[capacity];
		}

		public void Add(T vehicle)
		{
			for (int i = 0; i < Capacity; i++)
			{
				if (Vehicles[i] == null)
				{
					Vehicles[i] = vehicle;
					return;
				}
			}
			throw new InvalidOperationException("Garage is full.");
		}

		public bool Remove(string regNumber)
		{
			regNumber = regNumber?.ToUpper();
			for (int i = 0; i < Capacity; i++)
			{
				if (Vehicles[i] != null &&
					Vehicles[i].RegistrationNumber != null &&
					Vehicles[i].RegistrationNumber.Equals(regNumber, StringComparison.OrdinalIgnoreCase))
				{
					Vehicles[i] = Vehicles[Count() - 1];
					Vehicles[Count() - 1] = default;
					return true;
				}
			}
			return false;
		}

		public T Find(string regNumber)
		{
			regNumber = regNumber?.ToUpper();
			return Vehicles.FirstOrDefault(v => v != null &&
												v.RegistrationNumber != null &&
												v.RegistrationNumber.Equals(regNumber, StringComparison.OrdinalIgnoreCase));
		}

		public IEnumerable<T> Search(string color = null,
									 int? numberOfWheels = null,
									 string fuelType = null,
									 int? numberOfSeats = null,
									 Type vehicleType = null)
		{
			var query = Vehicles.Where(v => v != null);

			if (!string.IsNullOrWhiteSpace(color))
				query = query.Where(v => !string.IsNullOrWhiteSpace(v.Color) &&
										 v.Color.Equals(color, StringComparison.OrdinalIgnoreCase));

			if (numberOfWheels.HasValue)
				query = query.Where(v => v.NumberOfWheels == numberOfWheels.Value);

			if (!string.IsNullOrWhiteSpace(fuelType))
				query = query.Where(v => !string.IsNullOrWhiteSpace(v.FuelType) &&
										 v.FuelType.Equals(fuelType, StringComparison.OrdinalIgnoreCase));

			if (numberOfSeats.HasValue)
				query = query.Where(v => v.NumberOfSeats == numberOfSeats.Value);

			if (vehicleType != null)
				query = query.Where(v => v.GetType() == vehicleType);

			return query;
		}

		public int Count() => Vehicles.Count(v => v != null);

		public Dictionary<string, int> CountByType()
		{
			var result = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
			foreach (var v in Vehicles.Where(v => v != null))
			{
				var key = v.GetType().Name;
				if (!result.ContainsKey(key))
					result[key] = 0;
				result[key]++;
			}
			return result;
		}

		public IEnumerator<T> GetEnumerator()
		{
			foreach (var v in Vehicles)
			{
				if (v != null)
					yield return v;
			}
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}
	}
}
