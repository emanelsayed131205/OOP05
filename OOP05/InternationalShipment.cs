using System;
using System.Collections.Generic;
using System.Text;

namespace OOP05
{
    internal class InternationalShipment:Shipment,Iinsurable,Itrackable
    {
        public string DestinationCountry { get; set; }
        public decimal CustomsFee { get; set; }

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 10m) + CustomsFee;

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment\n");
            Console.WriteLine($"Tracking Code        : {Trackingcode}");
            Console.WriteLine($"Destination Country  : {DestinationCountry}");
            Console.WriteLine($"Estimated Cost       : {EstimatedCost} EGP");
        }

        public override string GetTrackingStatus() => $"Shipment {Trackingcode} is {trackingStatus}.";

        public decimal CalculateInsurance() => EstimatedCost * 0.12m;

        public override Shipment DeepCopy()
        {
            DeliveryAddress newAddr = new DeliveryAddress(Destination.City, Destination.Street, Destination.ZipCode);
            return new InternationalShipment(Trackingcode, description, Weight, DeliveryFee, newAddr, DestinationCountry, CustomsFee);
        }
    }
}
