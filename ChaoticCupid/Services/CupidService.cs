using ChaoticCupid.Models;
using ChaoticCupid.Repository;
using ChaoticCupid.Services.IServices;
using Microsoft.AspNetCore.SignalR;
using System.Security.Cryptography;

namespace ChaoticCupid.Services
{
    public class CupidService : ICupidService
    {
        private readonly IHubContext<LetterHub> _hubContext;
        private readonly PeopleRepository _people;

        public CupidService(PeopleRepository people, IHubContext<LetterHub> hubContext)
        {
            _people = people;
            _hubContext = hubContext;
        }

        public int CalculateScore(Person receiver, Person sender)
        {
            int score = 0;

            if (receiver.City.Equals(sender.City, StringComparison.OrdinalIgnoreCase))
                score += 30;

            if (Math.Abs(receiver.Age - sender.Age) <= 2)
                score += 20;

            score += RandomNumberGenerator.GetInt32(0, 101);
            return score;
        }

        public async Task MatchAndSendLetters()
        {
            foreach (var receiver in _people.People.Values)
            {
                if (receiver.IsAvailable == false || string.IsNullOrEmpty(receiver.ConnectionId))
                    continue;

                Person? bestMatch = null;
                int highestScore = -1;

                foreach (var sender in _people.People.Values)
                {
                    if (receiver.Username.Equals(sender.Username, StringComparison.OrdinalIgnoreCase))
                        continue;

                    if (receiver.BlockedPeople != null && receiver.BlockedPeople.Contains(sender.Username, StringComparer.OrdinalIgnoreCase))
                        continue;

                    int currentScore = CalculateScore(receiver, sender);

                    if (currentScore > highestScore)
                    {
                        highestScore = currentScore;
                        bestMatch = sender;
                    }
                }

                if (bestMatch != null)
                    await SendLetter(receiver, bestMatch);
            }
        }

        private async Task SendLetter(Person receiver, Person sender)
        {
            receiver.IsAvailable = false;
            string letterContent = FormLetter(sender);
            Console.WriteLine($"Sending letter from {sender.Username} to {receiver.Username}");
            await _hubContext.Clients.Client(receiver.ConnectionId).SendAsync("LetterArrived", letterContent);
        }

        private string FormLetter(Person sender)
        {
            string letterBody = "\n\n•.¸¸.•*´¨`*﻿ •.¸¸.•*´¨`*•.¸¸.•*´¨`*•.¸¸.•*´¨`*﻿ •.¸¸.\n\n";
            letterBody += $"Cupid has a letter from {sender.Username}...\n\n";
            letterBody += $"Username: {sender.Username}\n";
            letterBody += $"City: {sender.City}\n";
            letterBody += $"Age: {sender.Age}\n";
            string phone = $"Phone number: {sender.PhoneNumber}\n";
            int response = RandomNumberGenerator.GetInt32(0, 3);

            switch (response)
            {
                case 0:
                    letterBody += $"{phone}\n\nRadujem se našem susretu!";
                    break;
                case 1:
                    letterBody += $"{phone}\n\nŽelim da se upoznamo.";
                    break;
                case 2:
                    letterBody += $"\n\nNisam zainteresovan/a za upoznavanje.";
                    break;
            }
            letterBody += "\n\n•.¸¸.•*´¨`*﻿ •.¸¸.•*´¨`*•.¸¸.•*´¨`*•.¸¸.•*´¨`*﻿ •.¸¸.\n\n";
            return letterBody;
        }
    }
}
