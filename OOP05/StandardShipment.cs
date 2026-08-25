using System;
using System.Collections.Generic;
using System.Text;

namespace OOP05
{
    internal class StandardShipment:Shipment,Itrackable,Iinsurable
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }

    public override decimal EstimatedCost => DeliveryFee + (Weight * 3m);

    public override void PrintShipment()
    {
        Console.WriteLine("Standard Shipment\n");
        Console.WriteLine($"Tracking Code : {Trackingcode}");
        Console.WriteLine($"Description   : {description}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }

    public override string GetTrackingStatus() => $"Shipment {Trackingcode} is {trackingStatus}.";

    public decimal CalculateInsurance() => EstimatedCost * 0.05m;

    // Step 3: Deep Copy Implementation
    public override Shipment DeepCopy()
    {
        DeliveryAddress newAddr = new DeliveryAddress(Destination.City, Destination.Street, Destination.ZipCode);
        return new StandardShipment(Trackingcode, description, Weight, DeliveryFee, newAddr);
    }
}
}
