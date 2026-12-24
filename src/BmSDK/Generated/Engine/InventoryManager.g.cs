namespace BmSDK.Engine;

/// <summary>
/// Base class to manage Pawn's inventory
/// <br/>This provides a simple interface to control and interact with the Pawn's inventory, such as weapons, items and ammunition.
/// </summary>
public partial class InventoryManager : BmSDK.Engine.Actor, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "Engine.InventoryManager", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as InventoryManager.
    /// </summary>
    public static InventoryManager DefaultObject => (InventoryManager)StaticClass().DefaultObject;

    internal InventoryManager() { }

    /// <summary>
    /// Constructs a new InventoryManager
    /// </summary>
    public InventoryManager(System.Numerics.Vector3 Location = default, BmSDK.Rotator Rotation = default, BmSDK.Engine.Actor Template = null, BmSDK.GameObject Owner = null, BmSDK.GameObject Instigator = null, BmSDK.Engine.Level Level = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => BmSDK.Framework.Game.SpawnActorInternal(StaticClass(), default, Location, Rotation, Template, Owner, Instigator, Level)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected InventoryManager(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<InventoryManager>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<InventoryManager>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<InventoryManager>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<InventoryManager>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<InventoryManager>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<InventoryManager>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<InventoryManager>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<InventoryManager>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_UpdateController;
    public unsafe virtual void UpdateController()
    {
        if (__fn_UpdateController?.IsValid != true) __fn_UpdateController = this.FindFunction("UpdateController", true);
        var funcManaged = __fn_UpdateController;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientWeaponSet;
    /// <summary>
    /// Weapon just given to a player, check if player should switch to this weapon
    /// <br/>Network: LocalPlayer
    /// <br/>Called from Weapon.ClientWeaponSet()
    /// </summary>
    public unsafe virtual void ClientWeaponSet(BmSDK.Engine.Weapon NewWeapon, bool bOptionalSet, bool bDoNotActivate = default)
    {
        if (__fn_ClientWeaponSet?.IsValid != true) __fn_ClientWeaponSet = this.FindFunction("ClientWeaponSet", true);
        var funcManaged = __fn_ClientWeaponSet;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewWeapon, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bOptionalSet, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bDoNotActivate, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ChangedWeapon;
    /// <summary>
    /// ChangedWeapon is called when the current weapon is finished being deactivated
    /// </summary>
    public unsafe virtual void ChangedWeapon()
    {
        if (__fn_ChangedWeapon?.IsValid != true) __fn_ChangedWeapon = this.FindFunction("ChangedWeapon", true);
        var funcManaged = __fn_ChangedWeapon;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearPendingWeapon;
    /// <summary>
    /// Clear pending weapon, put it in a good state.
    /// </summary>
    public unsafe virtual void ClearPendingWeapon()
    {
        if (__fn_ClearPendingWeapon?.IsValid != true) __fn_ClearPendingWeapon = this.FindFunction("ClearPendingWeapon", true);
        var funcManaged = __fn_ClearPendingWeapon;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CancelWeaponChange;
    /// <summary>
    /// Prevents player from being without a weapon.
    /// </summary>
    public unsafe virtual bool CancelWeaponChange()
    {
        if (__fn_CancelWeaponChange?.IsValid != true) __fn_CancelWeaponChange = this.FindFunction("CancelWeaponChange", true);
        var funcManaged = __fn_CancelWeaponChange;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_SetPendingWeapon;
    /// <summary>
    /// Set the pending weapon for switching.
    /// <br/>This shouldn't be called outside of SetCurrentWeapon()
    /// </summary>
    public unsafe virtual void SetPendingWeapon(BmSDK.Engine.Weapon DesiredWeapon, BmSDK.FName MovementStance, BmSDK.FName WeaponStance)
    {
        if (__fn_SetPendingWeapon?.IsValid != true) __fn_SetPendingWeapon = this.FindFunction("SetPendingWeapon", true);
        var funcManaged = __fn_SetPendingWeapon;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DesiredWeapon, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MovementStance, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(WeaponStance, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InternalSetCurrentWeapon;
    public unsafe void InternalSetCurrentWeapon(BmSDK.Engine.Weapon DesiredWeapon, BmSDK.FName MovementStance = default, BmSDK.FName WeaponStance = default)
    {
        if (__fn_InternalSetCurrentWeapon?.IsValid != true) __fn_InternalSetCurrentWeapon = StaticClass().DefaultObject.FindFunction("InternalSetCurrentWeapon", true);
        var funcManaged = __fn_InternalSetCurrentWeapon;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DesiredWeapon, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MovementStance, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(WeaponStance, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ServerSetCurrentWeapon;
    /// <summary>
    /// ServerSetCurrentWeapon begins the Putdown sequence on the server. This function makes the assumption that if TryPutDown succeeded on the client, it will succeed on the server. This function shouldn't be called from anywhere except SetCurrentWeapon
    /// <para/>
    /// Network: Dedicated Server
    /// </summary>
    public unsafe virtual void ServerSetCurrentWeapon(BmSDK.Engine.Weapon DesiredWeapon, BmSDK.FName MovementStance = default, BmSDK.FName WeaponStance = default)
    {
        if (__fn_ServerSetCurrentWeapon?.IsValid != true) __fn_ServerSetCurrentWeapon = this.FindFunction("ServerSetCurrentWeapon", true);
        var funcManaged = __fn_ServerSetCurrentWeapon;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DesiredWeapon, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MovementStance, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(WeaponStance, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetCurrentWeapon;
    /// <summary>
    /// Set DesiredWeapon as Current (Active) Weapon.
    /// <br/>Network: LocalPlayer
    /// </summary>
    /// <param name="DesiredWeapon">
    /// Desired weapon to assign to player
    /// </param>
    public unsafe virtual void SetCurrentWeapon(BmSDK.Engine.Weapon DesiredWeapon, BmSDK.FName MovementStance = default, BmSDK.FName WeaponStance = default)
    {
        if (__fn_SetCurrentWeapon?.IsValid != true) __fn_SetCurrentWeapon = this.FindFunction("SetCurrentWeapon", true);
        var funcManaged = __fn_SetCurrentWeapon;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DesiredWeapon, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MovementStance, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(WeaponStance, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_NextWeapon;
    /// <summary>
    /// Switches to Next weapon
    /// <br/>Network: Client
    /// </summary>
    public unsafe virtual void NextWeapon()
    {
        if (__fn_NextWeapon?.IsValid != true) __fn_NextWeapon = this.FindFunction("NextWeapon", true);
        var funcManaged = __fn_NextWeapon;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PrevWeapon;
    /// <summary>
    /// Switches to Previous weapon
    /// <br/>Network: Client
    /// </summary>
    public unsafe virtual void PrevWeapon()
    {
        if (__fn_PrevWeapon?.IsValid != true) __fn_PrevWeapon = this.FindFunction("PrevWeapon", true);
        var funcManaged = __fn_PrevWeapon;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SwitchToBestWeapon;
    /// <summary>
    /// Switch to best weapon available in loadout
    /// <br/>Network: LocalPlayer
    /// </summary>
    public unsafe virtual void SwitchToBestWeapon(bool bForceADifferentWeapon = default)
    {
        if (__fn_SwitchToBestWeapon?.IsValid != true) __fn_SwitchToBestWeapon = this.FindFunction("SwitchToBestWeapon", true);
        var funcManaged = __fn_SwitchToBestWeapon;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bForceADifferentWeapon, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetBestWeapon;
    /// <summary>
    /// returns the best weapon for this Pawn in loadout
    /// </summary>
    public unsafe virtual BmSDK.Engine.Weapon GetBestWeapon(bool bForceADifferentWeapon = default)
    {
        if (__fn_GetBestWeapon?.IsValid != true) __fn_GetBestWeapon = this.FindFunction("GetBestWeapon", true);
        var funcManaged = __fn_GetBestWeapon;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bForceADifferentWeapon, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Weapon>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetWeaponRatingFor;
    /// <summary>
    /// Returns a weight reflecting the desire to use the given weapon, used for AI and player best weapon selection.
    /// </summary>
    /// <returns>
    /// Weapon rating (range -1.f to 1.f)
    /// </returns>
    public unsafe virtual float GetWeaponRatingFor(BmSDK.Engine.Weapon W)
    {
        if (__fn_GetWeaponRatingFor?.IsValid != true) __fn_GetWeaponRatingFor = this.FindFunction("GetWeaponRatingFor", true);
        var funcManaged = __fn_GetWeaponRatingFor;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(W, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_DrawHUD;
    /// <summary>
    /// Hook called from HUD actor. Gives access to HUD and Canvas
    /// </summary>
    /// <param name="H">
    /// HUD
    /// </param>
    public unsafe virtual void DrawHUD(BmSDK.Engine.HUD H)
    {
        if (__name_DrawHUD.Index == 0) __name_DrawHUD = new("DrawHUD");
        var funcManaged = this.FindFunction(__name_DrawHUD, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(H, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OwnerDied;
    /// <summary>
    /// called when our owner is killed
    /// </summary>
    public unsafe virtual void OwnerDied()
    {
        if (__fn_OwnerDied?.IsValid != true) __fn_OwnerDied = this.FindFunction("OwnerDied", true);
        var funcManaged = __fn_OwnerDied;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DiscardInventory;
    /// <summary>
    /// Discard full inventory, generally because the owner died
    /// </summary>
    public unsafe virtual void DiscardInventory()
    {
        if (__fn_DiscardInventory?.IsValid != true) __fn_DiscardInventory = this.FindFunction("DiscardInventory", true);
        var funcManaged = __fn_DiscardInventory;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RemoveFromInventory;
    /// <summary>
    /// Attempts to remove an item from the inventory list if it exists.
    /// </summary>
    public unsafe virtual void RemoveFromInventory(BmSDK.Engine.Inventory ItemToRemove)
    {
        if (__fn_RemoveFromInventory?.IsValid != true) __fn_RemoveFromInventory = this.FindFunction("RemoveFromInventory", true);
        var funcManaged = __fn_RemoveFromInventory;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ItemToRemove, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_AddInventory;
    /// <summary>
    /// Adds an existing inventory item to the list.
    /// <br/>Returns true to indicate it was added, false if it was already in the list.
    /// </summary>
    /// <param name="NewItem">
    /// Item to add to inventory manager.
    /// </param>
    /// <returns>
    /// true if item was added, false otherwise.
    /// </returns>
    public unsafe virtual bool AddInventory(BmSDK.Engine.Inventory NewItem, bool bDoNotActivate = default)
    {
        if (__name_AddInventory.Index == 0) __name_AddInventory = new("AddInventory");
        var funcManaged = this.FindFunction(__name_AddInventory, false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewItem, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bDoNotActivate, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_CreateInventory;
    /// <summary>
    /// Spawns a new Inventory actor of NewInventoryItemClass type, and adds it to the Inventory Manager.
    /// </summary>
    /// <param name="NewInventoryItemClass">
    /// Class of inventory item to spawn and add.
    /// </param>
    /// <returns>
    /// Inventory actor, None if couldn't be spawned.
    /// </returns>
    public unsafe virtual BmSDK.Engine.Inventory CreateInventory(BmSDK.Class NewInventoryItemClass, bool bDoNotActivate = default)
    {
        if (__fn_CreateInventory?.IsValid != true) __fn_CreateInventory = this.FindFunction("CreateInventory", true);
        var funcManaged = __fn_CreateInventory;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewInventoryItemClass, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bDoNotActivate, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Inventory>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_FindInventoryType;
    /// <summary>
    /// returns the inventory item of the requested class if it exists in this inventory manager.
    /// </summary>
    /// <param name="DesiredClass">
    /// class of inventory item we're trying to find.
    /// </param>
    /// <param name="bAllowSubclass">
    /// whether subclasses of the desired class are acceptable
    /// </param>
    /// <returns>
    /// Inventory actor if found, None otherwise.
    /// </returns>
    public unsafe virtual BmSDK.Engine.Inventory FindInventoryType(BmSDK.Class DesiredClass, bool bAllowSubclass = default)
    {
        if (__fn_FindInventoryType?.IsValid != true) __fn_FindInventoryType = this.FindFunction("FindInventoryType", true);
        var funcManaged = __fn_FindInventoryType;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DesiredClass, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bAllowSubclass, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Inventory>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_HandlePickupQuery;
    /// <summary>
    /// Handle Pickup. Can Pawn pickup this item?
    /// </summary>
    /// <param name="ItemClass">
    /// Class of Inventory our Owner is trying to pick up
    /// </param>
    /// <param name="Pickup">
    /// the Actor containing that item (this may be a PickupFactory or it may be a DroppedPickup)
    /// </param>
    /// <returns>
    /// whether or not the Pickup actor should give its item to Other
    /// </returns>
    public unsafe virtual bool HandlePickupQuery(BmSDK.Class ItemClass, BmSDK.Engine.Actor Pickup)
    {
        if (__fn_HandlePickupQuery?.IsValid != true) __fn_HandlePickupQuery = this.FindFunction("HandlePickupQuery", true);
        var funcManaged = __fn_HandlePickupQuery;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ItemClass, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Pickup, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.FName __name_Destroyed;
    /// <summary>
    /// Event called when inventory manager is destroyed, called from Pawn.Destroyed()
    /// </summary>
    public unsafe override void Destroyed()
    {
        if (__name_Destroyed.Index == 0) __name_Destroyed = new("Destroyed");
        var funcManaged = this.FindFunction(__name_Destroyed, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetupFor;
    /// <summary>
    /// Setup Inventory for Pawn P.
    /// <br/>Override this to change inventory assignment (from a pawn to another)
    /// <br/>Network: Server only
    /// </summary>
    public unsafe virtual void SetupFor(BmSDK.Engine.Pawn P)
    {
        if (__fn_SetupFor?.IsValid != true) __fn_SetupFor = this.FindFunction("SetupFor", true);
        var funcManaged = __fn_SetupFor;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(P, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsPendingFire;
    public unsafe virtual bool IsPendingFire(BmSDK.Engine.Weapon InWeapon, int InFiringMode)
    {
        if (__fn_IsPendingFire?.IsValid != true) __fn_IsPendingFire = this.FindFunction("IsPendingFire", true);
        var funcManaged = __fn_IsPendingFire;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InWeapon, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InFiringMode, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_ClearPendingFire;
    public unsafe virtual void ClearPendingFire(BmSDK.Engine.Weapon InWeapon, int InFiringMode)
    {
        if (__fn_ClearPendingFire?.IsValid != true) __fn_ClearPendingFire = this.FindFunction("ClearPendingFire", true);
        var funcManaged = __fn_ClearPendingFire;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InWeapon, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InFiringMode, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetPendingFire;
    public unsafe virtual void SetPendingFire(BmSDK.Engine.Weapon InWeapon, int InFiringMode)
    {
        if (__fn_SetPendingFire?.IsValid != true) __fn_SetPendingFire = this.FindFunction("SetPendingFire", true);
        var funcManaged = __fn_SetPendingFire;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InWeapon, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InFiringMode, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetPendingFireLength;
    public unsafe virtual int GetPendingFireLength(BmSDK.Engine.Weapon InWeapon)
    {
        if (__fn_GetPendingFireLength?.IsValid != true) __fn_GetPendingFireLength = this.FindFunction("GetPendingFireLength", true);
        var funcManaged = __fn_GetPendingFireLength;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InWeapon, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_PostBeginPlay;
    public unsafe override void PostBeginPlay()
    {
        if (__name_PostBeginPlay.Index == 0) __name_PostBeginPlay = new("PostBeginPlay");
        var funcManaged = this.FindFunction(__name_PostBeginPlay, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// First inventory item in inventory linked list
    /// </summary>
    public unsafe BmSDK.Engine.Inventory InventoryChain
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Inventory>(Ptr + 428); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 428); }
    }

    /// <summary>
    /// Player will switch to PendingWeapon, once the current weapon has been put down.
    /// </summary>
    public unsafe BmSDK.Engine.Weapon PendingWeapon
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Weapon>(Ptr + 432); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 432); }
    }

    public unsafe BmSDK.Engine.Weapon LastAttemptedSwitchToWeapon
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Weapon>(Ptr + 436); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 436); }
    }

    /// <summary>
    /// if true, don't allow player to put down weapon without switching to another one
    /// </summary>
    public unsafe bool bMustHoldWeapon
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 440) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 440); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 440); }
    }

    /// <summary>
    /// Holds the current "Fire" status for both firing modes
    /// </summary>
    public unsafe BmSDK.TArray<int> PendingFire
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<int>>(Ptr + 444); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 444); }
    }
}
