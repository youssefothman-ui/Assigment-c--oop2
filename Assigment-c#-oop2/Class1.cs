using System;
using System.Collections.Generic;
using System.Text;



namespace SmartDeliveryManagement
{
    // ==========================================
    // 1. DeliveryAddress STRUCT
    // ==========================================

    public struct DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }

        public DeliveryAddress(string city, string street)
        {
            City = city;
            Street = street;
        }

        public override string ToString()
        {
            return City + ", " + Street;
        }
    }

    // ==========================================
    // 2. Shipment BASE CLASS
    // ==========================================

    public class Shipment
    {
        public string TrackingCode { get; set; }
        public string Description { get; set; }
        public decimal Weight { get; set; }
        public decimal DeliveryFee { get; set; }
        public DeliveryAddress Destination { get; set; }

        // Constructor Overloading

        public Shipment(string trackingCode, string description,
            decimal weight, decimal deliveryFee,
            DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public Shipment(string trackingCode, string description,
            decimal weight, decimal deliveryFee)
            : this(trackingCode, description, weight,
                  deliveryFee, new DeliveryAddress("Unknown", "Unknown"))
        {
        }

        // Virtual Property

        public virtual decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5);
            }
        }

        // Update Delivery Fee

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee < 0)
            {
                throw new ArgumentException("Fee cannot be negative");
            }

            DeliveryFee = newFee;
        }

        // Print Shipment

        public virtual void PrintShipment()
        {
            Console.WriteLine("---------------------------");
            Console.WriteLine("Tracking Code: " + TrackingCode);
            Console.WriteLine("Description: " + Description);
            Console.WriteLine("Weight: " + Weight);
            Console.WriteLine("Delivery Fee: " + DeliveryFee);
            Console.WriteLine("Destination: " + Destination);
            Console.WriteLine("Estimated Cost: " + EstimatedCost);
        }
    }

    // ==========================================
    // 3. StandardShipment CLASS
    // ==========================================

    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description,
            decimal weight, decimal deliveryFee,
            DeliveryAddress destination)
            : base(trackingCode, description, weight,
                  deliveryFee, destination)
        {
        }
    }

    // ==========================================
    // 4. ExpressShipment CLASS
    // ==========================================

    public class ExpressShipment : Shipment
    {
        private decimal extraFee;

        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("ExtraFee cannot be negative");

                extraFee = value;
            }
        }

        public ExpressShipment(string trackingCode, string description,
            decimal weight, decimal deliveryFee,
            DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight,
                  deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + ExtraFee;
            }
        }

        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine("Extra Fee: " + ExtraFee);
        }
    }

    // ==========================================
    // 5. InternationalShipment CLASS
    // ==========================================

    public class InternationalShipment : Shipment
    {
        private string destinationCountry;
        private decimal customsFee;

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Country cannot be empty");

                destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("CustomsFee cannot be negative");

                customsFee = value;
            }
        }

        public InternationalShipment(string trackingCode, string description,
            decimal weight, decimal deliveryFee,
            DeliveryAddress destination,
            string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight,
                  deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }

        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine("Destination Country: " + DestinationCountry);
            Console.WriteLine("Customs Fee: " + CustomsFee);
        }
    }

    // ==========================================
    // 6. DeliveryCenter CLASS
    // ==========================================

    public class DeliveryCenter
    {
        public string CenterName { get; set; }

        private Shipment[] shipments;
        private int count;

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
            shipments = new Shipment[20];
            count = 0;
        }

        // Indexer using integer

        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= count)
                    throw new IndexOutOfRangeException();

                return shipments[index];
            }
        }

        // Indexer using Tracking Code

        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < count; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                        return shipments[i];
                }

                return null;
            }
        }

        // Add Shipment

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null || count >= 20)
                return false;

            shipments[count] = shipment;
            count++;

            return true;
        }

        // Remove Shipment

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < count; i++)
            {
                if (shipments[i].TrackingCode == trackingCode)
                {
                    for (int j = i; j < count - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }

                    shipments[count - 1] = null;
                    count--;

                    return true;
                }
            }

            return false;
        }

        // Print All Shipments

        public void PrintAllShipments()
        {
            Console.WriteLine("\nCenter Name: " + CenterName);

            if (count == 0)
            {
                Console.WriteLine("No shipments available.");
                return;
            }

            for (int i = 0; i < count; i++)
            {
                shipments[i].PrintShipment();
            }
        }
    }
}
