using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSession2Assingment.Classes
{
    internal class PriorityInternationalShipment:InternationalShipment
    {
        public override sealed decimal GenerateCustomsReport()
        {
            return base.GenerateCustomsReport()*2;
        }
        public override void PrintShipment()
        {
            Console.WriteLine("priority international shipment");
        }
    }
}
