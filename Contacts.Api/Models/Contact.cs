namespace Contacts.Api.Models
{
    public class Contact
    {  
        public int id { get; set; }
        public string name { get; set; } = "";
        public string email { get; set; } = "";
        public string? phone { get; set; } = "";
        public string? address { get; set; } = "";
        public string? company { get; set; } = "";

        public DateTime createdAt { get; set; } = DateTime.UtcNow;

    }
}
