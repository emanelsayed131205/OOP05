using System;
using System.Collections.Generic;
using System.Text;

namespace OOP05
{
    internal class DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }
        public int ZipCode { get; set; }

        public DeliveryAddress(string city, string street, int zipCode)
        {
            City = city;
            Street = street;
            ZipCode = zipCode;
        }

        public string GetFullAddress()
        {
            return $"{Street}, {City} ({ZipCode})";
        }
    }
}
