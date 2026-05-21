namespace MovieManagementBackend.DTOs;

public class UserProfileDto
{
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    
    // Stats
    public int TotalBookings { get; set; }
    public int TotalReviews { get; set; }
    public decimal TotalSpent { get; set; }
}

public class UpdateProfileDto
{
    public string FullName { get; set; } = string.Empty;
}

public class ChangePasswordDto
{
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}
