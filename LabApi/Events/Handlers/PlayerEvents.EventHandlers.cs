using LabApi.Events.Arguments.PlayerEvents;

namespace LabApi.Events.Handlers;

/// <summary>
/// Handles all the events related to the player.
/// </summary>
public static partial class PlayerEvents
{
    #region Connection & VC

    /// <summary>
    /// Gets called when the player has joined.
    /// </summary>
    public static LabEvent<PlayerJoinedEventArgs> Joined = new();

    /// <summary>
    /// Gets called when the player is leaving.
    /// </summary>
    public static LabEvent<PlayerLeavingEventArgs> Leaving = new();

    /// <summary>
    /// Gets called when the player has left.
    /// </summary>
    public static LabEvent<PlayerLeftEventArgs> Left = new();

    /// <summary>
    /// Gets called when the player is receiving a voice message.
    /// </summary>
    public static LabEvent<PlayerReceivingVoiceMessageEventArgs> ReceivingVoiceMessage = new();

    /// <summary>
    /// Gets called when the player is sending a voice message.
    /// </summary>
    public static LabEvent<PlayerSendingVoiceMessageEventArgs> SendingVoiceMessage = new();

    /// <summary>
    /// Gets called <b>on a separate thread</b> when the player is pre-authenticating.
    /// <b>DO NOT call Unity APIs in handlers of this event; doing so may cause the server to crash.</b>
    /// </summary>
    public static LabEvent<PlayerPreAuthenticatingEventArgs> PreAuthenticating = new();

    /// <summary>
    /// Gets called <b>on a separate thread</b> when the player has pre-authenticated.
    /// <b>DO NOT call Unity APIs in handlers of this event; doing so may cause the server to crash.</b>
    /// </summary>
    public static LabEvent<PlayerPreAuthenticatedEventArgs> PreAuthenticated = new();

    /// <summary>
    /// Gets called when the player is using the intercom.
    /// </summary>
    public static LabEvent<PlayerUsingIntercomEventArgs> UsingIntercom = new();

    /// <summary>
    /// Gets called when the player has used the intercom.
    /// </summary>
    public static LabEvent<PlayerUsedIntercomEventArgs> UsedIntercom = new();

    #endregion

    #region Moderation

    /// <summary>
    /// Gets called when the player is being banned.
    /// </summary>
    public static LabEvent<PlayerBanningEventArgs> Banning = new();

    /// <summary>
    /// Gets called when the player is banned.
    /// </summary>
    public static LabEvent<PlayerBannedEventArgs> Banned = new();

    /// <summary>
    /// Gets called when the player is being kicked.
    /// </summary>
    public static LabEvent<PlayerKickingEventArgs> Kicking = new();

    /// <summary>
    /// Gets called when the player has been kicked.
    /// </summary>
    public static LabEvent<PlayerKickedEventArgs> Kicked = new();

    /// <summary>
    /// Gets called when the player is being muted.
    /// </summary>
    public static LabEvent<PlayerMutingEventArgs> Muting = new();

    /// <summary>
    /// Gets called when the player has been muted.
    /// </summary>
    public static LabEvent<PlayerMutedEventArgs> Muted = new();

    /// <summary>
    /// Gets called when the player is being unmuted.
    /// </summary>
    public static LabEvent<PlayerUnmutingEventArgs> Unmuting = new();

    /// <summary>
    /// Gets called when the player has been unmuted.
    /// </summary>
    public static LabEvent<PlayerUnmutedEventArgs> Unmuted = new();

    /// <summary>
    /// Gets called when the player is reporting a cheater.
    /// </summary>
    public static LabEvent<PlayerReportingCheaterEventArgs> ReportingCheater = new();

    /// <summary>
    /// Gets called when the player has reported a cheater.
    /// </summary>
    public static LabEvent<PlayerReportedCheaterEventArgs> ReportedCheater = new();

    /// <summary>
    /// Gets called when the player is reporting another player.
    /// </summary>
    public static LabEvent<PlayerReportingPlayerEventArgs> ReportingPlayer = new();

    /// <summary>
    /// Gets called when the player has reported another player.
    /// </summary>
    public static LabEvent<PlayerReportedPlayerEventArgs> ReportedPlayer = new();

    /// <summary>
    /// Gets called when the player is attempting to toggle noclip (pressed alt).
    /// </summary>
    public static LabEvent<PlayerTogglingNoclipEventArgs> TogglingNoclip = new();

    /// <summary>
    /// Gets called when the player has toggled the noclip.
    /// </summary>
    public static LabEvent<PlayerToggledNoclipEventArgs> ToggledNoclip = new();

    /// <summary>
    /// Gets called when the player is requesting the remote admin player list.
    /// </summary>
    public static LabEvent<PlayerRequestingRaPlayerListEventArgs> RequestingRaPlayerList = new();

    /// <summary>
    /// Gets called when the player had requested the remote admin player list.
    /// </summary>
    public static LabEvent<PlayerRequestedRaPlayerListEventArgs> RequestedRaPlayerList = new();

    /// <summary>
    /// Gets called when adding a target player to the remote admin player list while processing the request for the player.
    /// </summary>
    public static LabEvent<PlayerRaPlayerListAddingPlayerEventArgs> RaPlayerListAddingPlayer = new();

    /// <summary>
    /// Gets called when a target player was added to the remote admin player list while processing the request for the player.
    /// </summary>
    public static LabEvent<PlayerRaPlayerListAddedPlayerEventArgs> RaPlayerListAddedPlayer = new();

    /// <summary>
    /// Gets called when a player requested info for an unknown target in the remote admin.
    /// </summary>
    public static LabEvent<PlayerRequestedCustomRaInfoEventArgs> RequestedCustomRaInfo = new();

    /// <summary>
    /// Gets called when a player is requesting info for multiple players in the remote admin.
    /// </summary>
    public static LabEvent<PlayerRequestingRaPlayersInfoEventArgs> RequestingRaPlayersInfo = new();

    /// <summary>
    /// Gets called when a player had requested info for multiple players in the remote admin.
    /// </summary>
    public static LabEvent<PlayerRequestedRaPlayersInfoEventArgs> RequestedRaPlayersInfo = new();

    /// <summary>
    /// Gets called when a player is requesting info for a target player in the remote admin.
    /// </summary>
    public static LabEvent<PlayerRequestingRaPlayerInfoEventArgs> RequestingRaPlayerInfo = new();

    /// <summary>
    /// Gets called when a player had requested info for a target player in the remote admin.
    /// </summary>
    public static LabEvent<PlayerRequestedRaPlayerInfoEventArgs> RequestedRaPlayerInfo = new();

    #endregion

    #region Badges

    /// <summary>
    /// Gets called when the player is changing their global or local badge visibility.
    /// </summary>
    public static LabEvent<PlayerChangingBadgeVisibilityEventArgs> ChangingBadgeVisibility = new();

    /// <summary>
    /// Gets called when the player has changed their global or local badge visibility.
    /// </summary>
    public static LabEvent<PlayerChangedBadgeVisibilityEventArgs> ChangedBadgeVisibility = new();

    #endregion

    #region Player properties, inventory and effects

    /// <summary>
    /// Gets called when a players' nickname is changing.
    /// </summary>
    public static LabEvent<PlayerChangingNicknameEventArgs> ChangingNickname = new();

    /// <summary>
    /// Gets called when a players' nickname has changed.
    /// </summary>
    public static LabEvent<PlayerChangedNicknameEventArgs> ChangedNickname = new();

    /// <summary>
    /// Gets called when the player's group is changing.
    /// </summary>
    public static LabEvent<PlayerGroupChangingEventArgs> GroupChanging = new();

    /// <summary>
    /// Gets called when the player's group has changed.
    /// </summary>
    public static LabEvent<PlayerGroupChangedEventArgs> GroupChanged = new();

    /// <summary>
    /// Gets called when the player is receiving an effect.
    /// </summary>
    public static LabEvent<PlayerEffectUpdatingEventArgs> UpdatingEffect = new();

    /// <summary>
    /// Gets called when the player has received an effect.
    /// </summary>
    public static LabEvent<PlayerEffectUpdatedEventArgs> UpdatedEffect = new();

    /// <summary>
    /// Gets called when the player is dying.
    /// </summary>
    public static LabEvent<PlayerDyingEventArgs> Dying = new();

    /// <summary>
    /// Gets called when the player has died.
    /// </summary>
    public static LabEvent<PlayerDeathEventArgs> Death = new();

    /// <summary>
    /// Gets called when the player is getting hurt.
    /// </summary>
    public static LabEvent<PlayerHurtingEventArgs> Hurting = new();

    /// <summary>
    /// Gets called when the player has been hurt.
    /// </summary>
    public static LabEvent<PlayerHurtEventArgs> Hurt = new();

    /// <summary>
    /// Gets called when the player's role is changing.
    /// </summary>
    public static LabEvent<PlayerChangingRoleEventArgs> ChangingRole = new();

    /// <summary>
    /// Gets called when the player's role has changed.
    /// </summary>
    public static LabEvent<PlayerChangedRoleEventArgs> ChangedRole = new();

    /// <summary>
    /// Gets called when the player is being disarmed by another.
    /// </summary>
    public static LabEvent<PlayerCuffingEventArgs> Cuffing = new();

    /// <summary>
    /// Gets called when the player has been disarmed by another.
    /// </summary>
    public static LabEvent<PlayerCuffedEventArgs> Cuffed = new();

    /// <summary>
    /// Gets called when the player is being undisarmed.
    /// </summary>
    public static LabEvent<PlayerUncuffingEventArgs> Uncuffing = new();

    /// <summary>
    /// Gets called when the player has been undisarmed.
    /// </summary>
    public static LabEvent<PlayerUncuffedEventArgs> Uncuffed = new();

    /// <summary>
    /// Gets called when the player is receiving a loadout.
    /// </summary>
    public static LabEvent<PlayerReceivingLoadoutEventArgs> ReceivingLoadout = new();

    /// <summary>
    /// Gets called when the player has received a loadout.
    /// </summary>
    public static LabEvent<PlayerReceivedLoadoutEventArgs> ReceivedLoadout = new();

    /// <summary>
    /// Gets called when the player is spawning.
    /// </summary>
    public static LabEvent<PlayerSpawningEventArgs> Spawning = new();

    /// <summary>
    /// Gets called when the player has spawned.
    /// </summary>
    public static LabEvent<PlayerSpawnedEventArgs> Spawned = new();

    #endregion

    #region Items

    /// <summary>
    /// Gets called when the player is changing their held item.
    /// </summary>
    public static LabEvent<PlayerChangingItemEventArgs> ChangingItem = new();

    /// <summary>
    /// Gets called when the player has changed their held item.
    /// </summary>
    public static LabEvent<PlayerChangedItemEventArgs> ChangedItem = new();

    /// <summary>
    /// Gets called when the player is dropping ammo.
    /// </summary>
    public static LabEvent<PlayerDroppingAmmoEventArgs> DroppingAmmo = new();

    /// <summary>
    /// Gets called when the player has dropped ammo.
    /// </summary>
    public static LabEvent<PlayerDroppedAmmoEventArgs> DroppedAmmo = new();

    /// <summary>
    /// Gets called when the player is dropping an item.
    /// </summary>
    public static LabEvent<PlayerDroppingItemEventArgs> DroppingItem = new();

    /// <summary>
    /// Gets called when the player has dropped an item.
    /// </summary>
    public static LabEvent<PlayerDroppedItemEventArgs> DroppedItem = new();

    /// <summary>
    /// Gets called when the player is picking up ammo.
    /// </summary>
    public static LabEvent<PlayerPickingUpAmmoEventArgs> PickingUpAmmo = new();

    /// <summary>
    /// Gets called when the player has picked up ammo.
    /// </summary>
    public static LabEvent<PlayerPickedUpAmmoEventArgs> PickedUpAmmo = new();

    /// <summary>
    /// Gets called when the player is picking up armor.
    /// </summary>
    public static LabEvent<PlayerPickingUpArmorEventArgs> PickingUpArmor = new();

    /// <summary>
    /// Gets called when the player has picked up armor.
    /// </summary>
    public static LabEvent<PlayerPickedUpArmorEventArgs> PickedUpArmor = new();

    /// <summary>
    /// Gets called when the player is picking up an item.
    /// </summary>
    public static LabEvent<PlayerPickingUpItemEventArgs> PickingUpItem = new();

    /// <summary>
    /// Gets called when the player has picked up an item.
    /// </summary>
    public static LabEvent<PlayerPickedUpItemEventArgs> PickedUpItem = new();

    /// <summary>
    /// Gets called when the player is picking up SCP-330.
    /// </summary>
    public static LabEvent<PlayerPickingUpScp330EventArgs> PickingUpScp330 = new();

    /// <summary>
    /// Gets called when the player has picked up SCP-330.
    /// </summary>
    public static LabEvent<PlayerPickedUpScp330EventArgs> PickedUpScp330 = new();

    /// <summary>
    /// Gets called when the player has searched for ammo.
    /// </summary>
    public static LabEvent<PlayerSearchedAmmoEventArgs> SearchedAmmo = new();

    /// <summary>
    /// Gets called when the player is searching for armor.
    /// </summary>
    public static LabEvent<PlayerSearchingArmorEventArgs> SearchingArmor = new();

    /// <summary>
    /// Gets called when the player has searched for armor.
    /// </summary>
    public static LabEvent<PlayerSearchedArmorEventArgs> SearchedArmor = new();

    /// <summary>
    /// Gets called when the player is searching a pickup.
    /// </summary>
    public static LabEvent<PlayerSearchingPickupEventArgs> SearchingPickup = new();

    /// <summary>
    /// Gets called when the player has interacted with an invisible interactable toy.
    /// </summary>
    public static LabEvent<PlayerInteractedToyEventArgs> InteractedToy = new();

    /// <summary>
    /// Gets called when the player has searched a pickup.
    /// </summary>
    public static LabEvent<PlayerSearchedPickupEventArgs> SearchedPickup = new();

    /// <summary>
    /// Gets called when the player is searching for ammo.
    /// </summary>
    public static LabEvent<PlayerSearchingAmmoEventArgs> SearchingAmmo = new();

    /// <summary>
    /// Gets called when the player is throwing an item.
    /// </summary>
    public static LabEvent<PlayerThrowingItemEventArgs> ThrowingItem = new();

    /// <summary>
    /// Gets called when the player has thrown an item.
    /// </summary>
    public static LabEvent<PlayerThrewItemEventArgs> ThrewItem = new();

    /// <summary>
    /// Gets called when the player is throwing a projectile.
    /// </summary>
    public static LabEvent<PlayerThrowingProjectileEventArgs> ThrowingProjectile = new();

    /// <summary>
    /// Gets called when the player has thrown a projectile.
    /// </summary>
    public static LabEvent<PlayerThrewProjectileEventArgs> ThrewProjectile = new();

    /// <summary>
    /// Gets called when the player wants to inspect any keycard item.
    /// </summary>
    public static LabEvent<PlayerInspectingKeycardEventArgs> InspectingKeycard = new();

    /// <summary>
    /// Gets called when the player inspected keycard item.
    /// </summary>
    public static LabEvent<PlayerInspectedKeycardEventArgs> InspectedKeycard = new();

    /// <summary>
    /// Gets called when the player requests to spin the revolver.
    /// </summary>
    public static LabEvent<PlayerSpinningRevolverEventArgs> SpinningRevolver = new();

    /// <summary>
    /// Gets called when the player spinned the revolver.
    /// </summary>
    public static LabEvent<PlayerSpinnedRevolverEventArgs> SpinnedRevolver = new();

    /// <summary>
    /// Gets called when the player toggled disruptor firing mode.
    /// </summary>
    public static LabEvent<PlayerToggledDisruptorFiringModeEventArgs> ToggledDisruptorFiringMode = new();

    /// <summary>
    /// Gets called when the player wants to inspect any item.
    /// </summary>
    /// <remarks>
    /// Keycard and Items that cannot be inspected will not run this event.
    /// </remarks>
    public static LabEvent<PlayerInspectingItemEventArgs> InspectingItem = new();

    /// <summary>
    /// Gets called when the player inspected item.
    /// </summary>
    /// <remarks>
    /// Keycard and Items that cannot be inspected will not run this event.
    /// </remarks>
    public static LabEvent<PlayerInspectedItemEventArgs> InspectedItem = new();

    #endregion

    #region Item Actions and Interactions

    /// <summary>
    /// Gets called when the player is using an item.
    /// </summary>
    public static LabEvent<PlayerUsingItemEventArgs> UsingItem = new();

    /// <summary>
    /// Gets called when the player has used an item.
    /// </summary>
    public static LabEvent<PlayerUsedItemEventArgs> UsedItem = new();

    /// <summary>
    /// Gets called when the player is about to complete using an item.
    /// </summary>
    public static LabEvent<PlayerItemUsageEffectsApplyingEventArgs> ItemUsageEffectsApplying = new();

    /// <summary>
    /// Gets called when the player is using the radio.
    /// </summary>
    public static LabEvent<PlayerUsingRadioEventArgs> UsingRadio = new();

    /// <summary>
    /// Gets called when the player has used the radio.
    /// </summary>
    public static LabEvent<PlayerUsedRadioEventArgs> UsedRadio = new();

    ///// <summary>
    ///// Gets called when the player is aiming the weapon.
    ///// </summary>
    // public static LabEvent<PlayerAimingWeaponEventArgs> AimingWeapon = new();

    /// <summary>
    /// Gets called when the player aimed the weapon.
    /// </summary>
    public static LabEvent<PlayerAimedWeaponEventArgs> AimedWeapon = new();

    /// <summary>
    /// Gets called when the player is dry-firing a weapon.
    /// </summary>
    public static LabEvent<PlayerDryFiringWeaponEventArgs> DryFiringWeapon = new();

    /// <summary>
    /// Gets called when the player has dry-fired a weapon.
    /// </summary>
    public static LabEvent<PlayerDryFiredWeaponEventArgs> DryFiredWeapon = new();

    /// <summary>
    /// Gets called when the player is unloading a weapon.
    /// </summary>
    public static LabEvent<PlayerUnloadingWeaponEventArgs> UnloadingWeapon = new();

    /// <summary>
    /// Gets called when the player has unloaded a weapon.
    /// </summary>
    public static LabEvent<PlayerUnloadedWeaponEventArgs> UnloadedWeapon = new();

    /// <summary>
    /// Gets called when the player is reloading a weapon.
    /// </summary>
    public static LabEvent<PlayerReloadingWeaponEventArgs> ReloadingWeapon = new();

    /// <summary>
    /// Gets called when the player has reloaded a weapon.
    /// </summary>
    public static LabEvent<PlayerReloadedWeaponEventArgs> ReloadedWeapon = new();

    /// <summary>
    /// Gets called when the player is shooting from a weapon.
    /// </summary>
    public static LabEvent<PlayerShootingWeaponEventArgs> ShootingWeapon = new();

    /// <summary>
    /// Gets called when the player has shot from a weapon.
    /// </summary>
    public static LabEvent<PlayerShotWeaponEventArgs> ShotWeapon = new();

    /// <summary>
    /// Gets called when player is changing weapon attachments.
    /// </summary>
    public static LabEvent<PlayerChangingAttachmentsEventArgs> ChangingAttachments = new();

    /// <summary>
    /// Gets called when player has changed weapon attachments.
    /// </summary>
    public static LabEvent<PlayerChangedAttachmentsEventArgs> ChangedAttachments = new();

    /// <summary>
    /// Gets called when player is changing weapon attachments preferences.
    /// </summary>
    public static LabEvent<PlayerSendingAttachmentsPrefsEventArgs> SendingAttachmentsPrefs = new();

    /// <summary>
    /// Gets called when player has changed weapon attachments preferences.
    /// </summary>
    public static LabEvent<PlayerSentAttachmentsPrefsEventArgs> SentAttachmentsPrefs = new();

    /// <summary>
    /// Gets called when the player is cancelling the use of an item.
    /// </summary>
    public static LabEvent<PlayerCancellingUsingItemEventArgs> CancellingUsingItem = new();

    /// <summary>
    /// Gets called when the player has cancelled the use of an item.
    /// </summary>
    public static LabEvent<PlayerCancelledUsingItemEventArgs> CancelledUsingItem = new();

    /// <summary>
    /// Gets called when the player is changing range of their radio.
    /// </summary>
    public static LabEvent<PlayerChangingRadioRangeEventArgs> ChangingRadioRange = new();

    /// <summary>
    /// Gets called when the player has changed range of their radio.
    /// </summary>
    public static LabEvent<PlayerChangedRadioRangeEventArgs> ChangedRadioRange = new();

    /// <summary>
    /// Gets called when processing a player's interaction with the jailbird item.
    /// </summary>
    public static LabEvent<PlayerProcessingJailbirdMessageEventArgs> ProcessingJailbirdMessage = new();

    /// <summary>
    /// Gets called when processed the player's interaction with the jailbird item.
    /// </summary>
    public static LabEvent<PlayerProcessedJailbirdMessageEventArgs> ProcessedJailbirdMessage = new();

    /// <summary>
    /// Gets called when the player is toggling a flashlight.
    /// </summary>
    public static LabEvent<PlayerTogglingFlashlightEventArgs> TogglingFlashlight = new();

    /// <summary>
    /// Gets called when the player has toggled a flashlight.
    /// </summary>
    public static LabEvent<PlayerToggledFlashlightEventArgs> ToggledFlashlight = new();

    /// <summary>
    /// Gets called when the player is toggling a weapon flashlight.
    /// </summary>
    public static LabEvent<PlayerTogglingWeaponFlashlightEventArgs> TogglingWeaponFlashlight = new();

    /// <summary>
    /// Gets called when the player has toggled a weapon flashlight.
    /// </summary>
    public static LabEvent<PlayerToggledWeaponFlashlightEventArgs> ToggledWeaponFlashlight = new();

    /// <summary>
    /// Gets called when the player is toggling a radio.
    /// </summary>
    public static LabEvent<PlayerTogglingRadioEventArgs> TogglingRadio = new();

    /// <summary>
    /// Gets called when the player has toggled a radio.
    /// </summary>
    public static LabEvent<PlayerToggledRadioEventArgs> ToggledRadio = new();

    /// <summary>
    /// Gets called when player successfully jumps. Not called when jumping is prevented by status effects.
    /// </summary>
    public static LabEvent<PlayerJumpedEventArgs> Jumped = new();

    /// <summary>
    /// Gets called when player's movement state change. Such as from walking to running, sneaking and opposite way around.
    /// </summary>
    public static LabEvent<PlayerMovementStateChangedEventArgs> MovementStateChanged = new();

    /// <summary>
    /// Gets called when processing a player's interaction with the Scp1509 item.
    /// </summary>
    public static LabEvent<PlayerProcessingScp1509MessageEventArgs> ProcessingScp1509Message = new();

    /// <summary>
    /// Gets called after a player's interaction with the Scp1509 item is processed.
    /// </summary>
    public static LabEvent<PlayerProcessedScp1509MessageEventArgs> ProcessedScp1509Message = new();

    /// <summary>
    /// Gets called when a player is about to be resurrected with the Scp1509 item.
    /// </summary>
    public static LabEvent<PlayerScp1509ResurrectingEventArgs> Scp1509Resurrecting = new();

    /// <summary>
    /// Gets called after a player has been resurrected with the Scp1509 item.
    /// </summary>
    public static LabEvent<PlayerScp1509ResurrectedEventArgs> Scp1509Resurrected = new();

    /// <summary>
    /// Gets called before the hitreg applying damage.
    /// </summary>
    /// <remarks>
    /// Runs in <see cref="InventorySystem.Items.Firearms.Modules.HitscanHitregModuleBase.ServerApplyDamage"/>.
    /// </remarks>
    public static LabEvent<PlayerHitregApplyingDamageEventArgs> HitregApplyingDamage = new();

    #endregion

    #region World Interaction

    /// <summary>
    /// Gets called when the player is damaging a shooting target toy.
    /// </summary>
    public static LabEvent<PlayerDamagingShootingTargetEventArgs> DamagingShootingTarget = new();

    /// <summary>
    /// Gets called when the player has damaged a shooting target toy.
    /// </summary>
    public static LabEvent<PlayerDamagedShootingTargetEventArgs> DamagedShootingTarget = new();

    /// <summary>
    /// Gets called when the player is damaging a window.
    /// </summary>
    public static LabEvent<PlayerDamagingWindowEventArgs> DamagingWindow = new();

    /// <summary>
    /// Gets called when the player has damaged a window.
    /// </summary>
    public static LabEvent<PlayerDamagedWindowEventArgs> DamagedWindow = new();

    /// <summary>
    /// Gets called when the player is entering the pocket dimension.
    /// </summary>
    public static LabEvent<PlayerEnteringPocketDimensionEventArgs> EnteringPocketDimension = new();

    /// <summary>
    /// Gets called when the player has entered the pocket dimension.
    /// </summary>
    public static LabEvent<PlayerEnteredPocketDimensionEventArgs> EnteredPocketDimension = new();

    /// <summary>
    /// Gets called when the player is leaving the pocket dimension.
    /// </summary>
    public static LabEvent<PlayerLeavingPocketDimensionEventArgs> LeavingPocketDimension = new();

    /// <summary>
    /// Gets called when the player has left the pocket dimension.
    /// </summary>
    public static LabEvent<PlayerLeftPocketDimensionEventArgs> LeftPocketDimension = new();

    /// <summary>
    /// Gets called when the player is triggering a <see cref="TeslaGate"/>.
    /// </summary>
    public static LabEvent<PlayerTriggeringTeslaEventArgs> TriggeringTesla = new();

    /// <summary>
    /// Gets called when the player has triggered a <see cref="TeslaGate"/>.
    /// </summary>
    public static LabEvent<PlayerTriggeredTeslaEventArgs> TriggeredTesla = new();

    /// <summary>
    /// Gets called when the player is escaping.
    /// </summary>
    public static LabEvent<PlayerEscapingEventArgs> Escaping = new();

    /// <summary>
    /// Gets called when the player has escaped.
    /// </summary>
    public static LabEvent<PlayerEscapedEventArgs> Escaped = new();

    /// <summary>
    /// Gets called when the player is flipping a coin.
    /// </summary>
    public static LabEvent<PlayerFlippingCoinEventArgs> FlippingCoin = new();

    /// <summary>
    /// Gets called when the player has flipped a coin.
    /// </summary>
    public static LabEvent<PlayerFlippedCoinEventArgs> FlippedCoin = new();

    /// <summary>
    /// Gets called when the player is searching an interactable toy.
    /// </summary>
    public static LabEvent<PlayerSearchingToyEventArgs> SearchingToy = new();

    /// <summary>
    /// Gets called when the player has searched an interactable toy.
    /// </summary>
    public static LabEvent<PlayerSearchedToyEventArgs> SearchedToy = new();

    /// <summary>
    /// Gets called when the player aborts their interactable toy search.
    /// </summary>
    public static LabEvent<PlayerSearchToyAbortedEventArgs> SearchToyAborted = new();

    /// <summary>
    /// Gets called when the player is sending a voice message.
    /// </summary>
    public static LabEvent<PlayerIdlingTeslaEventArgs> IdlingTesla = new();

    /// <summary>
    /// Gets called when a player was close enough to a Tesla-Gate for it to idle.
    /// </summary>
    public static LabEvent<PlayerIdledTeslaEventArgs> IdledTesla = new();

    /// <summary>
    /// Gets called when the player is interacting with a door.
    /// </summary>
    public static LabEvent<PlayerInteractingDoorEventArgs> InteractingDoor = new();

    /// <summary>
    /// Gets called when the player has interacted with a door.
    /// </summary>
    public static LabEvent<PlayerInteractedDoorEventArgs> InteractedDoor = new();

    /// <summary>
    /// Gets called when the player is interacting with an elevator.
    /// </summary>
    public static LabEvent<PlayerInteractingElevatorEventArgs> InteractingElevator = new();

    /// <summary>
    /// Gets called when the player has interacted with an elevator.
    /// </summary>
    public static LabEvent<PlayerInteractedElevatorEventArgs> InteractedElevator = new();

    /// <summary>
    /// Gets called when the player is interacting with a generator.
    /// </summary>
    public static LabEvent<PlayerInteractingGeneratorEventArgs> InteractingGenerator = new();

    /// <summary>
    /// Gets called when the player has interacted with a generator.
    /// </summary>
    public static LabEvent<PlayerInteractedGeneratorEventArgs> InteractedGenerator = new();

    /// <summary>
    /// Gets called when the player is opening a generator.
    /// </summary>
    public static LabEvent<PlayerOpeningGeneratorEventArgs> OpeningGenerator = new();

    /// <summary>
    /// Gets called when the player has opened a generator.
    /// </summary>
    public static LabEvent<PlayerOpenedGeneratorEventArgs> OpenedGenerator = new();

    /// <summary>
    /// Gets called when the player is activating the generator.
    /// </summary>
    public static LabEvent<PlayerActivatingGeneratorEventArgs> ActivatingGenerator = new();

    /// <summary>
    /// Gets called when the player activates the generator.
    /// </summary>
    public static LabEvent<PlayerActivatedGeneratorEventArgs> ActivatedGenerator = new();

    /// <summary>
    /// Gets called when the player is deactivating the generator.
    /// </summary>
    public static LabEvent<PlayerDeactivatingGeneratorEventArgs> DeactivatingGenerator = new();

    /// <summary>
    /// Gets called when the player has deactivated the generator.
    /// </summary>
    public static LabEvent<PlayerDeactivatedGeneratorEventArgs> DeactivatedGenerator = new();

    /// <summary>
    /// Gets called when the player is unlocking the generator.
    /// </summary>
    public static LabEvent<PlayerUnlockingGeneratorEventArgs> UnlockingGenerator = new();

    /// <summary>
    /// Gets called when the player unlocked the generator.
    /// </summary>
    public static LabEvent<PlayerUnlockedGeneratorEventArgs> UnlockedGenerator = new();

    /// <summary>
    /// Gets called when the player is closing the generator.
    /// </summary>
    public static LabEvent<PlayerClosingGeneratorEventArgs> ClosingGenerator = new();

    /// <summary>
    /// Gets called when the player has closed the generator.
    /// </summary>
    public static LabEvent<PlayerClosedGeneratorEventArgs> ClosedGenerator = new();

    /// <summary>
    /// Gets called when the player is interacting with a locker.
    /// </summary>
    public static LabEvent<PlayerInteractingLockerEventArgs> InteractingLocker = new();

    /// <summary>
    /// Gets called when the player has interacted with a locker.
    /// </summary>
    public static LabEvent<PlayerInteractedLockerEventArgs> InteractedLocker = new();

    /// <summary>
    /// Gets called when the player is interacting with SCP-330.
    /// </summary>
    public static LabEvent<PlayerInteractingScp330EventArgs> InteractingScp330 = new();

    /// <summary>
    /// Gets called when the player has interacted with SCP-330.
    /// </summary>
    public static LabEvent<PlayerInteractedScp330EventArgs> InteractedScp330 = new();

    /// <summary>
    /// Gets called when the player is interacting with a shooting target.
    /// </summary>
    public static LabEvent<PlayerInteractingShootingTargetEventArgs> InteractingShootingTarget = new();

    /// <summary>
    /// Gets called when the player has interacted with a shooting target.
    /// </summary>
    public static LabEvent<PlayerInteractedShootingTargetEventArgs> InteractedShootingTarget = new();

    /// <summary>
    /// Gets called when blood of the player is being placed.
    /// </summary>
    public static LabEvent<PlayerPlacingBloodEventArgs> PlacingBlood = new();

    /// <summary>
    /// Gets called when blood of the player was placed.
    /// </summary>
    public static LabEvent<PlayerPlacedBloodEventArgs> PlacedBlood = new();

    /// <summary>
    /// Gets called when the bullet hole is being placed.
    /// </summary>
    public static LabEvent<PlayerPlacingBulletHoleEventArgs> PlacingBulletHole = new();

    /// <summary>
    /// Gets called when the bullet hole has been placed.
    /// </summary>
    public static LabEvent<PlayerPlacedBulletHoleEventArgs> PlacedBulletHole = new();

    /// <summary>
    /// Gets called when ragdoll is being spawned.
    /// </summary>
    public static LabEvent<PlayerSpawningRagdollEventArgs> SpawningRagdoll = new();

    /// <summary>
    /// Gets called when ragdoll has been spawned.
    /// </summary>
    public static LabEvent<PlayerSpawnedRagdollEventArgs> SpawnedRagdoll = new();

    /// <summary>
    /// Gets called when warhead button on surface is being unlocked.
    /// </summary>
    public static LabEvent<PlayerUnlockingWarheadButtonEventArgs> UnlockingWarheadButton = new();

    /// <summary>
    /// Gets called when warhead button on surface has been unlocked.
    /// </summary>
    public static LabEvent<PlayerUnlockedWarheadButtonEventArgs> UnlockedWarheadButton = new();

    /// <summary>
    /// Gets called when the player has meet the requirements of an achievement.
    /// </summary>
    public static LabEvent<PlayerReceivedAchievementEventArgs> ReceivedAchievement = new();

    /// <summary>
    /// Gets called when player's last known room changes.
    /// </summary>
    public static LabEvent<PlayerRoomChangedEventArgs> RoomChanged = new();

    /// <summary>
    /// Gets called when player's last known zone changes.
    /// </summary>
    public static LabEvent<PlayerZoneChangedEventArgs> ZoneChanged = new();

    /// <summary>
    /// Gets called when player interacts with warhead lever.
    /// </summary>
    public static LabEvent<PlayerInteractingWarheadLeverEventArgs> InteractingWarheadLever = new();

    /// <summary>
    /// Gets called when player interacted with warhead lever.
    /// </summary>
    public static LabEvent<PlayerInteractedWarheadLeverEventArgs> InteractedWarheadLever = new();

    /// <summary>
    /// Gets called when a hitmarker is being sent to a player.
    /// </summary>
    public static LabEvent<PlayerSendingHitmarkerEventArgs> SendingHitmarker = new();

    /// <summary>
    /// Gets called when a hitmarker is sent to a player.
    /// </summary>
    public static LabEvent<PlayerSentHitmarkerEventArgs> SentHitmarker = new();

    /// <summary>
    /// Gets called when a hitmarker permission is checked for a player.
    /// </summary>
    public static LabEvent<PlayerCheckedHitmarkerEventArgs> CheckedHitmarker = new();

    /// <summary>
    /// Gets called when a door is being damaged.
    /// </summary>
    public static LabEvent<PlayerDoorDamagingEventArgs> DoorDamaging = new();

    /// <summary>
    /// Gets called when a door has been damaged.
    /// </summary>
    public static LabEvent<PlayerDoorDamagedEventArgs> DoorDamaged = new();

    #endregion

    #region Spectating

    /// <summary>
    /// Gets called when the player has changed the spectated player.
    /// </summary>
    public static LabEvent<PlayerChangedSpectatorEventArgs> ChangedSpectator = new();

    #endregion

    #region Hazards

    /// <summary>
    /// Gets called when player is entering any environmental hazard.
    /// </summary>
    public static LabEvent<PlayerEnteringHazardEventArgs> EnteringHazard = new();

    /// <summary>
    /// Gets called when player has entered any environmental hazard.
    /// </summary>
    public static LabEvent<PlayerEnteredHazardEventArgs> EnteredHazard = new();

    /// <summary>
    /// Gets called when player has entered any environmental hazard.
    /// </summary>
    public static LabEvent<PlayersStayingInHazardEventArgs> StayingInHazard = new();

    /// <summary>
    /// Gets called when player is leaving any environmental hazard.
    /// </summary>
    public static LabEvent<PlayerLeavingHazardEventArgs> LeavingHazard = new();

    /// <summary>
    /// Gets called when player has left any environmental hazard.
    /// </summary>
    public static LabEvent<PlayerLeftHazardEventArgs> LeftHazard = new();

    /// <summary>
    /// Gets called when a player has validated the visibility of a target player.
    /// </summary>
    public static LabEvent<PlayerValidatedVisibilityEventArgs> ValidatedVisibility = new();

    #endregion

    #region Scp1344

    /// <summary>
    /// Gets called when player detects enemy player using SCP-1344.
    /// </summary>
    public static LabEvent<PlayerDetectedByScp1344EventArgs> DetectedByScp1344 = new();

    #endregion
}