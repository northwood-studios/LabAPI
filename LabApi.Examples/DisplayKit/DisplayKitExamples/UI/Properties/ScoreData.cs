using LabApi.Features.Wrappers;

namespace DisplayKitExamples.UI.Properties;

/// <summary>
/// Data for the <see cref="ScoreboardEntry"/>.
/// </summary>
public class ScoreData
{
    public Player Player { get; }

    public int Score { get; set; }

    public ScoreData(Player player)
    {
        Player = player;
    }
}
