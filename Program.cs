/*
Code to demonstrate use of asynchronous REST API calls in C#
 Deliverable for Week 13:
• Use the HttpClient class along with async and await to call a web API to gather data.
• Deserialize that data - this time:
	• Use List<T> to manage arrays of data returned by the API
	• Use DateTime when deserializing date and time values returned by the API
	• Where applicable, if constants are being returned by the API, deal with them as Enums as opposed to just string or integer values.
If your web API does not return DateTime or Enum values, that's OK - just make sure to use them in your application.
*/
using System;
using System.ComponentModel;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json;
using System.Security.Cryptography.X509Certificates;

namespace WK13_Deliverable
{
    class Program
    {

        public enum DefaultDays
        {
            Sunday,
            Monday,
            Tuesday,
            Wednesday,
            Thursday,
            Friday,
            Saturday
        }
        static async Task Main(string[] args)
        {
                        
            using (HttpClient client = new HttpClient())
            {

                try
                {
                    // PokeAPI seed endpoint
                    string url = "https://pokeapi.co/api/v2/pokemon";
                    HttpResponseMessage response = await client.GetAsync(url);
                    response.EnsureSuccessStatusCode();
                    string responseBody = await response.Content.ReadAsStringAsync();
                    
                    // Deserialize the JSON response into a list of pokemons
                    var pokemonJSON = JsonSerializer.Deserialize<Pokemon>(responseBody);
                    // List to hold all pokenon URLs 
                    List<string> pokemonUrls = new List<string>();
                    // Iterate through the list of pokemons and display their details
                    Console.WriteLine("\nChoose a Pokemon from the list below:");
                    foreach (var poke in pokemonJSON.results)
                    {
                        Console.WriteLine($"Number: {pokemonJSON.results.IndexOf(poke)+1}, Name: {poke.name}, \tURL: {poke.url} ");
                        pokemonUrls.Add(poke.url);                       
                    }                    

                    DayOfWeek today = DateTime.Now.DayOfWeek;
                    DateTime now = DateTime.Now;
                    Console.WriteLine($"\nToday is: {today}, {now}\n");
                    DefaultDays day = (DefaultDays)6;
                    Console.WriteLine($"You should play Pokemon on: {day}\n");

                /*
                //User input to select a pokemon from the list to display additional details 
                Console.WriteLine($"Select a Pokemon to receive additional details by entering the corresponding number from 1 - {pokemonUrls.Count} ");
                string userInput = Console.ReadLine();
                int selectedIndex;

                if (int.TryParse(userInput, out selectedIndex) && selectedIndex >= 1 && selectedIndex <= 20)
                {
                    Console.WriteLine($"You selected Pokemon number: {selectedIndex}.");
                    string url2 = "https://pokeapi.co/api/v2/pokemon/" + userInput; // Secondary API to get additional details
                    Console.WriteLine($"Retrieving additional details from: {url2}:");
                    HttpResponseMessage response2 = await client.GetAsync(url2);
                    response2.EnsureSuccessStatusCode();
                    string responseBody2 = await response2.Content.ReadAsStringAsync();
                    var pokemonJSON2 = JsonSerializer.Deserialize<PokeAbilities>(responseBody2);
                    foreach (var poke2 in pokemonJSON2.abilities)
                    {
                        Console.WriteLine($"Ability: {poke2.ability.name}, Is Hidden: {poke2.is_hidden}, Slot: {poke2.slot}, Base Experience: {pokemonJSON2.base_experience}, Form Name: {pokemonJSON2.forms[0].name}, Game Index: {pokemonJSON2.game_indices[0].game_index}, Version Name: {pokemonJSON2.game_indices[0].version.name} ");   
                    }

                }
                else
                {
                    Console.WriteLine($"Invalid input. Please enter a number between 1 - {pokemonUrls.Count}");
                }
                */
                }
                catch (HttpRequestException e)
                {
                    Console.WriteLine($"Request error: {e.Message}");
                }
            }
        }
    }
}

/*
Pokemon first API JSON Format:
-------------------------
count: number
next: string
previous: string?
results - <List>
	name: string
	url: string
*/

public class Pokemon
{
    public int count { get; set; }
    public string next { get; set; }
    public string previous { get; set; }
    public List<PokemonResult> results { get; set; }
}

public class PokemonResult
{
    public string name { get; set; }
    public string url { get; set; } = "";
}
public class PokeAbilities
{
    public List<AbilityDetail> abilities { get; set; }
    public int base_experience { get; set; }
    public PokeCries cries { get; set; }
    public List<FormEntry> forms { get; set; }
    public List<GameIndexEntry> game_indices { get; set; }

}

public class AbilityDetail
{
    public AbilityInfo ability { get; set; }
    public bool is_hidden { get; set; }
    public int slot { get; set; }
}

public class AbilityInfo
{
    public string name { get; set;}
    public string url { get; set; }
}
public class FormEntry
{
    public string name { get; set;}
    public string url { get; set; }
}

public class GameIndexEntry
{
    public int game_index { get; set; }
    public VersionDetail version { get; set; }
}

public class PokeCries
{
    public string latest { get; set; }
    public string legacy { get; set; }
}

public class VersionDetail
{
    public string name { get; set; }
    public string url { get; set; }
}