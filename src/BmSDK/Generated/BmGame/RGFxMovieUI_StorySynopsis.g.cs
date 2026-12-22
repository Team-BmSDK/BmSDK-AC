#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmGame;

/// <summary>
/// Class: RGFxMovieUI_StorySynopsis<br/>
/// (size = 708)
/// (flags = 134217874)
/// </summary>
public partial class RGFxMovieUI_StorySynopsis : BmSDK.BmGame.RGFxMovieUI, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RGFxMovieUI_StorySynopsis", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RGFxMovieUI_StorySynopsis.
    /// </summary>
    public static RGFxMovieUI_StorySynopsis DefaultObject => (RGFxMovieUI_StorySynopsis)StaticClass().DefaultObject;

    internal RGFxMovieUI_StorySynopsis() { }

    /// <summary>
    /// Constructs a new RGFxMovieUI_StorySynopsis
    /// </summary>
    public RGFxMovieUI_StorySynopsis(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, RGFxMovieUI_StorySynopsis Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RGFxMovieUI_StorySynopsis(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGFxMovieUI_StorySynopsis>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieUI_StorySynopsis>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGFxMovieUI_StorySynopsis>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieUI_StorySynopsis>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieUI_StorySynopsis>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieUI_StorySynopsis>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGFxMovieUI_StorySynopsis>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieUI_StorySynopsis>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_LoadedSynopsisPackageCB;
    /// <summary>
    /// Function: LoadedSynopsisPackageCB
    /// </summary>
    public unsafe virtual void LoadedSynopsisPackageCB(int ItemId, BmSDK.Engine.Texture2D LoadedTexture)
    {
        if (__fn_LoadedSynopsisPackageCB?.IsValid != true) __fn_LoadedSynopsisPackageCB = this.FindFunction("LoadedSynopsisPackageCB", true);
        var funcManaged = __fn_LoadedSynopsisPackageCB;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ItemId, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LoadedTexture, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_LoadNext;
    /// <summary>
    /// Function: LoadNext
    /// </summary>
    public unsafe virtual void LoadNext()
    {
        if (__fn_LoadNext?.IsValid != true) __fn_LoadNext = this.FindFunction("LoadNext", true);
        var funcManaged = __fn_LoadNext;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_LoadSynopsisPackageSF;
    /// <summary>
    /// Function: LoadSynopsisPackageSF
    /// </summary>
    public unsafe virtual void LoadSynopsisPackageSF(BmSDK.FString PackageName)
    {
        if (__fn_LoadSynopsisPackageSF?.IsValid != true) __fn_LoadSynopsisPackageSF = this.FindFunction("LoadSynopsisPackageSF", true);
        var funcManaged = __fn_LoadSynopsisPackageSF;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PackageName, paramsPtr + 0);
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

    private static BmSDK.Function __fn_CancelSynopsisPackagesSF;
    /// <summary>
    /// Function: CancelSynopsisPackagesSF
    /// </summary>
    public unsafe virtual void CancelSynopsisPackagesSF()
    {
        if (__fn_CancelSynopsisPackagesSF?.IsValid != true) __fn_CancelSynopsisPackagesSF = this.FindFunction("CancelSynopsisPackagesSF", true);
        var funcManaged = __fn_CancelSynopsisPackagesSF;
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

    private static BmSDK.Function __fn_UpdateTextures;
    /// <summary>
    /// Function: UpdateTextures
    /// </summary>
    public unsafe virtual void UpdateTextures(int MyIndex)
    {
        if (__fn_UpdateTextures?.IsValid != true) __fn_UpdateTextures = this.FindFunction("UpdateTextures", true);
        var funcManaged = __fn_UpdateTextures;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MyIndex, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateBaseOnIndex;
    /// <summary>
    /// Function: UpdateBaseOnIndex
    /// </summary>
    public unsafe virtual void UpdateBaseOnIndex(int MyIndex)
    {
        if (__fn_UpdateBaseOnIndex?.IsValid != true) __fn_UpdateBaseOnIndex = this.FindFunction("UpdateBaseOnIndex", true);
        var funcManaged = __fn_UpdateBaseOnIndex;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MyIndex, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_LoadInitialTexturePkgs;
    /// <summary>
    /// Function: LoadInitialTexturePkgs
    /// </summary>
    public unsafe virtual void LoadInitialTexturePkgs(int InIndex)
    {
        if (__fn_LoadInitialTexturePkgs?.IsValid != true) __fn_LoadInitialTexturePkgs = this.FindFunction("LoadInitialTexturePkgs", true);
        var funcManaged = __fn_LoadInitialTexturePkgs;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InIndex, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnFocusLost;
    /// <summary>
    /// Function: OnFocusLost
    /// </summary>
    public unsafe override void OnFocusLost(int LocalPlayerIndex)
    {
        if (__name_OnFocusLost.Index == 0) __name_OnFocusLost = new("OnFocusLost");
        var funcManaged = this.FindFunction(__name_OnFocusLost, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LocalPlayerIndex, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnClosed;
    /// <summary>
    /// Function: OnClosed
    /// </summary>
    public unsafe override void OnClosed()
    {
        if (__name_OnClosed.Index == 0) __name_OnClosed = new("OnClosed");
        var funcManaged = this.FindFunction(__name_OnClosed, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnBackCustom;
    /// <summary>
    /// Function: OnBackCustom
    /// </summary>
    public unsafe override void OnBackCustom()
    {
        if (__name_OnBackCustom.Index == 0) __name_OnBackCustom = new("OnBackCustom");
        var funcManaged = this.FindFunction(__name_OnBackCustom, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnBack;
    /// <summary>
    /// Function: OnBack
    /// </summary>
    public unsafe override void OnBack()
    {
        if (__name_OnBack.Index == 0) __name_OnBack = new("OnBack");
        var funcManaged = this.FindFunction(__name_OnBack, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Init;
    /// <summary>
    /// Function: Init
    /// </summary>
    public unsafe override void Init(BmSDK.Engine.LocalPlayer LocPlay = default)
    {
        if (__name_Init.Index == 0) __name_Init = new("Init");
        var funcManaged = this.FindFunction(__name_Init, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LocPlay, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// IntProperty: UserIndex
    /// </summary>
    public unsafe int UserIndex
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 660); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 660); }
    }

    /// <summary>
    /// IntProperty: MaxLimit
    /// </summary>
    public unsafe int MaxLimit
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 664); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 664); }
    }

    /// <summary>
    /// IntProperty: PlusMinus
    /// </summary>
    public unsafe int PlusMinus
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 668); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 668); }
    }

    /// <summary>
    /// ArrayProperty: PkgsToLoad
    /// </summary>
    public unsafe BmSDK.TArray<int> PkgsToLoad
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<int>>(Ptr + 672); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 672); }
    }

    /// <summary>
    /// ArrayProperty: SF_Refs
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.FString> SF_Refs
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FString>>(Ptr + 684); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 684); }
    }

    /// <summary>
    /// ArrayProperty: TextureRefs
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.Texture2D> TextureRefs
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.Texture2D>>(Ptr + 696); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 696); }
    }
}
