namespace MovieManagementBackend.DTOs;

public class ActorDto
{
    public int ActorId { get; set; }
    public string Name { get; set; } = null!;
    public string? Bio { get; set; }
    public string? ProfileImageUrl { get; set; }
}

public class ActorCreateDto
{
    public string Name { get; set; } = null!;
    public string? Bio { get; set; }
    public string? ProfileImageUrl { get; set; }
}