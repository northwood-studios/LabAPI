using MapGeneration;
using MapGeneration.Rooms;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static MapGeneration.Rooms.MultiLevelRoomIdentifier;

namespace LabApi.Features.Wrappers;

/// <summary>
/// The wrapper representing <see cref="MultiLevelRoomIdentifier">multi level room identifier.</see>.<para/>
/// A room identifier that also contains information about the different levels of the room.
/// For example, it can be used to identify if a player is in a specific floor of <see cref="RoomName.HczWarhead"/>.
/// </summary>
public class MultiLevelRoom : Room
{
    /// <summary>
    /// Contains all the cached multi level rooms in the game, accessible through their <see cref="MultiLevelRoomIdentifier"/>.
    /// </summary>
    public static new Dictionary<MultiLevelRoomIdentifier, MultiLevelRoom> Dictionary { get; } = [];

    /// <summary>
    /// A reference to all <see cref="MultiLevelRoom"/> instances currently in the game.
    /// </summary>
    public static new IReadOnlyCollection<MultiLevelRoom> List => Dictionary.Values;

    /// <summary>
    /// An internal constructor to prevent external instantiation.
    /// </summary>
    /// <param name="multiLevelRoomIdentifier">The identifier of the multi level room.</param>
    internal MultiLevelRoom(MultiLevelRoomIdentifier multiLevelRoomIdentifier)
        : base(multiLevelRoomIdentifier)
    {
        Base = multiLevelRoomIdentifier;

        if (CanCache)
        {
            Dictionary.Add(multiLevelRoomIdentifier, this);
        }
    }

    /// <summary>
    /// The base <see cref="Base"/> object.
    /// </summary>
    public new MultiLevelRoomIdentifier Base { get; }

    /// <summary>
    /// Gets all <see cref="LevelBounds"/> of this room.
    /// </summary>
    public IReadOnlyCollection<LevelBounds> SubLevelsBounds => Base.Levels.AsReadOnly();

    /// <summary>
    /// Gets all available sublevel names of this room.
    /// </summary>
    public IEnumerable<RoomLevelName> SubLevels => SubLevelsBounds.Select(static n => n.Name);

    /// <summary>
    /// Attempts to get a sublevel at specified location.
    /// </summary>
    /// <param name="position">The position to check.</param>
    /// <param name="bounds">The out parameter as level bounds.</param>
    /// <returns>Whether was the sublevel found at specified position.</returns>
    public bool TryGetSublevel(Vector3 position, out LevelBounds bounds)
    {
        bounds = default;

        if (!Base.TryGetLevel(position, out RoomLevelName roomLevelName))
        {
            return false;
        }

        foreach (LevelBounds level in SubLevelsBounds)
        {
            if (level.Name == roomLevelName)
            {
                bounds = level;
                return true;
            }
        }

        return false;
    }

    /// <inheritdoc/>
    internal override void OnRemoved()
    {
        base.OnRemoved();

        Dictionary.Remove(Base);
    }
}