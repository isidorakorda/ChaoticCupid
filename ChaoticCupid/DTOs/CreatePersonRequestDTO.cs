using System.ComponentModel.DataAnnotations;

namespace ChaoticCupid.DTOs
{
    public class CreatePersonRequestDTO
    {
        public required string Username { get; set; }
        public required string City { get; set; }
        public required int Age { get; set; }
        public required string Phone { get; set; }
    }
}
