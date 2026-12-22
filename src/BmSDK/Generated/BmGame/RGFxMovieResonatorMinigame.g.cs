#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmGame;

/// <summary>
/// Class: RGFxMovieResonatorMinigame<br/>
/// (size = 624)
/// (flags = 134217874)
/// </summary>
public partial class RGFxMovieResonatorMinigame : BmSDK.BmGame.RGFxMovie, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RGFxMovieResonatorMinigame", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RGFxMovieResonatorMinigame.
    /// </summary>
    public static RGFxMovieResonatorMinigame DefaultObject => (RGFxMovieResonatorMinigame)StaticClass().DefaultObject;

    internal RGFxMovieResonatorMinigame() { }

    /// <summary>
    /// Constructs a new RGFxMovieResonatorMinigame
    /// </summary>
    public RGFxMovieResonatorMinigame(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, RGFxMovieResonatorMinigame Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RGFxMovieResonatorMinigame(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGFxMovieResonatorMinigame>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieResonatorMinigame>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGFxMovieResonatorMinigame>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieResonatorMinigame>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieResonatorMinigame>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieResonatorMinigame>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGFxMovieResonatorMinigame>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieResonatorMinigame>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_RadioScannerAudioCallback;
    /// <summary>
    /// Function: RadioScannerAudioCallback
    /// </summary>
    public unsafe virtual void RadioScannerAudioCallback(int CallbackFlags, BmSDK.Engine.AkWwise.FAkSoundHandle SoundHandle, int MarkerID)
    {
        if (__fn_RadioScannerAudioCallback?.IsValid != true) __fn_RadioScannerAudioCallback = this.FindFunction("RadioScannerAudioCallback", true);
        var funcManaged = __fn_RadioScannerAudioCallback;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CallbackFlags, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SoundHandle, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MarkerID, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RadioScannerAudioMarker;
    /// <summary>
    /// Function: RadioScannerAudioMarker
    /// </summary>
    public unsafe virtual void RadioScannerAudioMarker(BmSDK.Engine.AkWwise.FAkSoundHandle SoundHandle, int MarkerID)
    {
        if (__fn_RadioScannerAudioMarker?.IsValid != true) __fn_RadioScannerAudioMarker = this.FindFunction("RadioScannerAudioMarker", true);
        var funcManaged = __fn_RadioScannerAudioMarker;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SoundHandle, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MarkerID, paramsPtr + 12);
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

    private static BmSDK.Function __fn_FE_CloseResonator;
    /// <summary>
    /// Function: FE_CloseResonator
    /// </summary>
    public unsafe virtual void FE_CloseResonator()
    {
        if (__fn_FE_CloseResonator?.IsValid != true) __fn_FE_CloseResonator = this.FindFunction("FE_CloseResonator", true);
        var funcManaged = __fn_FE_CloseResonator;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_FE_StartResonator;
    /// <summary>
    /// Function: FE_StartResonator
    /// </summary>
    public unsafe virtual void FE_StartResonator()
    {
        if (__name_FE_StartResonator.Index == 0) __name_FE_StartResonator = new("FE_StartResonator");
        var funcManaged = this.FindFunction(__name_FE_StartResonator, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FE_NotifyPasswordFound;
    /// <summary>
    /// Function: FE_NotifyPasswordFound
    /// </summary>
    public unsafe virtual void FE_NotifyPasswordFound()
    {
        if (__fn_FE_NotifyPasswordFound?.IsValid != true) __fn_FE_NotifyPasswordFound = this.FindFunction("FE_NotifyPasswordFound", true);
        var funcManaged = __fn_FE_NotifyPasswordFound;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FE_PlayResonatorAudioEvent;
    /// <summary>
    /// Function: FE_PlayResonatorAudioEvent
    /// </summary>
    public unsafe virtual void FE_PlayResonatorAudioEvent(int event_index)
    {
        if (__fn_FE_PlayResonatorAudioEvent?.IsValid != true) __fn_FE_PlayResonatorAudioEvent = this.FindFunction("FE_PlayResonatorAudioEvent", true);
        var funcManaged = __fn_FE_PlayResonatorAudioEvent;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(event_index, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FE_SetRumbleFromFlash;
    /// <summary>
    /// Function: FE_SetRumbleFromFlash
    /// </summary>
    public unsafe virtual void FE_SetRumbleFromFlash(float left_rumble, float right_rumble)
    {
        if (__fn_FE_SetRumbleFromFlash?.IsValid != true) __fn_FE_SetRumbleFromFlash = this.FindFunction("FE_SetRumbleFromFlash", true);
        var funcManaged = __fn_FE_SetRumbleFromFlash;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(left_rumble, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(right_rumble, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FE_RedoPasswordPrompts;
    /// <summary>
    /// Function: FE_RedoPasswordPrompts
    /// </summary>
    public unsafe virtual void FE_RedoPasswordPrompts(bool _CanCyclePasswords)
    {
        if (__fn_FE_RedoPasswordPrompts?.IsValid != true) __fn_FE_RedoPasswordPrompts = this.FindFunction("FE_RedoPasswordPrompts", true);
        var funcManaged = __fn_FE_RedoPasswordPrompts;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_CanCyclePasswords, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FE_RedoDisruptedPrompts;
    /// <summary>
    /// Function: FE_RedoDisruptedPrompts
    /// </summary>
    public unsafe virtual void FE_RedoDisruptedPrompts(bool _CanExit)
    {
        if (__fn_FE_RedoDisruptedPrompts?.IsValid != true) __fn_FE_RedoDisruptedPrompts = this.FindFunction("FE_RedoDisruptedPrompts", true);
        var funcManaged = __fn_FE_RedoDisruptedPrompts;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_CanExit, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FE_RedoRadioPrompts;
    /// <summary>
    /// Function: FE_RedoRadioPrompts
    /// </summary>
    public unsafe virtual void FE_RedoRadioPrompts(bool _RadioCanScan, bool _RadioCanMove, bool _RadioCanFlick)
    {
        if (__fn_FE_RedoRadioPrompts?.IsValid != true) __fn_FE_RedoRadioPrompts = this.FindFunction("FE_RedoRadioPrompts", true);
        var funcManaged = __fn_FE_RedoRadioPrompts;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_RadioCanScan, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_RadioCanMove, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_RadioCanFlick, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FE_StopRadio;
    /// <summary>
    /// Function: FE_StopRadio
    /// </summary>
    public unsafe virtual void FE_StopRadio()
    {
        if (__fn_FE_StopRadio?.IsValid != true) __fn_FE_StopRadio = this.FindFunction("FE_StopRadio", true);
        var funcManaged = __fn_FE_StopRadio;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FE_SetCurrentRadioDecrypted;
    /// <summary>
    /// Function: FE_SetCurrentRadioDecrypted
    /// </summary>
    public unsafe virtual void FE_SetCurrentRadioDecrypted()
    {
        if (__fn_FE_SetCurrentRadioDecrypted?.IsValid != true) __fn_FE_SetCurrentRadioDecrypted = this.FindFunction("FE_SetCurrentRadioDecrypted", true);
        var funcManaged = __fn_FE_SetCurrentRadioDecrypted;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FE_SetCurrentRadioWarbleXY;
    /// <summary>
    /// Function: FE_SetCurrentRadioWarbleXY
    /// </summary>
    public unsafe virtual void FE_SetCurrentRadioWarbleXY(float value_x, float value_y)
    {
        if (__fn_FE_SetCurrentRadioWarbleXY?.IsValid != true) __fn_FE_SetCurrentRadioWarbleXY = this.FindFunction("FE_SetCurrentRadioWarbleXY", true);
        var funcManaged = __fn_FE_SetCurrentRadioWarbleXY;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(value_x, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(value_y, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FE_SetCurrentRadioAudioLevel;
    /// <summary>
    /// Function: FE_SetCurrentRadioAudioLevel
    /// </summary>
    public unsafe virtual void FE_SetCurrentRadioAudioLevel(float zero_to_one)
    {
        if (__fn_FE_SetCurrentRadioAudioLevel?.IsValid != true) __fn_FE_SetCurrentRadioAudioLevel = this.FindFunction("FE_SetCurrentRadioAudioLevel", true);
        var funcManaged = __fn_FE_SetCurrentRadioAudioLevel;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(zero_to_one, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FE_SetCurrentRadioStation;
    /// <summary>
    /// Function: FE_SetCurrentRadioStation
    /// </summary>
    public unsafe virtual void FE_SetCurrentRadioStation(BmSDK.FString RadioStationName, int CurrentSequence, bool encrypted)
    {
        if (__fn_FE_SetCurrentRadioStation?.IsValid != true) __fn_FE_SetCurrentRadioStation = this.FindFunction("FE_SetCurrentRadioStation", true);
        var funcManaged = __fn_FE_SetCurrentRadioStation;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RadioStationName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CurrentSequence, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(encrypted, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetRadioAudioStates;
    /// <summary>
    /// Function: SetRadioAudioStates
    /// </summary>
    public unsafe virtual void SetRadioAudioStates(BmSDK.Engine.AkStateName base_state, BmSDK.Engine.AkStateName sequence_state)
    {
        if (__fn_SetRadioAudioStates?.IsValid != true) __fn_SetRadioAudioStates = this.FindFunction("SetRadioAudioStates", true);
        var funcManaged = __fn_SetRadioAudioStates;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(base_state, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(sequence_state, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FE_SetRadioStationFound;
    /// <summary>
    /// Function: FE_SetRadioStationFound
    /// </summary>
    public unsafe virtual void FE_SetRadioStationFound(BmSDK.FString RadioStationName)
    {
        if (__fn_FE_SetRadioStationFound?.IsValid != true) __fn_FE_SetRadioStationFound = this.FindFunction("FE_SetRadioStationFound", true);
        var funcManaged = __fn_FE_SetRadioStationFound;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RadioStationName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FE_TriggerOneShotRadioEvent;
    /// <summary>
    /// Function: FE_TriggerOneShotRadioEvent
    /// </summary>
    public unsafe virtual void FE_TriggerOneShotRadioEvent(BmSDK.FString RadioStationName)
    {
        if (__fn_FE_TriggerOneShotRadioEvent?.IsValid != true) __fn_FE_TriggerOneShotRadioEvent = this.FindFunction("FE_TriggerOneShotRadioEvent", true);
        var funcManaged = __fn_FE_TriggerOneShotRadioEvent;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RadioStationName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FE_PasswordCrackerCrashedEvent;
    /// <summary>
    /// Function: FE_PasswordCrackerCrashedEvent
    /// </summary>
    public unsafe virtual void FE_PasswordCrackerCrashedEvent()
    {
        if (__fn_FE_PasswordCrackerCrashedEvent?.IsValid != true) __fn_FE_PasswordCrackerCrashedEvent = this.FindFunction("FE_PasswordCrackerCrashedEvent", true);
        var funcManaged = __fn_FE_PasswordCrackerCrashedEvent;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FE_TellFlashAboutControllerState;
    /// <summary>
    /// Function: FE_TellFlashAboutControllerState
    /// </summary>
    public unsafe virtual void FE_TellFlashAboutControllerState()
    {
        if (__fn_FE_TellFlashAboutControllerState?.IsValid != true) __fn_FE_TellFlashAboutControllerState = this.FindFunction("FE_TellFlashAboutControllerState", true);
        var funcManaged = __fn_FE_TellFlashAboutControllerState;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PlayResonatorAudioEvent;
    /// <summary>
    /// Function: PlayResonatorAudioEvent
    /// </summary>
    public unsafe virtual void PlayResonatorAudioEvent(int event_index)
    {
        if (__fn_PlayResonatorAudioEvent?.IsValid != true) __fn_PlayResonatorAudioEvent = this.FindFunction("PlayResonatorAudioEvent", true);
        var funcManaged = __fn_PlayResonatorAudioEvent;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(event_index, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_KillPasswordAudio;
    /// <summary>
    /// Function: KillPasswordAudio
    /// </summary>
    public unsafe virtual void KillPasswordAudio()
    {
        if (__fn_KillPasswordAudio?.IsValid != true) __fn_KillPasswordAudio = this.FindFunction("KillPasswordAudio", true);
        var funcManaged = __fn_KillPasswordAudio;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartPasswordAudio;
    /// <summary>
    /// Function: StartPasswordAudio
    /// </summary>
    public unsafe virtual void StartPasswordAudio()
    {
        if (__fn_StartPasswordAudio?.IsValid != true) __fn_StartPasswordAudio = this.FindFunction("StartPasswordAudio", true);
        var funcManaged = __fn_StartPasswordAudio;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DisplayMinigamePrompts;
    /// <summary>
    /// Function: DisplayMinigamePrompts
    /// </summary>
    public unsafe virtual void DisplayMinigamePrompts(BmSDK.BmGame.RHUDPrompt HelpPrompt)
    {
        if (__fn_DisplayMinigamePrompts?.IsValid != true) __fn_DisplayMinigamePrompts = this.FindFunction("DisplayMinigamePrompts", true);
        var funcManaged = __fn_DisplayMinigamePrompts;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HelpPrompt, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetRumbleFromFlash;
    /// <summary>
    /// Function: SetRumbleFromFlash
    /// </summary>
    public unsafe virtual void SetRumbleFromFlash(float left_rumble, float right_rumble)
    {
        if (__fn_SetRumbleFromFlash?.IsValid != true) __fn_SetRumbleFromFlash = this.FindFunction("SetRumbleFromFlash", true);
        var funcManaged = __fn_SetRumbleFromFlash;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(left_rumble, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(right_rumble, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RedoRadioPrompts;
    /// <summary>
    /// Function: RedoRadioPrompts
    /// </summary>
    public unsafe virtual void RedoRadioPrompts(bool _RadioCanScan, bool _RadioCanMove, bool _RadioCanFlick)
    {
        if (__fn_RedoRadioPrompts?.IsValid != true) __fn_RedoRadioPrompts = this.FindFunction("RedoRadioPrompts", true);
        var funcManaged = __fn_RedoRadioPrompts;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_RadioCanScan, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_RadioCanMove, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_RadioCanFlick, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_MakeUnresponsive;
    /// <summary>
    /// Function: MakeUnresponsive
    /// </summary>
    public unsafe virtual void MakeUnresponsive()
    {
        if (__fn_MakeUnresponsive?.IsValid != true) __fn_MakeUnresponsive = this.FindFunction("MakeUnresponsive", true);
        var funcManaged = __fn_MakeUnresponsive;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RequestQuit;
    /// <summary>
    /// Function: RequestQuit
    /// </summary>
    public unsafe virtual void RequestQuit()
    {
        if (__fn_RequestQuit?.IsValid != true) __fn_RequestQuit = this.FindFunction("RequestQuit", true);
        var funcManaged = __fn_RequestQuit;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_BroadcastIsJammed;
    /// <summary>
    /// Function: BroadcastIsJammed
    /// </summary>
    public unsafe virtual void BroadcastIsJammed()
    {
        if (__fn_BroadcastIsJammed?.IsValid != true) __fn_BroadcastIsJammed = this.FindFunction("BroadcastIsJammed", true);
        var funcManaged = __fn_BroadcastIsJammed;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EnableEncryptedChipIntro;
    /// <summary>
    /// Function: EnableEncryptedChipIntro
    /// </summary>
    public unsafe virtual void EnableEncryptedChipIntro()
    {
        if (__fn_EnableEncryptedChipIntro?.IsValid != true) __fn_EnableEncryptedChipIntro = this.FindFunction("EnableEncryptedChipIntro", true);
        var funcManaged = __fn_EnableEncryptedChipIntro;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AddStation;
    /// <summary>
    /// Function: AddStation
    /// </summary>
    public unsafe virtual void AddStation(BmSDK.FString StationName, float FrequencyX, float FrequencyY, int TransmissionRadius, byte CurrentSequence, bool HasBeenFound, bool HasHadHint, bool IsEncrypted, bool Mandatory, bool EasterEgg, BmSDK.FString StationTransmitterType, BmSDK.FString StationEncryptionType, BmSDK.FString StationEncryptionStrength, bool HasOneShotEvent)
    {
        if (__fn_AddStation?.IsValid != true) __fn_AddStation = this.FindFunction("AddStation", true);
        var funcManaged = __fn_AddStation;
        byte* paramsPtr = stackalloc byte[88];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StationName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FrequencyX, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FrequencyY, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TransmissionRadius, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CurrentSequence, paramsPtr + 24);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HasBeenFound, paramsPtr + 28);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HasHadHint, paramsPtr + 32);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(IsEncrypted, paramsPtr + 36);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Mandatory, paramsPtr + 40);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(EasterEgg, paramsPtr + 44);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StationTransmitterType, paramsPtr + 48);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StationEncryptionType, paramsPtr + 60);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StationEncryptionStrength, paramsPtr + 72);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HasOneShotEvent, paramsPtr + 84);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetAudioInterceptDetails;
    /// <summary>
    /// Function: SetAudioInterceptDetails
    /// </summary>
    public unsafe virtual void SetAudioInterceptDetails(BmSDK.FString StationName, BmSDK.FString SpeakerName)
    {
        if (__fn_SetAudioInterceptDetails?.IsValid != true) __fn_SetAudioInterceptDetails = this.FindFunction("SetAudioInterceptDetails", true);
        var funcManaged = __fn_SetAudioInterceptDetails;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StationName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SpeakerName, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RedoDisruptedPrompts;
    /// <summary>
    /// Function: RedoDisruptedPrompts
    /// </summary>
    public unsafe virtual void RedoDisruptedPrompts(bool _CanExit)
    {
        if (__fn_RedoDisruptedPrompts?.IsValid != true) __fn_RedoDisruptedPrompts = this.FindFunction("RedoDisruptedPrompts", true);
        var funcManaged = __fn_RedoDisruptedPrompts;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_CanExit, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetControlBoxParams;
    /// <summary>
    /// Function: SetControlBoxParams
    /// </summary>
    public unsafe virtual void SetControlBoxParams(int _SecurityLevel, BmSDK.FString _HackingNetworkString, BmSDK.FString _HackingTargetString, int _PasswordDifficultyLevel)
    {
        if (__fn_SetControlBoxParams?.IsValid != true) __fn_SetControlBoxParams = this.FindFunction("SetControlBoxParams", true);
        var funcManaged = __fn_SetControlBoxParams;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_SecurityLevel, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_HackingNetworkString, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_HackingTargetString, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_PasswordDifficultyLevel, paramsPtr + 28);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetDistortionEffectActive;
    /// <summary>
    /// Function: SetDistortionEffectActive
    /// </summary>
    public unsafe virtual void SetDistortionEffectActive()
    {
        if (__fn_SetDistortionEffectActive?.IsValid != true) __fn_SetDistortionEffectActive = this.FindFunction("SetDistortionEffectActive", true);
        var funcManaged = __fn_SetDistortionEffectActive;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetImminentJamming;
    /// <summary>
    /// Function: SetImminentJamming
    /// </summary>
    public unsafe virtual void SetImminentJamming()
    {
        if (__fn_SetImminentJamming?.IsValid != true) __fn_SetImminentJamming = this.FindFunction("SetImminentJamming", true);
        var funcManaged = __fn_SetImminentJamming;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetHighSecurity;
    /// <summary>
    /// Function: SetHighSecurity
    /// </summary>
    public unsafe virtual void SetHighSecurity()
    {
        if (__fn_SetHighSecurity?.IsValid != true) __fn_SetHighSecurity = this.FindFunction("SetHighSecurity", true);
        var funcManaged = __fn_SetHighSecurity;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RedoPasswordPrompts;
    /// <summary>
    /// Function: RedoPasswordPrompts
    /// </summary>
    public unsafe virtual void RedoPasswordPrompts(bool _CanCyclePasswords)
    {
        if (__fn_RedoPasswordPrompts?.IsValid != true) __fn_RedoPasswordPrompts = this.FindFunction("RedoPasswordPrompts", true);
        var funcManaged = __fn_RedoPasswordPrompts;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_CanCyclePasswords, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartResonatorMiniGame;
    /// <summary>
    /// Function: StartResonatorMiniGame
    /// </summary>
    public unsafe virtual void StartResonatorMiniGame()
    {
        if (__fn_StartResonatorMiniGame?.IsValid != true) __fn_StartResonatorMiniGame = this.FindFunction("StartResonatorMiniGame", true);
        var funcManaged = __fn_StartResonatorMiniGame;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetResonatorPassword;
    /// <summary>
    /// Function: SetResonatorPassword
    /// </summary>
    public unsafe virtual void SetResonatorPassword(int password_index, BmSDK.FString the_password)
    {
        if (__fn_SetResonatorPassword?.IsValid != true) __fn_SetResonatorPassword = this.FindFunction("SetResonatorPassword", true);
        var funcManaged = __fn_SetResonatorPassword;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(password_index, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(the_password, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetInstructionText;
    /// <summary>
    /// Function: SetInstructionText
    /// </summary>
    public unsafe virtual void SetInstructionText(BmSDK.FString new_instructions)
    {
        if (__fn_SetInstructionText?.IsValid != true) __fn_SetInstructionText = this.FindFunction("SetInstructionText", true);
        var funcManaged = __fn_SetInstructionText;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(new_instructions, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EnableDebugAction;
    /// <summary>
    /// Function: EnableDebugAction
    /// </summary>
    public unsafe virtual void EnableDebugAction()
    {
        if (__fn_EnableDebugAction?.IsValid != true) __fn_EnableDebugAction = this.FindFunction("EnableDebugAction", true);
        var funcManaged = __fn_EnableDebugAction;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TestThenClearFlag;
    /// <summary>
    /// Function: TestThenClearFlag
    /// </summary>
    public unsafe virtual bool TestThenClearFlag(BmSDK.FString FlagName)
    {
        if (__fn_TestThenClearFlag?.IsValid != true) __fn_TestThenClearFlag = this.FindFunction("TestThenClearFlag", true);
        var funcManaged = __fn_TestThenClearFlag;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FlagName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_OnCloseMinigame;
    /// <summary>
    /// Function: OnCloseMinigame
    /// </summary>
    public unsafe virtual void OnCloseMinigame()
    {
        if (__fn_OnCloseMinigame?.IsValid != true) __fn_OnCloseMinigame = this.FindFunction("OnCloseMinigame", true);
        var funcManaged = __fn_OnCloseMinigame;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CloseScreen;
    /// <summary>
    /// Function: CloseScreen
    /// </summary>
    public unsafe virtual void CloseScreen()
    {
        if (__fn_CloseScreen?.IsValid != true) __fn_CloseScreen = this.FindFunction("CloseScreen", true);
        var funcManaged = __fn_CloseScreen;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Hide;
    /// <summary>
    /// Function: Hide
    /// </summary>
    public unsafe virtual void Hide()
    {
        if (__fn_Hide?.IsValid != true) __fn_Hide = this.FindFunction("Hide", true);
        var funcManaged = __fn_Hide;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_show;
    /// <summary>
    /// Function: show
    /// </summary>
    public unsafe virtual void show()
    {
        if (__fn_show?.IsValid != true) __fn_show = this.FindFunction("show", true);
        var funcManaged = __fn_show;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HideItem;
    /// <summary>
    /// Function: HideItem
    /// </summary>
    public unsafe virtual void HideItem(BmSDK.FString ItemName)
    {
        if (__fn_HideItem?.IsValid != true) __fn_HideItem = this.FindFunction("HideItem", true);
        var funcManaged = __fn_HideItem;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ItemName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowItem;
    /// <summary>
    /// Function: ShowItem
    /// </summary>
    public unsafe virtual void ShowItem(BmSDK.FString ItemName)
    {
        if (__fn_ShowItem?.IsValid != true) __fn_ShowItem = this.FindFunction("ShowItem", true);
        var funcManaged = __fn_ShowItem;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ItemName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_KismetControlsInOut;
    /// <summary>
    /// Function: KismetControlsInOut
    /// </summary>
    public unsafe virtual void KismetControlsInOut(bool bTrue)
    {
        if (__fn_KismetControlsInOut?.IsValid != true) __fn_KismetControlsInOut = this.FindFunction("KismetControlsInOut", true);
        var funcManaged = __fn_KismetControlsInOut;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bTrue, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_LoadMiniGame;
    /// <summary>
    /// Function: LoadMiniGame
    /// </summary>
    public unsafe virtual void LoadMiniGame(BmSDK.FString minigame_path)
    {
        if (__fn_LoadMiniGame?.IsValid != true) __fn_LoadMiniGame = this.FindFunction("LoadMiniGame", true);
        var funcManaged = __fn_LoadMiniGame;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(minigame_path, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SendCachedMousePosition;
    /// <summary>
    /// Function: SendCachedMousePosition
    /// </summary>
    public unsafe virtual void SendCachedMousePosition()
    {
        if (__fn_SendCachedMousePosition?.IsValid != true) __fn_SendCachedMousePosition = this.FindFunction("SendCachedMousePosition", true);
        var funcManaged = __fn_SendCachedMousePosition;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetCachedMousePosition;
    /// <summary>
    /// Function: SetCachedMousePosition
    /// </summary>
    public unsafe virtual void SetCachedMousePosition(float _fCachedMouseX, float _fCachedMouseY)
    {
        if (__fn_SetCachedMousePosition?.IsValid != true) __fn_SetCachedMousePosition = this.FindFunction("SetCachedMousePosition", true);
        var funcManaged = __fn_SetCachedMousePosition;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_fCachedMouseX, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_fCachedMouseY, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_MinigameTick;
    /// <summary>
    /// Function: MinigameTick
    /// </summary>
    public unsafe virtual void MinigameTick()
    {
        if (__fn_MinigameTick?.IsValid != true) __fn_MinigameTick = this.FindFunction("MinigameTick", true);
        var funcManaged = __fn_MinigameTick;
        byte* paramsPtr = stackalloc byte[4];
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

    private static BmSDK.FName __name_SendRandomCharacterString;
    /// <summary>
    /// Function: SendRandomCharacterString
    /// </summary>
    public unsafe virtual void SendRandomCharacterString()
    {
        if (__name_SendRandomCharacterString.Index == 0) __name_SendRandomCharacterString = new("SendRandomCharacterString");
        var funcManaged = this.FindFunction(__name_SendRandomCharacterString, false);
        byte* paramsPtr = stackalloc byte[12];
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
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LocPlay, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Enum: ControllerStatusFields
    /// </summary>
    public enum ControllerStatusFields : byte
    {
        CSF_UsingController = 0,
        CSF_LeftX_OR_KeyboardX = 1,
        CSF_LeftY_OR_KeyboardY = 2,
        CSF_RightX_OR_MouseX = 3,
        CSF_RightY_OR_MouseY = 4,
        CSF_Left_Bumper = 5,
        CSF_Right_Bumper = 6,
        CSF_Left_Trigger = 7,
        CSF_Right_Trigger = 8,
        CSF_ButtonA = 9,
        CSF_ButtonB = 10,
        CSF_MAX = 11,
    }

    /// <summary>
    /// Enum: ResonatorAudioEvent
    /// </summary>
    public enum ResonatorAudioEvent : byte
    {
        RAE_StickStable = 0,
        RAE_BothSticksStable = 1,
        RAE_BothSticksCorrect = 2,
        RAE_ConfirmDisrupt = 3,
        RAE_LeftStickStartMove = 4,
        RAE_LeftStickStopMove = 5,
        RAE_RightStickStartMove = 6,
        RAE_RightStickStopMove = 7,
        RAE_StartSequencer = 8,
        RAE_StopSequencer = 9,
        RAE_MAX = 10,
    }

    /// <summary>
    /// BoolProperty: RadioCanScan
    /// </summary>
    public unsafe bool RadioCanScan
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 496) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 496); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 496); }
    }

    /// <summary>
    /// BoolProperty: RadioCanMove
    /// </summary>
    public unsafe bool RadioCanMove
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 496) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 496); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 496); }
    }

    /// <summary>
    /// BoolProperty: RadioCanFlick
    /// </summary>
    public unsafe bool RadioCanFlick
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 496) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 496); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 496); }
    }

    /// <summary>
    /// BoolProperty: CanExit
    /// </summary>
    public unsafe bool CanExit
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 496) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 496); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 496); }
    }

    /// <summary>
    /// BoolProperty: CanCyclePasswords
    /// </summary>
    public unsafe bool CanCyclePasswords
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 496) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 496); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 496); }
    }

    /// <summary>
    /// BoolProperty: bIsHighSecurity
    /// </summary>
    public unsafe bool bIsHighSecurity
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 496) & 32) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 496); var newMask = value ? (currentMask | 32) : (currentMask & ~32); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 496); }
    }

    /// <summary>
    /// BoolProperty: bJammingImminent
    /// </summary>
    public unsafe bool bJammingImminent
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 496) & 64) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 496); var newMask = value ? (currentMask | 64) : (currentMask & ~64); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 496); }
    }

    /// <summary>
    /// BoolProperty: bAlreadyJammed
    /// </summary>
    public unsafe bool bAlreadyJammed
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 496) & 128) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 496); var newMask = value ? (currentMask | 128) : (currentMask & ~128); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 496); }
    }

    /// <summary>
    /// BoolProperty: bIsInPasswordMode
    /// </summary>
    public unsafe bool bIsInPasswordMode
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 496) & 256) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 496); var newMask = value ? (currentMask | 256) : (currentMask & ~256); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 496); }
    }

    /// <summary>
    /// BoolProperty: RumbleEnabled
    /// </summary>
    public unsafe bool RumbleEnabled
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 496) & 512) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 496); var newMask = value ? (currentMask | 512) : (currentMask & ~512); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 496); }
    }

    /// <summary>
    /// BoolProperty: bAnyMandatoryStations
    /// </summary>
    public unsafe bool bAnyMandatoryStations
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 496) & 1024) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 496); var newMask = value ? (currentMask | 1024) : (currentMask & ~1024); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 496); }
    }

    /// <summary>
    /// StrProperty: GadgetHelpText
    /// </summary>
    public unsafe BmSDK.FString GadgetHelpText
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 500); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 500); }
    }

    /// <summary>
    /// ByteProperty: GadgetHelpIcon
    /// </summary>
    public unsafe BmSDK.BmGame.RHUDPrompt.EControlIcon GadgetHelpIcon
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RHUDPrompt.EControlIcon>(Ptr + 512); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 512); }
    }

    /// <summary>
    /// StrProperty: ResonatorInstructions
    /// </summary>
    public unsafe BmSDK.FString ResonatorInstructions
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 516); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 516); }
    }

    /// <summary>
    /// StrProperty: ResonatorMoviePath
    /// </summary>
    public unsafe BmSDK.FString ResonatorMoviePath
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 528); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 528); }
    }

    /// <summary>
    /// ArrayProperty: PasswordArray
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.FString> PasswordArray
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FString>>(Ptr + 540); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 540); }
    }

    /// <summary>
    /// FloatProperty: FlashRumbleValueLeft
    /// </summary>
    public unsafe float FlashRumbleValueLeft
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 552); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 552); }
    }

    /// <summary>
    /// FloatProperty: FlashRumbleValueRight
    /// </summary>
    public unsafe float FlashRumbleValueRight
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 556); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 556); }
    }

    /// <summary>
    /// IntProperty: SecurityLevel
    /// </summary>
    public unsafe int SecurityLevel
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 560); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 560); }
    }

    /// <summary>
    /// StrProperty: HackingNetworkString
    /// </summary>
    public unsafe BmSDK.FString HackingNetworkString
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 564); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 564); }
    }

    /// <summary>
    /// StrProperty: HackingTargetString
    /// </summary>
    public unsafe BmSDK.FString HackingTargetString
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 576); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 576); }
    }

    /// <summary>
    /// FloatProperty: fCachedMouseX
    /// </summary>
    public unsafe float fCachedMouseX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 588); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 588); }
    }

    /// <summary>
    /// FloatProperty: fCachedMouseY
    /// </summary>
    public unsafe float fCachedMouseY
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 592); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 592); }
    }

    /// <summary>
    /// StructProperty: BroadcastAnalyserSoundHandle
    /// </summary>
    public unsafe ref BmSDK.Engine.AkWwise.FAkSoundHandle BroadcastAnalyserSoundHandle
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Engine.AkWwise.FAkSoundHandle>(Ptr + 596);

    /// <summary>
    /// IntProperty: PasswordDifficultyLevel
    /// </summary>
    public unsafe int PasswordDifficultyLevel
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 608); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 608); }
    }

    /// <summary>
    /// ArrayProperty: ControllerStatusArray
    /// </summary>
    public unsafe BmSDK.TArray<float> ControllerStatusArray
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<float>>(Ptr + 612); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 612); }
    }
}
