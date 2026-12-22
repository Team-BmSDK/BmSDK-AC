#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmGame;

/// <summary>
/// Class: REvidenceLog<br/>
/// (size = 88)
/// (flags = 134217874)
/// </summary>
public partial class REvidenceLog : BmSDK.GameObject, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.REvidenceLog", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as REvidenceLog.
    /// </summary>
    public static REvidenceLog DefaultObject => (REvidenceLog)StaticClass().DefaultObject;

    internal REvidenceLog() { }

    /// <summary>
    /// Constructs a new REvidenceLog
    /// </summary>
    public REvidenceLog(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, REvidenceLog Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected REvidenceLog(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<REvidenceLog>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<REvidenceLog>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<REvidenceLog>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<REvidenceLog>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<REvidenceLog>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<REvidenceLog>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<REvidenceLog>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<REvidenceLog>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_SetEvidenceAnnounced;
    /// <summary>
    /// Function: SetEvidenceAnnounced
    /// </summary>
    public unsafe virtual void SetEvidenceAnnounced(BmSDK.GameObject evidence)
    {
        if (__fn_SetEvidenceAnnounced?.IsValid != true) __fn_SetEvidenceAnnounced = this.FindFunction("SetEvidenceAnnounced", true);
        var funcManaged = __fn_SetEvidenceAnnounced;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(evidence, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetEvidenceFound;
    /// <summary>
    /// Function: SetEvidenceFound
    /// </summary>
    public unsafe virtual bool SetEvidenceFound(BmSDK.GameObject evidence)
    {
        if (__fn_SetEvidenceFound?.IsValid != true) __fn_SetEvidenceFound = this.FindFunction("SetEvidenceFound", true);
        var funcManaged = __fn_SetEvidenceFound;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(evidence, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_SetEvidenceScanned;
    /// <summary>
    /// Function: SetEvidenceScanned
    /// </summary>
    public unsafe virtual bool SetEvidenceScanned(BmSDK.BmGame.REvidenceInterface evidence)
    {
        if (__fn_SetEvidenceScanned?.IsValid != true) __fn_SetEvidenceScanned = this.FindFunction("SetEvidenceScanned", true);
        var funcManaged = __fn_SetEvidenceScanned;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(evidence, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_IsRoomUnlocked;
    /// <summary>
    /// Function: IsRoomUnlocked
    /// </summary>
    public unsafe virtual bool IsRoomUnlocked(BmSDK.FName roomName)
    {
        if (__fn_IsRoomUnlocked?.IsValid != true) __fn_IsRoomUnlocked = this.FindFunction("IsRoomUnlocked", true);
        var funcManaged = __fn_IsRoomUnlocked;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(roomName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_SetRoomUnlocked;
    /// <summary>
    /// Function: SetRoomUnlocked
    /// </summary>
    public unsafe virtual void SetRoomUnlocked(BmSDK.FName roomName, bool bUnLock, BmSDK.BmGame.RPlayerController PC)
    {
        if (__fn_SetRoomUnlocked?.IsValid != true) __fn_SetRoomUnlocked = this.FindFunction("SetRoomUnlocked", true);
        var funcManaged = __fn_SetRoomUnlocked;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(roomName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bUnLock, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PC, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RefreshRooms;
    /// <summary>
    /// Function: RefreshRooms
    /// </summary>
    public unsafe virtual void RefreshRooms()
    {
        if (__fn_RefreshRooms?.IsValid != true) __fn_RefreshRooms = this.FindFunction("RefreshRooms", true);
        var funcManaged = __fn_RefreshRooms;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HasEvidenceBeenFoundAndNotAnnounced;
    /// <summary>
    /// Function: HasEvidenceBeenFoundAndNotAnnounced
    /// </summary>
    public unsafe virtual bool HasEvidenceBeenFoundAndNotAnnounced(BmSDK.GameObject evidence)
    {
        if (__fn_HasEvidenceBeenFoundAndNotAnnounced?.IsValid != true) __fn_HasEvidenceBeenFoundAndNotAnnounced = this.FindFunction("HasEvidenceBeenFoundAndNotAnnounced", true);
        var funcManaged = __fn_HasEvidenceBeenFoundAndNotAnnounced;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(evidence, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_HasEvidenceBeenScanned;
    /// <summary>
    /// Function: HasEvidenceBeenScanned
    /// </summary>
    public unsafe virtual bool HasEvidenceBeenScanned(BmSDK.BmGame.REvidence evidence)
    {
        if (__fn_HasEvidenceBeenScanned?.IsValid != true) __fn_HasEvidenceBeenScanned = this.FindFunction("HasEvidenceBeenScanned", true);
        var funcManaged = __fn_HasEvidenceBeenScanned;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(evidence, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetFilterName;
    /// <summary>
    /// Function: GetFilterName
    /// </summary>
    public unsafe virtual BmSDK.FString GetFilterName()
    {
        if (__fn_GetFilterName?.IsValid != true) __fn_GetFilterName = this.FindFunction("GetFilterName", true);
        var funcManaged = __fn_GetFilterName;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_DeleteFilterAndAwardXp;
    /// <summary>
    /// Function: DeleteFilterAndAwardXp
    /// </summary>
    public unsafe virtual void DeleteFilterAndAwardXp()
    {
        if (__fn_DeleteFilterAndAwardXp?.IsValid != true) __fn_DeleteFilterAndAwardXp = this.FindFunction("DeleteFilterAndAwardXp", true);
        var funcManaged = __fn_DeleteFilterAndAwardXp;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetOwner;
    /// <summary>
    /// Function: SetOwner
    /// </summary>
    public unsafe virtual void SetOwner(BmSDK.BmGame.RPlayerController Owner)
    {
        if (__fn_SetOwner?.IsValid != true) __fn_SetOwner = this.FindFunction("SetOwner", true);
        var funcManaged = __fn_SetOwner;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Owner, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// ObjectProperty: Controller
    /// </summary>
    public unsafe BmSDK.BmGame.RPlayerController Controller
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPlayerController>(Ptr + 44); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 44); }
    }

    /// <summary>
    /// ArrayProperty: EvidenceItems
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.REvidence> EvidenceItems
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.REvidence>>(Ptr + 48); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 48); }
    }

    /// <summary>
    /// ArrayProperty: RoomNames
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.FName> RoomNames
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FName>>(Ptr + 60); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 60); }
    }

    /// <summary>
    /// StrProperty: LastEvidence
    /// </summary>
    public unsafe BmSDK.FString LastEvidence
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 72); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 72); }
    }

    /// <summary>
    /// FloatProperty: TimeToDisplayEvidenceFound
    /// </summary>
    public unsafe float TimeToDisplayEvidenceFound
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 84); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 84); }
    }
}
