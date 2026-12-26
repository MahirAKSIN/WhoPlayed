using WhoPlayed.Domain.Repositories;

namespace WhoPlayed.Infrastructure.Game;

internal sealed class FamousPlayerCatalog : IPlayerCatalog
{
    private static readonly string[] PlayerIds =
    [
        "28003",
        "8198",
        "342229",
        "418560",
        "68290",
        "38221",
        "27992",
        "88755",
        "148455",
        "132098",
        "18922",
        "7600",
        "7607",
        "3455",
        "44352",
        "125781",
        "371998",
        "581678",
        "683840",
        "861410",
        "126414"
    ];

    public string PickRandomId()
        => PlayerIds[Random.Shared.Next(PlayerIds.Length)];
}
