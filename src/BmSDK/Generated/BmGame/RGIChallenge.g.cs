#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmGame;

/// <summary>
/// Class: RGIChallenge<br/>
/// (size = 1456)
/// (flags = 142606518)
/// </summary>
public partial class RGIChallenge : BmSDK.BmGame.RGameInfo, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RGIChallenge", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RGIChallenge.
    /// </summary>
    public static RGIChallenge DefaultObject => (RGIChallenge)StaticClass().DefaultObject;

    internal RGIChallenge() { }

    /// <summary>
    /// Constructs a new RGIChallenge
    /// </summary>
    public RGIChallenge(System.Numerics.Vector3 Location = default, BmSDK.Rotator Rotation = default, BmSDK.Engine.Actor Template = null, BmSDK.GameObject Owner = null, BmSDK.GameObject Instigator = null, BmSDK.Engine.Level Level = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => BmSDK.Framework.Game.SpawnActorInternal(StaticClass(), default, Location, Rotation, Template, Owner, Instigator, Level)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RGIChallenge(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGIChallenge>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGIChallenge>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGIChallenge>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGIChallenge>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGIChallenge>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGIChallenge>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGIChallenge>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGIChallenge>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_ShowLobby;
    /// <summary>
    /// Function: ShowLobby
    /// </summary>
    public unsafe override bool ShowLobby(BmSDK.BmGame.RPlayerController LobbyTarget)
    {
        if (__name_ShowLobby.Index == 0) __name_ShowLobby = new("ShowLobby");
        var funcManaged = this.FindFunction(__name_ShowLobby, false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LobbyTarget, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_Game_ExitToFrontend;
    /// <summary>
    /// Function: Game_ExitToFrontend
    /// </summary>
    public unsafe override void Game_ExitToFrontend()
    {
        if (__name_Game_ExitToFrontend.Index == 0) __name_Game_ExitToFrontend = new("Game_ExitToFrontend");
        var funcManaged = this.FindFunction(__name_Game_ExitToFrontend, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Game_PauseExitToFrontend;
    /// <summary>
    /// Function: Game_PauseExitToFrontend
    /// </summary>
    public unsafe override void Game_PauseExitToFrontend()
    {
        if (__name_Game_PauseExitToFrontend.Index == 0) __name_Game_PauseExitToFrontend = new("Game_PauseExitToFrontend");
        var funcManaged = this.FindFunction(__name_Game_PauseExitToFrontend, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Game_Retry;
    /// <summary>
    /// Function: Game_Retry
    /// </summary>
    public unsafe override void Game_Retry()
    {
        if (__name_Game_Retry.Index == 0) __name_Game_Retry = new("Game_Retry");
        var funcManaged = this.FindFunction(__name_Game_Retry, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Game_Restart;
    /// <summary>
    /// Function: Game_Restart
    /// </summary>
    public unsafe override void Game_Restart()
    {
        if (__name_Game_Restart.Index == 0) __name_Game_Restart = new("Game_Restart");
        var funcManaged = this.FindFunction(__name_Game_Restart, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Game_ExitGame;
    /// <summary>
    /// Function: Game_ExitGame
    /// </summary>
    public unsafe override void Game_ExitGame()
    {
        if (__name_Game_ExitGame.Index == 0) __name_Game_ExitGame = new("Game_ExitGame");
        var funcManaged = this.FindFunction(__name_Game_ExitGame, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FlushStats;
    /// <summary>
    /// Function: FlushStats
    /// </summary>
    public unsafe virtual void FlushStats()
    {
        if (__fn_FlushStats?.IsValid != true) __fn_FlushStats = this.FindFunction("FlushStats", true);
        var funcManaged = __fn_FlushStats;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_WriteOnlineStats;
    /// <summary>
    /// Function: WriteOnlineStats
    /// </summary>
    public unsafe override void WriteOnlineStats()
    {
        if (__name_WriteOnlineStats.Index == 0) __name_WriteOnlineStats = new("WriteOnlineStats");
        var funcManaged = this.FindFunction(__name_WriteOnlineStats, false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PreBeginPlay;
    /// <summary>
    /// Function: PreBeginPlay
    /// </summary>
    public unsafe override void PreBeginPlay()
    {
        if (__name_PreBeginPlay.Index == 0) __name_PreBeginPlay = new("PreBeginPlay");
        var funcManaged = this.FindFunction(__name_PreBeginPlay, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetChapterNumber;
    /// <summary>
    /// Function: GetChapterNumber
    /// </summary>
    public unsafe override int GetChapterNumber()
    {
        if (__name_GetChapterNumber.Index == 0) __name_GetChapterNumber = new("GetChapterNumber");
        var funcManaged = this.FindFunction(__name_GetChapterNumber, false);
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }
}
