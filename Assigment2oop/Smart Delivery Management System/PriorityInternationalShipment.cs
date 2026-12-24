using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment2oop.Smart_Delivery_Management_System
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, double weight, double deliveryFees, DeliveryAddress destination, string destinationCountry, double customFee) 
            : base(trackingCode, description, weight, deliveryFees, destination, destinationCountry, customFee)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            base.GenerateCustomsReport();
        }
    }
}
