using System.Text.Json;

namespace DemoApp.Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int? Age { get; set; }
    public string Place { get; set; }
    public string[] Technologies { get; set; } = [];
    public JsonElement Info { get; set; }
}

public class UserInput
{
    public string Name { get; set; }
    public int? Age { get; set; }
    public string Place { get; set; }
    public string[] Technologies { get; set; }
    public JsonElement? Info { get; set; }
}
