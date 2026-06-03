using ChaoticCupid.DTOs;
using ChaoticCupid.Repository;
using ChaoticCupid.Services.IServices;
using Microsoft.AspNetCore.SignalR;

namespace ChaoticCupid
{
    public class LetterHub : Hub
    {
        private readonly ICupidService _cupidService;
        private readonly IPersonService _personService;

        public LetterHub(ICupidService cupidService, IPersonService personService)
        {
            _cupidService = cupidService;
            _personService = personService;
        }

        public async Task<bool> InitSub(CreatePersonRequestDTO dto)
        {
            bool success = _personService.InitSinglePerson(dto);
            await Groups.AddToGroupAsync(Context.ConnectionId, "SendLetters");
            _personService.UpdateConnectionId(dto.Username, Context.ConnectionId);
            Console.WriteLine($"[SERVER] username: {dto.Username} is subscribed to receiving letters");
            return success;
        }

        public async Task<bool> ConfirmLetter(ReadLetterRequestDTO dto)
        {
            bool success = _personService.ReadLetter(dto);
            return success;
        }

        public async Task<bool> BlockUser(BlockPersonRequestDTO dto)
        {
            bool success = _personService.BlockPerson(dto);
            return success;
        }

        public async Task SendLetters()
        {
            await _cupidService.MatchAndSendLetters();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            string connectionId = Context.ConnectionId;
        }
    }
}
