using System;
using System.Collections.Generic;
using System.Text;

namespace OOP05
{
    internal static class ShipmentExtention
    {
        public static string GetSummary(this Shipment shipment)
        {
            string type = shipment.GetType().Name.Replace("Shipment", "");
            return $"{shipment.Trackingcode} | {type} | {shipment.Weight} KG | {shipment.GetTrackingStatus()}";
        }

        public static bool IsDelivered(this Shipment shipment)
        {
            return shipment.GetTrackingStatus().Contains("Delivered");
        }
    }
}
