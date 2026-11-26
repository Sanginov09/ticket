
namespace WebApplication6.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public string Name { get; set; }     
        public decimal Price { get; set; }
        public string Category { get; set; }   

   
        public string Description { get; set; }
        public string DateTimeInfo { get; set; }
        public string Venue { get; set; }
    }
}