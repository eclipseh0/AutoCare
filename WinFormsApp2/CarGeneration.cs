namespace PMSapp
{
    public class CarGeneration
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public string DisplayName { get; set; }
        public string OwnerName { get; set; }
        public string PlateNumber { get; set; }

        public CarGeneration(string brand, string model, string displayName, string ownerName, string plateNumber)
        {
            Brand = brand;
            Model = model;
            DisplayName = displayName;
            OwnerName = ownerName;
            PlateNumber = plateNumber;
        }
    }
}