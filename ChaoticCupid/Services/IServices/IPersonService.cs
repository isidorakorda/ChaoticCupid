using ChaoticCupid.DTOs;

namespace ChaoticCupid.Services.IServices
{
    public interface IPersonService
    {
        public bool InitSinglePerson(CreatePersonRequestDTO dto);
        public bool ReadLetter(ReadLetterRequestDTO dto);
        public bool BlockPerson(BlockPersonRequestDTO dto);
        void UpdateConnectionId(string username, string connectionId);
    }
}
