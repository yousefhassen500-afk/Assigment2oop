using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Assigment2oop.Smart_Delivery_Management_System
{
    internal class DeliveryCenter
    {

        public Driver driver  { get; set; }
        private string centerName;
        public string CenterName { get { return centerName; } 
            
            set {

                if (!string.IsNullOrWhiteSpace(value))
                {
                    centerName = value;
                }

            } }
        private Shipment[] shipments;

        public DeliveryCenter()
        {
            shipments = new Shipment[20];
        }
    
        public Shipment this[int index]
        {
            get
            {
                if (shipments is not null && index >= 0 && index < 10)
                {
                    return shipments[index];
                }
                else
                    return default;


            }

            set
            {
                if (shipments is not null && index >= 0 && index < 10)
                {
                    shipments[index] = value;  
                }


            }
        }
    
        public Shipment this[string trackingcode]
        {
            get
            {
                if (shipments is not null && !string.IsNullOrWhiteSpace(trackingcode))
                {
                    for (int i = 0; i < shipments.Length; i++)
                    {
                        if (shipments[i] is not null && shipments[i].TrackingCode.ToLower() == trackingcode.ToLower())
                        {
                            return shipments[i];
                        }
                    }
                }
                return default;

            }


        }

        public bool AddShipment(Shipment shipment)
        {

                
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] is null)
                {

                    shipments[i] = shipment;
                    return true;

                }

            }
            return false;


        }


        public bool RemoveShipment( String trackingcode)
        {


            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] is not  null && shipments[i].TrackingCode ==  trackingcode)
                {

                    shipments[i] = null;
                    return true;

                }

            }
            return false;


        }


        public void PrintAllShipments()
        {
            if (shipments is null)
                return;

            foreach (Shipment shipment in shipments)
            {

                if (shipment is not null)
                {
                    Console.WriteLine(shipment.PrintShipment());
                }
            }
            }



    }
}
