#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmScript;

/// <summary>
/// Class: RGFxMovieFlashMovie<br/>
/// (size = 528)
/// (flags = 18)
/// </summary>
public partial class RGFxMovieFlashMovie : BmSDK.BmGame.RGFxMovie, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmScript.RGFxMovieFlashMovie", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RGFxMovieFlashMovie.
    /// </summary>
    public static RGFxMovieFlashMovie DefaultObject => (RGFxMovieFlashMovie)StaticClass().DefaultObject;

    internal RGFxMovieFlashMovie() { }

    /// <summary>
    /// Constructs a new RGFxMovieFlashMovie
    /// </summary>
    public RGFxMovieFlashMovie(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, RGFxMovieFlashMovie Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RGFxMovieFlashMovie(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGFxMovieFlashMovie>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieFlashMovie>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGFxMovieFlashMovie>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieFlashMovie>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieFlashMovie>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieFlashMovie>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGFxMovieFlashMovie>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieFlashMovie>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_GameMovieSetPauseState;
    /// <summary>
    /// Function: GameMovieSetPauseState
    /// </summary>
    public unsafe override void GameMovieSetPauseState(bool bPause)
    {
        if (__name_GameMovieSetPauseState.Index == 0) __name_GameMovieSetPauseState = new("GameMovieSetPauseState");
        var funcManaged = this.FindFunction(__name_GameMovieSetPauseState, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPause, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_HasGameMovieContent;
    /// <summary>
    /// Function: HasGameMovieContent
    /// </summary>
    public unsafe override bool HasGameMovieContent()
    {
        if (__name_HasGameMovieContent.Index == 0) __name_HasGameMovieContent = new("HasGameMovieContent");
        var funcManaged = this.FindFunction(__name_HasGameMovieContent, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_OnClose;
    /// <summary>
    /// Function: OnClose
    /// </summary>
    public unsafe override void OnClose()
    {
        if (__name_OnClose.Index == 0) __name_OnClose = new("OnClose");
        var funcManaged = this.FindFunction(__name_OnClose, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FlashOnClose;
    /// <summary>
    /// Function: FlashOnClose
    /// </summary>
    public unsafe virtual void FlashOnClose()
    {
        if (__fn_FlashOnClose?.IsValid != true) __fn_FlashOnClose = this.FindFunction("FlashOnClose", true);
        var funcManaged = __fn_FlashOnClose;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_MovieStartOutro;
    /// <summary>
    /// Function: MovieStartOutro
    /// </summary>
    public unsafe virtual void MovieStartOutro()
    {
        if (__fn_MovieStartOutro?.IsValid != true) __fn_MovieStartOutro = this.FindFunction("MovieStartOutro", true);
        var funcManaged = __fn_MovieStartOutro;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_MovieUpdateVolumes;
    /// <summary>
    /// Function: MovieUpdateVolumes
    /// </summary>
    public unsafe virtual void MovieUpdateVolumes()
    {
        if (__fn_MovieUpdateVolumes?.IsValid != true) __fn_MovieUpdateVolumes = this.FindFunction("MovieUpdateVolumes", true);
        var funcManaged = __fn_MovieUpdateVolumes;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Flash_SetVolumes;
    /// <summary>
    /// Function: Flash_SetVolumes
    /// </summary>
    public unsafe virtual void Flash_SetVolumes(float MainVol, float SubVol)
    {
        if (__fn_Flash_SetVolumes?.IsValid != true) __fn_Flash_SetVolumes = this.FindFunction("Flash_SetVolumes", true);
        var funcManaged = __fn_Flash_SetVolumes;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MainVol, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SubVol, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AtEnd;
    /// <summary>
    /// Function: AtEnd
    /// </summary>
    public unsafe virtual void AtEnd()
    {
        if (__fn_AtEnd?.IsValid != true) __fn_AtEnd = this.FindFunction("AtEnd", true);
        var funcManaged = __fn_AtEnd;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_MovieClose;
    /// <summary>
    /// Function: MovieClose
    /// </summary>
    public unsafe virtual void MovieClose()
    {
        if (__fn_MovieClose?.IsValid != true) __fn_MovieClose = this.FindFunction("MovieClose", true);
        var funcManaged = __fn_MovieClose;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_MoviePause;
    /// <summary>
    /// Function: MoviePause
    /// </summary>
    public unsafe virtual void MoviePause()
    {
        if (__fn_MoviePause?.IsValid != true) __fn_MoviePause = this.FindFunction("MoviePause", true);
        var funcManaged = __fn_MoviePause;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_MoviePlay;
    /// <summary>
    /// Function: MoviePlay
    /// </summary>
    public unsafe virtual void MoviePlay()
    {
        if (__fn_MoviePlay?.IsValid != true) __fn_MoviePlay = this.FindFunction("MoviePlay", true);
        var funcManaged = __fn_MoviePlay;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HandleCUE;
    /// <summary>
    /// Function: HandleCUE
    /// </summary>
    public unsafe virtual void HandleCUE(BmSDK.FString CueStr)
    {
        if (__fn_HandleCUE?.IsValid != true) __fn_HandleCUE = this.FindFunction("HandleCUE", true);
        var funcManaged = __fn_HandleCUE;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CueStr, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetSubtitleTo;
    /// <summary>
    /// Function: SetSubtitleTo
    /// </summary>
    public unsafe virtual void SetSubtitleTo(BmSDK.FString Message)
    {
        if (__fn_SetSubtitleTo?.IsValid != true) __fn_SetSubtitleTo = this.FindFunction("SetSubtitleTo", true);
        var funcManaged = __fn_SetSubtitleTo;
        byte* paramsPtr = stackalloc byte[44];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Message, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_UpdateHudVisibility;
    /// <summary>
    /// Function: UpdateHudVisibility
    /// </summary>
    public unsafe override void UpdateHudVisibility(bool bVisible)
    {
        if (__name_UpdateHudVisibility.Index == 0) __name_UpdateHudVisibility = new("UpdateHudVisibility");
        var funcManaged = this.FindFunction(__name_UpdateHudVisibility, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bVisible, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CustomInit;
    /// <summary>
    /// Function: CustomInit
    /// </summary>
    public unsafe virtual bool CustomInit(BmSDK.BmGame.RPlayerController PC, BmSDK.FString USM_MovieName, float USM_BufferSize, bool bLoop, BmSDK.TArray<float> pos = default, BmSDK.TArray<float> Rot = default, bool bUseSubs = default)
    {
        if (__fn_CustomInit?.IsValid != true) __fn_CustomInit = this.FindFunction("CustomInit", true);
        var funcManaged = __fn_CustomInit;
        byte* paramsPtr = stackalloc byte[84];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PC, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(USM_MovieName, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(USM_BufferSize, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bLoop, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(pos, paramsPtr + 24);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Rot, paramsPtr + 36);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bUseSubs, paramsPtr + 48);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 52);
    }

    /// <summary>
    /// ObjectProperty: TheAction
    /// </summary>
    public unsafe BmSDK.BmScript.RSeqAct_FlashTextureMovieControl TheAction
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RSeqAct_FlashTextureMovieControl>(Ptr + 496); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 496); }
    }

    /// <summary>
    /// StrProperty: TheMovieName
    /// </summary>
    public unsafe BmSDK.FString TheMovieName
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 500); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 500); }
    }

    /// <summary>
    /// BoolProperty: bFinished
    /// </summary>
    public unsafe bool bFinished
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 512); }
    }

    /// <summary>
    /// BoolProperty: bUseSubtitles
    /// </summary>
    public unsafe bool bUseSubtitles
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 512); }
    }

    /// <summary>
    /// StrProperty: LastSub
    /// </summary>
    public unsafe BmSDK.FString LastSub
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 516); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 516); }
    }
}
