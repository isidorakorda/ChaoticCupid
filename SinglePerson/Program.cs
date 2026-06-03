using Microsoft.AspNetCore.SignalR.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace SinglePerson
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Title = "CHAOTIC CUPID";
            Console.WriteLine("Welcome to ChaoticCupid...");
            bool hasLetter = false;

            var connection = new HubConnectionBuilder()
                .WithUrl("http://localhost:5089/letterHub")
                .Build();
            await connection.StartAsync();

            string current_username = await RegisterLoop(connection);

            connection.On<string>("LetterArrived", async (msg) =>
            {
                Console.WriteLine(msg);
                Console.WriteLine("You will not receive any other letters until you click Enter");
                hasLetter = true;
            });

            while (true)
            {
                string commandInput = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(commandInput))
                {
                    if (hasLetter)
                    {
                        var req = new { Username = current_username };
                        bool success = await connection.InvokeAsync<bool>("ConfirmLetter", req);
                        if (!success)
                            Console.WriteLine("Something went wrong");
                        else
                        {
                            hasLetter = false;
                            Console.WriteLine("You are now available to receive letters again");
                        }
                    }
                    else
                        continue;
                }
                else if (commandInput.StartsWith("/block ", StringComparison.OrdinalIgnoreCase))
                {
                    string targetUser = commandInput.Substring(7).Trim();
                    await HandleBlockCommand(connection, current_username, targetUser);
                }
                else
                {
                    Console.WriteLine("Unknown command");
                }
            }
        }

        private static async Task HandleBlockCommand(HubConnection connection, string current_username, string username)
        {
            if (string.IsNullOrEmpty(username))
            {
                Console.WriteLine("Please specify a username to block. Example: /block john_doe");
                return;
            }

            var req = new { Username = current_username, BlockedUser = username };
            bool success = await connection.InvokeAsync<bool>("BlockUser", req);
            if (success)
                Console.WriteLine($"\n\nSuccessfully blocked user {username}");
            else
                Console.WriteLine("There has been an error");
        }

        private static async Task<string> RegisterLoop(HubConnection connection)
        {
            bool isSuccessfullyAdded = false;

            while (!isSuccessfullyAdded)
            {
                Console.WriteLine("\nPlease enter your details:");

                string username = "";
                while (string.IsNullOrWhiteSpace(username))
                {
                    Console.Write("Username: ");
                    username = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(username))
                        Console.WriteLine("Username cannot be empty");
                }

                string city = "";
                while (string.IsNullOrWhiteSpace(city))
                {
                    Console.Write("City: ");
                    city = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(city))
                        Console.WriteLine("City cannot be empty");
                }

                int age = 0;
                while (age == 0)
                {
                    Console.Write("Age: ");
                    string ageInput = Console.ReadLine();

                    if (!int.TryParse(ageInput, out age))
                    {
                        Console.WriteLine("Enter a number");
                        age = 0;
                    }
                }

                string phone = "";
                var phoneAttribute = new PhoneAttribute();
                while (string.IsNullOrWhiteSpace(phone) || !phoneAttribute.IsValid(phone))
                {
                    Console.Write("Phone: ");
                    phone = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(phone))
                    {
                        Console.WriteLine("Phone cannot be empty");
                    }
                    else if (!phoneAttribute.IsValid(phone))
                    {
                        Console.WriteLine("Phone has to be a valid format");
                    }
                }

                var req = new
                {
                    Username = username,
                    City = city,
                    Age = age,
                    Phone = phone
                };
                bool success = await connection.InvokeAsync<bool>("InitSub", req);
                if (success)
                    Console.WriteLine("Cupid will soon start sending letters your way <3");
                else
                    Console.WriteLine("There has been an error");
                return username;
            }
            return "";
        }
    }
}
