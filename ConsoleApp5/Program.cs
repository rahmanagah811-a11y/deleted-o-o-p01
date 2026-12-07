namespace ConsoleApp5
{
    using System;

    namespace SmartDeliverySystem
    {
        // Q1
        public struct DeliveryAddress
        {
            public string City;
            public string Street;
            public int BuildingNumber;

            public DeliveryAddress(string city, string street, int buildingNumber)
            {
                City = city;
                Street = street;
                BuildingNumber = buildingNumber;
            }

            public string GetFullAddress()
            {
                return $"{BuildingNumber} {Street}, {City}";
            }
        }

        // Theoretical Q1
        // a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
        // DeliveryAddress is a struct, so it is a value type. Copying it creates a completely
        // independent copy of all its data. Modifying the copy changes only the copy,
        // and the original variable stays the same.
        //
        // b) What happens when a Customer variable is copied into another variable and one variable modifies the object?
        // Customer is a class, so it is a reference type. Copying the variable copies only the reference,
        // so both variables point to the same object in memory. If one variable modifies the object,
        // the change is visible through the other variable too.

        // Q2
        public class Shipment
        {
            private string _trackingCode = "Unknown";
            private string _description = "Unknown";
            private double _weight = 1;
            private decimal _deliveryFee = 50;

            public string TrackingCode
            {
                get { return _trackingCode; }
                private set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        _trackingCode = value;
                }
            }

            public string Description
            {
                get { return _description; }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        _description = value;
                }
            }

            public double Weight
            {
                get { return _weight; }
                set
                {
                    if (value > 0)
                        _weight = value;
                }
            }

            public decimal DeliveryFee
            {
                get { return _deliveryFee; }
                private set
                {
                    if (value > 0)
                        _deliveryFee = value;
                }
            }

            public DeliveryAddress Destination { get; set; }

            public decimal EstimatedCost
            {
                get { return DeliveryFee + (decimal)(Weight * 5); }
            }

            // Theoretical Q2
            // a) Identify at least three problems with this design from an encapsulation perspective.
            // 1. All the fields are public, so any code outside the class can read and change them directly.
            // 2. There is no validation, so invalid values can be assigned (negative Weight or DeliveryFee, empty Description).
            // 3. There is no control over access, so a field can't be made read-only or have a private setter.
            // 4. The internal implementation is exposed, so changing it later would break the code that uses the class.
            //
            // b) How can private fields and public properties improve this design?
            // Private fields hide the data, and the public properties become the only way to access it.
            // This allows validation inside the setters, read-only or private-set properties,
            // calculated properties, and changing the internal implementation without affecting
            // the code that uses the class.

            // Q3
            public Shipment(string trackingCode)
                : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 0))
            {
            }

            public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
            {
                TrackingCode = trackingCode;
                Description = description;
                Weight = weight;
                DeliveryFee = deliveryFee;
                Destination = destination;
            }

            // Q4
            public void UpdateDeliveryFee(decimal newFee)
            {
                if (newFee > 0)
                    DeliveryFee = newFee;
            }

            public void PrintShipment()
            {
                Console.WriteLine($"TrackingCode: {TrackingCode}");
                Console.WriteLine($"Description: {Description}");
                Console.WriteLine($"Weight: {Weight} KG");
                Console.WriteLine($"DeliveryFee: {DeliveryFee} EGP");
                Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
                Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            }
        }

        // Q5
        public class DeliveryCenter
        {
            private Shipment[] _shipments = new Shipment[10];

            public bool AddShipment(Shipment shipment)
            {
                for (int i = 0; i < _shipments.Length; i++)
                {
                    if (_shipments[i] == null)
                    {
                        _shipments[i] = shipment;
                        return true;
                    }
                }

                return false;
            }
        }

        internal class Program
        {
            // Q6
            static void Main(string[] args)
            {
                DeliveryCenter center = new DeliveryCenter();

                for (int i = 1; i <= 3; i++)
                {
                    Console.WriteLine($"Enter Shipment {i} Data");

                    Console.Write("TrackingCode: ");
                    string trackingCode = Console.ReadLine();

                    Console.Write("Description: ");
                    string description = Console.ReadLine();

                    Console.Write("Weight: ");
                    double.TryParse(Console.ReadLine(), out double weight);

                    Console.Write("DeliveryFee: ");
                    decimal.TryParse(Console.ReadLine(), out decimal fee);

                    Console.Write("City: ");
                    string city = Console.ReadLine();

                    Console.Write("Street: ");
                    string street = Console.ReadLine();

                    Console.Write("Building Number: ");
                    int.TryParse(Console.ReadLine(), out int buildingNumber);

                    DeliveryAddress address = new DeliveryAddress(city, street, buildingNumber);
                    Shipment shipment = new Shipment(trackingCode, description, weight, fee, address);

                    if (center.AddShipment(shipment))
                        Console.WriteLine("Shipment added successfully.");
                    else
                        Console.WriteLine("Delivery center is full.");

                    Console.WriteLine();
                }

                Console.WriteLine("--- Struct Copy Test ---");
                DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir Street", 15);
                DeliveryAddress copy = original;
                copy.BuildingNumber = 20;
                copy.Street = "Makram Ebeid Street";

                Console.WriteLine($"Original Address: {original.GetFullAddress()}");
                Console.WriteLine($"Copied Address: {copy.GetFullAddress()}");
            }
        }
    }
}
