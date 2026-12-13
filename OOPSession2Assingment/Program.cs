using OOPSession2Assingment.Classes;

namespace OOPSession2Assingment
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Question 1

            //overloading is making a method with the same name but just different parameters, either different data types, or different number of parameters
            // the methods have different implementations

            //overriding is changing the implementation of a method that is inherited 


            //b) the main difference is when the method call is resolved,
            //static binding happens with method overloading, the compliler calls methods

            //dynamic binding the methods executes is determined at runtime, happens using virtual and override 
            #endregion

            #region Question 2

            //a) sealed keyword is used when we don't want any class to inherit from that class 

            //b) sealed class means no classes can inherit from it, sealed methods mean that the method can't be overridden by any 
            // inherited class

            //c) no it can't. 
            #endregion

            Driver driver = new Driver();
            DeliveryCenter deliveryCenter = new DeliveryCenter();

            deliveryCenter.Driver = driver;

            StandardShipment standardShipment = new StandardShipment()
            {
                DeliveryFee = 12,
                Description = "descriptions for standard",
                Destination = new DeliveryAddress(),
                TrackingCode = "Tracking for standard ",
                Weight = 12

            };

            ExpressShipment expressShipment = new ExpressShipment()
            {
                DeliveryFee = 12,
                Description = "descriptions for express",
                Destination = new DeliveryAddress(),
                TrackingCode = "Tracking for express ",
                Weight = 20,
                ExtreFee = 12

            };

            InternationalShipment internationalShipment = new InternationalShipment()
            {
                DeliveryFee = 52,
                Description = "descriptions for international",
                Destination = new DeliveryAddress(),
                TrackingCode = "Tracking for international ",
                Weight = 20,
                CustomsFees = 33,
                DestinationCountry = "country"

            };
            deliveryCenter.AddShipment(standardShipment);
            deliveryCenter.AddShipment(expressShipment);
            deliveryCenter.AddShipment(internationalShipment);

            deliveryCenter.PrintAllShipments();
            Console.WriteLine("----------------helper-------------------");
            DeliveryHelper delivery = new DeliveryHelper();

            DeliveryHelper.PrintShipmentDetails(expressShipment);
            Console.WriteLine();
            DeliveryHelper.PrintShipmentDetails(internationalShipment);
            Console.WriteLine();
            DeliveryHelper.PrintShipmentDetails(standardShipment);
            Console.WriteLine();
            standardShipment.UpdateWeight(12);
            Console.WriteLine(standardShipment.Weight);

            expressShipment.UpdateWeight(12,11);

            Console.WriteLine(expressShipment.Weight);

            Shipment[] shipments = new Shipment[] {
                standardShipment,
                expressShipment,
                internationalShipment };
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("-----------------loop--------------");
            foreach (Shipment shipment in shipments)

            {
                Console.WriteLine();
                shipment.PrintShipment();
                Console.WriteLine();
            }


            //if we try to override a sealed method, it won't be possible, or if we try to inherit from a sealed class



        }
    }
}
