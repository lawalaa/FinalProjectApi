namespace FinalProjectApi.Models;

public class Hobby
{
    public int Id { get; set; }            
    public string Name { get; set; } = "";
    public int YearsDoing { get; set; }
    public string SkillLevel { get; set; } = "";
    public string Notes { get; set; } = "";
}