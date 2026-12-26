using WhoPlayed.Domain.Entities;

namespace WhoPlayed.Domain.Services;

public static class CareerFactory
{
    public static PlayerCareer Create(PlayerCareerSnapshot snapshot)
    {
        var clubs = BuildClubSpells(snapshot.Player, snapshot.Transfers);

        return new PlayerCareer
        {
            PlayerId = snapshot.Player.Id,
            PlayerName = snapshot.Player.Name,
            CurrentClub = clubs.FirstOrDefault(club => club.IsCurrent),
            Clubs = clubs,
            Transfers = snapshot.Transfers
                .OrderBy(item => item.Date)
                .ToList(),
            YouthClubs = snapshot.YouthClubs,
            NationalTeams = snapshot.NationalTeams
        };
    }

    private static List<ClubSpell> BuildClubSpells(Player player, IReadOnlyList<PlayerTransfer> transfers)
    {
        var chronological = transfers
            .Where(item => !item.Upcoming)
            .OrderBy(item => item.Date)
            .ToList();

        var spells = new List<ClubSpell>();

        foreach (var transfer in chronological)
        {
            if (string.IsNullOrWhiteSpace(transfer.ToClubName))
            {
                continue;
            }

            var previous = spells.LastOrDefault();
            if (previous is not null && previous.Left is null)
            {
                previous.Left = transfer.Date;
            }

            spells.Add(new ClubSpell
            {
                ClubId = transfer.ToClubId,
                ClubName = transfer.ToClubName,
                Country = transfer.ToCountry,
                League = transfer.ToLeague,
                Joined = transfer.Date,
                IsCurrent = false
            });
        }

        if (!string.IsNullOrWhiteSpace(player.ClubName))
        {
            var current = spells.LastOrDefault(spell =>
                string.Equals(spell.ClubId, player.ClubId, StringComparison.Ordinal));

            if (current is null)
            {
                spells.Add(new ClubSpell
                {
                    ClubId = player.ClubId,
                    ClubName = player.ClubName,
                    Joined = player.ClubJoined,
                    IsCurrent = !player.IsRetired,
                    Left = player.IsRetired ? player.RetiredSince : null
                });
            }
            else
            {
                current.IsCurrent = !player.IsRetired;
                current.Joined ??= player.ClubJoined;
                if (player.IsRetired)
                {
                    current.Left ??= player.RetiredSince;
                }
            }
        }

        return spells;
    }
}
