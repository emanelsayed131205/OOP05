using System;
using System.Collections.Generic;
using System.Text;

namespace OOP05
{
    internal abstract partial class Shipment
    {
        protected string trackingStatus = "In Transit";

        public virtual string GetTrackingStatus()
        {
            return trackingStatus;
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            trackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus); // Calling Partial Method
        }

        // Step 10: Partial Method Declaration
        partial void OnTrackingStatusChanged(string newStatus);

        // Step 10: Partial Method Implementation
        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }
    }
}
