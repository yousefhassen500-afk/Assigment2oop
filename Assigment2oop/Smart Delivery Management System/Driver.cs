using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Assigment2oop.Smart_Delivery_Management_System
{
    internal class Driver
    {

        private double driverId;
        private string driverName;
        private string phoneNumber;

     

        public double DriverId
        {
            get
            {
                return driverId;

            }
            set
            {

                if (value > 0)
                {
                    driverId = value;

                }
                else throw new ArgumentException("wirght  can't be zero or less");

            }
        }
        public string DriverName
        {
            get
            {

                return driverName;
            }



            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    driverName = value;
                }


            }
        }
        public string PhoneNumber
        {
            get => phoneNumber;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Phone number cannot be empty.", nameof(value));

                string cleaned = value.Trim();

                // مثال: أرقام دولية E.164 مثل +201012345678 أو محلية 10-15 رقم
                if (!Regex.IsMatch(cleaned, @"^\+?\d{8,15}$"))
                    throw new ArgumentException("Invalid phone number format.", nameof(value));

                phoneNumber = cleaned;
            }
        }

        public Driver(double driverId, string driverName, string phoneNumber)
        {
            DriverId = driverId;
            DriverName = driverName;
            PhoneNumber = phoneNumber;
        }
    }
}
