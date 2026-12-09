namespace OOPPrinciples.VehicleDemo
{
    public class Vehicle
    {
        public string Brand = "";
        public double Speed;

        public void Start()
        {
            Console.WriteLine($"{Brand} is starting.");
        }

        public void Stop()
        {
            Console.WriteLine($"{Brand} has stopped.");
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Vehicle — Brand: {Brand}, Speed: {Speed} km/h");
        }
    }

    public class Car : Vehicle
    {
        public int Seats;

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Type: Car, Seats: {Seats}");
        }
    }

    public class Motorcycle : Vehicle
    {
        public bool HasFairing;

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Type: Motorcycle, Fairing: {HasFairing}");
        }
    }

    public class VehicleShowroom
    {
        private List<Vehicle> vehicles = new List<Vehicle>();

        public void AddVehicle(Vehicle vehicle)
        {
            vehicles.Add(vehicle);
            Console.WriteLine($"Added: {vehicle.Brand}");
        }

        public void RemoveVehicle(Vehicle vehicle)
        {
            if (vehicles.Remove(vehicle))
            {
                Console.WriteLine($"Removed: {vehicle.Brand}");
            }
            else
            {
                Console.WriteLine($"Vehicle not found: {vehicle.Brand}");
            }
        }

        public void ShowAllVehicles()
        {
            Console.WriteLine("--- All vehicles ---");
            foreach (Vehicle vehicle in vehicles)
            {
                vehicle.DisplayInfo();
            }
        }
    }
}
