namespace ChaoticCupid.Models
{
    public class Person
    {
        public required string ConnectionId { get; set; }
        public required string Username { get; set; }
        public required string City { get; set; }
        public required int Age { get; set; }
        public required string PhoneNumber { get; set; }
        public bool? IsAvailable { get; set; } = true;
        public List<string> BlockedPeople { get; set; } = [];
    }
}
