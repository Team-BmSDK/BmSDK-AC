#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.Engine;

/// <summary>
/// Class: DownloadableContentEnumerator<br/>
/// (size = 92)
/// (flags = 134217874)
/// </summary>
public partial class DownloadableContentEnumerator : BmSDK.GameObject, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "Engine.DownloadableContentEnumerator", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as DownloadableContentEnumerator.
    /// </summary>
    public static DownloadableContentEnumerator DefaultObject => (DownloadableContentEnumerator)StaticClass().DefaultObject;

    internal DownloadableContentEnumerator() { }

    /// <summary>
    /// Constructs a new DownloadableContentEnumerator
    /// </summary>
    public DownloadableContentEnumerator(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, DownloadableContentEnumerator Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected DownloadableContentEnumerator(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<DownloadableContentEnumerator>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<DownloadableContentEnumerator>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<DownloadableContentEnumerator>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<DownloadableContentEnumerator>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<DownloadableContentEnumerator>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<DownloadableContentEnumerator>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<DownloadableContentEnumerator>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<DownloadableContentEnumerator>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_TriggerFindDLCDelegates;
    /// <summary>
    /// Function: TriggerFindDLCDelegates
    /// </summary>
    public unsafe virtual void TriggerFindDLCDelegates()
    {
        if (__fn_TriggerFindDLCDelegates?.IsValid != true) __fn_TriggerFindDLCDelegates = this.FindFunction("TriggerFindDLCDelegates", true);
        var funcManaged = __fn_TriggerFindDLCDelegates;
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

    private static BmSDK.Function __fn_InstallAllDLC;
    /// <summary>
    /// Function: InstallAllDLC
    /// </summary>
    public unsafe virtual void InstallAllDLC()
    {
        if (__fn_InstallAllDLC?.IsValid != true) __fn_InstallAllDLC = this.FindFunction("InstallAllDLC", true);
        var funcManaged = __fn_InstallAllDLC;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearFindDLCDelegate;
    /// <summary>
    /// Function: ClearFindDLCDelegate
    /// </summary>
    public unsafe virtual void ClearFindDLCDelegate(System.IntPtr InDelegate)
    {
        if (__fn_ClearFindDLCDelegate?.IsValid != true) __fn_ClearFindDLCDelegate = this.FindFunction("ClearFindDLCDelegate", true);
        var funcManaged = __fn_ClearFindDLCDelegate;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InDelegate, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AddFindDLCDelegate;
    /// <summary>
    /// Function: AddFindDLCDelegate
    /// </summary>
    public unsafe virtual void AddFindDLCDelegate(System.IntPtr InDelegate)
    {
        if (__fn_AddFindDLCDelegate?.IsValid != true) __fn_AddFindDLCDelegate = this.FindFunction("AddFindDLCDelegate", true);
        var funcManaged = __fn_AddFindDLCDelegate;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InDelegate, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnFindDLCComplete;
    /// <summary>
    /// Function: OnFindDLCComplete
    /// </summary>
    public unsafe virtual void OnFindDLCComplete()
    {
        if (__name_OnFindDLCComplete.Index == 0) __name_OnFindDLCComplete = new("OnFindDLCComplete");
        var funcManaged = this.FindFunction(__name_OnFindDLCComplete, false);
        byte* paramsPtr = stackalloc byte[0];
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
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bCorrupt, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FString>>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_AnyInvalid;
    /// <summary>
    /// Function: AnyInvalid
    /// </summary>
    public unsafe virtual bool AnyInvalid()
    {
        if (__fn_AnyInvalid?.IsValid != true) __fn_AnyInvalid = this.FindFunction("AnyInvalid", true);
        var funcManaged = __fn_AnyInvalid;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_AnyCorrupt;
    /// <summary>
    /// Function: AnyCorrupt
    /// </summary>
    public unsafe virtual bool AnyCorrupt()
    {
        if (__fn_AnyCorrupt?.IsValid != true) __fn_AnyCorrupt = this.FindFunction("AnyCorrupt", true);
        var funcManaged = __fn_AnyCorrupt;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_ClearAllContent;
    /// <summary>
    /// Function: ClearAllContent
    /// </summary>
    public unsafe virtual void ClearAllContent()
    {
        if (__name_ClearAllContent.Index == 0) __name_ClearAllContent = new("ClearAllContent");
        var funcManaged = this.FindFunction(__name_ClearAllContent, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_FindDLC;
    /// <summary>
    /// Function: FindDLC
    /// </summary>
    public unsafe virtual void FindDLC()
    {
        if (__name_FindDLC.Index == 0) __name_FindDLC = new("FindDLC");
        var funcManaged = this.FindFunction(__name_FindDLC, false);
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

    /// <summary>
    /// ArrayProperty: DLCBundles
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.OnlineSubsystem.FOnlineContent> DLCBundles
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.OnlineSubsystem.FOnlineContent>>(Ptr + 44); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 44); }
    }

    /// <summary>
    /// StrProperty: DLCRootDir
    /// </summary>
    public unsafe BmSDK.FString DLCRootDir
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 56); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 56); }
    }

    /// <summary>
    /// ArrayProperty: FindDLCDelegates
    /// </summary>
    public unsafe BmSDK.TArray<System.IntPtr> FindDLCDelegates
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<System.IntPtr>>(Ptr + 68); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 68); }
    }

    /// <summary>
    /// DelegateProperty: __OnFindDLCComplete__Delegate
    /// </summary>
    public unsafe System.IntPtr __OnFindDLCComplete__Delegate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 80); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 80); }
    }
}
