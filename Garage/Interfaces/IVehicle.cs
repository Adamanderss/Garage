using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Garage.Interfaces
{
	public interface IVehicle
	{
		public string RegistrationNumber { get; set; }
		public string Color { get; set; }
		public int NumberOfWheels { get; set; }
		public string FuelType { get; set; }
		public int NumberOfSeats { get; set; }
		public static int VehicleId { get; }

	}
}
