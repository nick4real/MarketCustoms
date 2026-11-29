namespace MC.Profiles.Infrastructure.Options;

public class ProfilesSeedingOptions
{
    public const string SectionName = "Seeding:Profiles";

    public DevUserSeedingOptions DevUser { get; set; } = new();
}
