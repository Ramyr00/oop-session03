using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSession2Assingment.Classes
{
    internal class StandardShipment:Shipment
    {
        public StandardShipment(string code, decimal weight, decimal fee, string description)
        {
            this.DeliveryFee = fee;
            this.Description = description;
            this.Destination = new DeliveryAddress();
            this.TrackingCode = code;
            this.Weight = weight;
            
        }
        public StandardShipment():this("",0,0,"")
        {
            
        }

        public override decimal EstimatedCost => base.EstimatedCost;

        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"standard shipmen , estimated cost : {EstimatedCost}");
        }

      
    }
}
