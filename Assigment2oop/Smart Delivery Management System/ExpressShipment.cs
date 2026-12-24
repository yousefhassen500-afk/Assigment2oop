using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment2oop.Smart_Delivery_Management_System
{
    internal class ExpressShipment : Shipment
    {
        private double extrafee;
        public double ExtraFee { get { 
            return extrafee;
            } 
            set {
                if (value>0)
                {
                    extrafee = value;
                }

            }
        }
        public ExpressShipment(string trackingCode, string description, double weight, double deliveryFees, DeliveryAddress destination,double extrafee) 
            : base(trackingCode, description, weight, deliveryFees, destination)
        {
this.ExtraFee = extrafee;
        }


        
        public override double EstimatedCost { get
            { 
                
                
                return DeliveryFees + (Weight * 5) + ExtraFee  ;
            }
        }

        public override string PrintShipment()
        {
            return $" Tracking Code : {TrackingCode}  \n Description : {Description} \n  Weight : {Weight} \n  Delivery Fees : {DeliveryFees}\n  Extra Fees : {ExtraFee} \n Estimated Cost {EstimatedCost}\n Delivery Address :{Destination.GetFullAddress()}   ";
        }

    }
}
