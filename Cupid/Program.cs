using System;
using Microsoft.AspNetCore.SignalR.Client;
using System.Threading.Tasks;

namespace Cupid
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var connection = new HubConnectionBuilder()
                 .WithUrl("http://localhost:5089/letterHub")
                 .Build();
            await connection.StartAsync();
            Console.WriteLine("[PUB] I'm sending letters every 10 seconds...");
            while (true)
            {
                await connection.InvokeAsync("SendLetters");
                await Task.Delay(10000);
            }
        }
    }
}
