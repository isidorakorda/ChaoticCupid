using System.ComponentModel.DataAnnotations;

namespace ChaoticCupid.DTOs
{
    public class BlockPersonRequestDTO
    {
        public required string Username { get; set; }
        public required string BlockedUser { get; set; }
    }
}
