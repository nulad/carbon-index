namespace carbon_index.Models
{
    public class CarbonIndex
    {
        public int Id { get; set; }
        public DateTime LookUp { get; set; }
        public string Intensity { get; set; } = "";
        public int IntensityValue { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
