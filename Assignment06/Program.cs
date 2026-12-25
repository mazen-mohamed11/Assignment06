using System;

namespace Assignment06
{
    class Program
    {
        static void Main(string[] args)
        {
            #region
            //Part 01
            //Q1
            //(a)
            // class => reference type - heap - support inheritance - default constructor provided if none defined - can be null.
            // struct => value type - stack - not support inheritance - default constructor always exists - cannot be null.
            //(b)
            // because classes support inheritance ,allow multiple variables to share the same object (by reference) and avoid copying large amounts of data or repeat data over the project so they more flexible for complex objects and complex data.
            #endregion
            #region
            //Q2
            //(a) class Shipment
            //(b) class ExpressShipment 
            //(c) TrackingCode
            //(d) because inheritance avoid repeating the properties again and easy maintenance if we need to fix something we fix it in the parent and it be fixed in all childs also better organization
            #endregion
            //Part 02 
            DeliveryCenter center01 = new DeliveryCenter();
            Console.Write("Enter Your Delivery Center Name: ");
            center01.centerName = Console.ReadLine();

            Console.Write("Enter Tracking Code: ");
            string standardTrackingCode = Console.ReadLine();

            Console.Write("Enter Description: ");
            string standardDescription = Console.ReadLine();

            Console.Write("Enter Weight: ");
            double standardWeight = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter DeliveryFee: ");
            decimal standardDeliveryFee = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Enter City: ");
            string standardCity = Console.ReadLine();

            Console.Write("Enter Street: ");
            string standardStreet = Console.ReadLine();

            Console.Write("Enter The Building Number: ");
            int standardBuildingNumber = Convert.ToInt32(Console.ReadLine());

            DeliveryAddress standardAddress = new DeliveryAddress(standardCity, standardStreet, standardBuildingNumber);

            StandardShipment standard01 = new StandardShipment(standardTrackingCode, standardDescription, standardWeight, standardDeliveryFee, standardAddress);





            Console.Write("Enter Tracking Code: ");
            string expressTrackingCode = Console.ReadLine();

            Console.Write("Enter Description: ");
            string expressDescription = Console.ReadLine();

            Console.Write("Enter Weight: ");
            double expressWeight = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter Delivery Fee: ");
            decimal expressDeliveryFee = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Enter City: ");
            string expressCity = Console.ReadLine();

            Console.Write("Enter Street: ");
            string expressStreet = Console.ReadLine();

            Console.Write("Enter Building Number: ");
            int expressBuildingNumber = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Extra Fee: ");
            decimal extraFee = Convert.ToDecimal(Console.ReadLine());

            DeliveryAddress expressAddress = new DeliveryAddress(expressCity,expressStreet,expressBuildingNumber);

            ExpressShipment express01 = new ExpressShipment(expressTrackingCode, expressDescription, expressWeight, expressDeliveryFee, expressAddress, extraFee);




            Console.Write("Enter TrackingCode: ");
            string internationalTrackingCode = Console.ReadLine();

            Console.Write("Enter Description: ");
            string internationalDescription = Console.ReadLine();

            Console.Write("Enter Weight: ");
            double internationalWeight = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter DeliveryFee: ");
            decimal internationalDeliveryFee = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Enter City: ");
            string internationalCity = Console.ReadLine();

            Console.Write("Enter Street: ");
            string internationalStreet = Console.ReadLine();

            Console.Write("Enter BuildingNumber: ");
            int internationalBuildingNumber = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Destination Country:");
            string destinationCountry = Console.ReadLine();

            Console.Write("Enter CustomsFee: ");
            decimal customsFee = Convert.ToDecimal(Console.ReadLine());

            DeliveryAddress internationalAddress = new DeliveryAddress(internationalCity, internationalStreet, internationalBuildingNumber);

            InternationalShipment international01 = new InternationalShipment(internationalTrackingCode, internationalDescription, internationalWeight, internationalDeliveryFee, internationalAddress, destinationCountry, customsFee);


            center01.AddShipment(standard01);
            center01.AddShipment(express01);
            center01.AddShipment(international01);


            Console.WriteLine($"CenterName: {center01.centerName}");
            Console.WriteLine("All Shipments: ");
            center01.PrintAllShipments();


            Console.WriteLine("Enter Your TrackingCode To Search: ");
            string searchCode = Console.ReadLine();

            Shipment shipment01 = center01[searchCode];
            if (shipment01 != null)
            {
                Console.WriteLine("Shipment Found.");
                shipment01.PrintShipment();
            }
            else
                Console.WriteLine("Shipment Not Found.");



            Console.WriteLine("Enter TrackingCode To Remove: ");
            string removeCode = Console.ReadLine();

            bool isRemoved = center01.RemoveShipment(removeCode);
            if (isRemoved)
            {
                Console.WriteLine("Shipment Removed Successfully");
            }
            else
                Console.WriteLine("Shipment Not Found");



            Console.WriteLine("Remaining Shipments:");
            center01.PrintAllShipments();

         
        }
    }
}
