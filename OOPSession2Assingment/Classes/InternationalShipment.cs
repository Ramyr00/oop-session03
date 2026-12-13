using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSession2Assingment.Classes
{
    internal class InternationalShipment:Shipment
    {
        string _destinationCountry;

        private decimal _customsFees;

        public string DestinationCountry { 
            get { return _destinationCountry; }
            set {
                if (string.IsNullOrWhiteSpace(value))
                    value = "any random destination";
                _destinationCountry = value;
            }
        }

        public decimal CustomsFees
        {
            get { return _customsFees; }
            set { _customsFees = value >= 0 ? value : 0; }
        }
        public override decimal EstimatedCost {
            get { return base.DeliveryFee+(base.Weight*5)+CustomsFees; }


        }
        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal customsFees, string destinationCountry)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
            DestinationCountry = destinationCountry;
            CustomsFees = customsFees;

        }
        public InternationalShipment(): this("", "",0,0,new DeliveryAddress(),0,"")
        {

        }
        public virtual decimal GenerateCustomsReport()
        {
            return CustomsFees;
        }
        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"international shipment customs fees: {CustomsFees} , destination country : {DestinationCountry}, estimated cost : {EstimatedCost}");
        }

    }
}
