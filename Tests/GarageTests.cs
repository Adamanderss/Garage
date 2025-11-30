using Moq;
using Garage.Models;
using Garage.Interfaces;

namespace Tests
{
	public class GarageTests
	{
		private IVehicle CreateMockVehicle(string regNumber = "ABC123", string color = "Red", int wheels = 4, int seats = 4, string fuel = "Petrol", Type type = null)
		{
			var mock = new Mock<IVehicle>();
			mock.SetupAllProperties();
			mock.Object.RegistrationNumber = regNumber;
			mock.Object.Color = color;
			mock.Object.NumberOfWheels = wheels;
			mock.Object.NumberOfSeats = seats;
			mock.Object.FuelType = fuel;

			if (type != null && type.IsSubclassOf(typeof(IVehicle)))
			{
				return (IVehicle)Activator.CreateInstance(type);
			}

			return mock.Object;
		}

		[Fact]
		public void Add_ShouldIncreaseCount_WhenSpaceAvailable()
		{
			var garage = new Garage<IVehicle>(2);
			var vehicle = CreateMockVehicle();

			garage.Add(vehicle);

			Assert.Equal(1, garage.Count());
		}

		[Fact]
		public void Add_ShouldThrow_WhenGarageIsFull()
		{
			var garage = new Garage<IVehicle>(1);
			garage.Add(CreateMockVehicle());

			Assert.Throws<InvalidOperationException>(() => garage.Add(CreateMockVehicle("XYZ999")));
		}

		[Fact]
		public void Remove_ShouldReturnTrue_WhenVehicleExists()
		{
			var garage = new Garage<IVehicle>(2);
			var vehicle = CreateMockVehicle("ABC123");
			garage.Add(vehicle);

			var result = garage.Remove("ABC123");

			Assert.True(result);
			Assert.Equal(0, garage.Count());
		}

		[Fact]
		public void Remove_ShouldReturnFalse_WhenVehicleDoesNotExist()
		{
			var garage = new Garage<IVehicle>(2);

			var result = garage.Remove("NOTFOUND");

			Assert.False(result);
		}

		[Fact]
		public void Find_ShouldReturnVehicle_WhenExists()
		{
			var garage = new Garage<IVehicle>(2);
			var vehicle = CreateMockVehicle("ABC123");
			garage.Add(vehicle);

			var found = garage.Find("ABC123");

			Assert.NotNull(found);
			Assert.Equal(vehicle, found);
		}

		[Fact]
		public void Find_ShouldBeCaseInsensitive()
		{
			var garage = new Garage<IVehicle>(2);
			var vehicle = CreateMockVehicle("abc123");
			garage.Add(vehicle);

			var found = garage.Find("ABC123");

			Assert.NotNull(found);
			Assert.Equal(vehicle, found);
		}

		[Fact]
		public void Search_ShouldFilterByColor()
		{
			var garage = new Garage<IVehicle>(3);
			var redCar = CreateMockVehicle("A1", "Red");
			var blueCar = CreateMockVehicle("B2", "Blue");
			garage.Add(redCar);
			garage.Add(blueCar);

			var result = garage.Search(color: "Red");

			Assert.Single(result);
			Assert.Contains(redCar, result);
		}

		[Fact]
		public void Search_ShouldFilterByMultipleProperties()
		{
			var garage = new Garage<IVehicle>(3);
			var vehicle1 = CreateMockVehicle("A1", "Red", 4, 4);
			var vehicle2 = CreateMockVehicle("B2", "Red", 2, 2);
			garage.Add(vehicle1);
			garage.Add(vehicle2);

			var result = garage.Search(color: "Red", numberOfWheels: 4);

			Assert.Single(result);
			Assert.Contains(vehicle1, result);
		}

		[Fact]
		public void CountByType_ShouldReturnCorrectCounts()
		{
			var garage = new Garage<IVehicle>(5);
			garage.Add(CreateMockVehicle("V1"));
			garage.Add(CreateMockVehicle("V2"));

			var counts = garage.CountByType();

			Assert.True(counts.ContainsKey("IVehicle"));
			Assert.Equal(2, counts["IVehicle"]);
		}

		[Fact]
		public void Count_ShouldReturnNumberOfNonNullVehicles()
		{
			var garage = new Garage<IVehicle>(3);
			var vehicle = CreateMockVehicle();
			garage.Add(vehicle);

			Assert.Equal(1, garage.Count());
		}

		[Fact]
		public void Enumerator_ShouldReturnOnlyNonNullVehicles()
		{
			var garage = new Garage<IVehicle>(3);
			var v1 = CreateMockVehicle("V1");
			var v2 = CreateMockVehicle("V2");
			garage.Add(v1);
			garage.Add(v2);

			var list = garage.ToList();

			Assert.Equal(2, list.Count);
			Assert.Contains(v1, list);
			Assert.Contains(v2, list);
		}

		[Fact]
		public void Search_ShouldReturnEmpty_WhenNoMatch()
		{
			var garage = new Garage<IVehicle>(2);
			garage.Add(CreateMockVehicle("V1", "Red"));

			var result = garage.Search(color: "Blue");

			Assert.Empty(result);
		}
	}
}
