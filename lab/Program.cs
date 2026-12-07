

using System.Text.Json;
using APIKlient;

HttpClient client = new();

client.BaseAddress = new Uri("https://digi-api.com/api/v1/");

HttpResponseMessage result = client.GetAsync("digimon/399").Result;

// Console.WriteLine(result.StatusCode);

string json = result.Content.ReadAsStringAsync().Result;

JsonSerializerOptions options = new()
{
    PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
};

Digimon mydigimon = JsonSerializer.Deserialize<Digimon>(json, options);

// File.WriteAllText("snorlax.json", json);

Console.WriteLine(mydigimon.Name);
Console.WriteLine(mydigimon.Id);
Console.WriteLine(mydigimon.xAntibody);



Console.ReadLine();





// CRUD
//  Create
//  Read
//  Update
//  Delete
// 
// HTTP
//  GET
//  POST
//  UPDATE
//  DELETE
// 
// REST
//  CRUD över HTTP
// 