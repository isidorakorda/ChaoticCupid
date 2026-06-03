using ChaoticCupid.DTOs;
using ChaoticCupid.Models;
using ChaoticCupid.Repository;
using ChaoticCupid.Services.IServices;

namespace ChaoticCupid.Services
{
    public class PersonService : IPersonService
    {
        private readonly PeopleRepository _people;

        public PersonService(PeopleRepository people)
        {
            _people = people;
        }

        public bool InitSinglePerson(CreatePersonRequestDTO dto)
        {
            if (_people.People.ContainsKey(dto.Username))
                return false;

            Person person = new Person()
            {
                ConnectionId = string.Empty,
                Username = dto.Username,
                City = dto.City,
                Age = dto.Age,
                PhoneNumber = dto.Phone
            };

            _people.People[dto.Username] = person;
            return true;
        }

        public bool ReadLetter(ReadLetterRequestDTO dto)
        {
            if (_people.People.TryGetValue(dto.Username, out var person))
            {
                person.IsAvailable = true;
                return true;
            }
            return false;
        }

        public bool BlockPerson(BlockPersonRequestDTO dto)
        {
            if (_people.People.TryGetValue(dto.Username, out var person))
            {
                var userExists = _people.People.ContainsKey(dto.BlockedUser);

                if (userExists && !person.BlockedPeople.Contains(dto.BlockedUser) && !person.Username.Equals(dto.BlockedUser))
                {
                    person.BlockedPeople.Add(dto.BlockedUser);
                    return true;
                }
                return false;
            }
            return false;
        }

        public void UpdateConnectionId(string username, string connectionId)
        {
            if (_people.People.TryGetValue(username, out var person))
            {
                person.ConnectionId = connectionId;
            }
        }

        public void OnPersonDisconnected(string connectionId)
        {
            var pair = _people.People.FirstOrDefault(p => p.Value.ConnectionId.Equals(connectionId));

            if (pair.Key != null)
            {
                _people.People.TryRemove(pair.Key, out _);
            }
        }
    }
}
