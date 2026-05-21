using System;
using System.Collections.Generic;

namespace MovieManagementBackend.Models;

public partial class Actor
{
    public int ActorId { get; set; }

    public string Name { get; set; } = null!;

    public string? Bio { get; set; }

    public string? ProfileImageUrl { get; set; }

    public virtual ICollection<Movie> Movies { get; set; } = new List<Movie>();
}
