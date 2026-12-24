using Assigment2oop.Smart_Delivery_Management_System;

namespace Assigment2oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            #region Assigmnet 1

            //DeliveryCenter deliveryCenter = new DeliveryCenter();

            //int numberofshipments = ReadInt("Enter number of shipments ");
            //for (int i = 0; i < numberofshipments; i++)
            //{
            //    Console.WriteLine($" Enter shipment {i+1} data :");

            //    string trackingcode = ReadString("Enter TrackingCode");
            //    string Description = ReadString("Enter Description");
            //    double weight = ReadDouble("Enter Weight");
            //    double deliveryfee = ReadDouble("Enter Delivery Fee");
            //    string city = ReadString("Enter City");
            //    string street = ReadString("Enter Street");
            //    int buildingnumber = ReadInt("Enter Building Number");
            //    DeliveryAddress deliveryAddress = new DeliveryAddress(city,street,buildingnumber);

            //    Shipment shipment = new Shipment(trackingcode,Description,weight,deliveryfee,deliveryAddress);

            //    if (deliveryCenter.AddShipment(shipment))
            //    {
            //        Console.WriteLine("Shipment Added Succesfully");
            //    }
            //    else
            //    {
            //        Console.WriteLine("Center is Full");
            //    }

            //}

            //Console.WriteLine("============================");

            //for (int i = 0; i < numberofshipments; i++)
            //{
            //    Shipment shipment = deliveryCenter[i];
            //    if (shipment is not null)
            //    {
            //        Console.WriteLine(shipment.PrintShipment());
            //    }
            //}
            //Console.WriteLine("================================");

            //string trackingcodetosearch = ReadString("EnterrackingCodetosearch : ");
            //Shipment shipmwnttoreceive = deliveryCenter[trackingcodetosearch];
            //if (shipmwnttoreceive is not null)
            //{
            //    Console.WriteLine($"Shipment Found   {shipmwnttoreceive.TrackingCode}  -- {shipmwnttoreceive.Description}");
            //}
            //else
            //    Console.WriteLine("Shipment Not Found");

            #endregion

            #region Assigment 2
            //DeliveryCenter deliveryCenter = new DeliveryCenter();

            //deliveryCenter.CenterName = ReadString("Enter Center Name");
            //int deliveryCount = ReadInt("Enter Number of Shipments");

            //Console.WriteLine("Standard Shipment");

            //string trackingcode = ReadString("Enter TrackingCode");
            //string Description = ReadString("Enter Description");
            //double weight = ReadDouble("Enter Weight");
            //double deliveryfee = ReadDouble("Enter Delivery Fee");
            //string city = ReadString("Enter City");
            //string street = ReadString("Enter Street");
            //int buildingnumber = ReadInt("Enter Building Number");
            //DeliveryAddress destination = new DeliveryAddress(city, street, buildingnumber);

            //StandardShipment standardShipment =new StandardShipment(trackingcode,Description,weight,deliveryfee,destination);
            //deliveryCenter.AddShipment(standardShipment);
            //Console.WriteLine("===================================");

            //Console.WriteLine("Express Shipment");

            //string trackingcode1 = ReadString("Enter TrackingCode");
            //string Description1 = ReadString("Enter Description");
            //double weight1 = ReadDouble("Enter Weight");
            //double deliveryfee1 = ReadDouble("Enter Delivery Fee");
            //string city1 = ReadString("Enter City");
            //string street1 = ReadString("Enter Street");
            //int buildingnumber1 = ReadInt("Enter Building Number");
            //double Extrafee = ReadInt("Enter Extra Fees ");

            //DeliveryAddress destination1 = new DeliveryAddress(city1, street1, buildingnumber1);
            //ExpressShipment expressShipment = new ExpressShipment(trackingcode1,Description1,weight1,deliveryfee1,destination1,Extrafee);

            //deliveryCenter.AddShipment(expressShipment);

            //Console.WriteLine("============================");


            //Console.WriteLine("International  Shipment");

            //string trackingcode3 = ReadString("Enter TrackingCode");
            //string Description3 = ReadString("Enter Description");
            //string DestinationCountery = ReadString("Enter Destination Country");
            //double weight3 = ReadDouble("Enter Weight");
            //double deliveryfee3 = ReadDouble("Enter Delivery Fee");
            //double CustomerFee = ReadDouble("Enter Custom Fee");
            //string city3 = ReadString("Enter City");
            //string street3 = ReadString("Enter Street");
            //int buildingnumber3 = ReadInt("Enter Building Number");

            //DeliveryAddress destination3 = new DeliveryAddress(city3, street3, buildingnumber3);
            //InternationalShipment internationalShipment = new InternationalShipment(trackingcode3,Description3,weight3,deliveryfee3,destination3,DestinationCountery,CustomerFee);


            //deliveryCenter.AddShipment(internationalShipment);

            //Console.WriteLine("================================================");

            //Console.WriteLine($"Center Name :  {deliveryCenter.CenterName}");
            //Console.WriteLine("======================================");
            //for (int i = 0; i < deliveryCount ; i++)
            //{
            //    Shipment shipment = deliveryCenter[i];
            //    if (shipment is not null)
            //    {
            //        Console.WriteLine(shipment.PrintShipment());
            //    }
            //}

            //string trackingcodetoremove = ReadString("Enter Tracking Code To Remove");

            //deliveryCenter.RemoveShipment(trackingcodetoremove);

            //for (int i = 0; i < deliveryCount; i++)
            //{
            //    Shipment shipment = deliveryCenter[i];
            //    if (shipment is not null)
            //    {
            //        Console.WriteLine(shipment.PrintShipment());
            //    }
            //}

            #endregion


            string drivername = ReadString("Enter Driver Name");

            Driver driver = new Driver(1, drivername, "01095593961");

            DeliveryCenter deliveryCenter = new DeliveryCenter();

            deliveryCenter.driver = driver;

            Console.WriteLine("Standard Shipment");

            string trackingcode = ReadString("Enter TrackingCode");
            string Description = ReadString("Enter Description");
            double weight = ReadDouble("Enter Weight");
            double deliveryfee = ReadDouble("Enter Delivery Fee");
            string city = ReadString("Enter City");
            string street = ReadString("Enter Street");
            int buildingnumber = ReadInt("Enter Building Number");
            DeliveryAddress destination = new DeliveryAddress(city, street, buildingnumber);

            StandardShipment standardShipment = new StandardShipment(trackingcode, Description, weight, deliveryfee, destination);
            deliveryCenter.AddShipment(standardShipment);
            Console.WriteLine("===================================");

            Console.WriteLine("Express Shipment");

            string trackingcode1 = ReadString("Enter TrackingCode");
            string Description1 = ReadString("Enter Description");
            double weight1 = ReadDouble("Enter Weight");
            double deliveryfee1 = ReadDouble("Enter Delivery Fee");
            string city1 = ReadString("Enter City");
            string street1 = ReadString("Enter Street");
            int buildingnumber1 = ReadInt("Enter Building Number");
            double Extrafee = ReadInt("Enter Extra Fees ");

            DeliveryAddress destination1 = new DeliveryAddress(city1, street1, buildingnumber1);
            ExpressShipment expressShipment = new ExpressShipment(trackingcode1, Description1, weight1, deliveryfee1, destination1, Extrafee);

            deliveryCenter.AddShipment(expressShipment);

            Console.WriteLine("============================");


            Console.WriteLine("International  Shipment");

            string trackingcode3 = ReadString("Enter TrackingCode");
            string Description3 = ReadString("Enter Description");
            string DestinationCountery = ReadString("Enter Destination Country");
            double weight3 = ReadDouble("Enter Weight");
            double deliveryfee3 = ReadDouble("Enter Delivery Fee");
            double CustomerFee = ReadDouble("Enter Custom Fee");
            string city3 = ReadString("Enter City");
            string street3 = ReadString("Enter Street");
            int buildingnumber3 = ReadInt("Enter Building Number");

            DeliveryAddress destination3 = new DeliveryAddress(city3, street3, buildingnumber3);
            InternationalShipment internationalShipment = new InternationalShipment(trackingcode3, Description3, weight3, deliveryfee3, destination3, DestinationCountery, CustomerFee);


            deliveryCenter.AddShipment(internationalShipment);

            Console.WriteLine("================================================");



            deliveryCenter.PrintAllShipments();

            Console.WriteLine("=============================");

            DeliveryHelper.PrintShipmentDetails(standardShipment);
            Console.WriteLine("=================================");
            DeliveryHelper.PrintShipmentDetails(internationalShipment);
            Console.WriteLine("==================================");
            DeliveryHelper.PrintShipmentDetails(expressShipment);

            Console.WriteLine("============================================");

            

            double weighttoupdate = ReadDouble("Enter Weight To be updated");

            double packingweight = ReadDouble("Enter PAcking Weight");

            Console.WriteLine($"Original weight is {standardShipment.Weight}");

            standardShipment.UpdateWeight(weighttoupdate);


            Console.WriteLine($"Updated Weight is {standardShipment.Weight}");

            standardShipment.UpdateWeight(standardShipment.Weight,packingweight);

            Console.WriteLine($"Updated Weight with Extra Packing {standardShipment.Weight}");

            Console.WriteLine("=========================================");


            Shipment[] shipments = new Shipment[]{
            standardShipment,
            expressShipment,
            internationalShipment

            };

            foreach ( Shipment shipment in shipments)
            {

                Console.WriteLine(shipment.PrintShipment());

            }
        }


        public static double ReadDouble(string msg )
        {

            bool isparsed = true;
            int value = 0;
            do
            {
                Console.WriteLine(msg);
                 isparsed = int.TryParse(Console.ReadLine(), out value);

            } while (!isparsed );
            return value;
        }

        public static int ReadInt(string msg)
        {

            bool isparsed = true;
            int value = 0;
            do
            {
                Console.WriteLine(msg);
                isparsed = int.TryParse(Console.ReadLine(), out value);

            } while (!isparsed );
            return value;
        }

        public static string ReadString (string msg)
        {
            string value = string.Empty;
            do
            {
                Console.WriteLine(msg);
                value = Console.ReadLine();
            }
            while (string.IsNullOrWhiteSpace(value));
            return value;
        }
    
    
    }
}
