using System.Collections.Generic;

namespace MovieMangementFrontend.DTOs.Omdb
{
    public class OmdbSearchResponseDto
    {
        public List<OmdbSearchResultDto>? Search { get; set; }
        public string? totalResults { get; set; }
        public string? Response { get; set; }
        public string? Error { get; set; }
    }
}
