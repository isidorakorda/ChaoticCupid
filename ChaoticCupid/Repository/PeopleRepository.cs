using ChaoticCupid.Models;
using System.Collections.Concurrent;

namespace ChaoticCupid.Repository
{
    public class PeopleRepository
    {
        public ConcurrentDictionary<string, Person> People { get; } = new();
    }
}
