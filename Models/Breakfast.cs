namespace FinalProjectApi.Models;

public class Breakfast
{
    public int Id { get; set; }                
    public string Item { get; set; } = "";
    public bool IsSweet { get; set; }
    public int Calories { get; set; }
    public string PreferredDrink { get; set; } = "";
}
