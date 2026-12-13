using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSession2Assingment.Classes
{
    public class Shipment
    {
        public string TrackingCode { get; set; }
        public string Description { get; set; }
        public decimal Weight { get; set; }
        public decimal DeliveryFee { get; set; }
        public DeliveryAddress Destination{ get; set; }

        public virtual decimal EstimatedCost { 
            get
            {
                return DeliveryFee + (Weight * 5);
            }
        }
        public void UpdateDeliveryFee(decimal newFee)
        {
            DeliveryFee =newFee>0 ? newFee:DeliveryFee;

        }
        public virtual void PrintShipment()
        {
            Console.WriteLine($"tracking code : {TrackingCode},description :  {Description}, weight : {Weight}");
        }

        public void UpdateWeight(decimal newWeight)
        {
            this.Weight = newWeight;

        }
        public void UpdateWeight(decimal newWeight,decimal Packing)
        {
            this.Weight = newWeight+Packing;
        }


        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination ?? new DeliveryAddress();


        }
        public Shipment()
        {
            TrackingCode = "";
            Description = "";
            Weight= 0;
            DeliveryFee = 0;
            Destination = new DeliveryAddress();
        }



    }
}
