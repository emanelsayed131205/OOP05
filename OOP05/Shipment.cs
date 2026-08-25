using System;
using System.Collections.Generic;
using System.Text;

namespace OOP05
{
        internal abstract partial class Shipment
        {
            private string trackingCode;
            public string Trackingcode
            {
                get => trackingCode;
                private set
                {
                    if (string.IsNullOrEmpty(value)) Console.WriteLine("invalid code");
                    else trackingCode = value;
                }
            }

            private string Description;
            public string description
            {
                get => Description;
                set
                {
                    if (string.IsNullOrEmpty(value)) Console.WriteLine("invalid description");
                    else Description = value;
                }
            }

            private decimal weight;
            public decimal Weight
            {
                get => weight;
                set
                {
                    if (value <= 0) Console.WriteLine("invalid weight");
                    else weight = value;
                }
            }

            private decimal deliveryfee;
            public decimal DeliveryFee
            {
                get => deliveryfee;
                private set
                {
                    if (value <= 0) Console.WriteLine("invalid deliveryfee");
                    else deliveryfee = value;
                }
            }

            public DeliveryAddress Destination { get; set; }

            // Step 4: Static Field
            private static int totalShipmentsCreated;

            // Step 5: Static Constructor
            static Shipment()
            {
                totalShipmentsCreated = 0;
                Console.WriteLine("Shipment System Initialized");
            }

            // Step 6: Static Method
            public static int GetTotalShipmentsCreated()
            {
                return totalShipmentsCreated;
            }

            public abstract decimal EstimatedCost { get; }

            public Shipment(string trackingcode)
            {
                Trackingcode = trackingcode;
                Description = "Unknown";
                Weight = 1;
                DeliveryFee = 50;
                Destination = default;
                totalShipmentsCreated++;
            }

            public Shipment(string Strackingcode, string Sdecription, decimal Sweight, decimal Sdeliveryfee, DeliveryAddress destination)
            {
                Trackingcode = Strackingcode;
                description = Sdecription;
                Weight = Sweight;
                DeliveryFee = Sdeliveryfee;
                Destination = destination;
                totalShipmentsCreated++;
            }

            // Step 1: Reference Assignment Copy
            public Shipment CopyShipment()
            {
                return this;
            }

            // Step 2: Shallow Copy using MemberwiseClone
            public Shipment ShallowCopy()
            {
                return (Shipment)this.MemberwiseClone();
            }

            // Step 3: Deep Copy Abstract Method
            public abstract Shipment DeepCopy();

            #region overload oop3
            public void UpdateWeight(decimal neWweight)
            {
                Weight = neWweight;
            }

            public void UpdateWeight(decimal neWweight, decimal extraPackingWeight)
            {
                Weight = neWweight + extraPackingWeight;
            }
            #endregion

            public void UpdateDeliveryFee(decimal newFee)
            {
                if (newFee > 0)
                    DeliveryFee = newFee;
            }

            public abstract void PrintShipment();
        }
    
}

