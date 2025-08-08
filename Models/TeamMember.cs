namespace FinalProjectApi;

public enum ProgramYear { freshman = 1, Sophomore, Junior, Senior, Graduate }

public class TeamMember
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public DateTime BirthDate { get; set; }
    public string CollegeProgram { get; set; } = "";
    public string YearInProgram { get; set; } = string.Empty;
    public string Email { get; set; } = "";
}