using System;
using System.Collections.Generic;
using System.Text;

namespace OOP05
{
    internal class ExpressShipment:Shipment,Iinsurable,Itrackable
    {
        public decimal ExtraFee { get; set; }

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5m) + ExtraFee;

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment\n");
            Console.WriteLine($"Tracking Code : {Trackingcode}");
            Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        public override string GetTrackingStatus() => $"Shipment {Trackingcode} is {trackingStatus}.";

        public decimal CalculateInsurance() => EstimatedCost * 0.08m;

        public override Shipment DeepCopy()
        {
            DeliveryAddress newAddr = new DeliveryAddress(Destination.City, Destination.Street, Destination.ZipCode);
            return new ExpressShipment(Trackingcode, description, Weight, DeliveryFee, newAddr, ExtraFee);
        }
    }
}
