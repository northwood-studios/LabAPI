using Generators;
using Interactables.Interobjects;
using Interactables.Interobjects.DoorUtils;
using LabApi.Features.Networking;
using MapGeneration.Distributors;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using UnityEngine;
using Utils;
using BaseElevatorDoor = Interactables.Interobjects.ElevatorDoor;

namespace LabApi.Features.Wrappers;

/// <summary>
/// The wrapper representing <see cref="ElevatorChamber">elevators</see>, the in-game elevators.
/// </summary>
public class Elevator
{
    /// <summary>
    /// Contains all the cached <see cref="Elevator">elevators</see> in the game, accessible through their <see cref="ElevatorChamber"/>.
    /// </summary>
    public static Dictionary<ElevatorChamber, Elevator> Dictionary { get; } = [];

    /// <summary>
    /// A reference to all <see cref="Elevator"/> instances currently in the game.
    /// </summary>
    public static IReadOnlyCollection<Elevator> List => Dictionary.Values;

    /// <summary>
    /// Locks every door of every elevator on map.
    /// </summary>
    public static void LockAll()
    {
        foreach (Elevator el in List)
        {
            el.LockAllDoors();
        }
    }

    /// <summary>
    /// Unlocks every door of every elevator on map.
    /// </summary>
    public static void UnlockAll()
    {
        foreach (Elevator el in List)
        {
            el.UnlockAllDoors();
        }
    }

    /// <summary>
    /// Gets the elevator wrapper from the <see cref="Dictionary"/>, or creates a new one if it doesn't exist.
    /// </summary>
    /// <param name="elevatorChamber">The <see cref="ElevatorChamber"/> of the elevator.</param>
    /// <returns>The requested elevator.</returns>
    [return: NotNullIfNotNull(nameof(elevatorChamber))]
    public static Elevator? Get(ElevatorChamber? elevatorChamber)
    {
        if (elevatorChamber == null)
        {
            return null;
        }

        return TryGet(elevatorChamber, out Elevator? item) ? item : new Elevator(elevatorChamber);
    }

    /// <summary>
    /// Tries to get the <see cref="Elevator"/> wrapper from the <see cref="Dictionary"/>.
    /// </summary>
    /// <param name="elevatorChamber">The <see cref="ElevatorChamber"/> of the elevator.</param>
    /// <param name="elevator">The requested elevator wrapper.</param>
    /// <returns><see langword="true"/> if the elevator wrapper exists, otherwise <see langword="false"/>.</returns>
    public static bool TryGet(ElevatorChamber? elevatorChamber, [NotNullWhen(true)] out Elevator? elevator)
    {
        if (elevatorChamber == null)
        {
            elevator = null;
            return false;
        }

        return Dictionary.TryGetValue(elevatorChamber, out elevator) && elevator != null;
    }

    /// <summary>
    /// Gets the enumerable of elevators that are assigned to the specific group.
    /// </summary>
    /// <param name="group">The specified elevator group.</param>
    /// <returns>Enumerable where the group is equal to the one specified.</returns>
    public static IEnumerable<Elevator> GetByGroup(ElevatorGroup group) => List.Where(n => n.Group == group);

    /// <summary>
    /// Initializes the <see cref="Elevator"/> class to subscribe to <see cref="ElevatorChamber"/> events.
    /// </summary>
    [InitializeWrapper]
    internal static void Initialize()
    {
        Dictionary.Clear();

        ElevatorChamber.OnElevatorSpawned += OnAdded;
        ElevatorChamber.OnElevatorRemoved += OnRemoved;

        SpawnablePrefabs.Ignore<ElevatorChamber>();
    }

    /// <summary>
    /// Private method to handle the creation of new elevators in the server.
    /// </summary>
    /// <param name="structure">The <see cref="ElevatorChamber"/> that was created.</param>
    private static void OnAdded(ElevatorChamber structure)
    {
        try
        {
            if (!Dictionary.ContainsKey(structure))
            {
                new Elevator(structure);
            }
        }
        catch (Exception ex)
        {
            Console.Logger.InternalError(ex);
        }
    }

    /// <summary>
    /// Private method to handle the removal of elevators from the server.
    /// </summary>
    /// <param name="elevatorChamber">The <see cref="ElevatorChamber"/> that was removed.</param>
    private static void OnRemoved(ElevatorChamber elevatorChamber)
    {
        try
        {
            Dictionary.Remove(elevatorChamber);
        }
        catch (Exception ex)
        {
            Console.Logger.InternalError(ex);
        }
    }

    /// <summary>
    /// A private constructor to prevent external instantiation.
    /// </summary>
    /// <param name="elevator">The <see cref="ElevatorChamber"/> of the elevator.</param>
    private Elevator(ElevatorChamber elevator)
    {
        Base = elevator;
        IsPrefab = elevator.IsSpawnablePrefab();

        if (!IsDestroyed)
        {
            if (!IsPrefab)
            {
                Dictionary.Add(elevator, this);
            }
        }
    }

    /// <summary>
    /// The base object.
    /// </summary>
    public ElevatorChamber Base { get; }

    /// <summary>
    /// Gets whether the <see cref="Base"/> is the prefab instance.
    /// </summary>
    public bool IsPrefab { get; }

    /// <summary>
    /// Gets whether the <see cref="Base"/> was destroyed.
    /// </summary>
    public bool IsDestroyed => Base == null;

    /// <summary>
    /// Gets all the doors associated with this elevator.
    /// </summary>
    public IEnumerable<ElevatorDoor> Doors => BaseElevatorDoor.GetDoorsForGroup(Group).Select(ElevatorDoor.Get)!;

    /// <summary>
    /// Gets all the rooms associated with this elevator.
    /// </summary>
    public IEnumerable<Room> Rooms => Doors.SelectMany(static x => x.Rooms);

    /// <summary>
    /// Gets the current destination / location of the elevator.
    /// </summary>
    public ElevatorDoor CurrentDestination => ElevatorDoor.Get(Base.DestinationDoor);

    /// <summary>
    /// Gets the destination/current floor of the elevator.
    /// </summary>
    public int CurrentDestinationLevel => Base.DestinationLevel;

    /// <summary>
    /// Gets the destination door this elevator will head towards once activated.
    /// </summary>
    public ElevatorDoor? NextDestination
    {
        get
        {
            if (Base.TryGetDoorAtLevel(NextDestinationLevel, out var elevatorDoor))
            {
                return ElevatorDoor.Get(elevatorDoor);
            }

            return null;
        }
    }

    /// <summary>
    /// Gets the destination floor index this elevator will head towards once activated.
    /// </summary>
    public int NextDestinationLevel => Base.NextLevel;

    /// <summary>
    /// Gets whether this elevator is ready to be activated.
    /// </summary>
    public bool IsReady => Base.IsReady;

    /// <summary>
    /// Gets whether the level of this elevator is increasing.
    /// </summary>
    public bool GoingUp => Base.GoingUp;

    /// <summary>
    /// Gets or sets the <see cref="ElevatorGroup"/> this elevator belongs to.
    /// </summary>
    public ElevatorGroup Group
    {
        get => Base.AssignedGroup;
        set => Base.AssignedGroup = value;
    }

    /// <summary>
    /// Gets the current <see cref="ElevatorChamber.ElevatorSequence"/>.
    /// </summary>
    public ElevatorChamber.ElevatorSequence CurrentSequence => Base.CurSequence;

    /// <summary>
    /// Gets the current world space bounds of this elevator.
    /// <para>World space bounds are cached and recalculated if not valid after elevator movement.</para>
    /// </summary>
    // Rename WorldSpaceRelativeBounds to WorldSpaceBounds in the next major.
    [Obsolete("Use WorldSpaceRelativeBounds.Bounds instead.")]
    public Bounds WorldSpaceBounds => Base.WorldspaceBounds.Bounds;

    /// <summary>
    /// Gets the current world space bounds of this elevator.
    /// <para>World space bounds are cached and recalculated if not valid after elevator movement.</para>
    /// </summary>
    public RelativeBounds WorldSpaceRelativeBounds => Base.WorldspaceBounds;

    /// <summary>
    /// Gets the reason why is ANY elevator door locked.
    /// </summary>
    public DoorLockReason AnyDoorLockedReason => Base.ActiveLocksAnyDoors;

    /// <summary>
    /// Gets the reason why is EVERY elevator door locked.
    /// </summary>
    public DoorLockReason AllDoorsLockedReason => Base.ActiveLocksAllDoors;

    /// <summary>
    /// Indicates whether dynamic admin lock is enabled.
    /// <para>Dynamic Admin Lock is a mode where only doors on the floor with elevator are unlocked.</para>
    /// </summary>
    public bool DynamicAdminLock
    {
        get => Base.DynamicAdminLock;
        set => Base.DynamicAdminLock = value;
    }

    /// <inheritdoc />
    public override string ToString()
    {
        return $"[Elevator: Group={Group}, IsReady={IsReady}, GoingUp={GoingUp}, CurrentSequence={CurrentSequence}]";
    }

    /// <summary>
    /// Attempts to send the elevator to target destination.
    /// </summary>
    /// <param name="targetLevel">Target level index of the floor.</param>
    /// <param name="force">Whether the destination should be changed even that the elevator is not ready/is still moving.</param>
    public void SetDestination(int targetLevel, bool force = false) => Base.ServerSetDestination(targetLevel, force);

    /// <summary>
    /// Simulates interaction of specified <see cref="Player"/> on this elevator.
    /// </summary>
    /// <param name="player">The player who is interacting with this elevator.</param>
    public void Interact(Player player) => Base.ServerInteract(player.ReferenceHub, 0);

    /// <summary>
    /// Attempts to send the elevator to the next available floor.
    /// </summary>
    public void SendToNextFloor() => SetDestination(NextDestinationLevel, false);

    /// <summary>
    /// Sets the lock reason of all elevator doors to the specified state.
    /// </summary>
    public void LockAllDoors() => Base.ServerLockAllDoors(DoorLockReason.AdminCommand, true);

    /// <summary>
    /// Unlocks all elevator doors assigned to this chamber.
    /// </summary>
    public void UnlockAllDoors() => Base.ServerLockAllDoors(DoorLockReason.AdminCommand, false);
}