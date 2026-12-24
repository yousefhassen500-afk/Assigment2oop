using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment2oop.Smart_Delivery_Management_System
{
    internal class InternationalShipment : Shipment
    {

        private string destinationCountry;
        private double customsFee;

        public  string DestinationCountry { get { 
            
                return destinationCountry;
            } set {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    destinationCountry = value;
                }

            } }
        public double CustomFee { get {
                return customsFee;
            } set {

                if (value>0)
                {
                    customsFee = value;
                }

            } }
        public InternationalShipment(string trackingCode, string description, double weight, double deliveryFees, DeliveryAddress destination,string destinationCountry,double customFee) 
            : base(trackingCode, description, weight, deliveryFees, destination)
        {
            this.DestinationCountry = destinationCountry;
            this.CustomFee = customFee;
        }


        public override double EstimatedCost { get {

                return DeliveryFees + (Weight * 5) + CustomFee;



            }
       
        
      }


        public virtual void  GenerateCustomsReport()
        {


        }

        public override string PrintShipment()
        {
            return $" Tracking Code : {TrackingCode}  \n Description : {Description} \n  Weight : {Weight} \n  Delivery Fees : {DeliveryFees}\n  Destination Country : {DestinationCountry}\n  Custom Fees : {CustomFee} \n Estimated Cost {EstimatedCost}\n Delivery Address :{Destination.GetFullAddress()}   ";

        }
    }
}
