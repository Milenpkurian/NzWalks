namespace NzWalks.API.Models.DTO
{
    public record RegionDto(Guid Id, string Name, string Code, string? RegionImageUrl);

    public record AddRegionRequestDto(string Name, string Code, string? RegionImageUrl);

    public record UpdateRegionDto(string Name, string Code, string? RegionImageUrl);
}
