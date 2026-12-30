using System;

namespace CharacterApp.Models;

public class Character
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Class { get; set; } = string.Empty;
    public int Age { get; set; }
}