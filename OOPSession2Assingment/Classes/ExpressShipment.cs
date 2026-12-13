using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSession2Assingment.Classes
{
    internal class ExpressShipment:Shipment
    {
        private decimal _extraFee;
        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + _extraFee; }
        }
        public decimal ExtreFee {
            get { return _extraFee; }
            set
            {

                if (value < 0)
                    value = 0;
                 _extraFee= value;
            }
        }
        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination,decimal extraFee)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
            ExtreFee = extraFee;


        }
        public ExpressShipment()
        {
            TrackingCode = "";
            Description = "";
            Weight = 0;
            DeliveryFee = 0;
            Destination = new DeliveryAddress();
            ExtreFee = 0;


        }
        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"express shipment{ExtreFee},{EstimatedCost}");
        }

    }
}
