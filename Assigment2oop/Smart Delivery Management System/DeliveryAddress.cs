using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment2oop.Smart_Delivery_Management_System
{
    internal struct DeliveryAddress
    {
        private string city;

        private string street;

        private int buildingNumber;

        public string City { get; set; }
        public string Street { get; set; }
        public int BuildingNumber
        {
            get {

                return buildingNumber;
            }
            
            set
            {

                if (value>0)
                {
                    buildingNumber = value;
                }

            } }



        public DeliveryAddress(string city, string description, int buildingnumber)
        {
            this.City = city;
            this.Street = description;
            this.BuildingNumber = buildingnumber;
        }

        public string GetFullAddress()
        {

            return $"City : {City} -- Description : {Street} --- Building Number : {BuildingNumber}";
        }

    }
}
