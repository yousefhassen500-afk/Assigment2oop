using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment2oop.Smart_Delivery_Management_System
{
    internal class StandardShipment : Shipment
    {
        

        public StandardShipment(string trackingCode, string description, double weight, double deliveryFees, DeliveryAddress destination) 
            : base(trackingCode, description, weight, deliveryFees, destination)
        {


        }
    }
}
