#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.Engine;

/// <summary>
/// Class: DownloadableContentManager<br/>
/// (size = 216)
/// (flags = 134217874)
/// </summary>
public partial class DownloadableContentManager : BmSDK.GameObject, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "Engine.DownloadableContentManager", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as DownloadableContentManager.
    /// </summary>
    public static DownloadableContentManager DefaultObject => (DownloadableContentManager)StaticClass().DefaultObject;

    internal DownloadableContentManager() { }

    /// <summary>
    /// Constructs a new DownloadableContentManager
    /// </summary>
    public DownloadableContentManager(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, DownloadableContentManager Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected DownloadableContentManager(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<DownloadableContentManager>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<DownloadableContentManager>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<DownloadableContentManager>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<DownloadableContentManager>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<DownloadableContentManager>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<DownloadableContentManager>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<DownloadableContentManager>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<DownloadableContentManager>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_RefreshDLCEnumComplete;
    /// <summary>
    /// Function: RefreshDLCEnumComplete
    /// </summary>
    public unsafe virtual void RefreshDLCEnumComplete()
    {
        if (__name_RefreshDLCEnumComplete.Index == 0) __name_RefreshDLCEnumComplete = new("RefreshDLCEnumComplete");
        var funcManaged = this.FindFunction(__name_RefreshDLCEnumComplete, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_RefreshDLC;
    /// <summary>
    /// Function: RefreshDLC
    /// </summary>
    public unsafe virtual void RefreshDLC()
    {
        if (__name_RefreshDLC.Index == 0) __name_RefreshDLC = new("RefreshDLC");
        var funcManaged = this.FindFunction(__name_RefreshDLC, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetListOfBadBundles;
    /// <summary>
    /// Function: GetListOfBadBundles
    /// </summary>
    public unsafe virtual BmSDK.TArray<BmSDK.FString> GetListOfBadBundles(bool bCorrupt)
    {
        if (__fn_GetListOfBadBundles?.IsValid != true) __fn_GetListOfBadBundles = this.FindFunction("GetListOfBadBundles", true);
        var funcManaged = __fn_GetListOfBadBundles;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bCorrupt, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FString>>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_AreAnyBundlesInvalidUser;
    /// <summary>
    /// Function: AreAnyBundlesInvalidUser
    /// </summary>
    public unsafe virtual bool AreAnyBundlesInvalidUser()
    {
        if (__fn_AreAnyBundlesInvalidUser?.IsValid != true) __fn_AreAnyBundlesInvalidUser = this.FindFunction("AreAnyBundlesInvalidUser", true);
        var funcManaged = __fn_AreAnyBundlesInvalidUser;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_AreAnyBundlesCorrupt;
    /// <summary>
    /// Function: AreAnyBundlesCorrupt
    /// </summary>
    public unsafe virtual bool AreAnyBundlesCorrupt()
    {
        if (__fn_AreAnyBundlesCorrupt?.IsValid != true) __fn_AreAnyBundlesCorrupt = this.FindFunction("AreAnyBundlesCorrupt", true);
        var funcManaged = __fn_AreAnyBundlesCorrupt;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_ClearALLDLC;
    /// <summary>
    /// Function: ClearALLDLC
    /// </summary>
    public unsafe virtual void ClearALLDLC()
    {
        if (__fn_ClearALLDLC?.IsValid != true) __fn_ClearALLDLC = this.FindFunction("ClearALLDLC", true);
        var funcManaged = __fn_ClearALLDLC;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Init;
    /// <summary>
    /// Function: Init
    /// </summary>
    public unsafe virtual void Init()
    {
        if (__fn_Init?.IsValid != true) __fn_Init = this.FindFunction("Init", true);
        var funcManaged = __fn_Init;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FlushOpenHandles;
    /// <summary>
    /// Function: FlushOpenHandles
    /// </summary>
    public unsafe virtual void FlushOpenHandles()
    {
        if (__fn_FlushOpenHandles?.IsValid != true) __fn_FlushOpenHandles = this.FindFunction("FlushOpenHandles", true);
        var funcManaged = __fn_FlushOpenHandles;
        byte* paramsPtr = stackalloc byte[0];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return;
    }

    private static BmSDK.Function __fn_ClearDLC;
    /// <summary>
    /// Function: ClearDLC
    /// </summary>
    public unsafe virtual void ClearDLC()
    {
        if (__fn_ClearDLC?.IsValid != true) __fn_ClearDLC = this.FindFunction("ClearDLC", true);
        var funcManaged = __fn_ClearDLC;
        byte* paramsPtr = stackalloc byte[0];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return;
    }

    private static BmSDK.Function __fn_InstallDLCs;
    /// <summary>
    /// Function: InstallDLCs
    /// </summary>
    public unsafe virtual void InstallDLCs(out BmSDK.TArray<BmSDK.Engine.OnlineSubsystem.FOnlineContent> DLCBundles)
    {
        if (__fn_InstallDLCs?.IsValid != true) __fn_InstallDLCs = this.FindFunction("InstallDLCs", true);
        var funcManaged = __fn_InstallDLCs;
        byte* paramsPtr = stackalloc byte[12];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        DLCBundles = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.OnlineSubsystem.FOnlineContent>>(paramsPtr + 0);
        return;
    }

    /// <summary>
    /// ArrayProperty: DLCConfigCacheChanges
    /// </summary>
    public unsafe BmSDK.TArray<System.IntPtr> DLCConfigCacheChanges
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<System.IntPtr>>(Ptr + 44); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 44); }
    }

    /// <summary>
    /// ArrayProperty: InstalledDLC
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.FString> InstalledDLC
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FString>>(Ptr + 56); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 56); }
    }

    /// <summary>
    /// StructProperty: TextureCachePathMap
    /// </summary>
    public unsafe ref BmSDK.GameObject.FMap_Mirror TextureCachePathMap
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.GameObject.FMap_Mirror>(Ptr + 68);

    /// <summary>
    /// StructProperty: RockDLCCachePathMap
    /// </summary>
    public unsafe ref BmSDK.GameObject.FMap_Mirror RockDLCCachePathMap
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.GameObject.FMap_Mirror>(Ptr + 128);

    /// <summary>
    /// ArrayProperty: ClassesToReload
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Class> ClassesToReload
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Class>>(Ptr + 188); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 188); }
    }

    /// <summary>
    /// ArrayProperty: ObjectsToReload
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.GameObject> ObjectsToReload
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.GameObject>>(Ptr + 200); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 200); }
    }

    /// <summary>
    /// ObjectProperty: GameEngine
    /// </summary>
    public unsafe BmSDK.Engine.GameEngine GameEngine
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.GameEngine>(Ptr + 212); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 212); }
    }
}
