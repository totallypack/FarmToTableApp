namespace FarmToTableApp.Models
{
    public class Services
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Type { get; set; }
        public DateTime DateTime { get; set; }
        public decimal Price { get; set; }
    }
}
