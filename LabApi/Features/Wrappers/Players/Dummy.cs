using Generators;
using Interactables;
using InventorySystem.Items.Autosync;
using InventorySystem.Items.Usables;
using InventorySystem.Searching;
using Mirror;
using NetworkManagerUtils.Dummies;
using PlayerRoles.FirstPersonControl;
using PlayerRoles.Subroutines;
using RelativePositioning;
using System.Collections.Generic;
using UnityEngine;

namespace LabApi.Features.Wrappers;

/// <summary>
/// The wrapper representing <see cref="ReferenceHub">reference hubs</see>, the dummy players.
/// </summary>
public class Dummy : Player
{
    /// <summary>
    /// Contains all the cached dummies in the game, accessible through their <see cref="ReferenceHub"/>.
    /// </summary>
    public static new Dictionary<ReferenceHub, Dummy> Dictionary { get; } = [];

    /// <summary>
    /// A reference to all <see cref="Dummy"/> instances currently in the game.
    /// </summary>
    public static new IReadOnlyCollection<Dummy> List => Dictionary.Values;

    #region Dummy static actions

    /// <summary>
    /// Attempts to run <paramref name="item"/> dummy action with <paramref name="actionName"/>.
    /// </summary>
    /// <typeparam name="T">Any <see cref="AutosyncItem"/>.</typeparam>
    /// <param name="item">The item to run action on.</param>
    /// <param name="actionName">The <see cref="ActionName"/> to run.</param>
    /// <param name="isClick">Whether this is a click action.</param>
    /// <returns><see langword="true"/> on success otherwise <see langword="false"/>.</returns>
    public static bool TryRunItemAction<T>(T item, ActionName actionName, bool isClick)
        where T : AutosyncItem
    {
        if (item is null)
        {
            return false;
        }

        // Validate item can be emulated
        if (!item.IsEmulatedDummy)
        {
            return false;
        }

        // Add entry to dummy emulator
        item.DummyEmulator.AddEntry(actionName, isClick);
        return true;
    }

    /// <summary>
    /// Attempts to stop <paramref name="item"/> dummy action with <paramref name="actionName"/>.
    /// </summary>
    /// <typeparam name="T">Any <see cref="AutosyncItem"/>.</typeparam>
    /// <param name="item">The item to stop action on.</param>
    /// <param name="actionName">The <see cref="ActionName"/> to stop.</param>
    /// <returns><see langword="true"/> on success otherwise <see langword="false"/>.</returns>
    public static bool TryStopItemAction<T>(T item, ActionName actionName)
        where T : AutosyncItem
    {
        if (item is null)
        {
            return false;
        }

        // Validate item can be emulated
        if (!item.IsEmulatedDummy)
        {
            return false;
        }

        // Remove entry to dummy emulator
        item.DummyEmulator.RemoveEntry(actionName);
        return true;
    }

    /// <summary>
    /// Attempts to run <paramref name="subroutine"/> dummy action with <paramref name="actionName"/>.
    /// </summary>
    /// <typeparam name="T">Any <see cref="SubroutineBase"/>.</typeparam>
    /// <param name="subroutine">The subroutine to run action on.</param>
    /// <param name="actionName">The <see cref="ActionName"/> to run.</param>
    /// <param name="isClick">Whether this is a click action.</param>
    /// <returns><see langword="true"/> on success otherwise <see langword="false"/>.</returns>
    public static bool TryRunRoleAction<T>(T subroutine, ActionName actionName, bool isClick)
        where T : SubroutineBase
    {
        if (subroutine == null)
        {
            return false;
        }

        // Validate role can be emulated
        if (!subroutine.Role.IsEmulatedDummy)
        {
            return false;
        }

        // Add entry to dummy emulator
        subroutine.DummyEmulator.AddEntry(actionName, isClick);
        return true;
    }

    /// <summary>
    /// Attempts to stop <paramref name="subroutine"/> dummy action with <paramref name="actionName"/>.
    /// </summary>
    /// <typeparam name="T">Any <see cref="SubroutineBase"/>.</typeparam>
    /// <param name="subroutine">The subroutine to stop action on.</param>
    /// <param name="actionName">The <see cref="ActionName"/> to stop.</param>
    /// <returns><see langword="true"/> on success otherwise <see langword="false"/>.</returns>
    public static bool TryStopRoleAction<T>(T subroutine, ActionName actionName)
        where T : SubroutineBase
    {
        if (subroutine == null)
        {
            return false;
        }

        // Validate role can be emulated
        if (!subroutine.Role.IsEmulatedDummy)
        {
            return false;
        }

        // Remove entry to dummy emulator
        subroutine.DummyEmulator.RemoveEntry(actionName);
        return true;
    }

    #endregion

    /// <summary>
    /// Spawns a new dummy in the server with the given <paramref name="nickmame"/>.
    /// </summary>
    /// <param name="nickmame">The nickname of the dummy.</param>
    /// <returns>The new spawned dummy wrapper.</returns>
    public static Dummy Spawn(string nickmame = "Dummy")
    {
        ReferenceHub hub = DummyUtils.SpawnDummy(nickmame);

        Dummy dummy = CreateDummyWrapper(hub);

        return dummy;
    }

    /// <summary>
    /// Despawns the given <paramref name="dummy"/> from the server.
    /// </summary>
    /// <param name="dummy">The dummy to despawn.</param>
    public static void Despawn(Dummy dummy)
    {
        if (dummy == null)
        {
            return;
        }

        if (dummy.GameObject == null)
        {
            return;
        }

        NetworkServer.Destroy(dummy.GameObject);
    }

    /// <summary>
    /// Creates a new wrapper for the dummy using the dummy's <see cref="ReferenceHub"/>.
    /// </summary>
    /// <param name="referenceHub">The <see cref="ReferenceHub"/> of the dummy.</param>
    /// <returns>The created dummy wrapper.</returns>
    private static Dummy CreateDummyWrapper(ReferenceHub referenceHub)
    {
        Dummy dummy = new(referenceHub);

        return dummy;
    }

    /// <summary>
    /// An internal constructor to prevent external instantiation.
    /// </summary>
    /// <param name="referenceHub">The reference hub of the player.</param>
    internal Dummy(ReferenceHub referenceHub)
        : base(referenceHub)
    {
        if (!IsDummy)
        {
            return;
        }

        Dictionary.TryAdd(referenceHub, this);
    }

    /// <summary>
    /// Gets or sets the current horizontal rotation.
    /// </summary>
    public float CurrentHorizontal
    {
        get
        {
            if (ReferenceHub.roleManager.CurrentRole is not IFpcRole fpcRole)
            {
                return 0;
            }

            return fpcRole.FpcModule.MouseLook.CurrentHorizontal;
        }

        set
        {
            if (ReferenceHub.roleManager.CurrentRole is not IFpcRole fpcRole)
            {
                return;
            }

            fpcRole.FpcModule.MouseLook.CurrentHorizontal = value;
        }
    }

    /// <summary>
    /// Gets or sets the current vertical rotation.
    /// </summary>
    public float CurrentVertical
    {
        get
        {
            if (ReferenceHub.roleManager.CurrentRole is not IFpcRole fpcRole)
            {
                return 0;
            }

            return fpcRole.FpcModule.MouseLook.CurrentVertical;
        }

        set
        {
            if (ReferenceHub.roleManager.CurrentRole is not IFpcRole fpcRole)
            {
                return;
            }

            fpcRole.FpcModule.MouseLook.CurrentVertical = value;
        }
    }

    /// <summary>
    /// Forces the dummy to look at a specific direction.
    /// </summary>
    /// <param name="direction">The direction to look at.</param>
    /// <param name="lerp">The lerp interpolation amount.</param>
    public void LookAtDirection(Vector3 direction, float lerp = 1)
    {
        if (ReferenceHub.roleManager.CurrentRole is not IFpcRole fpcRole)
        {
            return;
        }

        fpcRole.FpcModule.MouseLook.LookAtDirection(direction, lerp);
    }

    /// <summary>
    /// Forces the dummy to look at a specific position.
    /// </summary>
    /// <param name="position">The position to look at.</param>
    /// <param name="lerp">The lerp interpolation amount.</param>
    public void LookAtPoint(Vector3 position, float lerp = 1)
    {
        if (ReferenceHub.roleManager.CurrentRole is not IFpcRole fpcRole)
        {
            return;
        }

        fpcRole.LookAtPoint(position, lerp);
    }

    /// <summary>
    /// Moves the dummy in a specific direction for a specific distance.
    /// </summary>
    /// <param name="direction">The direction the dummy move to.</param>
    /// <param name="distance">The distance to move.</param>
    /// <remarks>
    /// The direction is relative to the dummy's camera orientation.
    /// </remarks>
    public void Move(Vector3 direction, float distance)
    {
        if (ReferenceHub.roleManager.CurrentRole is not IFpcRole fpcRole)
        {
            return;
        }

        Transform cam = ReferenceHub.PlayerCameraReference;
        Vector3 relDir = cam.TransformDirection(direction).NormalizeIgnoreY();

        fpcRole.FpcModule.Motor.ReceivedPosition = new RelativePosition(Position + (relDir * distance));
    }

    /// <summary>
    /// Start using the current item.
    /// </summary>
    public void StartUseItem()
    {
        if (CurrentItem is UsableItem usableItem)
        {
            UsableItemsController.ServerEmulateMessage(usableItem.Serial, StatusMessage.StatusType.Start);
        }
    }

    /// <summary>
    /// Cancel using the current item.
    /// </summary>
    public void CancelUseItem()
    {
        if (CurrentItem is UsableItem usableItem)
        {
            UsableItemsController.ServerEmulateMessage(usableItem.Serial, StatusMessage.StatusType.Cancel);
        }
    }

    /// <summary>
    /// Attempts to interact with the <paramref name="interactableCollider"/>.
    /// </summary>
    /// <param name="interactableCollider">The interactable object.</param>
    /// <returns><see langword="true"/> on success otherwise <see langword="false"/>.</returns>
    /// <remarks>
    /// This does not check if the interactible is in front of the dummy.
    /// </remarks>
    public bool TryInteract(InteractableCollider interactableCollider)
    {
        if (interactableCollider == null)
        {
            return false;
        }

        if (interactableCollider.Target == null)
        {
            return false;
        }

        // Validate interactable
        if (interactableCollider.Target is not IServerInteractable serverInteractable)
        {
            return false;
        }

        // Checks if user can interact.
        if (!InteractionCoordinator.GetSafeRule(serverInteractable).ServerCanInteract(ReferenceHub, interactableCollider))
        {
            return false;
        }

        serverInteractable.ServerInteract(ReferenceHub, interactableCollider.ColliderId);
        return true;
    }

    /// <summary>
    /// Interact with the <paramref name="serverInteractable"/>.
    /// </summary>
    /// <param name="serverInteractable">The interactable object.</param>
    /// <param name="colliderId">The id of the collider, it's used to determine which collider was exactly trigerred.</param>
    /// <remarks>
    /// This does not check if the interactible is in front of the dummy or if the server can interact with it.
    /// </remarks>
    public void Interact(IServerInteractable serverInteractable, byte colliderId = 0)
    {
        if (serverInteractable == null)
        {
            return;
        }

        serverInteractable.ServerInteract(ReferenceHub, colliderId);
    }

    /// <summary>
    /// Searches the given <paramref name="searchable"/>.
    /// </summary>
    /// <param name="searchable">The object to search.</param>
    /// <param name="maxSqrDistance">The max distance allowed for this search.</param>
    public void Search(ISearchable searchable, float maxSqrDistance = float.MaxValue)
    {
        if (searchable == null)
        {
            return;
        }

        if (!searchable.CanSearch)
        {
            return;
        }

        ISearchCompletor searchCompletor = searchable.GetSearchCompletor(ReferenceHub.searchCoordinator, maxSqrDistance);
        if (searchCompletor == null)
        {
            return;
        }

        if (!searchCompletor.ValidateStart())
        {
            return;
        }

        searchCompletor.Complete();
    }

    /// <summary>
    /// Despawns this dummy from the server.
    /// </summary>
    public void Despawn()
    {
        Despawn(this);
    }
}
