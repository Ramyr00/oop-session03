namespace OOPSession2Assingment.Classes
{
    public class DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }
        public int  BuildingNumber { get; set; }


        public string GetFullAddress()
        {
            if (City is not null && Street is not null)
                return $"{City}, {Street} ,{BuildingNumber}";
            else return $"unkown address ";

        }
        public DeliveryAddress(string city,string street,int buildingNumber )

        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
            
        }
        public DeliveryAddress()
        {
            City = "";
            Street = "";
            BuildingNumber = 0;
        }


    }
}