using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment2oop.Smart_Delivery_Management_System
{
    internal class Shipment
    {

        private string trackingCode;
        private string description;
        private double weight;
        private double deliveryFees;
        public DeliveryAddress Destination;

        public  virtual  double EstimatedCost { get
            {
                return DeliveryFees + (Weight * 5);
            }
        }
     
        public string TrackingCode
        {

            get
            {
                
                return trackingCode;
            }

            private set
            {

                if (!string.IsNullOrWhiteSpace(value))
                {
                    trackingCode = value;
                }
            }
        }


        public string  Description {

            get
            {

                return description;
            } 
            
            
            
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }


            } 
        
        
        
        }




        public double Weight { 
            get { 
            return weight;

            }
            set {

                if (value > 0)
                {
                    weight = value;

                }
                else throw new ArgumentException("wirght  can't be zero or less");
            
            }
        }
        public double DeliveryFees
        {
            get
            {
                return deliveryFees;

            }
            set
            {

                if (value > 0)
                {
                    deliveryFees = value;

                }

            }
        }


        public Shipment(string trackingCode, string description, double weight, double deliveryFees, DeliveryAddress destination)
        {
            this.trackingCode = trackingCode;
            this.description = description;
            this.Weight = weight;
            this.DeliveryFees = deliveryFees;
            Destination = destination;
        }

        public Shipment(string trackingCode) : this(trackingCode, "UnKnown", 1, 50, default)
        {
            this.trackingCode = trackingCode;
        }

        public void UpdateDeliveryFee(double newFee)
        {
            if (newFee > 0)

                DeliveryFees = newFee;


        }


        public virtual  string PrintShipment()
        {

            return $" Tracking Code : {TrackingCode}  \n Description : {Description} \n  Weight : {Weight} \n  Delivery Fees : {DeliveryFees}\n Estimated Cost {EstimatedCost}\n Delivery Address :{Destination.GetFullAddress()}   "   ;

        }
    
    
        public void UpdateWeight(double newweight)
        {

            if (newweight>0)
            {
                Weight = newweight;
            }

        }


        public void UpdateWeight(double newweight, double extrapackingweight)
        {
            if (newweight >0&& extrapackingweight>0)
            {
                Weight = newweight + extrapackingweight;
            }


        }
    }
}
