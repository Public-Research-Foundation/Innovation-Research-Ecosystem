using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Innovation_Research_Ecosystem.Samples.Clients
{
    /// <summary>
    /// Sample .NET client for Innovasjon Forskning Stiftelsen API
    /// </summary>
    public class SampleClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        public SampleClient(string baseUrl = "https://localhost:5001")
        {
            _baseUrl = baseUrl;
            _httpClient = new HttpClient();
        }

        /// <summary>
        /// Example of creating a user through the API
        /// </summary>
        public async Task CreateUserAsync(string email, string firstName, string lastName)
        {
            var user = new
            {
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                Type = "FitnessEnthusiast"
            };

            var json = JsonSerializer.Serialize(user);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{_baseUrl}/api/users", content);

            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"User created: {responseContent}");
            }
            else
            {
                Console.WriteLine($"Error: {response.StatusCode}");
            }
        }

        /// <summary>
        /// Example of fetching active competitions
        /// </summary>
        public async Task GetActiveCompetitionsAsync()
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/api/competitions/active");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Active competitions: {content}");
            }
        }
    }
}
