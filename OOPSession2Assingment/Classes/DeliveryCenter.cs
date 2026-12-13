
using OOPSession2Assingment.Classes;

internal class DeliveryCenter
{
    public string CenterName { get; set; }

    public Shipment[] shipments { get; set; }

    public Driver Driver { get; set; }
    public DeliveryCenter()
    {
        shipments = new Shipment[10];
    }

    public Shipment this[int index]
    {
        get
        {
            if (index >= 0 && index < shipments.Length)
                return shipments[index];

            return default;
        }
        set
        {
            if (index >= 0 && index < shipments.Length)
                shipments[index] = value;
        }
    }

    public Shipment this[string trackingCode]
    {
        get
        {
            foreach (Shipment shipment in shipments)
            {
                if (shipment != null &&
                    shipment.TrackingCode == trackingCode)
                    return shipment;
            }

            return default;
        }
    }

    public bool AddShipment(Shipment shipment)
    {
        for (int i = 0; i < shipments.Length; i++)
        {
            if (shipments[i] == null)
            {
                shipments[i] = shipment;
                return true;
            }
        }

        return false;
    }

    public bool RemoveShipment(string trackingCode)
    {
        for (int i = 0; i < shipments.Length; i++)
        {
            if (shipments[i] != null &&
                shipments[i].TrackingCode == trackingCode)
            {
                shipments[i] = null;
                return true;
            }
        }

        return false;
    }

    public void PrintAllShipments()
    {
        foreach (Shipment shipment in shipments)
        {
            if (shipment != null)
                shipment.PrintShipment();
            Console.WriteLine();
        }
    }
}
