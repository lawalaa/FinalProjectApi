namespace FinalProjectApi;

public class TeamMember
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public DateTime BirthDate { get; set; }
    public string CollegeProgram { get; set; } = "";
    public string YearInProgram { get; set; } = string.Empty;
    public string Email { get; set; } = "";
}