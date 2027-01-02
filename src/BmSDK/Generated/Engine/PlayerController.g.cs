namespace BmSDK.Engine;

/// <summary>
/// PlayerControllers are used by human players to control pawns.
/// <para/>
/// This is a built-in Unreal class and it shouldn't be modified. for the change in Possess().
/// </summary>
public partial class PlayerController : BmSDK.Engine.Controller, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "Engine.PlayerController", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as PlayerController.
    /// </summary>
    public static PlayerController DefaultObject => (PlayerController)StaticClass().DefaultObject;

    internal PlayerController() { }

    /// <summary>
    /// Constructs a new PlayerController
    /// </summary>
    public PlayerController(System.Numerics.Vector3 Location = default, BmSDK.Rotator Rotation = default, BmSDK.Engine.Actor Template = null, BmSDK.GameObject Owner = null, BmSDK.GameObject Instigator = null, BmSDK.Engine.Level Level = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => BmSDK.Framework.Game.SpawnActorInternal(StaticClass(), default, Location, Rotation, Template, Owner, Instigator, Level)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected PlayerController(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<PlayerController>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<PlayerController>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<PlayerController>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<PlayerController>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<PlayerController>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<PlayerController>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<PlayerController>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<PlayerController>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_ReceivedGameClass;
    /// <summary>
    /// This function will be called to notify the player controller that the world has received it's game class. In the case of a client we need to initialize the Input System here.
    /// </summary>
    /// <param name="GameClass">
    /// The Class of the game that was replicated
    /// </param>
    public unsafe virtual void ReceivedGameClass(BmSDK.Class GameClass)
    {
        if (__fn_ReceivedGameClass?.IsValid != true) __fn_ReceivedGameClass = this.FindFunction("ReceivedGameClass", true);
        var funcManaged = __fn_ReceivedGameClass;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(GameClass, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_LogOutBugItAIGoToLogFile;
    public unsafe void LogOutBugItAIGoToLogFile(BmSDK.FString InScreenShotDesc, BmSDK.FString InGoString, BmSDK.FString InLocString)
    {
        if (__fn_LogOutBugItAIGoToLogFile?.IsValid != true) __fn_LogOutBugItAIGoToLogFile = StaticClass().DefaultObject.FindFunction("LogOutBugItAIGoToLogFile", true);
        var funcManaged = __fn_LogOutBugItAIGoToLogFile;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InScreenShotDesc, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InGoString, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InLocString, paramsPtr + 24);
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

    private static BmSDK.Function __fn_LogOutBugItGoToLogFile;
    public unsafe void LogOutBugItGoToLogFile(BmSDK.FString InScreenShotDesc, BmSDK.FString InGoString, BmSDK.FString InLocString)
    {
        if (__fn_LogOutBugItGoToLogFile?.IsValid != true) __fn_LogOutBugItGoToLogFile = StaticClass().DefaultObject.FindFunction("LogOutBugItGoToLogFile", true);
        var funcManaged = __fn_LogOutBugItGoToLogFile;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InScreenShotDesc, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InGoString, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InLocString, paramsPtr + 24);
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

    private static BmSDK.Function __fn_DisableDebugAI;
    public unsafe virtual void DisableDebugAI()
    {
        if (__fn_DisableDebugAI?.IsValid != true) __fn_DisableDebugAI = this.FindFunction("DisableDebugAI", true);
        var funcManaged = __fn_DisableDebugAI;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DumpPeers;
    /// <summary>
    /// Logs the list of active peer connections for this player
    /// </summary>
    public unsafe virtual void DumpPeers()
    {
        if (__fn_DumpPeers?.IsValid != true) __fn_DumpPeers = this.FindFunction("DumpPeers", true);
        var funcManaged = __fn_DumpPeers;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DumpVoiceMutingState;
    /// <summary>
    /// Logs the current muting state of the server
    /// </summary>
    public unsafe virtual void DumpVoiceMutingState()
    {
        if (__fn_DumpVoiceMutingState?.IsValid != true) __fn_DumpVoiceMutingState = this.FindFunction("DumpVoiceMutingState", true);
        var funcManaged = __fn_DumpVoiceMutingState;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DumpOnlineSessionState;
    /// <summary>
    /// Logs the current session state for the online layer
    /// </summary>
    public unsafe virtual void DumpOnlineSessionState()
    {
        if (__fn_DumpOnlineSessionState?.IsValid != true) __fn_DumpOnlineSessionState = this.FindFunction("DumpOnlineSessionState", true);
        var funcManaged = __fn_DumpOnlineSessionState;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugLogPRIs;
    /// <summary>
    /// Logs the list of active PRIs in the game
    /// </summary>
    public unsafe virtual void DebugLogPRIs()
    {
        if (__fn_DebugLogPRIs?.IsValid != true) __fn_DebugLogPRIs = this.FindFunction("DebugLogPRIs", true);
        var funcManaged = __fn_DebugLogPRIs;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnEngineInitialTick;
    /// <summary>
    /// An event that is called after the first tick of GEngine
    /// </summary>
    public unsafe virtual void OnEngineInitialTick()
    {
        if (__fn_OnEngineInitialTick?.IsValid != true) __fn_OnEngineInitialTick = this.FindFunction("OnEngineInitialTick", true);
        var funcManaged = __fn_OnEngineInitialTick;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_BugItStringCreator;
    /// <summary>
    /// This will create a BugItGo string for us. Nice for calling form c++ where you just want the string and no Screenshots
    /// </summary>
    public unsafe virtual void BugItStringCreator(out System.Numerics.Vector3 ViewLocation, out BmSDK.Rotator ViewRotation, out BmSDK.FString GoString, out BmSDK.FString LocString)
    {
        if (__fn_BugItStringCreator?.IsValid != true) __fn_BugItStringCreator = this.FindFunction("BugItStringCreator", true);
        var funcManaged = __fn_BugItStringCreator;
        byte* paramsPtr = stackalloc byte[48];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out ViewLocation);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ViewLocation, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out ViewRotation);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ViewRotation, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        GoString = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 24);
        LocString = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 36);
        return;
    }

    private static BmSDK.Function __fn_BugItAI;
    public unsafe virtual void BugItAI(BmSDK.FString ScreenShotDescription = default)
    {
        if (__fn_BugItAI?.IsValid != true) __fn_BugItAI = this.FindFunction("BugItAI", true);
        var funcManaged = __fn_BugItAI;
        byte* paramsPtr = stackalloc byte[60];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ScreenShotDescription, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_LogLoc;
    /// <summary>
    /// Logs the current location in bugit format without taking screenshot and further routing.
    /// </summary>
    public unsafe virtual void LogLoc()
    {
        if (__fn_LogLoc?.IsValid != true) __fn_LogLoc = this.FindFunction("LogLoc", true);
        var funcManaged = __fn_LogLoc;
        byte* paramsPtr = stackalloc byte[48];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_BugIt;
    /// <summary>
    /// This function is used to print out the BugIt location. It prints out copy and paste versions for both IMing someone to type in and also a gameinfo ?options version so that you can append it to your launching url and be taken to the correct place. Additionally, it will take a screen shot so reporting bugs is a one command action!
    /// </summary>
    public unsafe virtual void BugIt(BmSDK.FString ScreenShotDescription = default)
    {
        if (__fn_BugIt?.IsValid != true) __fn_BugIt = this.FindFunction("BugIt", true);
        var funcManaged = __fn_BugIt;
        byte* paramsPtr = stackalloc byte[60];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ScreenShotDescription, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_BugItWorker;
    /// <summary>
    /// This will move the player and set their rotation to the passed in values.
    /// <br/>This actually does the location / rotation setting. Additionally it will set you as ghost as the level may have changed since the last time you were here. And the bug may actually be inside of something.
    /// </summary>
    public unsafe virtual void BugItWorker(System.Numerics.Vector3 TheLocation, BmSDK.Rotator TheRotation)
    {
        if (__fn_BugItWorker?.IsValid != true) __fn_BugItWorker = this.FindFunction("BugItWorker", true);
        var funcManaged = __fn_BugItWorker;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TheLocation, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TheRotation, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_BugItGo;
    /// <summary>
    /// This will move the player and set their rotation to the passed in values. We have this version of the BugIt family as it is easier to type in just raw numbers in the console.
    /// </summary>
    public unsafe virtual void BugItGo(float X, float Y, float Z, int Pitch, int Yaw, int Roll)
    {
        if (__fn_BugItGo?.IsValid != true) __fn_BugItGo = this.FindFunction("BugItGo", true);
        var funcManaged = __fn_BugItGo;
        byte* paramsPtr = stackalloc byte[48];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(X, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Y, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Z, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Pitch, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Yaw, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Roll, paramsPtr + 20);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientSpawnCameraLensEffect;
    /// <summary>
    /// Spawn a camera lens effect (e.g. blood).
    /// </summary>
    public unsafe virtual void ClientSpawnCameraLensEffect(BmSDK.Class LensEffectEmitterClass)
    {
        if (__fn_ClientSpawnCameraLensEffect?.IsValid != true) __fn_ClientSpawnCameraLensEffect = this.FindFunction("ClientSpawnCameraLensEffect", true);
        var funcManaged = __fn_ClientSpawnCameraLensEffect;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LensEffectEmitterClass, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugCameraAnims;
    /// <summary>
    /// Toggle camera animation debug output
    /// </summary>
    public unsafe virtual void DebugCameraAnims()
    {
        if (__fn_DebugCameraAnims?.IsValid != true) __fn_DebugCameraAnims = this.FindFunction("DebugCameraAnims", true);
        var funcManaged = __fn_DebugCameraAnims;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientStopCameraAnim;
    public unsafe virtual void ClientStopCameraAnim(BmSDK.Engine.CameraAnim AnimToStop)
    {
        if (__fn_ClientStopCameraAnim?.IsValid != true) __fn_ClientStopCameraAnim = this.FindFunction("ClientStopCameraAnim", true);
        var funcManaged = __fn_ClientStopCameraAnim;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AnimToStop, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientPlayCameraAnim;
    public unsafe virtual void ClientPlayCameraAnim(BmSDK.Engine.CameraAnim AnimToPlay, float Scale = default, float Rate = default, float BlendInTime = default, float BlendOutTime = default, bool bLoop = default, bool bRandomStartTime = default, BmSDK.Engine.Camera.ECameraAnimPlaySpace Space = default, BmSDK.Rotator CustomPlaySpace = default)
    {
        if (__fn_ClientPlayCameraAnim?.IsValid != true) __fn_ClientPlayCameraAnim = this.FindFunction("ClientPlayCameraAnim", true);
        var funcManaged = __fn_ClientPlayCameraAnim;
        byte* paramsPtr = stackalloc byte[48];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AnimToPlay, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Scale, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Rate, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BlendInTime, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BlendOutTime, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bLoop, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bRandomStartTime, paramsPtr + 24);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Space, paramsPtr + 28);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CustomPlaySpace, paramsPtr + 32);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnCameraShake;
    /// <summary>
    /// Scripting hook for camera shakes.
    /// </summary>
    public unsafe virtual void OnCameraShake(BmSDK.Engine.SeqAct_CameraShake inAction)
    {
        if (__fn_OnCameraShake?.IsValid != true) __fn_OnCameraShake = this.FindFunction("OnCameraShake", true);
        var funcManaged = __fn_OnCameraShake;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(inAction, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientStopCameraShake;
    public unsafe virtual void ClientStopCameraShake(BmSDK.Engine.CameraShake Shake)
    {
        if (__fn_ClientStopCameraShake?.IsValid != true) __fn_ClientStopCameraShake = this.FindFunction("ClientStopCameraShake", true);
        var funcManaged = __fn_ClientStopCameraShake;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Shake, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientPlayCameraShake;
    /// <summary>
    /// Play Camera Shake
    /// </summary>
    public unsafe virtual void ClientPlayCameraShake(BmSDK.Engine.CameraShake Shake, float Scale = default, bool bTryForceFeedback = default, BmSDK.Engine.Camera.ECameraAnimPlaySpace PlaySpace = default, BmSDK.Rotator UserPlaySpaceRot = default)
    {
        if (__fn_ClientPlayCameraShake?.IsValid != true) __fn_ClientPlayCameraShake = this.FindFunction("ClientPlayCameraShake", true);
        var funcManaged = __fn_ClientPlayCameraShake;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Shake, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Scale, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bTryForceFeedback, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlaySpace, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(UserPlaySpaceRot, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DoForceFeedbackForScreenShake;
    /// <summary>
    /// Attempts to play force-feedback that matches the camera shake. To be implemented at a higher level (see GameFramework).
    /// </summary>
    public unsafe virtual void DoForceFeedbackForScreenShake(BmSDK.Engine.CameraShake ShakeData, float ShakeScale)
    {
        if (__name_DoForceFeedbackForScreenShake.Index == 0) __name_DoForceFeedbackForScreenShake = new("DoForceFeedbackForScreenShake");
        var funcManaged = this.FindFunction(__name_DoForceFeedbackForScreenShake, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ShakeData, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ShakeScale, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_InputMatchDelegate;
    public unsafe virtual void InputMatchDelegate()
    {
        if (__name_InputMatchDelegate.Index == 0) __name_InputMatchDelegate = new("InputMatchDelegate");
        var funcManaged = this.FindFunction(__name_InputMatchDelegate, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientPrestreamTextures;
    /// <summary>
    /// Forces the streaming system to disregard the normal logic for the specified duration and instead always load all mip-levels for all textures used by the specified actor.
    /// </summary>
    /// <param name="ForcedActor">
    /// The actor whose textures should be forced into memory.
    /// </param>
    /// <param name="ForceDuration">
    /// Number of seconds to keep all mip-levels in memory, disregarding the normal priority logic.
    /// </param>
    /// <param name="bEnableStreaming">
    /// Whether to start (TRUE) or stop (FALSE) streaming
    /// </param>
    /// <param name="CinematicTextureGroups">
    /// Bitfield indicating which texture groups that use extra high-resolution mips
    /// </param>
    public unsafe virtual void ClientPrestreamTextures(BmSDK.Engine.Actor ForcedActor, float ForceDuration, bool bEnableStreaming, int CinematicTextureGroups = default)
    {
        if (__fn_ClientPrestreamTextures?.IsValid != true) __fn_ClientPrestreamTextures = this.FindFunction("ClientPrestreamTextures", true);
        var funcManaged = __fn_ClientPrestreamTextures;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ForcedActor, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ForceDuration, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bEnableStreaming, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CinematicTextureGroups, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientSetForceMipLevelsToBeResident;
    /// <summary>
    /// Forces the streaming system to disregard the normal logic for the specified duration and instead always load all mip-levels for all textures used by the specified material.
    /// </summary>
    /// <param name="Material">
    /// The material whose textures should be forced into memory.
    /// </param>
    /// <param name="ForceDuration">
    /// Number of seconds to keep all mip-levels in memory, disregarding the normal priority logic.
    /// </param>
    /// <param name="CinematicTextureGroups">
    /// Bitfield indicating which texture groups that use extra high-resolution mips
    /// </param>
    public unsafe virtual void ClientSetForceMipLevelsToBeResident(BmSDK.Engine.MaterialInterface Material, float ForceDuration, int CinematicTextureGroups = default)
    {
        if (__fn_ClientSetForceMipLevelsToBeResident?.IsValid != true) __fn_ClientSetForceMipLevelsToBeResident = this.FindFunction("ClientSetForceMipLevelsToBeResident", true);
        var funcManaged = __fn_ClientSetForceMipLevelsToBeResident;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Material, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ForceDuration, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CinematicTextureGroups, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientControlMovieTexture;
    public unsafe virtual void ClientControlMovieTexture(BmSDK.Engine.TextureMovie MovieTexture, BmSDK.Engine.SeqAct_ControlMovieTexture.EMovieControlType Mode)
    {
        if (__fn_ClientControlMovieTexture?.IsValid != true) __fn_ClientControlMovieTexture = this.FindFunction("ClientControlMovieTexture", true);
        var funcManaged = __fn_ClientControlMovieTexture;
        byte* paramsPtr = stackalloc byte[5];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MovieTexture, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Mode, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetSplitscreenPlayerByIndex;
    /// <summary>
    /// Returns the PRI associated with the player at the specified index.
    /// </summary>
    /// <param name="PlayerIndex">
    /// the index [into the local player's GamePlayers array] for the player PRI to find
    /// </param>
    /// <returns>
    /// the PRI associated with the player at the specified index, or None if the player is not a split-screen player or the index was out of range.
    /// </returns>
    public unsafe virtual BmSDK.Engine.PlayerReplicationInfo GetSplitscreenPlayerByIndex(int PlayerIndex = default)
    {
        if (__fn_GetSplitscreenPlayerByIndex?.IsValid != true) __fn_GetSplitscreenPlayerByIndex = this.FindFunction("GetSplitscreenPlayerByIndex", true);
        var funcManaged = __fn_GetSplitscreenPlayerByIndex;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerIndex, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.PlayerReplicationInfo>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_IsSplitscreenPlayer;
    /// <summary>
    /// Determines whether this player is playing split-screen.
    /// </summary>
    /// <param name="out_SplitscreenPlayerIndex">
    /// receives the index [into the player's local GamePlayers array] for this player, if playing splitscreen.
    /// </param>
    /// <returns>
    /// TRUE if this player is playing splitscreen.
    /// </returns>
    public unsafe virtual bool IsSplitscreenPlayer(out int out_SplitscreenPlayerIndex)
    {
        if (__fn_IsSplitscreenPlayer?.IsValid != true) __fn_IsSplitscreenPlayer = this.FindFunction("IsSplitscreenPlayer", true);
        var funcManaged = __fn_IsSplitscreenPlayer;
        byte* paramsPtr = stackalloc byte[24];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out out_SplitscreenPlayerIndex);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(out_SplitscreenPlayerIndex, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        out_SplitscreenPlayerIndex = BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_IsPrimaryPlayer;
    /// <summary>
    /// Wrapper for determining whether this player is the first player on their console.
    /// </summary>
    /// <returns>
    /// TRUE if this player is not using splitscreen, or is the first player in the split-screen layout.
    /// </returns>
    public unsafe virtual bool IsPrimaryPlayer()
    {
        if (__fn_IsPrimaryPlayer?.IsValid != true) __fn_IsPrimaryPlayer = this.FindFunction("IsPrimaryPlayer", true);
        var funcManaged = __fn_IsPrimaryPlayer;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_PathClear;
    public unsafe virtual void PathClear()
    {
        if (__fn_PathClear?.IsValid != true) __fn_PathClear = this.FindFunction("PathClear", true);
        var funcManaged = __fn_PathClear;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PathChild;
    public unsafe virtual void PathChild(int Cnt = default)
    {
        if (__fn_PathChild?.IsValid != true) __fn_PathChild = this.FindFunction("PathChild", true);
        var funcManaged = __fn_PathChild;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Cnt, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PathStep;
    /// <summary>
    /// AI PATHING DEBUG
    /// </summary>
    public unsafe virtual void PathStep(int Cnt = default)
    {
        if (__fn_PathStep?.IsValid != true) __fn_PathStep = this.FindFunction("PathStep", true);
        var funcManaged = __fn_PathStep;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Cnt, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnPlayerHasBeenMoved;
    public unsafe virtual void OnPlayerHasBeenMoved()
    {
        if (__name_OnPlayerHasBeenMoved.Index == 0) __name_OnPlayerHasBeenMoved = new("OnPlayerHasBeenMoved");
        var funcManaged = this.FindFunction(__name_OnPlayerHasBeenMoved, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SoakPause;
    /// <summary>
    /// For AI debugging
    /// </summary>
    public unsafe virtual void SoakPause(BmSDK.Engine.Pawn P)
    {
        if (__fn_SoakPause?.IsValid != true) __fn_SoakPause = this.FindFunction("SoakPause", true);
        var funcManaged = __fn_SoakPause;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(P, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IncrementNumberOfMatchesPlayed;
    public unsafe virtual void IncrementNumberOfMatchesPlayed()
    {
        if (__fn_IncrementNumberOfMatchesPlayed?.IsValid != true) __fn_IncrementNumberOfMatchesPlayed = this.FindFunction("IncrementNumberOfMatchesPlayed", true);
        var funcManaged = __fn_IncrementNumberOfMatchesPlayed;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientEndOnlineGame;
    /// <summary>
    /// Ends the online game using the session name in the PRI
    /// </summary>
    public unsafe virtual void ClientEndOnlineGame()
    {
        if (__fn_ClientEndOnlineGame?.IsValid != true) __fn_ClientEndOnlineGame = this.FindFunction("ClientEndOnlineGame", true);
        var funcManaged = __fn_ClientEndOnlineGame;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientStartOnlineGame;
    /// <summary>
    /// Starts the online game using the session name in the PRI
    /// </summary>
    public unsafe virtual void ClientStartOnlineGame()
    {
        if (__fn_ClientStartOnlineGame?.IsValid != true) __fn_ClientStartOnlineGame = this.FindFunction("ClientStartOnlineGame", true);
        var funcManaged = __fn_ClientStartOnlineGame;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ServerRegisterClientStatGuid;
    /// <summary>
    /// Registers the client's stat guid with the online subsystem
    /// </summary>
    /// <param name="StatGuid">
    /// the stat guid to register
    /// </param>
    public unsafe virtual void ServerRegisterClientStatGuid(BmSDK.FString StatGuid)
    {
        if (__fn_ServerRegisterClientStatGuid?.IsValid != true) __fn_ServerRegisterClientStatGuid = this.FindFunction("ServerRegisterClientStatGuid", true);
        var funcManaged = __fn_ServerRegisterClientStatGuid;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StatGuid, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnRegisterHostStatGuidComplete;
    /// <summary>
    /// Called once the host registration has completed. Sends the host this clients stat guid
    /// </summary>
    /// <param name="bWasSuccessful">
    /// true if the registration worked, false otherwise
    /// </param>
    public unsafe virtual void OnRegisterHostStatGuidComplete(bool bWasSuccessful)
    {
        if (__fn_OnRegisterHostStatGuidComplete?.IsValid != true) __fn_OnRegisterHostStatGuidComplete = this.FindFunction("OnRegisterHostStatGuidComplete", true);
        var funcManaged = __fn_OnRegisterHostStatGuidComplete;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasSuccessful, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientRegisterHostStatGuid;
    /// <summary>
    /// Registers the host's stat guid with the online subsystem
    /// </summary>
    /// <param name="StatGuid">
    /// the stat guid to register
    /// </param>
    public unsafe virtual void ClientRegisterHostStatGuid(BmSDK.FString StatGuid)
    {
        if (__fn_ClientRegisterHostStatGuid?.IsValid != true) __fn_ClientRegisterHostStatGuid = this.FindFunction("ClientRegisterHostStatGuid", true);
        var funcManaged = __fn_ClientRegisterHostStatGuid;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StatGuid, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RemoveAllDebugStrings;
    /// <summary>
    /// Remove all debug text
    /// </summary>
    public unsafe virtual void RemoveAllDebugStrings()
    {
        if (__fn_RemoveAllDebugStrings?.IsValid != true) __fn_RemoveAllDebugStrings = this.FindFunction("RemoveAllDebugStrings", true);
        var funcManaged = __fn_RemoveAllDebugStrings;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RemoveDebugText;
    /// <summary>
    /// Remove debug text for the specific actor.
    /// </summary>
    public unsafe virtual void RemoveDebugText(BmSDK.Engine.Actor SrcActor)
    {
        if (__fn_RemoveDebugText?.IsValid != true) __fn_RemoveDebugText = this.FindFunction("RemoveDebugText", true);
        var funcManaged = __fn_RemoveDebugText;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SrcActor, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AddDebugText;
    /// <summary>
    /// Add debug text for a specific actor to be displayed via DrawDebugTextList(). If the debug text is invalid then it will attempt to remove any previous entries via RemoveDebugText().
    /// </summary>
    public unsafe virtual void AddDebugText(BmSDK.FString DebugText, BmSDK.Engine.Actor SrcActor = default, float Duration = default, System.Numerics.Vector3 Offset = default, System.Numerics.Vector3 DesiredOffset = default, BmSDK.GameObject.FColor TextColor = default, bool bSkipOverwriteCheck = default, bool bAbsoluteLocation = default, bool bKeepAttachedToActor = default, BmSDK.Engine.Font InFont = default)
    {
        if (__fn_AddDebugText?.IsValid != true) __fn_AddDebugText = this.FindFunction("AddDebugText", true);
        var funcManaged = __fn_AddDebugText;
        byte* paramsPtr = stackalloc byte[64];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DebugText, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SrcActor, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Duration, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Offset, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DesiredOffset, paramsPtr + 32);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TextColor, paramsPtr + 44);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bSkipOverwriteCheck, paramsPtr + 48);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bAbsoluteLocation, paramsPtr + 52);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bKeepAttachedToActor, paramsPtr + 56);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InFont, paramsPtr + 60);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DrawDebugTextList;
    /// <summary>
    /// Iterate through list of debug text and draw it over the associated actors in world space. Also handles culling null entries, and reducing the duration for timed debug text.
    /// </summary>
    public unsafe virtual void DrawDebugTextList(BmSDK.Engine.Canvas Canvas, float RenderDelta)
    {
        if (__fn_DrawDebugTextList?.IsValid != true) __fn_DrawDebugTextList = this.FindFunction("DrawDebugTextList", true);
        var funcManaged = __fn_DrawDebugTextList;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Canvas, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RenderDelta, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SendToConsole;
    public unsafe virtual void SendToConsole(BmSDK.FString Command)
    {
        if (__fn_SendToConsole?.IsValid != true) __fn_SendToConsole = this.FindFunction("SendToConsole", true);
        var funcManaged = __fn_SendToConsole;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Command, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ConsoleKey;
    /// <summary>
    /// console control commands, useful when remote debugging so you can't touch the console the normal way
    /// </summary>
    public unsafe virtual void ConsoleKey(BmSDK.FName Key)
    {
        if (__fn_ConsoleKey?.IsValid != true) __fn_ConsoleKey = this.FindFunction("ConsoleKey", true);
        var funcManaged = __fn_ConsoleKey;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Key, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnDestroy;
    public unsafe override void OnDestroy(BmSDK.Engine.SeqAct_Destroy Action)
    {
        if (__name_OnDestroy.Index == 0) __name_OnDestroy = new("OnDestroy");
        var funcManaged = this.FindFunction(__name_OnDestroy, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Action, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientStartNetworkedVoice;
    /// <summary>
    /// Tells this client that it should send voice data over the network
    /// </summary>
    public unsafe virtual void ClientStartNetworkedVoice()
    {
        if (__fn_ClientStartNetworkedVoice?.IsValid != true) __fn_ClientStartNetworkedVoice = this.FindFunction("ClientStartNetworkedVoice", true);
        var funcManaged = __fn_ClientStartNetworkedVoice;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientStopNetworkedVoice;
    /// <summary>
    /// Tells this client that it should not send voice data over the network
    /// </summary>
    public unsafe virtual void ClientStopNetworkedVoice()
    {
        if (__fn_ClientStopNetworkedVoice?.IsValid != true) __fn_ClientStopNetworkedVoice = this.FindFunction("ClientStopNetworkedVoice", true);
        var funcManaged = __fn_ClientStopNetworkedVoice;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ClientSetHostUniqueId;
    /// <summary>
    /// Sets the host's net id for handling dropped arbitrated matches
    /// </summary>
    /// <param name="InHostId">
    /// the host's unique net id to report the drop for
    /// </param>
    public unsafe virtual void ClientSetHostUniqueId(BmSDK.Engine.OnlineSubsystem.FUniqueNetId InHostId)
    {
        if (__name_ClientSetHostUniqueId.Index == 0) __name_ClientSetHostUniqueId = new("ClientSetHostUniqueId");
        var funcManaged = this.FindFunction(__name_ClientSetHostUniqueId, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InHostId, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ClientWriteLeaderboardStats;
    /// <summary>
    /// Tells the clients to write the stats using the specified stats object
    /// </summary>
    /// <param name="OnlineStatsWriteClass">
    /// the stats class to write with
    /// </param>
    public unsafe virtual void ClientWriteLeaderboardStats(BmSDK.Class OnlineStatsWriteClass)
    {
        if (__name_ClientWriteLeaderboardStats.Index == 0) __name_ClientWriteLeaderboardStats = new("ClientWriteLeaderboardStats");
        var funcManaged = this.FindFunction(__name_ClientWriteLeaderboardStats, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(OnlineStatsWriteClass, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientWriteOnlinePlayerScores;
    /// <summary>
    /// Writes the scores for all active players. Override this in your playercontroller class to provide custom scoring
    /// </summary>
    /// <param name="LeaderboardId">
    /// the leaderboard the scores are being written to
    /// </param>
    public unsafe virtual void ClientWriteOnlinePlayerScores(int LeaderboardId)
    {
        if (__fn_ClientWriteOnlinePlayerScores?.IsValid != true) __fn_ClientWriteOnlinePlayerScores = this.FindFunction("ClientWriteOnlinePlayerScores", true);
        var funcManaged = __fn_ClientWriteOnlinePlayerScores;
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LeaderboardId, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientArbitratedMatchEnded;
    /// <summary>
    /// Called when an arbitrated match has ended and we need to disconnect
    /// </summary>
    public unsafe virtual void ClientArbitratedMatchEnded()
    {
        if (__fn_ClientArbitratedMatchEnded?.IsValid != true) __fn_ClientArbitratedMatchEnded = this.FindFunction("ClientArbitratedMatchEnded", true);
        var funcManaged = __fn_ClientArbitratedMatchEnded;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_NotifyNotEnoughSpaceInInvite;
    /// <summary>
    /// Override to display a message to the user
    /// </summary>
    public unsafe virtual void NotifyNotEnoughSpaceInInvite()
    {
        if (__fn_NotifyNotEnoughSpaceInInvite?.IsValid != true) __fn_NotifyNotEnoughSpaceInInvite = this.FindFunction("NotifyNotEnoughSpaceInInvite", true);
        var funcManaged = __fn_NotifyNotEnoughSpaceInInvite;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_NotifyNotAllPlayersCanJoinInvite;
    /// <summary>
    /// Override to display a message to the user
    /// </summary>
    public unsafe virtual void NotifyNotAllPlayersCanJoinInvite()
    {
        if (__fn_NotifyNotAllPlayersCanJoinInvite?.IsValid != true) __fn_NotifyNotAllPlayersCanJoinInvite = this.FindFunction("NotifyNotAllPlayersCanJoinInvite", true);
        var funcManaged = __fn_NotifyNotAllPlayersCanJoinInvite;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_NotifyInviteFailed;
    /// <summary>
    /// Override to display a message to the user
    /// </summary>
    public unsafe virtual void NotifyInviteFailed()
    {
        if (__fn_NotifyInviteFailed?.IsValid != true) __fn_NotifyInviteFailed = this.FindFunction("NotifyInviteFailed", true);
        var funcManaged = __fn_NotifyInviteFailed;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnInviteJoinComplete;
    /// <summary>
    /// Once the join completes, use the platform specific connection information to connect to it
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session that was joined
    /// </param>
    /// <param name="bWasSuccessful">
    /// whether the join worked or not
    /// </param>
    public unsafe virtual void OnInviteJoinComplete(BmSDK.FName SessionName, bool bWasSuccessful)
    {
        if (__fn_OnInviteJoinComplete?.IsValid != true) __fn_OnInviteJoinComplete = this.FindFunction("OnInviteJoinComplete", true);
        var funcManaged = __fn_OnInviteJoinComplete;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SessionName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasSuccessful, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ModifyClientURL;
    /// <summary>
    /// Allows the game to modify the URL that clients will use to connect to a server (should be called by pretty much anyone who calls GetResolvedConnectString())
    /// </summary>
    public unsafe virtual BmSDK.FString ModifyClientURL(BmSDK.FString URL)
    {
        if (__fn_ModifyClientURL?.IsValid != true) __fn_ModifyClientURL = this.FindFunction("ModifyClientURL", true);
        var funcManaged = __fn_ModifyClientURL;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(URL, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_OnDestroyForInviteComplete;
    /// <summary>
    /// Delegate called once the destroy of an online game before accepting an invite is complete. From here, the game invite can be accepted
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session being ended
    /// </param>
    /// <param name="bWasSuccessful">
    /// whether the end completed ok or not
    /// </param>
    public unsafe virtual void OnDestroyForInviteComplete(BmSDK.FName SessionName, bool bWasSuccessful)
    {
        if (__fn_OnDestroyForInviteComplete?.IsValid != true) __fn_OnDestroyForInviteComplete = this.FindFunction("OnDestroyForInviteComplete", true);
        var funcManaged = __fn_OnDestroyForInviteComplete;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SessionName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasSuccessful, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnEndForInviteComplete;
    /// <summary>
    /// Delegate called once the destroy of an online game before accepting an invite is complete. From here, the game invite can be accepted
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session being ended
    /// </param>
    /// <param name="bWasSuccessful">
    /// whether the end completed ok or not
    /// </param>
    public unsafe virtual void OnEndForInviteComplete(BmSDK.FName SessionName, bool bWasSuccessful)
    {
        if (__fn_OnEndForInviteComplete?.IsValid != true) __fn_OnEndForInviteComplete = this.FindFunction("OnEndForInviteComplete", true);
        var funcManaged = __fn_OnEndForInviteComplete;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SessionName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasSuccessful, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearInviteDelegates;
    /// <summary>
    /// Clears all of the invite delegates
    /// </summary>
    public unsafe virtual void ClearInviteDelegates()
    {
        if (__fn_ClearInviteDelegates?.IsValid != true) __fn_ClearInviteDelegates = this.FindFunction("ClearInviteDelegates", true);
        var funcManaged = __fn_ClearInviteDelegates;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CanAllPlayersPlayOnline;
    /// <summary>
    /// Validates that each local player can play online
    /// </summary>
    /// <returns>
    /// true if there is sufficient space, false if not
    /// </returns>
    public unsafe virtual bool CanAllPlayersPlayOnline()
    {
        if (__fn_CanAllPlayersPlayOnline?.IsValid != true) __fn_CanAllPlayersPlayOnline = this.FindFunction("CanAllPlayersPlayOnline", true);
        var funcManaged = __fn_CanAllPlayersPlayOnline;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_InviteHasEnoughSpace;
    /// <summary>
    /// Counts the number of local players to verify there is enough space
    /// </summary>
    /// <returns>
    /// true if there is sufficient space, false if not
    /// </returns>
    public unsafe virtual bool InviteHasEnoughSpace(BmSDK.Engine.OnlineGameSettings InviteSettings)
    {
        if (__fn_InviteHasEnoughSpace?.IsValid != true) __fn_InviteHasEnoughSpace = this.FindFunction("InviteHasEnoughSpace", true);
        var funcManaged = __fn_InviteHasEnoughSpace;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InviteSettings, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_OnGameInviteAccepted;
    /// <summary>
    /// Delegate called when the user accepts a game invite externally. This allows the game code a chance to clean up before joining the game via AcceptGameInvite() call.
    /// <para/>
    /// NOTE: There must be space for all signed in players to join the game. All players must also have permission to play online too.
    /// </summary>
    /// <param name="InviteResult">
    /// the search/settings for the game we're to join
    /// </param>
    public unsafe virtual void OnGameInviteAccepted(out BmSDK.Engine.OnlineGameSearch.FOnlineGameSearchResult InviteResult)
    {
        if (__fn_OnGameInviteAccepted?.IsValid != true) __fn_OnGameInviteAccepted = this.FindFunction("OnGameInviteAccepted", true);
        var funcManaged = __fn_OnGameInviteAccepted;
        byte* paramsPtr = stackalloc byte[12];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out InviteResult);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InviteResult, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ServerRegisteredForArbitration;
    /// <summary>
    /// Notifies the server that the arbitration registration is complete
    /// </summary>
    /// <param name="bWasSuccessful">
    /// whether the registration with arbitration worked
    /// </param>
    public unsafe virtual void ServerRegisteredForArbitration(bool bWasSuccessful)
    {
        if (__fn_ServerRegisteredForArbitration?.IsValid != true) __fn_ServerRegisteredForArbitration = this.FindFunction("ServerRegisteredForArbitration", true);
        var funcManaged = __fn_ServerRegisteredForArbitration;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasSuccessful, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnArbitrationRegisterComplete;
    /// <summary>
    /// Delegate that is notified when registration is complete. Forwards the call to the server so that it can finalize processing
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session this is for
    /// </param>
    /// <param name="bWasSuccessful">
    /// whether registration worked or not
    /// </param>
    public unsafe virtual void OnArbitrationRegisterComplete(BmSDK.FName SessionName, bool bWasSuccessful)
    {
        if (__fn_OnArbitrationRegisterComplete?.IsValid != true) __fn_OnArbitrationRegisterComplete = this.FindFunction("OnArbitrationRegisterComplete", true);
        var funcManaged = __fn_OnArbitrationRegisterComplete;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SessionName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasSuccessful, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientRegisterForArbitration;
    /// <summary>
    /// Tells the client to register with arbitration. The client must notify the server once that is complete or it will be kicked from the match
    /// </summary>
    public unsafe virtual void ClientRegisterForArbitration()
    {
        if (__fn_ClientRegisterForArbitration?.IsValid != true) __fn_ClientRegisterForArbitration = this.FindFunction("ClientRegisterForArbitration", true);
        var funcManaged = __fn_ClientRegisterForArbitration;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ClientWasKicked;
    public unsafe virtual void ClientWasKicked()
    {
        if (__name_ClientWasKicked.Index == 0) __name_ClientWasKicked = new("ClientWasKicked");
        var funcManaged = this.FindFunction(__name_ClientWasKicked, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsShowingSubtitles;
    /// <summary>
    /// This will turn return whether the subtitles are on or off
    /// </summary>
    public unsafe virtual bool IsShowingSubtitles()
    {
        if (__fn_IsShowingSubtitles?.IsValid != true) __fn_IsShowingSubtitles = this.FindFunction("IsShowingSubtitles", true);
        var funcManaged = __fn_IsShowingSubtitles;
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_SetShowSubtitles;
    /// <summary>
    /// This will turn the subtitles on or off depending on the value of bValue
    /// </summary>
    /// <param name="bValue">
    /// to show or not to show
    /// </param>
    public unsafe virtual void SetShowSubtitles(bool bValue)
    {
        if (__fn_SetShowSubtitles?.IsValid != true) __fn_SetShowSubtitles = this.FindFunction("SetShowSubtitles", true);
        var funcManaged = __fn_SetShowSubtitles;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bValue, paramsPtr + 0);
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

    private static BmSDK.FName __name_NotifyDirectorControl;
    /// <summary>
    /// notification when a matinee director track starts or stops controlling the ViewTarget of this PlayerController
    /// </summary>
    public unsafe virtual void NotifyDirectorControl(bool bNowControlling)
    {
        if (__name_NotifyDirectorControl.Index == 0) __name_NotifyDirectorControl = new("NotifyDirectorControl");
        var funcManaged = this.FindFunction(__name_NotifyDirectorControl, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bNowControlling, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientVoiceHandshakeComplete;
    /// <summary>
    /// Tells the client that the server has all the information it needs and that it is ok to start sending voice packets. The server will already send voice packets when this function is called, since it is set server side and then forwarded
    /// <para/>
    /// NOTE: This is done as an RPC instead of variable replication because ordering matters
    /// </summary>
    public unsafe virtual void ClientVoiceHandshakeComplete()
    {
        if (__fn_ClientVoiceHandshakeComplete?.IsValid != true) __fn_ClientVoiceHandshakeComplete = this.FindFunction("ClientVoiceHandshakeComplete", true);
        var funcManaged = __fn_ClientVoiceHandshakeComplete;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ClientSetOnlineStatus;
    /// <summary>
    /// Looks at the current game state and uses that to set the rich presence strings
    /// <para/>
    /// Licensees should override this in their player controller derived class
    /// </summary>
    public unsafe virtual void ClientSetOnlineStatus()
    {
        if (__name_ClientSetOnlineStatus.Index == 0) __name_ClientSetOnlineStatus = new("ClientSetOnlineStatus");
        var funcManaged = this.FindFunction(__name_ClientSetOnlineStatus, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SeamlessTravelFrom;
    /// <summary>
    /// called when seamless travelling and the specified PC is being replaced by this one copy over data that should persist
    /// <br/>(not called if PlayerControllerClass is the same for the from and to gametypes)
    /// </summary>
    public unsafe virtual void SeamlessTravelFrom(BmSDK.Engine.PlayerController OldPC)
    {
        if (__fn_SeamlessTravelFrom?.IsValid != true) __fn_SeamlessTravelFrom = this.FindFunction("SeamlessTravelFrom", true);
        var funcManaged = __fn_SeamlessTravelFrom;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(OldPC, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SeamlessTravelTo;
    /// <summary>
    /// called when seamless travelling and we are being replaced by the specified PC clean up any persistent state (post process chains on LocalPlayers, for example) (not called if PlayerControllerClass is the same for the from and to gametypes)
    /// </summary>
    public unsafe virtual void SeamlessTravelTo(BmSDK.Engine.PlayerController NewPC)
    {
        if (__name_SeamlessTravelTo.Index == 0) __name_SeamlessTravelTo = new("SeamlessTravelTo");
        var funcManaged = this.FindFunction(__name_SeamlessTravelTo, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewPC, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetSeamlessTravelActorList;
    /// <summary>
    /// called on client during seamless level transitions to get the list of Actors that should be moved into the new level PlayerControllers, Role &lt; ROLE_Authority Actors, and any non-Actors that are inside an Actor that is in the list (i.e. Object.Outer == Actor in the list)
    /// <br/>are all autmoatically moved regardless of whether they're included here
    /// <br/>only dynamic (!bStatic and !bNoDelete) actors in the PersistentLevel may be moved (this includes all actors spawned during gameplay) this is called for both parts of the transition because actors might change while in the middle (e.g. players might join or leave the game)
    /// <br/>See: also GameInfo::GetSeamlessTravelActorList() (the function that's called on servers)
    /// </summary>
    /// <param name="bToEntry">
    /// true if we are going from old level -&gt; entry, false if we are going from entry -&gt; new level
    /// </param>
    /// <param name="ActorList">
    /// (out) list of actors to maintain
    /// </param>
    public unsafe virtual void GetSeamlessTravelActorList(bool bToEntry, out BmSDK.TArray<BmSDK.Engine.Actor> ActorList)
    {
        if (__fn_GetSeamlessTravelActorList?.IsValid != true) __fn_GetSeamlessTravelActorList = this.FindFunction("GetSeamlessTravelActorList", true);
        var funcManaged = __fn_GetSeamlessTravelActorList;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bToEntry, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        ActorList = BmSDK.TArray<BmSDK.Engine.Actor>.TakeResult(paramsPtr + 4);
        return;
    }

    private static BmSDK.Function __fn_GetUIController;
    /// <summary>
    /// Returns the interaction that manages the UI system.
    /// </summary>
    public unsafe virtual BmSDK.Engine.UIInteraction GetUIController()
    {
        if (__fn_GetUIController?.IsValid != true) __fn_GetUIController = this.FindFunction("GetUIController", true);
        var funcManaged = __fn_GetUIController;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.UIInteraction>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_SaveActorConfig;
    /// <summary>
    /// Force a save config on the specified actor.
    /// </summary>
    public unsafe virtual void SaveActorConfig(BmSDK.FName actorName)
    {
        if (__fn_SaveActorConfig?.IsValid != true) __fn_SaveActorConfig = this.FindFunction("SaveActorConfig", true);
        var funcManaged = __fn_SaveActorConfig;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(actorName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SaveClassConfig;
    /// <summary>
    /// Force a save config on the specified class.
    /// </summary>
    public unsafe virtual void SaveClassConfig(BmSDK.FString ClassName)
    {
        if (__fn_SaveClassConfig?.IsValid != true) __fn_SaveClassConfig = this.FindFunction("SaveClassConfig", true);
        var funcManaged = __fn_SaveClassConfig;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ClassName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientSetBlockOnAsyncLoading;
    /// <summary>
    /// sets bRequestedBlockOnAsyncLoading which will later bring up a loading screen and then finish any async loading in progress called automatically on all clients whenever something triggers it on the server
    /// </summary>
    public unsafe virtual void ClientSetBlockOnAsyncLoading()
    {
        if (__fn_ClientSetBlockOnAsyncLoading?.IsValid != true) __fn_ClientSetBlockOnAsyncLoading = this.FindFunction("ClientSetBlockOnAsyncLoading", true);
        var funcManaged = __fn_ClientSetBlockOnAsyncLoading;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientFlushLevelStreaming;
    /// <summary>
    /// tells the client to block until all pending level streaming actions are complete happens at the end of the tick
    /// <br/>primarily used to force update the client ASAP at join time
    /// </summary>
    public unsafe virtual void ClientFlushLevelStreaming()
    {
        if (__fn_ClientFlushLevelStreaming?.IsValid != true) __fn_ClientFlushLevelStreaming = this.FindFunction("ClientFlushLevelStreaming", true);
        var funcManaged = __fn_ClientFlushLevelStreaming;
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

    private static BmSDK.Function __fn_ClientCancelPendingMapChange;
    /// <summary>
    /// tells client to cancel any pending map change
    /// </summary>
    public unsafe virtual void ClientCancelPendingMapChange()
    {
        if (__fn_ClientCancelPendingMapChange?.IsValid != true) __fn_ClientCancelPendingMapChange = this.FindFunction("ClientCancelPendingMapChange", true);
        var funcManaged = __fn_ClientCancelPendingMapChange;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ClientCommitMapChange;
    /// <summary>
    /// actually performs the level transition prepared by PrepareMapChange()
    /// </summary>
    public unsafe virtual void ClientCommitMapChange()
    {
        if (__name_ClientCommitMapChange.Index == 0) __name_ClientCommitMapChange = new("ClientCommitMapChange");
        var funcManaged = this.FindFunction(__name_ClientCommitMapChange, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DelayedPrepareMapChange;
    /// <summary>
    /// used to wait until a map change can be prepared when one was already in progress
    /// </summary>
    public unsafe virtual void DelayedPrepareMapChange()
    {
        if (__fn_DelayedPrepareMapChange?.IsValid != true) __fn_DelayedPrepareMapChange = this.FindFunction("DelayedPrepareMapChange", true);
        var funcManaged = __fn_DelayedPrepareMapChange;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ClientPrepareMapChange;
    /// <summary>
    /// asynchronously loads the given level in preparation for a streaming map transition. the server sends one function per level name since dynamic arrays can't be replicated
    /// </summary>
    /// <param name="bFirst">
    /// whether this is the first item in the list (so clear the list first)
    /// </param>
    /// <param name="bLast">
    /// whether this is the last item in the list (so start preparing the change after receiving it)
    /// </param>
    public unsafe virtual void ClientPrepareMapChange(BmSDK.FName LevelName, bool bFirst, bool bLast)
    {
        if (__name_ClientPrepareMapChange.Index == 0) __name_ClientPrepareMapChange = new("ClientPrepareMapChange");
        var funcManaged = this.FindFunction(__name_ClientPrepareMapChange, false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LevelName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bFirst, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bLast, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ServerUpdateLevelVisibility;
    /// <summary>
    /// called when the client adds/removes a streamed level
    /// <br/>the server will only replicate references to Actors in visible levels so that it's impossible to send references to Actors the client has not initialized
    /// </summary>
    /// <param name="PackageName">
    /// the name of the package for the level whose status changed
    /// </param>
    public unsafe virtual void ServerUpdateLevelVisibility(BmSDK.FName PackageName, bool bIsVisible)
    {
        if (__fn_ServerUpdateLevelVisibility?.IsValid != true) __fn_ServerUpdateLevelVisibility = this.FindFunction("ServerUpdateLevelVisibility", true);
        var funcManaged = __fn_ServerUpdateLevelVisibility;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PackageName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bIsVisible, paramsPtr + 8);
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

    private static BmSDK.FName __name_ClientUpdateLevelStreamingStatus;
    public unsafe virtual void ClientUpdateLevelStreamingStatus(BmSDK.FName PackageName, bool bNewShouldBeLoaded, bool bNewShouldBeVisible, bool bNewShouldBlockOnLoad)
    {
        if (__name_ClientUpdateLevelStreamingStatus.Index == 0) __name_ClientUpdateLevelStreamingStatus = new("ClientUpdateLevelStreamingStatus");
        var funcManaged = this.FindFunction(__name_ClientUpdateLevelStreamingStatus, false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PackageName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bNewShouldBeLoaded, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bNewShouldBeVisible, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bNewShouldBlockOnLoad, paramsPtr + 16);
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

    private static BmSDK.FName __name_LevelStreamingStatusChanged;
    public unsafe virtual void LevelStreamingStatusChanged(BmSDK.Engine.LevelStreaming LevelObject, bool bNewShouldBeLoaded, bool bNewShouldBeVisible, bool bNewShouldBlockOnLoad)
    {
        if (__name_LevelStreamingStatusChanged.Index == 0) __name_LevelStreamingStatusChanged = new("LevelStreamingStatusChanged");
        var funcManaged = this.FindFunction(__name_LevelStreamingStatusChanged, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LevelObject, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bNewShouldBeLoaded, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bNewShouldBeVisible, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bNewShouldBlockOnLoad, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientForceGarbageCollection;
    /// <summary>
    /// forces GC at the end of the tick on the client
    /// </summary>
    public unsafe virtual void ClientForceGarbageCollection()
    {
        if (__fn_ClientForceGarbageCollection?.IsValid != true) __fn_ClientForceGarbageCollection = this.FindFunction("ClientForceGarbageCollection", true);
        var funcManaged = __fn_ClientForceGarbageCollection;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnConsoleCommand;
    /// <summary>
    /// Kismet hook to trigger console events
    /// </summary>
    public unsafe virtual void OnConsoleCommand(BmSDK.Engine.SeqAct_ConsoleCommand inAction)
    {
        if (__fn_OnConsoleCommand?.IsValid != true) __fn_OnConsoleCommand = this.FindFunction("OnConsoleCommand", true);
        var funcManaged = __fn_OnConsoleCommand;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(inAction, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ResetPlayerMovementInput;
    /// <summary>
    /// reset input to defaults
    /// </summary>
    public unsafe virtual void ResetPlayerMovementInput()
    {
        if (__name_ResetPlayerMovementInput.Index == 0) __name_ResetPlayerMovementInput = new("ResetPlayerMovementInput");
        var funcManaged = this.FindFunction(__name_ResetPlayerMovementInput, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_IsLookInputIgnored;
    /// <summary>
    /// return TRUE if look input is ignored.
    /// </summary>
    public unsafe virtual bool IsLookInputIgnored()
    {
        if (__name_IsLookInputIgnored.Index == 0) __name_IsLookInputIgnored = new("IsLookInputIgnored");
        var funcManaged = this.FindFunction(__name_IsLookInputIgnored, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IgnoreLookInput;
    /// <summary>
    /// Toggles look input. FALSE means look input is cleared.
    /// </summary>
    public unsafe virtual void IgnoreLookInput(bool bNewLookInput)
    {
        if (__fn_IgnoreLookInput?.IsValid != true) __fn_IgnoreLookInput = this.FindFunction("IgnoreLookInput", true);
        var funcManaged = __fn_IgnoreLookInput;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bNewLookInput, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_IsMoveInputIgnored;
    /// <summary>
    /// return TRUE if movement input is ignored.
    /// </summary>
    public unsafe virtual bool IsMoveInputIgnored()
    {
        if (__name_IsMoveInputIgnored.Index == 0) __name_IsMoveInputIgnored = new("IsMoveInputIgnored");
        var funcManaged = this.FindFunction(__name_IsMoveInputIgnored, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IgnoreMoveInput;
    /// <summary>
    /// Toggles move input. FALSE means movement input is cleared.
    /// </summary>
    public unsafe virtual void IgnoreMoveInput(bool bNewMoveInput)
    {
        if (__fn_IgnoreMoveInput?.IsValid != true) __fn_IgnoreMoveInput = this.FindFunction("IgnoreMoveInput", true);
        var funcManaged = __fn_IgnoreMoveInput;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bNewMoveInput, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientSetCinematicMode;
    /// <summary>
    /// called by the server to synchronize cinematic transitions with the client
    /// </summary>
    public unsafe virtual void ClientSetCinematicMode(bool bInCinematicMode, bool bAffectsMovement, bool bAffectsTurning, bool bAffectsHUD)
    {
        if (__fn_ClientSetCinematicMode?.IsValid != true) __fn_ClientSetCinematicMode = this.FindFunction("ClientSetCinematicMode", true);
        var funcManaged = __fn_ClientSetCinematicMode;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bInCinematicMode, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bAffectsMovement, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bAffectsTurning, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bAffectsHUD, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetCinematicMode;
    /// <summary>
    /// Server/SP only function for changing whether the player is in cinematic mode. Updates values of various state variables, then replicates the call to the client to sync the current cinematic mode.
    /// </summary>
    /// <param name="bInCinematicMode">
    /// specify TRUE if the player is entering cinematic mode; FALSE if the player is leaving cinematic mode.
    /// </param>
    /// <param name="bHidePlayer">
    /// specify TRUE to hide the player's pawn (only relevant if bInCinematicMode is TRUE)
    /// </param>
    /// <param name="bAffectsHUD">
    /// specify TRUE if we should show/hide the HUD to match the value of bCinematicMode
    /// </param>
    /// <param name="bAffectsMovement">
    /// specify TRUE to disable movement in cinematic mode, enable it when leaving
    /// </param>
    /// <param name="bAffectsTurning">
    /// specify TRUE to disable turning in cinematic mode or enable it when leaving
    /// </param>
    /// <param name="bAffectsButtons">
    /// specify TRUE to disable button input in cinematic mode or enable it when leaving.
    /// </param>
    public unsafe virtual void SetCinematicMode(bool bInCinematicMode, bool bHidePlayer, bool bAffectsHUD, bool bAffectsMovement, bool bAffectsTurning, bool bAffectsButtons, bool bCheckMovieFinishedForPause)
    {
        if (__name_SetCinematicMode.Index == 0) __name_SetCinematicMode = new("SetCinematicMode");
        var funcManaged = this.FindFunction(__name_SetCinematicMode, false);
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bInCinematicMode, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bHidePlayer, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bAffectsHUD, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bAffectsMovement, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bAffectsTurning, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bAffectsButtons, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bCheckMovieFinishedForPause, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnToggleCinematicMode;
    /// <summary>
    /// Handles switching the player in/out of cinematic mode.
    /// </summary>
    public unsafe virtual void OnToggleCinematicMode(BmSDK.Engine.SeqAct_ToggleCinematicMode Action)
    {
        if (__fn_OnToggleCinematicMode?.IsValid != true) __fn_OnToggleCinematicMode = this.FindFunction("OnToggleCinematicMode", true);
        var funcManaged = __fn_OnToggleCinematicMode;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Action, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsForceFeedbackAllowed;
    /// <returns>
    /// TRUE if starting a force feedback waveform is allowed; child classes should override this method to e.g. temporarily disable force feedback
    /// </returns>
    public unsafe virtual bool IsForceFeedbackAllowed()
    {
        if (__fn_IsForceFeedbackAllowed?.IsValid != true) __fn_IsForceFeedbackAllowed = this.FindFunction("IsForceFeedbackAllowed", true);
        var funcManaged = __fn_IsForceFeedbackAllowed;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_ClientStopForceFeedbackWaveform;
    /// <summary>
    /// Tells the client to stop any waveform that is playing. Note if the optional parameter is passed in, then the waveform is only stopped if it matches
    /// </summary>
    /// <param name="FFWaveform">
    /// The forcefeedback waveform to stop
    /// </param>
    public unsafe virtual void ClientStopForceFeedbackWaveform(BmSDK.Engine.ForceFeedbackWaveform FFWaveform = default)
    {
        if (__fn_ClientStopForceFeedbackWaveform?.IsValid != true) __fn_ClientStopForceFeedbackWaveform = this.FindFunction("ClientStopForceFeedbackWaveform", true);
        var funcManaged = __fn_ClientStopForceFeedbackWaveform;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FFWaveform, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientPlayForceFeedbackWaveform;
    /// <summary>
    /// Tells the client to play a waveform for the specified damage type
    /// </summary>
    /// <param name="FFWaveform">
    /// The forcefeedback waveform to play
    /// </param>
    /// <param name="FFWaveformInstigator">
    /// the actor causing the waveform to play
    /// </param>
    public unsafe virtual void ClientPlayForceFeedbackWaveform(BmSDK.Engine.ForceFeedbackWaveform FFWaveform, BmSDK.Engine.Actor FFWaveformInstigator = default)
    {
        if (__fn_ClientPlayForceFeedbackWaveform?.IsValid != true) __fn_ClientPlayForceFeedbackWaveform = this.FindFunction("ClientPlayForceFeedbackWaveform", true);
        var funcManaged = __fn_ClientPlayForceFeedbackWaveform;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FFWaveform, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FFWaveformInstigator, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PlayRumble;
    /// <summary>
    /// This will take an AnimNotify_Rumble and then grab out the correct waveform to be played
    /// </summary>
    public unsafe virtual void PlayRumble(BmSDK.Engine.AnimNotify_Rumble TheAnimNotify)
    {
        if (__fn_PlayRumble?.IsValid != true) __fn_PlayRumble = this.FindFunction("PlayRumble", true);
        var funcManaged = __fn_PlayRumble;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TheAnimNotify, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnForceFeedback;
    /// <summary>
    /// Kismet interface for playing/stopping force feedback.
    /// </summary>
    public unsafe virtual void OnForceFeedback(BmSDK.Engine.SeqAct_ForceFeedback Action)
    {
        if (__fn_OnForceFeedback?.IsValid != true) __fn_OnForceFeedback = this.FindFunction("OnForceFeedback", true);
        var funcManaged = __fn_OnForceFeedback;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Action, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_NotifyTakeHit;
    /// <summary>
    /// Notification from pawn that it has received damage via TakeDamage().
    /// </summary>
    public unsafe override void NotifyTakeHit(BmSDK.Engine.Controller InstigatedBy, System.Numerics.Vector3 HitLocation, int Damage, BmSDK.Class DamageType, System.Numerics.Vector3 Momentum)
    {
        if (__name_NotifyTakeHit.Index == 0) __name_NotifyTakeHit = new("NotifyTakeHit");
        var funcManaged = this.FindFunction(__name_NotifyTakeHit, false);
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InstigatedBy, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitLocation, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Damage, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DamageType, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Momentum, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowGameState;
    public unsafe virtual void ShowGameState()
    {
        if (__fn_ShowGameState?.IsValid != true) __fn_ShowGameState = this.FindFunction("ShowGameState", true);
        var funcManaged = __fn_ShowGameState;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowPlayerState;
    public unsafe virtual void ShowPlayerState()
    {
        if (__fn_ShowPlayerState?.IsValid != true) __fn_ShowPlayerState = this.FindFunction("ShowPlayerState", true);
        var funcManaged = __fn_ShowPlayerState;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ServerRemoteEvent;
    public unsafe virtual void ServerRemoteEvent(BmSDK.FName EventName)
    {
        if (__fn_ServerRemoteEvent?.IsValid != true) __fn_ServerRemoteEvent = this.FindFunction("ServerRemoteEvent", true);
        var funcManaged = __fn_ServerRemoteEvent;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(EventName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RE;
    public unsafe virtual void RE(BmSDK.FName EventName = default)
    {
        if (__fn_RE?.IsValid != true) __fn_RE = this.FindFunction("RE", true);
        var funcManaged = __fn_RE;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(EventName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RemoteEvent;
    /// <summary>
    /// triggers a SeqEvent_RemoteEvent instead of a console event; LDs specifically requested separate commands
    /// </summary>
    public unsafe virtual void RemoteEvent(BmSDK.FName EventName = default)
    {
        if (__fn_RemoteEvent?.IsValid != true) __fn_RemoteEvent = this.FindFunction("RemoteEvent", true);
        var funcManaged = __fn_RemoteEvent;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(EventName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ListCE;
    public unsafe virtual void ListCE()
    {
        if (__fn_ListCE?.IsValid != true) __fn_ListCE = this.FindFunction("ListCE", true);
        var funcManaged = __fn_ListCE;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ListConsoleEvents;
    /// <summary>
    /// Lists all console events to the HUD.
    /// </summary>
    public unsafe virtual void ListConsoleEvents()
    {
        if (__fn_ListConsoleEvents?.IsValid != true) __fn_ListConsoleEvents = this.FindFunction("ListConsoleEvents", true);
        var funcManaged = __fn_ListConsoleEvents;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ServerCauseEvent;
    /// <summary>
    /// Attempts to match the name passed in to a SeqEvent_Console object and then activate it.
    /// </summary>
    /// <param name="EventName">
    /// name of the event to cause
    /// </param>
    public unsafe virtual void ServerCauseEvent(BmSDK.FName EventName)
    {
        if (__name_ServerCauseEvent.Index == 0) __name_ServerCauseEvent = new("ServerCauseEvent");
        var funcManaged = this.FindFunction(__name_ServerCauseEvent, false);
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(EventName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnToggleHUD;
    public unsafe virtual void OnToggleHUD(BmSDK.Engine.SeqAct_ToggleHUD inAction)
    {
        if (__fn_OnToggleHUD?.IsValid != true) __fn_OnToggleHUD = this.FindFunction("OnToggleHUD", true);
        var funcManaged = __fn_OnToggleHUD;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(inAction, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnSetCameraTarget;
    /// <summary>
    /// Sets the specified view target.
    /// </summary>
    public unsafe virtual void OnSetCameraTarget(BmSDK.Engine.SeqAct_SetCameraTarget inAction)
    {
        if (__fn_OnSetCameraTarget?.IsValid != true) __fn_OnSetCameraTarget = this.FindFunction("OnSetCameraTarget", true);
        var funcManaged = __fn_OnSetCameraTarget;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(inAction, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientClearKismetText;
    /// <summary>
    /// Stop drawing a kismet message on the HUD
    /// </summary>
    public unsafe virtual void ClientClearKismetText(System.Numerics.Vector2 MessageOffset)
    {
        if (__fn_ClientClearKismetText?.IsValid != true) __fn_ClientClearKismetText = this.FindFunction("ClientClearKismetText", true);
        var funcManaged = __fn_ClientClearKismetText;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MessageOffset, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientDrawKismetText;
    /// <summary>
    /// Start drawing a kismet message on the HUD
    /// </summary>
    public unsafe virtual void ClientDrawKismetText(BmSDK.Engine.HUD.FKismetDrawTextInfo DrawTextInfo, float DisplayTime)
    {
        if (__fn_ClientDrawKismetText?.IsValid != true) __fn_ClientDrawKismetText = this.FindFunction("ClientDrawKismetText", true);
        var funcManaged = __fn_ClientDrawKismetText;
        byte* paramsPtr = stackalloc byte[56];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DrawTextInfo, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DisplayTime, paramsPtr + 52);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnDrawText;
    /// <summary>
    /// Displays text according to parameters set in inAction
    /// </summary>
    public unsafe virtual void OnDrawText(BmSDK.Engine.SeqAct_DrawText inAction)
    {
        if (__fn_OnDrawText?.IsValid != true) __fn_OnDrawText = this.FindFunction("OnDrawText", true);
        var funcManaged = __fn_OnDrawText;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(inAction, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DisplayDebug;
    /// <summary>
    /// list important PlayerController variables on canvas. HUD will call DisplayDebug() on the current ViewTarget when the ShowDebug exec is used
    /// <para/>
    /// <list type="bullet">
    /// <item>Input: out_YL - Height of the current font</item>
    /// <item>Input: out_YPos - Y position on Canvas. out_YPos += out_YL, gives position to draw text for next debug line.</item>
    /// </list>
    /// </summary>
    /// <param name="HUD">
    /// HUD with canvas to draw on
    /// </param>
    public unsafe override void DisplayDebug(BmSDK.Engine.HUD HUD, out float out_YL, out float out_YPos)
    {
        if (__name_DisplayDebug.Index == 0) __name_DisplayDebug = new("DisplayDebug");
        var funcManaged = this.FindFunction(__name_DisplayDebug, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HUD, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out out_YL);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(out_YL, paramsPtr + 4);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out out_YPos);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(out_YPos, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        out_YL = BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 4);
        out_YPos = BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 8);
        return;
    }

    private static BmSDK.Function __fn_ClientIgnoreLookInput;
    /// <summary>
    /// calls IgnoreLookInput on client
    /// </summary>
    public unsafe virtual void ClientIgnoreLookInput(bool bIgnore)
    {
        if (__fn_ClientIgnoreLookInput?.IsValid != true) __fn_ClientIgnoreLookInput = this.FindFunction("ClientIgnoreLookInput", true);
        var funcManaged = __fn_ClientIgnoreLookInput;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bIgnore, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientIgnoreMoveInput;
    /// <summary>
    /// calls IgnoreMoveInput on client
    /// </summary>
    public unsafe virtual void ClientIgnoreMoveInput(bool bIgnore)
    {
        if (__fn_ClientIgnoreMoveInput?.IsValid != true) __fn_ClientIgnoreMoveInput = this.FindFunction("ClientIgnoreMoveInput", true);
        var funcManaged = __fn_ClientIgnoreMoveInput;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bIgnore, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnToggleInput;
    /// <summary>
    /// Looks at the activated input from the SeqAct_ToggleInput op and sets bPlayerInputEnabled accordingly.
    /// </summary>
    public unsafe virtual void OnToggleInput(BmSDK.Engine.SeqAct_ToggleInput inAction)
    {
        if (__fn_OnToggleInput?.IsValid != true) __fn_OnToggleInput = this.FindFunction("OnToggleInput", true);
        var funcManaged = __fn_OnToggleInput;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(inAction, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DrawHUD;
    /// <summary>
    /// Hook called from HUD actor. Gives access to HUD and Canvas
    /// </summary>
    public unsafe virtual void DrawHUD(BmSDK.Engine.HUD H)
    {
        if (__name_DrawHUD.Index == 0) __name_DrawHUD = new("DrawHUD");
        var funcManaged = this.FindFunction(__name_DrawHUD, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(H, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CanRestartPlayer;
    public unsafe virtual bool CanRestartPlayer()
    {
        if (__fn_CanRestartPlayer?.IsValid != true) __fn_CanRestartPlayer = this.FindFunction("CanRestartPlayer", true);
        var funcManaged = __fn_CanRestartPlayer;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_ViewAPlayer;
    /// <summary>
    /// View next active player in PRIArray.
    /// </summary>
    /// <param name="Dir">
    /// is the direction to go in the array
    /// </param>
    public unsafe virtual void ViewAPlayer(int Dir)
    {
        if (__fn_ViewAPlayer?.IsValid != true) __fn_ViewAPlayer = this.FindFunction("ViewAPlayer", true);
        var funcManaged = __fn_ViewAPlayer;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Dir, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ServerViewPrevPlayer;
    public unsafe virtual void ServerViewPrevPlayer()
    {
        if (__fn_ServerViewPrevPlayer?.IsValid != true) __fn_ServerViewPrevPlayer = this.FindFunction("ServerViewPrevPlayer", true);
        var funcManaged = __fn_ServerViewPrevPlayer;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ServerViewNextPlayer;
    public unsafe virtual void ServerViewNextPlayer()
    {
        if (__fn_ServerViewNextPlayer?.IsValid != true) __fn_ServerViewNextPlayer = this.FindFunction("ServerViewNextPlayer", true);
        var funcManaged = __fn_ServerViewNextPlayer;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_IsSpectating;
    public unsafe override bool IsSpectating()
    {
        if (__name_IsSpectating.Index == 0) __name_IsSpectating = new("IsSpectating");
        var funcManaged = this.FindFunction(__name_IsSpectating, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_CheckJumpOrDuck;
    /// <summary>
    /// Called by ProcessMove()
    /// <br/>handle jump and duck buttons which are pressed
    /// </summary>
    public unsafe virtual void CheckJumpOrDuck()
    {
        if (__fn_CheckJumpOrDuck?.IsValid != true) __fn_CheckJumpOrDuck = this.FindFunction("CheckJumpOrDuck", true);
        var funcManaged = __fn_CheckJumpOrDuck;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_LimitViewRotation;
    /// <summary>
    /// Limit the player's view rotation. (Pitch component).
    /// </summary>
    public unsafe virtual BmSDK.Rotator LimitViewRotation(BmSDK.Rotator ViewRotation, float ViewPitchMin, float ViewPitchMax)
    {
        if (__fn_LimitViewRotation?.IsValid != true) __fn_LimitViewRotation = this.FindFunction("LimitViewRotation", true);
        var funcManaged = __fn_LimitViewRotation;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ViewRotation, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ViewPitchMin, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ViewPitchMax, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Rotator>(paramsPtr + 20);
    }

    private static BmSDK.FName __name_ProcessViewRotation;
    /// <summary>
    /// Processes the player's ViewRotation
    /// <br/>adds delta rot (player input), applies any limits and post-processing returns the final ViewRotation set on PlayerController
    /// </summary>
    /// <param name="DeltaTime">
    /// time since last frame
    /// </param>
    /// <param name="DeltaRot">
    /// player input added to ViewRotation
    /// </param>
    public unsafe virtual void ProcessViewRotation(float DeltaTime, out BmSDK.Rotator out_ViewRotation, BmSDK.Rotator DeltaRot)
    {
        if (__name_ProcessViewRotation.Index == 0) __name_ProcessViewRotation = new("ProcessViewRotation");
        var funcManaged = this.FindFunction(__name_ProcessViewRotation, false);
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out out_ViewRotation);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(out_ViewRotation, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaRot, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        out_ViewRotation = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Rotator>(paramsPtr + 4);
        return;
    }

    private static BmSDK.FName __name_UpdateRotation;
    public unsafe virtual void UpdateRotation(float DeltaTime)
    {
        if (__name_UpdateRotation.Index == 0) __name_UpdateRotation = new("UpdateRotation");
        var funcManaged = this.FindFunction(__name_UpdateRotation, false);
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ViewShake;
    /// <summary>
    /// Updates any camera view shaking that is going on
    /// </summary>
    public unsafe virtual void ViewShake(float DeltaTime)
    {
        if (__name_ViewShake.Index == 0) __name_ViewShake = new("ViewShake");
        var funcManaged = this.FindFunction(__name_ViewShake, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetPlayerViewPoint;
    /// <summary>
    /// Returns Player's Point of View
    /// <br/>For the AI this means the Pawn's 'Eyes' ViewPoint
    /// <br/>For a Human player, this means the Camera's ViewPoint
    /// <para/>
    /// <list type="bullet">
    /// <item>Output: out_Location, view location of player</item>
    /// <item>Output: out_rotation, view rotation of player</item>
    /// </list>
    /// </summary>
    public unsafe override void GetPlayerViewPoint(out System.Numerics.Vector3 out_Location, out BmSDK.Rotator out_Rotation)
    {
        if (__name_GetPlayerViewPoint.Index == 0) __name_GetPlayerViewPoint = new("GetPlayerViewPoint");
        var funcManaged = this.FindFunction(__name_GetPlayerViewPoint, false);
        byte* paramsPtr = stackalloc byte[28];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out out_Location);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(out_Location, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out out_Rotation);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(out_Rotation, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        out_Location = BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
        out_Rotation = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Rotator>(paramsPtr + 12);
        return;
    }

    private static BmSDK.Function __fn_SpawnPlayerCamera;
    public unsafe virtual void SpawnPlayerCamera()
    {
        if (__fn_SpawnPlayerCamera?.IsValid != true) __fn_SpawnPlayerCamera = this.FindFunction("SpawnPlayerCamera", true);
        var funcManaged = __fn_SpawnPlayerCamera;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ServerVerifyViewTarget;
    public unsafe virtual void ServerVerifyViewTarget()
    {
        if (__fn_ServerVerifyViewTarget?.IsValid != true) __fn_ServerVerifyViewTarget = this.FindFunction("ServerVerifyViewTarget", true);
        var funcManaged = __fn_ServerVerifyViewTarget;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetViewTarget;
    public unsafe virtual BmSDK.Engine.Actor GetViewTarget()
    {
        if (__fn_GetViewTarget?.IsValid != true) __fn_GetViewTarget = this.FindFunction("GetViewTarget", true);
        var funcManaged = __fn_GetViewTarget;
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_ClientSetViewTarget;
    public unsafe virtual void ClientSetViewTarget(BmSDK.Engine.Actor A, BmSDK.Engine.Camera.FViewTargetTransitionParams TransitionParams = default)
    {
        if (__name_ClientSetViewTarget.Index == 0) __name_ClientSetViewTarget = new("ClientSetViewTarget");
        var funcManaged = this.FindFunction(__name_ClientSetViewTarget, false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(A, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TransitionParams, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetViewTarget;
    /// <summary>
    /// Set the player controller to treat NewTarget as its new view target.
    /// </summary>
    public unsafe virtual void SetViewTarget(BmSDK.Engine.Actor NewViewTarget, BmSDK.Engine.Camera.FViewTargetTransitionParams TransitionParams = default)
    {
        if (__fn_SetViewTarget?.IsValid != true) __fn_SetViewTarget = this.FindFunction("SetViewTarget", true);
        var funcManaged = __fn_SetViewTarget;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewViewTarget, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TransitionParams, paramsPtr + 4);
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

    private static BmSDK.FName __name_IsLocalPlayerController;
    /// <summary>
    /// returns whether this Controller is a locally controlled PlayerController
    /// <br/>Note: not valid until the Controller is completely spawned (i.e, unusable in Pre/PostBeginPlay())
    /// </summary>
    public unsafe override bool IsLocalPlayerController()
    {
        if (__name_IsLocalPlayerController.Index == 0) __name_IsLocalPlayerController = new("IsLocalPlayerController");
        var funcManaged = this.FindFunction(__name_IsLocalPlayerController, false);
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetFOVAngle;
    /// <summary>
    /// returns player's FOV angle
    /// </summary>
    public unsafe virtual float GetFOVAngle()
    {
        if (__fn_GetFOVAngle?.IsValid != true) __fn_GetFOVAngle = this.FindFunction("GetFOVAngle", true);
        var funcManaged = __fn_GetFOVAngle;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_AdjustFOV;
    /// <summary>
    /// FOVAngle smoothly interpolates to DesiredFOV
    /// </summary>
    public unsafe virtual void AdjustFOV(float DeltaTime)
    {
        if (__fn_AdjustFOV?.IsValid != true) __fn_AdjustFOV = this.FindFunction("AdjustFOV", true);
        var funcManaged = __fn_AdjustFOV;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_NotifyLanded;
    public unsafe override bool NotifyLanded(System.Numerics.Vector3 HitNormal, BmSDK.Engine.Actor FloorActor)
    {
        if (__name_NotifyLanded.Index == 0) __name_NotifyLanded = new("NotifyLanded");
        var funcManaged = this.FindFunction(__name_NotifyLanded, false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitNormal, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FloorActor, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 16);
    }

    private static BmSDK.Function __fn_AimHelpDot;
    /// <returns>
    /// the dot product corresponding to the maximum deflection of target for which aiming help should be applied
    /// </returns>
    public unsafe virtual float AimHelpDot(bool bInstantHit)
    {
        if (__fn_AimHelpDot?.IsValid != true) __fn_AimHelpDot = this.FindFunction("AimHelpDot", true);
        var funcManaged = __fn_AimHelpDot;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bInstantHit, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_GetAdjustedAimFor;
    /// <summary>
    /// Adjusts weapon aiming direction.
    /// <br/>Gives controller a chance to modify the aiming of the pawn. For example aim error, auto aiming, adhesion, AI help... Requested by weapon prior to firing.
    /// </summary>
    /// <param name="W">
    /// weapon about to fire
    /// </param>
    /// <param name="StartFireLoc">
    /// world location of weapon fire start trace, or projectile spawn loc.
    /// </param>
    public unsafe override BmSDK.Rotator GetAdjustedAimFor(BmSDK.Engine.Weapon W, System.Numerics.Vector3 StartFireLoc)
    {
        if (__name_GetAdjustedAimFor.Index == 0) __name_GetAdjustedAimFor = new("GetAdjustedAimFor");
        var funcManaged = this.FindFunction(__name_GetAdjustedAimFor, false);
        byte* paramsPtr = stackalloc byte[148];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(W, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StartFireLoc, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Rotator>(paramsPtr + 16);
    }

    private static BmSDK.Function __fn_AimingHelp;
    public unsafe virtual bool AimingHelp(bool bInstantHit)
    {
        if (__fn_AimingHelp?.IsValid != true) __fn_AimingHelp = this.FindFunction("AimingHelp", true);
        var funcManaged = __fn_AimingHelp;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bInstantHit, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_PlayerMove;
    public unsafe virtual void PlayerMove(float DeltaTime)
    {
        if (__name_PlayerMove.Index == 0) __name_PlayerMove = new("PlayerMove");
        var funcManaged = this.FindFunction(__name_PlayerMove, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PlayerTick;
    /// <summary>
    /// PlayerTick is only called if the PlayerController has a PlayerInput object. Therefore, it will not be called on servers for non-locally controlled playercontrollers
    /// </summary>
    public unsafe virtual void PlayerTick(float DeltaTime)
    {
        if (__name_PlayerTick.Index == 0) __name_PlayerTick = new("PlayerTick");
        var funcManaged = this.FindFunction(__name_PlayerTick, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_NotifyChangedWeapon;
    /// <summary>
    /// Just changed to pendingWeapon
    /// </summary>
    public unsafe override void NotifyChangedWeapon(BmSDK.Engine.Weapon PreviousWeapon, BmSDK.Engine.Weapon NewWeapon)
    {
        if (__name_NotifyChangedWeapon.Index == 0) __name_NotifyChangedWeapon = new("NotifyChangedWeapon");
        var funcManaged = this.FindFunction(__name_NotifyChangedWeapon, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PreviousWeapon, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewWeapon, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientGameEnded;
    /// <summary>
    /// Replicated function called by GameHasEnded().
    /// </summary>
    /// <param name="EndGameFocus">
    /// actor to view with camera
    /// </param>
    /// <param name="bIsWinner">
    /// true if this controller is on winning team
    /// </param>
    public unsafe virtual void ClientGameEnded(BmSDK.Engine.Actor EndGameFocus, bool bIsWinner)
    {
        if (__fn_ClientGameEnded?.IsValid != true) __fn_ClientGameEnded = this.FindFunction("ClientGameEnded", true);
        var funcManaged = __fn_ClientGameEnded;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(EndGameFocus, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bIsWinner, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GameHasEnded;
    /// <summary>
    /// Called from game info upon end of the game, used to transition to proper state.
    /// </summary>
    public unsafe override void GameHasEnded(BmSDK.Engine.Actor EndGameFocus = default, bool bIsWinner = default)
    {
        if (__name_GameHasEnded.Index == 0) __name_GameHasEnded = new("GameHasEnded");
        var funcManaged = this.FindFunction(__name_GameHasEnded, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(EndGameFocus, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bIsWinner, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ClientRestart;
    public unsafe virtual void ClientRestart(BmSDK.Engine.Pawn NewPawn)
    {
        if (__name_ClientRestart.Index == 0) __name_ClientRestart = new("ClientRestart");
        var funcManaged = this.FindFunction(__name_ClientRestart, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewPawn, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EnterStartState;
    public unsafe virtual void EnterStartState()
    {
        if (__fn_EnterStartState?.IsValid != true) __fn_EnterStartState = this.FindFunction("EnterStartState", true);
        var funcManaged = __fn_EnterStartState;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ForceSingleNetUpdateFor;
    /// <summary>
    /// forces a full replication check of the specified Actor on only the client that owns this PlayerController (equivalent to setting bForceNetUpdate and bNetDirty to true, but only for that client) this function has no effect if this PC is not a remote client or if the Actor is not relevant to that client
    /// </summary>
    public unsafe virtual void ForceSingleNetUpdateFor(BmSDK.Engine.Actor Target)
    {
        if (__fn_ForceSingleNetUpdateFor?.IsValid != true) __fn_ForceSingleNetUpdateFor = this.FindFunction("ForceSingleNetUpdateFor", true);
        var funcManaged = __fn_ForceSingleNetUpdateFor;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Target, paramsPtr + 0);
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

    private static BmSDK.Function __fn_HasClientLoadedCurrentWorld;
    /// <summary>
    /// returns whether the client has completely loaded the server's current world (valid on server only)
    /// </summary>
    public unsafe virtual bool HasClientLoadedCurrentWorld()
    {
        if (__fn_HasClientLoadedCurrentWorld?.IsValid != true) __fn_HasClientLoadedCurrentWorld = this.FindFunction("HasClientLoadedCurrentWorld", true);
        var funcManaged = __fn_HasClientLoadedCurrentWorld;
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_NotifyLoadedWorld;
    /// <summary>
    /// called clientside when it is loaded a new world via seamless travelling
    /// </summary>
    /// <param name="WorldPackageName">
    /// the name of the world package that was loaded
    /// </param>
    /// <param name="bFinalDest">
    /// whether this world is the destination map for the travel (i.e. not the transition level)
    /// </param>
    public unsafe virtual void NotifyLoadedWorld(BmSDK.FName WorldPackageName, bool bFinalDest)
    {
        if (__fn_NotifyLoadedWorld?.IsValid != true) __fn_NotifyLoadedWorld = this.FindFunction("NotifyLoadedWorld", true);
        var funcManaged = __fn_NotifyLoadedWorld;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(WorldPackageName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bFinalDest, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ServerNotifyLoadedWorld;
    /// <summary>
    /// called to notify the server when the client has loaded a new world via seamless travelling
    /// </summary>
    /// <param name="WorldPackageName">
    /// the name of the world package that was loaded
    /// </param>
    public unsafe virtual void ServerNotifyLoadedWorld(BmSDK.FName WorldPackageName)
    {
        if (__fn_ServerNotifyLoadedWorld?.IsValid != true) __fn_ServerNotifyLoadedWorld = this.FindFunction("ServerNotifyLoadedWorld", true);
        var funcManaged = __fn_ServerNotifyLoadedWorld;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(WorldPackageName, paramsPtr + 0);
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

    private static BmSDK.FName __name_Restart;
    public unsafe override void Restart(bool bVehicleTransition)
    {
        if (__name_Restart.Index == 0) __name_Restart = new("Restart");
        var funcManaged = this.FindFunction(__name_Restart, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bVehicleTransition, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientSetProgressMessage;
    /// <summary>
    /// server to client RPC for server-generated network messages that aren't part of the connection process (e.g. being kicked)
    /// </summary>
    public unsafe virtual void ClientSetProgressMessage(BmSDK.Engine.PlayerController.EProgressMessageType MessageType, BmSDK.FString Message, BmSDK.FString Title = default, bool bIgnoreFutureNetworkMessages = default)
    {
        if (__fn_ClientSetProgressMessage?.IsValid != true) __fn_ClientSetProgressMessage = this.FindFunction("ClientSetProgressMessage", true);
        var funcManaged = __fn_ClientSetProgressMessage;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MessageType, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Message, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Title, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bIgnoreFutureNetworkMessages, paramsPtr + 28);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SwitchLevel;
    public unsafe virtual void SwitchLevel(BmSDK.FString URL)
    {
        if (__fn_SwitchLevel?.IsValid != true) __fn_SwitchLevel = this.FindFunction("SwitchLevel", true);
        var funcManaged = __fn_SwitchLevel;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(URL, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ServerChangeTeam;
    public unsafe virtual void ServerChangeTeam(int N)
    {
        if (__name_ServerChangeTeam.Index == 0) __name_ServerChangeTeam = new("ServerChangeTeam");
        var funcManaged = this.FindFunction(__name_ServerChangeTeam, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(N, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ChangeTeam;
    public unsafe virtual void ChangeTeam(BmSDK.FString TeamName = default)
    {
        if (__fn_ChangeTeam?.IsValid != true) __fn_ChangeTeam = this.FindFunction("ChangeTeam", true);
        var funcManaged = __fn_ChangeTeam;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TeamName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SwitchTeam;
    public unsafe virtual void SwitchTeam()
    {
        if (__fn_SwitchTeam?.IsValid != true) __fn_SwitchTeam = this.FindFunction("SwitchTeam", true);
        var funcManaged = __fn_SwitchTeam;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ServerChangeName;
    public unsafe virtual void ServerChangeName(BmSDK.FString S)
    {
        if (__fn_ServerChangeName?.IsValid != true) __fn_ServerChangeName = this.FindFunction("ServerChangeName", true);
        var funcManaged = __fn_ServerChangeName;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(S, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetName;
    public unsafe virtual void SetName(BmSDK.FString S)
    {
        if (__fn_SetName?.IsValid != true) __fn_SetName = this.FindFunction("SetName", true);
        var funcManaged = __fn_SetName;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(S, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ServerSuicide;
    public unsafe virtual void ServerSuicide()
    {
        if (__name_ServerSuicide.Index == 0) __name_ServerSuicide = new("ServerSuicide");
        var funcManaged = this.FindFunction(__name_ServerSuicide, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Suicide;
    public unsafe virtual void Suicide()
    {
        if (__name_Suicide.Index == 0) __name_Suicide = new("Suicide");
        var funcManaged = this.FindFunction(__name_Suicide, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TriggerInteracted;
    /// <summary>
    /// Examines the nearby enviroment and generates a priority sorted list of interactable actors, and then attempts to activate each of them until either one was successfully activated, or no more actors are available.
    /// </summary>
    public unsafe virtual bool TriggerInteracted()
    {
        if (__fn_TriggerInteracted?.IsValid != true) __fn_TriggerInteracted = this.FindFunction("TriggerInteracted", true);
        var funcManaged = __fn_TriggerInteracted;
        byte* paramsPtr = stackalloc byte[80];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_PerformedUseAction;
    /// <summary>
    /// return true if player the Use action was handled
    /// </summary>
    public unsafe virtual bool PerformedUseAction()
    {
        if (__fn_PerformedUseAction?.IsValid != true) __fn_PerformedUseAction = this.FindFunction("PerformedUseAction", true);
        var funcManaged = __fn_PerformedUseAction;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_ServerUse;
    /// <summary>
    /// Player pressed UseKey
    /// </summary>
    public unsafe virtual void ServerUse()
    {
        if (__fn_ServerUse?.IsValid != true) __fn_ServerUse = this.FindFunction("ServerUse", true);
        var funcManaged = __fn_ServerUse;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Use;
    /// <summary>
    /// Entry point function for player interactions with the world, re-directs to ServerUse.
    /// </summary>
    public unsafe virtual void Use()
    {
        if (__name_Use.Index == 0) __name_Use = new("Use");
        var funcManaged = this.FindFunction(__name_Use, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetTriggerUseList;
    /// <summary>
    /// Looks at all nearby triggers, looking for any that can be interacted with.
    /// </summary>
    /// <param name="interactDistanceToCheck">
    /// distance to search for nearby triggers
    /// </param>
    /// <param name="crosshairDist">
    /// distance from the crosshair that triggers must be, else they will be filtered out
    /// </param>
    /// <param name="minDot">
    /// minimum dot product between trigger and the camera orientation needed to make the list
    /// </param>
    /// <param name="bUsuableOnly">
    /// if true, event must return true from SequenceEvent::CheckActivate()
    /// </param>
    /// <param name="out_useList">
    /// the list of triggers found to be usuable
    /// </param>
    public unsafe virtual void GetTriggerUseList(float interactDistanceToCheck, float crosshairDist, float minDot, bool bUsuableOnly, out BmSDK.TArray<BmSDK.Engine.Trigger> out_useList)
    {
        if (__fn_GetTriggerUseList?.IsValid != true) __fn_GetTriggerUseList = this.FindFunction("GetTriggerUseList", true);
        var funcManaged = __fn_GetTriggerUseList;
        byte* paramsPtr = stackalloc byte[64];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(interactDistanceToCheck, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(crosshairDist, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(minDot, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bUsuableOnly, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        out_useList = BmSDK.TArray<BmSDK.Engine.Trigger>.TakeResult(paramsPtr + 16);
        return;
    }

    private static BmSDK.Function __fn_StopAltFire;
    public unsafe virtual void StopAltFire(byte FireModeNum = default)
    {
        if (__fn_StopAltFire?.IsValid != true) __fn_StopAltFire = this.FindFunction("StopAltFire", true);
        var funcManaged = __fn_StopAltFire;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FireModeNum, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartAltFire;
    /// <summary>
    /// The player wants to alternate-fire.
    /// </summary>
    public unsafe virtual void StartAltFire(byte FireModeNum = default)
    {
        if (__fn_StartAltFire?.IsValid != true) __fn_StartAltFire = this.FindFunction("StartAltFire", true);
        var funcManaged = __fn_StartAltFire;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FireModeNum, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StopFire;
    public unsafe virtual void StopFire(byte FireModeNum = default)
    {
        if (__fn_StopFire?.IsValid != true) __fn_StopFire = this.FindFunction("StopFire", true);
        var funcManaged = __fn_StopFire;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FireModeNum, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_StartFire;
    /// <summary>
    /// The player wants to fire.
    /// </summary>
    public unsafe virtual void StartFire(byte FireModeNum = default)
    {
        if (__name_StartFire.Index == 0) __name_StartFire = new("StartFire");
        var funcManaged = this.FindFunction(__name_StartFire, false);
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FireModeNum, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_NextWeapon;
    /// <summary>
    /// switch to next inventory group weapon
    /// </summary>
    public unsafe virtual void NextWeapon()
    {
        if (__name_NextWeapon.Index == 0) __name_NextWeapon = new("NextWeapon");
        var funcManaged = this.FindFunction(__name_NextWeapon, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PrevWeapon;
    /// <summary>
    /// switch to previous inventory group weapon
    /// </summary>
    public unsafe virtual void PrevWeapon()
    {
        if (__name_PrevWeapon.Index == 0) __name_PrevWeapon = new("PrevWeapon");
        var funcManaged = this.FindFunction(__name_PrevWeapon, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ServerThrowWeapon;
    public unsafe virtual void ServerThrowWeapon()
    {
        if (__fn_ServerThrowWeapon?.IsValid != true) __fn_ServerThrowWeapon = this.FindFunction("ServerThrowWeapon", true);
        var funcManaged = __fn_ServerThrowWeapon;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ThrowWeapon;
    /// <summary>
    /// Throw out current weapon, and switch to a new weapon
    /// </summary>
    public unsafe virtual void ThrowWeapon()
    {
        if (__name_ThrowWeapon.Index == 0) __name_ThrowWeapon = new("ThrowWeapon");
        var funcManaged = this.FindFunction(__name_ThrowWeapon, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UTrace;
    public unsafe virtual void UTrace()
    {
        if (__fn_UTrace?.IsValid != true) __fn_UTrace = this.FindFunction("UTrace", true);
        var funcManaged = __fn_UTrace;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ServerUTrace;
    public unsafe virtual void ServerUTrace()
    {
        if (__fn_ServerUTrace?.IsValid != true) __fn_ServerUTrace = this.FindFunction("ServerUTrace", true);
        var funcManaged = __fn_ServerUTrace;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ConditionalPause;
    /// <summary>
    /// Toggles the game's paused state if it does not match the desired pause state.
    /// </summary>
    /// <param name="bDesiredPauseState">
    /// TRUE indicates that the game should be paused.
    /// </param>
    public unsafe virtual void ConditionalPause(bool bDesiredPauseState)
    {
        if (__fn_ConditionalPause?.IsValid != true) __fn_ConditionalPause = this.FindFunction("ConditionalPause", true);
        var funcManaged = __fn_ConditionalPause;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bDesiredPauseState, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ServerPause;
    public unsafe virtual void ServerPause()
    {
        if (__fn_ServerPause?.IsValid != true) __fn_ServerPause = this.FindFunction("ServerPause", true);
        var funcManaged = __fn_ServerPause;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Pause;
    /// <summary>
    /// Command to try to pause the game.
    /// </summary>
    public unsafe virtual void Pause()
    {
        if (__name_Pause.Index == 0) __name_Pause = new("Pause");
        var funcManaged = this.FindFunction(__name_Pause, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsPaused;
    /// <summary>
    /// Returns whether the game is currently paused.
    /// </summary>
    public unsafe virtual bool IsPaused()
    {
        if (__fn_IsPaused?.IsValid != true) __fn_IsPaused = this.FindFunction("IsPaused", true);
        var funcManaged = __fn_IsPaused;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_SetPause;
    /// <summary>
    /// Try to pause game; returns success indicator.
    /// </summary>
    public unsafe virtual bool SetPause(bool bPause, System.IntPtr CanUnpauseDelegate = default)
    {
        if (__fn_SetPause?.IsValid != true) __fn_SetPause = this.FindFunction("SetPause", true);
        var funcManaged = __fn_SetPause;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPause, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CanUnpauseDelegate, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 16);
    }

    private static BmSDK.Function __fn_CanUnpause;
    /// <summary>
    /// Callback the server uses to determine if the unpause can happen
    /// </summary>
    public unsafe virtual bool CanUnpause()
    {
        if (__fn_CanUnpause?.IsValid != true) __fn_CanUnpause = this.FindFunction("CanUnpause", true);
        var funcManaged = __fn_CanUnpause;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_PauseRumbleForAllPlayers;
    /// <summary>
    /// Pause force-feedback for all players.
    /// </summary>
    /// <param name="bShouldPauseRumble">
    /// indicates whether force-feedback should be paused or unpaused.
    /// </param>
    public unsafe virtual void PauseRumbleForAllPlayers(bool bShouldPauseRumble = default)
    {
        if (__fn_PauseRumbleForAllPlayers?.IsValid != true) __fn_PauseRumbleForAllPlayers = this.FindFunction("PauseRumbleForAllPlayers", true);
        var funcManaged = __fn_PauseRumbleForAllPlayers;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bShouldPauseRumble, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_LocalTravel;
    public unsafe virtual void LocalTravel(BmSDK.FString URL)
    {
        if (__fn_LocalTravel?.IsValid != true) __fn_LocalTravel = this.FindFunction("LocalTravel", true);
        var funcManaged = __fn_LocalTravel;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(URL, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_RestartLevel;
    public unsafe virtual void RestartLevel()
    {
        if (__name_RestartLevel.Index == 0) __name_RestartLevel = new("RestartLevel");
        var funcManaged = this.FindFunction(__name_RestartLevel, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ServerSpeech;
    public unsafe virtual void ServerSpeech(BmSDK.FName Type, int Index, BmSDK.FString Callsign)
    {
        if (__name_ServerSpeech.Index == 0) __name_ServerSpeech = new("ServerSpeech");
        var funcManaged = this.FindFunction(__name_ServerSpeech, false);
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Type, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Index, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Callsign, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Speech;
    /// <summary>
    /// Send a voice message of a certain type to a certain player.
    /// </summary>
    public unsafe virtual void Speech(BmSDK.FName Type, int Index, BmSDK.FString Callsign)
    {
        if (__fn_Speech?.IsValid != true) __fn_Speech = this.FindFunction("Speech", true);
        var funcManaged = __fn_Speech;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Type, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Index, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Callsign, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ServerRestartGame;
    public unsafe virtual void ServerRestartGame()
    {
        if (__name_ServerRestartGame.Index == 0) __name_ServerRestartGame = new("ServerRestartGame");
        var funcManaged = this.FindFunction(__name_ServerRestartGame, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HandleWalking;
    /// <summary>
    /// Called by PlayerController and PlayerInput to set bIsWalking flag, affecting Pawn's velocity
    /// </summary>
    public unsafe virtual void HandleWalking()
    {
        if (__fn_HandleWalking?.IsValid != true) __fn_HandleWalking = this.FindFunction("HandleWalking", true);
        var funcManaged = __fn_HandleWalking;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearAckedMoves;
    /// <summary>
    /// clear out acknowledged/missed sent moves
    /// </summary>
    public unsafe virtual void ClearAckedMoves()
    {
        if (__fn_ClearAckedMoves?.IsValid != true) __fn_ClearAckedMoves = this.FindFunction("ClearAckedMoves", true);
        var funcManaged = __fn_ClearAckedMoves;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientCapBandwidth;
    public unsafe virtual void ClientCapBandwidth(int Cap)
    {
        if (__fn_ClientCapBandwidth?.IsValid != true) __fn_ClientCapBandwidth = this.FindFunction("ClientCapBandwidth", true);
        var funcManaged = __fn_ClientCapBandwidth;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Cap, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_MoveAutonomous;
    public unsafe virtual void MoveAutonomous(float DeltaTime, byte CompressedFlags, System.Numerics.Vector3 newAccel, BmSDK.Rotator DeltaRot)
    {
        if (__name_MoveAutonomous.Index == 0) __name_MoveAutonomous = new("MoveAutonomous");
        var funcManaged = this.FindFunction(__name_MoveAutonomous, false);
        byte* paramsPtr = stackalloc byte[33];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CompressedFlags, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(newAccel, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaRot, paramsPtr + 20);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ProcessMove;
    public unsafe virtual void ProcessMove(float DeltaTime, System.Numerics.Vector3 newAccel, BmSDK.Engine.Actor.EDoubleClickDir DoubleClickMove, BmSDK.Rotator DeltaRot)
    {
        if (__name_ProcessMove.Index == 0) __name_ProcessMove = new("ProcessMove");
        var funcManaged = this.FindFunction(__name_ProcessMove, false);
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(newAccel, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DoubleClickMove, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaRot, paramsPtr + 20);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ForceDeathUpdate;
    /// <summary>
    /// Make sure ClientAdjustPosition immediately informs client of pawn's death
    /// </summary>
    public unsafe virtual void ForceDeathUpdate()
    {
        if (__fn_ForceDeathUpdate?.IsValid != true) __fn_ForceDeathUpdate = this.FindFunction("ForceDeathUpdate", true);
        var funcManaged = __fn_ForceDeathUpdate;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientSetCameraFade;
    public unsafe virtual void ClientSetCameraFade(bool bEnableFading, BmSDK.GameObject.FColor FadeColor = default, System.Numerics.Vector2 FadeAlpha = default, float FadeTime = default)
    {
        if (__fn_ClientSetCameraFade?.IsValid != true) __fn_ClientSetCameraFade = this.FindFunction("ClientSetCameraFade", true);
        var funcManaged = __fn_ClientSetCameraFade;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bEnableFading, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FadeColor, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FadeAlpha, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FadeTime, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ResetCameraMode;
    /// <summary>
    /// Reset Camera Mode to default
    /// </summary>
    public unsafe virtual void ResetCameraMode()
    {
        if (__fn_ResetCameraMode?.IsValid != true) __fn_ResetCameraMode = this.FindFunction("ResetCameraMode", true);
        var funcManaged = __fn_ResetCameraMode;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetCameraMode;
    /// <summary>
    /// Set new camera mode
    /// </summary>
    /// <param name="NewCamMode">
    /// new camera mode.
    /// </param>
    public unsafe virtual void SetCameraMode(BmSDK.FName NewCamMode)
    {
        if (__fn_SetCameraMode?.IsValid != true) __fn_SetCameraMode = this.FindFunction("SetCameraMode", true);
        var funcManaged = __fn_SetCameraMode;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewCamMode, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientSetCameraMode;
    /// <summary>
    /// Replicated function to set camera style on client
    /// </summary>
    /// <param name="NewCamMode">
    /// name defining the new camera mode
    /// </param>
    public unsafe virtual void ClientSetCameraMode(BmSDK.FName NewCamMode)
    {
        if (__fn_ClientSetCameraMode?.IsValid != true) __fn_ClientSetCameraMode = this.FindFunction("ClientSetCameraMode", true);
        var funcManaged = __fn_ClientSetCameraMode;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewCamMode, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ServerCamera;
    public unsafe virtual void ServerCamera(BmSDK.FName NewMode)
    {
        if (__fn_ServerCamera?.IsValid != true) __fn_ServerCamera = this.FindFunction("ServerCamera", true);
        var funcManaged = __fn_ServerCamera;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewMode, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Camera;
    /// <summary>
    /// Change Camera mode
    /// </summary>
    public unsafe virtual void Camera(BmSDK.FName NewMode)
    {
        if (__fn_Camera?.IsValid != true) __fn_Camera = this.FindFunction("Camera", true);
        var funcManaged = __fn_Camera;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewMode, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PreClientTravel;
    /// <summary>
    /// Called when the local player is about to travel to a new map or IP address. Provides subclass with an opportunity to perform cleanup or other tasks prior to the travel.
    /// </summary>
    public unsafe virtual void PreClientTravel(BmSDK.FString PendingURL, BmSDK.Engine.Actor.ETravelType TravelType, bool bIsSeamlessTravel)
    {
        if (__name_PreClientTravel.Index == 0) __name_PreClientTravel = new("PreClientTravel");
        var funcManaged = this.FindFunction(__name_PreClientTravel, false);
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PendingURL, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TravelType, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bIsSeamlessTravel, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ServerMutate;
    public unsafe virtual void ServerMutate(BmSDK.FString MutateString)
    {
        if (__fn_ServerMutate?.IsValid != true) __fn_ServerMutate = this.FindFunction("ServerMutate", true);
        var funcManaged = __fn_ServerMutate;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MutateString, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Mutate;
    public unsafe virtual void Mutate(BmSDK.FString MutateString)
    {
        if (__fn_Mutate?.IsValid != true) __fn_Mutate = this.FindFunction("Mutate", true);
        var funcManaged = __fn_Mutate;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MutateString, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FOV;
    public unsafe virtual void FOV(float F)
    {
        if (__fn_FOV?.IsValid != true) __fn_FOV = this.FindFunction("FOV", true);
        var funcManaged = __fn_FOV;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(F, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ResetFOV;
    public unsafe virtual void ResetFOV()
    {
        if (__fn_ResetFOV?.IsValid != true) __fn_ResetFOV = this.FindFunction("ResetFOV", true);
        var funcManaged = __fn_ResetFOV;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetFOV;
    public unsafe virtual void SetFOV(float NewFOV)
    {
        if (__fn_SetFOV?.IsValid != true) __fn_SetFOV = this.FindFunction("SetFOV", true);
        var funcManaged = __fn_SetFOV;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewFOV, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FixFOV;
    public unsafe virtual void FixFOV()
    {
        if (__fn_FixFOV?.IsValid != true) __fn_FixFOV = this.FindFunction("FixFOV", true);
        var funcManaged = __fn_FixFOV;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Destroyed;
    public unsafe override void Destroyed()
    {
        if (__name_Destroyed.Index == 0) __name_Destroyed = new("Destroyed");
        var funcManaged = this.FindFunction(__name_Destroyed, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CleanupPawn;
    /// <summary>
    /// When the Controller is destroyed, the controlled pawn will need to be killed, but not the vehicle
    /// </summary>
    public unsafe virtual void CleanupPawn()
    {
        if (__fn_CleanupPawn?.IsValid != true) __fn_CleanupPawn = this.FindFunction("CleanupPawn", true);
        var funcManaged = __fn_CleanupPawn;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ClearOnlineDelegates;
    /// <summary>
    /// Unregisters all delegates previously registered with the online subsystem. Called when the player controller is being destroyed and/or replaced.
    /// <para/>
    /// Note: in certain cases (i.e. when the channel is closed from the server's end), the player controller will no longer have a reference its ULocalPlayer object. these delegates won't be cleared, but GC should clear the references for us.
    /// </summary>
    public unsafe virtual void ClearOnlineDelegates()
    {
        if (__name_ClearOnlineDelegates.Index == 0) __name_ClearOnlineDelegates = new("ClearOnlineDelegates");
        var funcManaged = this.FindFunction(__name_ClearOnlineDelegates, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnPartyMembersInfoChanged;
    /// <summary>
    /// Is called when someone in your party chat has their custom data change (game controlled)
    /// </summary>
    /// <param name="PlayerName">
    /// the name of the player that was affected
    /// </param>
    /// <param name="PlayerID">
    /// the net id of the player that had data change
    /// </param>
    /// <param name="CustomData1">
    /// the first 4 bytes of the custom data
    /// </param>
    /// <param name="CustomData2">
    /// the second 4 bytes of the custom data
    /// </param>
    /// <param name="CustomData3">
    /// the third 4 bytes of the custom data
    /// </param>
    /// <param name="CustomData4">
    /// the fourth 4 bytes of the custom data
    /// </param>
    public unsafe virtual void OnPartyMembersInfoChanged(BmSDK.FString PlayerName, BmSDK.Engine.OnlineSubsystem.FUniqueNetId PlayerID, int CustomData1, int CustomData2, int CustomData3, int CustomData4)
    {
        if (__name_OnPartyMembersInfoChanged.Index == 0) __name_OnPartyMembersInfoChanged = new("OnPartyMembersInfoChanged");
        var funcManaged = this.FindFunction(__name_OnPartyMembersInfoChanged, false);
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerID, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CustomData1, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CustomData2, paramsPtr + 24);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CustomData3, paramsPtr + 28);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CustomData4, paramsPtr + 32);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnPartyMemberListChanged;
    /// <summary>
    /// Is called when someone joins/leaves the player's party chat session
    /// </summary>
    /// <param name="bJoinedOrLeft">
    /// true if the player joined, false if they left
    /// </param>
    /// <param name="PlayerName">
    /// the name of the player that was affected
    /// </param>
    /// <param name="PlayerID">
    /// the net id of the player that left
    /// </param>
    public unsafe virtual void OnPartyMemberListChanged(bool bJoinedOrLeft, BmSDK.FString PlayerName, BmSDK.Engine.OnlineSubsystem.FUniqueNetId PlayerID)
    {
        if (__name_OnPartyMemberListChanged.Index == 0) __name_OnPartyMemberListChanged = new("OnPartyMemberListChanged");
        var funcManaged = this.FindFunction(__name_OnPartyMemberListChanged, false);
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bJoinedOrLeft, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerName, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerID, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_RegisterOnlineDelegates;
    /// <summary>
    /// Registers any handlers for delegates in the OnlineSubsystem. Called when a player is being created and/or ControllerId is changing.
    /// </summary>
    public unsafe virtual void RegisterOnlineDelegates()
    {
        if (__name_RegisterOnlineDelegates.Index == 0) __name_RegisterOnlineDelegates = new("RegisterOnlineDelegates");
        var funcManaged = this.FindFunction(__name_RegisterOnlineDelegates, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PlayBeepSound;
    public unsafe virtual void PlayBeepSound()
    {
        if (__name_PlayBeepSound.Index == 0) __name_PlayBeepSound = new("PlayBeepSound");
        var funcManaged = this.FindFunction(__name_PlayBeepSound, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TeamMessage;
    public unsafe virtual void TeamMessage(BmSDK.Engine.PlayerReplicationInfo PRI, BmSDK.FString S, BmSDK.FName Type, float MsgLifeTime = default)
    {
        if (__fn_TeamMessage?.IsValid != true) __fn_TeamMessage = this.FindFunction("TeamMessage", true);
        var funcManaged = __fn_TeamMessage;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PRI, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(S, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Type, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MsgLifeTime, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PlayUICue;
    public unsafe virtual BmSDK.Engine.AudioComponent PlayUICue(BmSDK.Engine.SoundCue Cue)
    {
        if (__fn_PlayUICue?.IsValid != true) __fn_PlayUICue = this.FindFunction("PlayUICue", true);
        var funcManaged = __fn_PlayUICue;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Cue, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AudioComponent>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_CanCommunicate;
    /// <summary>
    /// Overridden by specific games
    /// </summary>
    public unsafe bool CanCommunicate()
    {
        if (__fn_CanCommunicate?.IsValid != true) __fn_CanCommunicate = StaticClass().DefaultObject.FindFunction("CanCommunicate", true);
        var funcManaged = __fn_CanCommunicate;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_ClientMessage;
    public unsafe virtual void ClientMessage(BmSDK.FString S, BmSDK.FName Type = default, float MsgLifeTime = default)
    {
        if (__fn_ClientMessage?.IsValid != true) __fn_ClientMessage = this.FindFunction("ClientMessage", true);
        var funcManaged = __fn_ClientMessage;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(S, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Type, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MsgLifeTime, paramsPtr + 20);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientPlayActorFaceFXAnim;
    /// <summary>
    /// plays a FaceFX anim on the specified actor for the client
    /// </summary>
    public unsafe virtual void ClientPlayActorFaceFXAnim(BmSDK.Engine.Actor SourceActor, BmSDK.Engine.FaceFXAnimSet AnimSet, BmSDK.FString GroupName, BmSDK.FString SeqName, BmSDK.Engine.RDialogueEvent DialogueEvent)
    {
        if (__fn_ClientPlayActorFaceFXAnim?.IsValid != true) __fn_ClientPlayActorFaceFXAnim = this.FindFunction("ClientPlayActorFaceFXAnim", true);
        var funcManaged = __fn_ClientPlayActorFaceFXAnim;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SourceActor, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AnimSet, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(GroupName, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SeqName, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DialogueEvent, paramsPtr + 32);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Kismet_ClientStopSound;
    public unsafe virtual void Kismet_ClientStopSound(BmSDK.Engine.SoundCue ASound, BmSDK.Engine.Actor SourceActor, float FadeOutTime)
    {
        if (__fn_Kismet_ClientStopSound?.IsValid != true) __fn_Kismet_ClientStopSound = this.FindFunction("Kismet_ClientStopSound", true);
        var funcManaged = __fn_Kismet_ClientStopSound;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ASound, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SourceActor, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FadeOutTime, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Kismet_ClientKeyOffSound;
    public unsafe virtual void Kismet_ClientKeyOffSound(BmSDK.Engine.SoundCue ASound, BmSDK.Engine.Actor SourceActor)
    {
        if (__name_Kismet_ClientKeyOffSound.Index == 0) __name_Kismet_ClientKeyOffSound = new("Kismet_ClientKeyOffSound");
        var funcManaged = this.FindFunction(__name_Kismet_ClientKeyOffSound, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ASound, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SourceActor, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Kismet_ClientPlaySound;
    public unsafe virtual void Kismet_ClientPlaySound(BmSDK.Engine.SoundCue ASound, BmSDK.Engine.Actor SourceActor, float VolumeMultiplier, float PitchMultiplier, float FadeInTime, bool bSuppressSubtitles, bool bSuppressSpatialization)
    {
        if (__name_Kismet_ClientPlaySound.Index == 0) __name_Kismet_ClientPlaySound = new("Kismet_ClientPlaySound");
        var funcManaged = this.FindFunction(__name_Kismet_ClientPlaySound, false);
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ASound, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SourceActor, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(VolumeMultiplier, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PitchMultiplier, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FadeInTime, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bSuppressSubtitles, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bSuppressSpatialization, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ReceiveLocalizedMessage;
    public unsafe virtual void ReceiveLocalizedMessage(BmSDK.Class Message, int Switch = default, BmSDK.Engine.PlayerReplicationInfo RelatedPRI_1 = default, BmSDK.Engine.PlayerReplicationInfo RelatedPRI_2 = default, BmSDK.GameObject OptionalObject = default)
    {
        if (__fn_ReceiveLocalizedMessage?.IsValid != true) __fn_ReceiveLocalizedMessage = this.FindFunction("ReceiveLocalizedMessage", true);
        var funcManaged = __fn_ReceiveLocalizedMessage;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Message, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Switch, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RelatedPRI_1, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RelatedPRI_2, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(OptionalObject, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CleanupPRI;
    /// <summary>
    /// Called from Destroyed(). Cleans up PlayerReplicationInfo.
    /// <br/>PlayerControllers add their PRI to the gameinfo's InactivePRI list, so disconnected players can rejoin without losing their score.
    /// </summary>
    public unsafe override void CleanupPRI()
    {
        if (__name_CleanupPRI.Index == 0) __name_CleanupPRI = new("CleanupPRI");
        var funcManaged = this.FindFunction(__name_CleanupPRI, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_HandlePickup;
    public unsafe override void HandlePickup(BmSDK.Engine.Inventory Inv)
    {
        if (__name_HandlePickup.Index == 0) __name_HandlePickup = new("HandlePickup");
        var funcManaged = this.FindFunction(__name_HandlePickup, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Inv, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientSetHUD;
    public unsafe virtual void ClientSetHUD(BmSDK.Class newHUDType)
    {
        if (__fn_ClientSetHUD?.IsValid != true) __fn_ClientSetHUD = this.FindFunction("ClientSetHUD", true);
        var funcManaged = __fn_ClientSetHUD;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(newHUDType, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PawnDied;
    /// <summary>
    /// unpossessed a pawn (because pawn was killed)
    /// </summary>
    public unsafe override void PawnDied(BmSDK.Engine.Pawn P)
    {
        if (__name_PawnDied.Index == 0) __name_PawnDied = new("PawnDied");
        var funcManaged = this.FindFunction(__name_PawnDied, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(P, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_UnPossess;
    /// <summary>
    /// unpossessed a pawn (not because pawn was killed)
    /// </summary>
    public unsafe override void UnPossess()
    {
        if (__name_UnPossess.Index == 0) __name_UnPossess = new("UnPossess");
        var funcManaged = this.FindFunction(__name_UnPossess, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ServerAcknowledgePossession;
    public unsafe virtual void ServerAcknowledgePossession(BmSDK.Engine.Pawn P)
    {
        if (__fn_ServerAcknowledgePossession?.IsValid != true) __fn_ServerAcknowledgePossession = this.FindFunction("ServerAcknowledgePossession", true);
        var funcManaged = __fn_ServerAcknowledgePossession;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(P, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AcknowledgePossession;
    public unsafe virtual void AcknowledgePossession(BmSDK.Engine.Pawn P)
    {
        if (__fn_AcknowledgePossession?.IsValid != true) __fn_AcknowledgePossession = this.FindFunction("AcknowledgePossession", true);
        var funcManaged = __fn_AcknowledgePossession;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(P, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Possess;
    /// <summary>
    /// Possess a pawn
    /// </summary>
    public unsafe override void Possess(BmSDK.Engine.Pawn aPawn, bool bVehicleTransition)
    {
        if (__name_Possess.Index == 0) __name_Possess = new("Possess");
        var funcManaged = this.FindFunction(__name_Possess, false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(aPawn, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bVehicleTransition, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GivePawn;
    public unsafe virtual void GivePawn(BmSDK.Engine.Pawn NewPawn)
    {
        if (__fn_GivePawn?.IsValid != true) __fn_GivePawn = this.FindFunction("GivePawn", true);
        var funcManaged = __fn_GivePawn;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewPawn, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AskForPawn;
    public unsafe virtual void AskForPawn()
    {
        if (__fn_AskForPawn?.IsValid != true) __fn_AskForPawn = this.FindFunction("AskForPawn", true);
        var funcManaged = __fn_AskForPawn;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ClientGotoState;
    /// <summary>
    /// server uses this to force client into NewState
    /// </summary>
    public unsafe virtual void ClientGotoState(BmSDK.FName NewState, BmSDK.FName NewLabel = default)
    {
        if (__name_ClientGotoState.Index == 0) __name_ClientGotoState = new("ClientGotoState");
        var funcManaged = this.FindFunction(__name_ClientGotoState, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewState, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewLabel, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetUseTiltForwardAndBack;
    /// <summary>
    /// sets whether or not to use the tilt forward and back input controls
    /// </summary>
    public unsafe virtual void SetUseTiltForwardAndBack(bool bActive)
    {
        if (__fn_SetUseTiltForwardAndBack?.IsValid != true) __fn_SetUseTiltForwardAndBack = this.FindFunction("SetUseTiltForwardAndBack", true);
        var funcManaged = __fn_SetUseTiltForwardAndBack;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bActive, paramsPtr + 0);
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

    private static BmSDK.Function __fn_SetOnlyUseControllerTiltInput;
    /// <summary>
    /// sets whether or not to ONLY use the tilt input controls
    /// </summary>
    public unsafe virtual void SetOnlyUseControllerTiltInput(bool bActive)
    {
        if (__fn_SetOnlyUseControllerTiltInput?.IsValid != true) __fn_SetOnlyUseControllerTiltInput = this.FindFunction("SetOnlyUseControllerTiltInput", true);
        var funcManaged = __fn_SetOnlyUseControllerTiltInput;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bActive, paramsPtr + 0);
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

    private static BmSDK.FName __name_SetControllerTiltActive;
    /// <summary>
    /// sets whether or not the Tilt functionality is turned on
    /// </summary>
    public unsafe virtual void SetControllerTiltActive(bool bActive)
    {
        if (__name_SetControllerTiltActive.Index == 0) __name_SetControllerTiltActive = new("SetControllerTiltActive");
        var funcManaged = this.FindFunction(__name_SetControllerTiltActive, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bActive, paramsPtr + 0);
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

    private static BmSDK.FName __name_SetControllerTiltDesiredIfAvailable;
    public unsafe virtual void SetControllerTiltDesiredIfAvailable(bool bActive)
    {
        if (__name_SetControllerTiltDesiredIfAvailable.Index == 0) __name_SetControllerTiltDesiredIfAvailable = new("SetControllerTiltDesiredIfAvailable");
        var funcManaged = this.FindFunction(__name_SetControllerTiltDesiredIfAvailable, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bActive, paramsPtr + 0);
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

    private static BmSDK.FName __name_ReloadProfileSettings;
    /// <summary>
    /// Refetches this player's profile settings.
    /// </summary>
    public unsafe virtual void ReloadProfileSettings()
    {
        if (__name_ReloadProfileSettings.Index == 0) __name_ReloadProfileSettings = new("ReloadProfileSettings");
        var funcManaged = this.FindFunction(__name_ReloadProfileSettings, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnregisterStandardPlayerDataStores;
    /// <summary>
    /// Unregisters all player data stores that remain after unregistering all player data stores that require custom unregister logic.
    /// </summary>
    public unsafe virtual void UnregisterStandardPlayerDataStores()
    {
        if (__fn_UnregisterStandardPlayerDataStores?.IsValid != true) __fn_UnregisterStandardPlayerDataStores = this.FindFunction("UnregisterStandardPlayerDataStores", true);
        var funcManaged = __fn_UnregisterStandardPlayerDataStores;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnregisterPlayerDataStores;
    /// <summary>
    /// Unregisters the "PlayerOwner" data store for this player. Called when this PlayerController is destroyed.
    /// </summary>
    public unsafe virtual void UnregisterPlayerDataStores()
    {
        if (__fn_UnregisterPlayerDataStores?.IsValid != true) __fn_UnregisterPlayerDataStores = this.FindFunction("UnregisterPlayerDataStores", true);
        var funcManaged = __fn_UnregisterPlayerDataStores;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RegisterStandardPlayerDataStores;
    /// <summary>
    /// Register any player data stores which do not require special initialization.
    /// </summary>
    public unsafe virtual void RegisterStandardPlayerDataStores()
    {
        if (__fn_RegisterStandardPlayerDataStores?.IsValid != true) __fn_RegisterStandardPlayerDataStores = this.FindFunction("RegisterStandardPlayerDataStores", true);
        var funcManaged = __fn_RegisterStandardPlayerDataStores;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RegisterCustomPlayerDataStores;
    /// <summary>
    /// Creates and initializes the "PlayerOwner" and "PlayerSettings" data stores. This function assumes that the PlayerReplicationInfo for this player has not yet been created.
    /// </summary>
    public unsafe virtual void RegisterCustomPlayerDataStores()
    {
        if (__fn_RegisterCustomPlayerDataStores?.IsValid != true) __fn_RegisterCustomPlayerDataStores = this.FindFunction("RegisterCustomPlayerDataStores", true);
        var funcManaged = __fn_RegisterCustomPlayerDataStores;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RegisterPlayerDataStores;
    /// <summary>
    /// Register all player data stores.
    /// </summary>
    public unsafe virtual void RegisterPlayerDataStores()
    {
        if (__fn_RegisterPlayerDataStores?.IsValid != true) __fn_RegisterPlayerDataStores = this.FindFunction("RegisterPlayerDataStores", true);
        var funcManaged = __fn_RegisterPlayerDataStores;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientInitializeDataStores;
    /// <summary>
    /// Initializes this client's Player data stores after seamless map travel
    /// </summary>
    public unsafe virtual void ClientInitializeDataStores()
    {
        if (__fn_ClientInitializeDataStores?.IsValid != true) __fn_ClientInitializeDataStores = this.FindFunction("ClientInitializeDataStores", true);
        var funcManaged = __fn_ClientInitializeDataStores;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_InitInputSystem;
    /// <summary>
    /// Spawn the appropriate class of PlayerInput Only called for playercontrollers that belong to local players
    /// </summary>
    public unsafe virtual void InitInputSystem()
    {
        if (__name_InitInputSystem.Index == 0) __name_InitInputSystem = new("InitInputSystem");
        var funcManaged = this.FindFunction(__name_InitInputSystem, false);
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PostControllerIdChange;
    /// <summary>
    /// Notification that the ControllerId for this PC's LocalPlayer has been changed. Re-register all player data stores and any delegates that require a ControllerId.
    /// </summary>
    public unsafe virtual void PostControllerIdChange()
    {
        if (__fn_PostControllerIdChange?.IsValid != true) __fn_PostControllerIdChange = this.FindFunction("PostControllerIdChange", true);
        var funcManaged = __fn_PostControllerIdChange;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PreControllerIdChange;
    /// <summary>
    /// Notification that the ControllerId for this PC LocalPlayer is about to change. Provides the PC a chance to cleanup anything that was associated with the old ControllerId. When this method is called, LocalPlayer.ControllerId is still the old value.
    /// </summary>
    public unsafe virtual void PreControllerIdChange()
    {
        if (__fn_PreControllerIdChange?.IsValid != true) __fn_PreControllerIdChange = this.FindFunction("PreControllerIdChange", true);
        var funcManaged = __fn_PreControllerIdChange;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CleanOutSavedMoves;
    public unsafe virtual void CleanOutSavedMoves()
    {
        if (__fn_CleanOutSavedMoves?.IsValid != true) __fn_CleanOutSavedMoves = this.FindFunction("CleanOutSavedMoves", true);
        var funcManaged = __fn_CleanOutSavedMoves;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientReset;
    public unsafe virtual void ClientReset()
    {
        if (__fn_ClientReset?.IsValid != true) __fn_ClientReset = this.FindFunction("ClientReset", true);
        var funcManaged = __fn_ClientReset;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Reset;
    /// <summary>
    /// reset actor to initial state - used when restarting level without reloading.
    /// </summary>
    public unsafe override void Reset()
    {
        if (__name_Reset.Index == 0) __name_Reset = new("Reset");
        var funcManaged = this.FindFunction(__name_Reset, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SpawnDefaultHUD;
    /// <summary>
    /// Spawn a HUD (make sure that PlayerController always has valid HUD, even if \ ClientSetHUD() hasn't been called\
    /// </summary>
    public unsafe virtual void SpawnDefaultHUD()
    {
        if (__fn_SpawnDefaultHUD?.IsValid != true) __fn_SpawnDefaultHUD = this.FindFunction("SpawnDefaultHUD", true);
        var funcManaged = __fn_SpawnDefaultHUD;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EnableCheats;
    public unsafe virtual void EnableCheats()
    {
        if (__fn_EnableCheats?.IsValid != true) __fn_EnableCheats = this.FindFunction("EnableCheats", true);
        var funcManaged = __fn_EnableCheats;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AddCheats;
    public unsafe virtual void AddCheats(bool bForce = default)
    {
        if (__fn_AddCheats?.IsValid != true) __fn_AddCheats = this.FindFunction("AddCheats", true);
        var funcManaged = __fn_AddCheats;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bForce, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_KickWarning;
    public unsafe virtual void KickWarning()
    {
        if (__fn_KickWarning?.IsValid != true) __fn_KickWarning = this.FindFunction("KickWarning", true);
        var funcManaged = __fn_KickWarning;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ServerGivePawn;
    public unsafe override void ServerGivePawn()
    {
        if (__name_ServerGivePawn.Index == 0) __name_ServerGivePawn = new("ServerGivePawn");
        var funcManaged = this.FindFunction(__name_ServerGivePawn, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ServerShortTimeout;
    public unsafe virtual void ServerShortTimeout()
    {
        if (__name_ServerShortTimeout.Index == 0) __name_ServerShortTimeout = new("ServerShortTimeout");
        var funcManaged = this.FindFunction(__name_ServerShortTimeout, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ResetTimeMargin;
    public unsafe virtual void ResetTimeMargin()
    {
        if (__fn_ResetTimeMargin?.IsValid != true) __fn_ResetTimeMargin = this.FindFunction("ResetTimeMargin", true);
        var funcManaged = __fn_ResetTimeMargin;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PreRender;
    public unsafe virtual void PreRender(BmSDK.Engine.Canvas Canvas)
    {
        if (__name_PreRender.Index == 0) __name_PreRender = new("PreRender");
        var funcManaged = this.FindFunction(__name_PreRender, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Canvas, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ReceivedPlayer;
    /// <summary>
    /// Called after this PlayerController's viewport/net connection is associated with this player controller.
    /// </summary>
    public unsafe virtual void ReceivedPlayer()
    {
        if (__name_ReceivedPlayer.Index == 0) __name_ReceivedPlayer = new("ReceivedPlayer");
        var funcManaged = this.FindFunction(__name_ReceivedPlayer, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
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

    private static BmSDK.FName __name_CheckForDelayedPause;
    public unsafe virtual bool CheckForDelayedPause()
    {
        if (__name_CheckForDelayedPause.Index == 0) __name_CheckForDelayedPause = new("CheckForDelayedPause");
        var funcManaged = this.FindFunction(__name_CheckForDelayedPause, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_OnControllerChanged;
    /// <summary>
    /// Attempts to pause/unpause the game when a controller becomes disconnected/connected
    /// </summary>
    /// <param name="ControllerId">
    /// the id of the controller that changed
    /// </param>
    /// <param name="bIsConnected">
    /// whether the controller is connected or not
    /// </param>
    public unsafe virtual void OnControllerChanged(int ControllerId, bool bIsConnected)
    {
        if (__fn_OnControllerChanged?.IsValid != true) __fn_OnControllerChanged = this.FindFunction("OnControllerChanged", true);
        var funcManaged = __fn_OnControllerChanged;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ControllerId, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bIsConnected, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CanUnpauseExternalUI;
    /// <summary>
    /// Callback that checks the external UI state before allowing unpause
    /// </summary>
    public unsafe virtual bool CanUnpauseExternalUI()
    {
        if (__fn_CanUnpauseExternalUI?.IsValid != true) __fn_CanUnpauseExternalUI = this.FindFunction("CanUnpauseExternalUI", true);
        var funcManaged = __fn_CanUnpauseExternalUI;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_OnExternalUIChanged;
    /// <summary>
    /// Attempts to pause/unpause the game when the UI opens/closes. Note: pausing only happens in standalone mode
    /// </summary>
    /// <param name="bIsOpening">
    /// whether the UI is opening or closing
    /// </param>
    public unsafe virtual void OnExternalUIChanged(bool bIsOpening)
    {
        if (__name_OnExternalUIChanged.Index == 0) __name_OnExternalUIChanged = new("OnExternalUIChanged");
        var funcManaged = this.FindFunction(__name_OnExternalUIChanged, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bIsOpening, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ForceClearUnpauseDelegates;
    /// <summary>
    /// Tells the game info to forcibly remove this player's CanUnpause delegates from its list of Pausers.
    /// <para/>
    /// Called when the player controller is being destroyed to prevent the game from being stuck in a paused state when a PC that paused the game is destroyed before the game is unpaused.
    /// </summary>
    public unsafe virtual void ForceClearUnpauseDelegates()
    {
        if (__fn_ForceClearUnpauseDelegates?.IsValid != true) __fn_ForceClearUnpauseDelegates = this.FindFunction("ForceClearUnpauseDelegates", true);
        var funcManaged = __fn_ForceClearUnpauseDelegates;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_FellOutOfWorld;
    /// <summary>
    /// called when the actor falls out of the world 'safely' (below KillZ and such)
    /// </summary>
    public unsafe override void FellOutOfWorld(BmSDK.Class dmgType)
    {
        if (__name_FellOutOfWorld.Index == 0) __name_FellOutOfWorld = new("FellOutOfWorld");
        var funcManaged = this.FindFunction(__name_FellOutOfWorld, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(dmgType, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CleanUpAudioComponents;
    /// <summary>
    /// Clears out 'left-over' audio components.
    /// </summary>
    public unsafe virtual void CleanUpAudioComponents()
    {
        if (__fn_CleanUpAudioComponents?.IsValid != true) __fn_CleanUpAudioComponents = this.FindFunction("CleanUpAudioComponents", true);
        var funcManaged = __fn_CleanUpAudioComponents;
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

    private static BmSDK.Function __fn_PasteFromClipboard;
    public unsafe virtual BmSDK.FString PasteFromClipboard()
    {
        if (__fn_PasteFromClipboard?.IsValid != true) __fn_PasteFromClipboard = this.FindFunction("PasteFromClipboard", true);
        var funcManaged = __fn_PasteFromClipboard;
        byte* paramsPtr = stackalloc byte[12];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_CopyToClipboard;
    /// <summary>
    /// Execute a console command in the context of this player, then forward to Actor.ConsoleCommand.
    /// </summary>
    public unsafe virtual void CopyToClipboard(BmSDK.FString Text)
    {
        if (__fn_CopyToClipboard?.IsValid != true) __fn_CopyToClipboard = this.FindFunction("CopyToClipboard", true);
        var funcManaged = __fn_CopyToClipboard;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Text, paramsPtr + 0);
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

    private static BmSDK.Function __fn_GetDefaultURL;
    public unsafe virtual BmSDK.FString GetDefaultURL(BmSDK.FString Option)
    {
        if (__fn_GetDefaultURL?.IsValid != true) __fn_GetDefaultURL = this.FindFunction("GetDefaultURL", true);
        var funcManaged = __fn_GetDefaultURL;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Option, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_UpdateURL;
    public unsafe virtual void UpdateURL(BmSDK.FString NewOption, BmSDK.FString NewValue, bool bSave1Default)
    {
        if (__fn_UpdateURL?.IsValid != true) __fn_UpdateURL = this.FindFunction("UpdateURL", true);
        var funcManaged = __fn_UpdateURL;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewOption, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewValue, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bSave1Default, paramsPtr + 24);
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

    private static BmSDK.FName __name_ClientTravel;
    /// <summary>
    /// Travel to a different map or IP address. Calls the PreClientTravel event before doing anything.
    /// </summary>
    /// <param name="URL">
    /// a string containing the mapname (or IP address) to travel to, along with option key/value pairs
    /// </param>
    /// <param name="TravelType">
    /// specifies whether the client should append URL options used in previous travels; if TRUE is specified for the bSeamlesss parameter, this value must be TRAVEL_Relative.
    /// </param>
    /// <param name="bSeamless">
    /// indicates whether to use seamless travel (requires TravelType of TRAVEL_Relative)
    /// </param>
    /// <param name="MapPackageGuid">
    /// the GUID of the map package to travel to - this is used to find the file when it has been autodownloaded, so it is only needed for clients
    /// </param>
    public unsafe virtual void ClientTravel(BmSDK.FString URL, BmSDK.Engine.Actor.ETravelType TravelType, bool bSeamless = default, BmSDK.GameObject.FGuid MapPackageGuid = default)
    {
        if (__name_ClientTravel.Index == 0) __name_ClientTravel = new("ClientTravel");
        var funcManaged = this.FindFunction(__name_ClientTravel, false);
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(URL, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TravelType, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bSeamless, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MapPackageGuid, paramsPtr + 20);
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

    private static BmSDK.FName __name_ConsoleCommand;
    public unsafe override BmSDK.FString ConsoleCommand(BmSDK.FString Command, bool bWriteToLog = default)
    {
        if (__name_ConsoleCommand.Index == 0) __name_ConsoleCommand = new("ConsoleCommand");
        var funcManaged = this.FindFunction(__name_ConsoleCommand, false);
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Command, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWriteToLog, paramsPtr + 12);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 16);
    }

    private static BmSDK.Function __fn_GetPlayerNetworkAddress;
    public unsafe virtual BmSDK.FString GetPlayerNetworkAddress()
    {
        if (__fn_GetPlayerNetworkAddress?.IsValid != true) __fn_GetPlayerNetworkAddress = this.FindFunction("GetPlayerNetworkAddress", true);
        var funcManaged = __fn_GetPlayerNetworkAddress;
        byte* paramsPtr = stackalloc byte[12];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_SetNetSpeed;
    public unsafe virtual void SetNetSpeed(int NewSpeed)
    {
        if (__fn_SetNetSpeed?.IsValid != true) __fn_SetNetSpeed = this.FindFunction("SetNetSpeed", true);
        var funcManaged = __fn_SetNetSpeed;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewSpeed, paramsPtr + 0);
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

    private static BmSDK.Function __fn_AllowConsole;
    public unsafe virtual bool AllowConsole()
    {
        if (__fn_AllowConsole?.IsValid != true) __fn_AllowConsole = this.FindFunction("AllowConsole", true);
        var funcManaged = __fn_AllowConsole;
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    [StructLayout(LayoutKind.Explicit, Size = 16)]
    public partial record struct FAmbientSoundStruct
    {
        public unsafe int AmbientSound_ReferenceNumber
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        public unsafe BmSDK.Engine.SoundCue AmbientSound_Cue
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SoundCue>(Ptr + 4); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4); }; }
        }

        public unsafe int AmbientSound_Priority
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 8); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8); }; }
        }

        public unsafe float AmbientSound_Time
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 12); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 12); }; }
        }

        public readonly bool Equals(FAmbientSoundStruct other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    /// <summary>
    /// Different types of progress messages
    /// </summary>
    public enum EProgressMessageType : byte
    {
        /// <summary>
        /// Clears existing progress messages
        /// </summary>
        PMT_Clear = 0,
        /// <summary>
        /// No change in connection status - simply update the text being displayed
        /// </summary>
        PMT_Information = 1,
        /// <summary>
        /// Message from the server admin
        /// </summary>
        PMT_AdminMessage = 2,
        /// <summary>
        /// Updates the amount remaining on a package download
        /// </summary>
        PMT_DownloadProgress = 3,
        /// <summary>
        /// Indicates that the connection to the server was lost
        /// </summary>
        PMT_ConnectionFailure = 4,
        /// <summary>
        /// Indicates that a peer connection to another peer was lost
        /// </summary>
        PMT_PeerConnectionFailure = 5,
        /// <summary>
        /// Indicates that host migration was started but failed to complete
        /// </summary>
        PMT_PeerHostMigrationFailure = 6,
        /// <summary>
        /// Indicates that an unrecoverable error was encountered by an open network socket. In cases where the socket in question was the endpoint for the connection to the server, a PMT_ConnectionFailure event will generally be fired as well, probably during the next frame.
        /// </summary>
        PMT_SocketFailure = 7,
        PMT_MAX = 8,
    }

    /// <summary>
    /// List of actors and debug text to draw, see AddDebugText(), RemoveDebugText(), and DrawDebugTextList()
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 72)]
    public partial record struct FDebugTextInfo
    {
        /// <summary>
        /// Actor to draw DebugText over
        /// </summary>
        public unsafe BmSDK.Engine.Actor SrcActor
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        /// <summary>
        /// Offset from SrcActor.Location to apply
        /// </summary>
        public unsafe System.Numerics.Vector3 SrcActorOffset
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(Ptr + 4); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4); }; }
        }

        /// <summary>
        /// Desired offset to interpolate to
        /// </summary>
        public unsafe System.Numerics.Vector3 SrcActorDesiredOffset
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(Ptr + 16); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 16); }; }
        }

        /// <summary>
        /// Text to display
        /// </summary>
        public unsafe BmSDK.FString DebugText
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 28); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 28); }; }
        }

        /// <summary>
        /// Time remaining for the debug text, -1.f == infinite
        /// </summary>
        public unsafe float TimeRemaining
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 40); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 40); }; }
        }

        /// <summary>
        /// Duration used to lerp desired offset
        /// </summary>
        public unsafe float Duration
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 44); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 44); }; }
        }

        /// <summary>
        /// Text color
        /// </summary>
        public unsafe BmSDK.GameObject.FColor TextColor
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.GameObject.FColor>(Ptr + 48); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 48); }; }
        }

        /// <summary>
        /// whether the offset should be treated as absolute world location of the string
        /// </summary>
        public unsafe bool bAbsoluteLocation
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 52) & 1) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 52); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 52); }; }
        }

        /// <summary>
        /// If the actor moves does the text also move with it?
        /// </summary>
        public unsafe bool bKeepAttachedToActor
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 52) & 2) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 52); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 52); }; }
        }

        /// <summary>
        /// When we first spawn store off the original actor location for use with bKeepAttachedToActor
        /// </summary>
        public unsafe System.Numerics.Vector3 OrigActorLocation
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(Ptr + 56); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 56); }; }
        }

        /// <summary>
        /// The Font which to display this as. Will Default to GetSmallFont()
        /// </summary>
        public unsafe BmSDK.Engine.Font Font
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Font>(Ptr + 68); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 68); }; }
        }

        public readonly bool Equals(FDebugTextInfo other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    /// <summary>
    /// Contains information to match a series of a inputs and call the given function upon a match. Processed by PlayerInput, defined in the PlayerController.
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 60)]
    public partial record struct FInputMatchRequest
    {
        /// <summary>
        /// Number of inputs to match, in sequence
        /// </summary>
        public unsafe BmSDK.TArray<BmSDK.Engine.PlayerController.FInputEntry> Inputs
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.PlayerController.FInputEntry>>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        /// <summary>
        /// Actor to call below functions on
        /// </summary>
        public unsafe BmSDK.Engine.Actor MatchActor
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 12); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 12); }; }
        }

        /// <summary>
        /// Name of function to call upon successful match
        /// </summary>
        public unsafe BmSDK.FName MatchFuncName
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 16); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 16); }; }
        }

        public unsafe System.IntPtr MatchDelegate
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 24); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 24); }; }
        }

        /// <summary>
        /// Name of function to call upon a failed partial match
        /// </summary>
        public unsafe BmSDK.FName FailedFuncName
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 36); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 36); }; }
        }

        /// <summary>
        /// Name of this input request, mainly for debugging
        /// </summary>
        public unsafe BmSDK.FName RequestName
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 44); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 44); }; }
        }

        /// <summary>
        /// Current index into Inputs that is being matched
        /// </summary>
        public unsafe int MatchIdx
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 52); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 52); }; }
        }

        /// <summary>
        /// Last time an input entry in Inputs was matched
        /// </summary>
        public unsafe float LastMatchTime
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 56); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 56); }; }
        }

        public readonly bool Equals(FInputMatchRequest other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    /// <summary>
    /// Individual entry to input matching sequences
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 16)]
    public partial record struct FInputEntry
    {
        /// <summary>
        /// Type of input to match
        /// </summary>
        public unsafe BmSDK.Engine.PlayerController.EInputTypes Type
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.PlayerController.EInputTypes>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        /// <summary>
        /// Min value required to consider as a valid match
        /// </summary>
        public unsafe float Value
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4); }; }
        }

        /// <summary>
        /// Max amount of time since last match before sequence resets
        /// </summary>
        public unsafe float TimeDelta
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8); }; }
        }

        /// <summary>
        /// What type of match is this?
        /// </summary>
        public unsafe BmSDK.Engine.PlayerController.EInputMatchAction Action
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.PlayerController.EInputMatchAction>(Ptr + 12); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 12); }; }
        }

        public readonly bool Equals(FInputEntry other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    /// <summary>
    /// How to match an input action
    /// </summary>
    public enum EInputMatchAction : byte
    {
        IMA_GreaterThan = 0,
        IMA_LessThan = 1,
        IMA_MAX = 2,
    }

    /// <summary>
    /// Type of inputs the matching code recognizes
    /// </summary>
    public enum EInputTypes : byte
    {
        IT_XAxis = 0,
        IT_YAxis = 1,
        IT_MAX = 2,
    }

    /// <summary>
    /// Info about a connected peer relative to this player
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 16)]
    public partial record struct FConnectedPeerInfo
    {
        /// <summary>
        /// Unique net id for the remote peer player
        /// </summary>
        public unsafe BmSDK.Engine.OnlineSubsystem.FUniqueNetId PlayerID
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.OnlineSubsystem.FUniqueNetId>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        /// <summary>
        /// NAT type of remote peer connection
        /// </summary>
        public unsafe BmSDK.Engine.OnlineSubsystem.ENATType NatType
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.OnlineSubsystem.ENATType>(Ptr + 8); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8); }; }
        }

        /// <summary>
        /// TRUE if remote peer has lost connecttion to the game host
        /// </summary>
        public unsafe bool bLostConnectionToHost
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 12) & 1) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 12); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 12); }; }
        }

        public readonly bool Equals(FConnectedPeerInfo other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    /// <summary>
    /// ClientAdjustPosition replication (event called at end of frame)
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 52)]
    public partial record struct FClientAdjustment
    {
        public unsafe float TimeStamp
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        public unsafe BmSDK.Engine.Actor.EPhysics newPhysics
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor.EPhysics>(Ptr + 4); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4); }; }
        }

        public unsafe System.Numerics.Vector3 NewLoc
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(Ptr + 8); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8); }; }
        }

        public unsafe System.Numerics.Vector3 NewVel
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(Ptr + 20); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 20); }; }
        }

        public unsafe BmSDK.Engine.Actor NewBase
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 32); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 32); }; }
        }

        public unsafe System.Numerics.Vector3 NewFloor
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(Ptr + 36); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 36); }; }
        }

        public unsafe byte bAckGoodMove
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 48); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 48); }; }
        }

        public readonly bool Equals(FClientAdjustment other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    /// <summary>
    /// Player info
    /// </summary>
    public unsafe BmSDK.Engine.Player Player
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Player>(Ptr + 852); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 852); }
    }

    /// <summary>
    /// Camera associated with this Player Controller
    /// </summary>
    public unsafe BmSDK.Engine.Camera PlayerCamera
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Camera>(Ptr + 856); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 856); }
    }

    /// <summary>
    /// Camera class to use for the PlayerCamera
    /// </summary>
    public unsafe BmSDK.Class CameraClass
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 860); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 860); }
    }

    public unsafe BmSDK.Engine.ForceFeedbackWaveform simpleFFWaveform
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ForceFeedbackWaveform>(Ptr + 864); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 864); }
    }

    /// <summary>
    /// Set when game ends or player dies to temporarily prevent player from restarting (until cleared by timer)
    /// </summary>
    public unsafe bool bFrozen
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 868); }
    }

    public unsafe bool bPressedJump
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 868); }
    }

    public unsafe bool bDoubleJump
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 868); }
    }

    public unsafe bool bUpdatePosition
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 868); }
    }

    public unsafe bool bUpdating
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 868); }
    }

    /// <summary>
    /// If true, don't automatically switch to picked up weapon
    /// </summary>
    public unsafe bool bNeverSwitchOnPickup
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868) & 32) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868); var newMask = value ? (currentMask | 32) : (currentMask & ~32); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 868); }
    }

    /// <summary>
    /// instantly stop in flying mode
    /// </summary>
    public unsafe bool bCheatFlying
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868) & 64) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868); var newMask = value ? (currentMask | 64) : (currentMask & ~64); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 868); }
    }

    public unsafe bool bCameraPositionLocked
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868) & 128) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868); var newMask = value ? (currentMask | 128) : (currentMask & ~128); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 868); }
    }

    /// <summary>
    /// when true, reduces connect timeout to 15 seconds
    /// </summary>
    public unsafe bool bShortConnectTimeOut
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868) & 256) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868); var newMask = value ? (currentMask | 256) : (currentMask & ~256); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 868); }
    }

    /// <summary>
    /// when true, playercontroller is being destroyed
    /// </summary>
    public unsafe bool bPendingDestroy
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868) & 512) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868); var newMask = value ? (currentMask | 512) : (currentMask & ~512); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 868); }
    }

    public unsafe bool bWasSpeedHack
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868) & 1024) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868); var newMask = value ? (currentMask | 1024) : (currentMask & ~1024); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 868); }
    }

    /// <summary>
    /// used by servers to identify saturated client connections
    /// </summary>
    public unsafe bool bWasSaturated
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868) & 2048) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868); var newMask = value ? (currentMask | 2048) : (currentMask & ~2048); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 868); }
    }

    public unsafe bool bAimingHelp
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868) & 4096) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868); var newMask = value ? (currentMask | 4096) : (currentMask & ~4096); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 868); }
    }

    /// <summary>
    /// True if clients are handling setting their own viewtarget and the server should not replicate it (e.g. during certain matinees)
    /// </summary>
    public unsafe bool bClientSimulatingViewTarget
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868) & 8192) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868); var newMask = value ? (currentMask | 8192) : (currentMask & ~8192); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 868); }
    }

    /// <summary>
    /// Indicates that the server and client
    /// </summary>
    public unsafe bool bHasVoiceHandshakeCompleted
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868) & 16384) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868); var newMask = value ? (currentMask | 16384) : (currentMask & ~16384); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 868); }
    }

    /// <summary>
    /// Is this player currently in cinematic mode? Prevents rotation/movement/firing/etc
    /// </summary>
    public unsafe bool bCinematicMode
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868) & 32768) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868); var newMask = value ? (currentMask | 32768) : (currentMask & ~32768); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 868); }
    }

    /// <summary>
    /// The state of the inputs from cinematic mode
    /// </summary>
    public unsafe bool bCinemaDisableInputMove
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868) & 65536) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868); var newMask = value ? (currentMask | 65536) : (currentMask & ~65536); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 868); }
    }

    /// <summary>
    /// The state of the inputs from cinematic mode
    /// </summary>
    public unsafe bool bCinemaDisableInputLook
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868) & 131072) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868); var newMask = value ? (currentMask | 131072) : (currentMask & ~131072); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 868); }
    }

    /// <summary>
    /// Whether to ignore network error messages from now on
    /// </summary>
    public unsafe bool bIgnoreNetworkMessages
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868) & 262144) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868); var newMask = value ? (currentMask | 262144) : (currentMask & ~262144); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 868); }
    }

    /// <summary>
    /// if true, all pawns will be considered relevant
    /// </summary>
    public unsafe bool bReplicateAllPawns
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868) & 524288) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868); var newMask = value ? (currentMask | 524288) : (currentMask & ~524288); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 868); }
    }

    /// <summary>
    /// Whether this controller is using streaming volumes
    /// </summary>
    public unsafe bool bIsUsingStreamingVolumes
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868) & 1048576) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868); var newMask = value ? (currentMask | 1048576) : (currentMask & ~1048576); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 868); }
    }

    /// <summary>
    /// True if there is externally controlled UI that should pause the game
    /// </summary>
    public unsafe bool bIsExternalUIOpen
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868) & 2097152) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868); var newMask = value ? (currentMask | 2097152) : (currentMask & ~2097152); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 868); }
    }

    /// <summary>
    /// True if the controller is connected for this player
    /// </summary>
    public unsafe bool bIsControllerConnected
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868) & 4194304) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868); var newMask = value ? (currentMask | 4194304) : (currentMask & ~4194304); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 868); }
    }

    /// <summary>
    /// If true, do a trace to check if sound is occluded, and reduce the effective sound radius if so
    /// </summary>
    public unsafe bool bCheckSoundOcclusion
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868) & 8388608) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868); var newMask = value ? (currentMask | 8388608) : (currentMask & ~8388608); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 868); }
    }

    /// <summary>
    /// Whether to print the list of current camera anims to the screen
    /// </summary>
    public unsafe bool bDebugCameraAnims
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868) & 16777216) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868); var newMask = value ? (currentMask | 16777216) : (currentMask & ~16777216); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 868); }
    }

    /// <summary>
    /// Whether camera anims should be blocked from overriding post process
    /// </summary>
    public unsafe bool bBlockCameraAnimsFromOverridingPostProcess
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868) & 33554432) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868); var newMask = value ? (currentMask | 33554432) : (currentMask & ~33554432); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 868); }
    }

    /// <summary>
    /// option to print out list of sounds when MaxConcurrentHearSounds is exceeded
    /// </summary>
    public unsafe bool bLogHearSoundOverflow
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868) & 67108864) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868); var newMask = value ? (currentMask | 67108864) : (currentMask & ~67108864); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 868); }
    }

    /// <summary>
    /// if true, check relevancy of Actors through portals listed in VisiblePortals array
    /// </summary>
    public unsafe bool bCheckRelevancyThroughPortals
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868) & 134217728) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868); var newMask = value ? (currentMask | 134217728) : (currentMask & ~134217728); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 868); }
    }

    public unsafe bool bControllerWasDisconnected
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868) & 268435456) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868); var newMask = value ? (currentMask | 268435456) : (currentMask & ~268435456); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 868); }
    }

    public unsafe bool bDidLoseFocusDeferPause
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868) & 536870912) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868); var newMask = value ? (currentMask | 536870912) : (currentMask & ~536870912); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 868); }
    }

    /// <summary>
    /// debug
    /// </summary>
    public unsafe bool bDebugClientAdjustPosition
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868) & 1073741824) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 868); var newMask = value ? (currentMask | 1073741824) : (currentMask & ~1073741824); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 868); }
    }

    /// <summary>
    /// how long server will wait for client move update before setting position
    /// </summary>
    public unsafe float MaxResponseTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 872); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 872); }
    }

    /// <summary>
    /// Delay time until can restart
    /// </summary>
    public unsafe float WaitDelay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 876); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 876); }
    }

    /// <summary>
    /// Used in net games so client can acknowledge it possessed a pawn
    /// </summary>
    public unsafe BmSDK.Engine.Pawn AcknowledgedPawn
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Pawn>(Ptr + 880); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 880); }
    }

    /// <summary>
    /// direction of movement key double click (for special moves)
    /// </summary>
    public unsafe BmSDK.Engine.Actor.EDoubleClickDir DoubleClickDir
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor.EDoubleClickDir>(Ptr + 884); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 884); }
    }

    /// <summary>
    /// Ignores movement input. Stacked state storage, Use accessor function IgnoreMoveInput()
    /// </summary>
    public unsafe byte bIgnoreMoveInput
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 885); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 885); }
    }

    /// <summary>
    /// Ignores look input. Stacked state storage, use accessor function IgnoreLookInput().
    /// </summary>
    public unsafe byte bIgnoreLookInput
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 886); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 886); }
    }

    public unsafe byte bRun
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 887); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 887); }
    }

    public unsafe byte bDuck
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 888); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 888); }
    }

    /// <summary>
    /// index identifying players using the same base connection (splitscreen clients) Used by netcode to match replicated PlayerControllers to the correct splitscreen viewport and child connection replicated via special internal code, not through normal variable replication
    /// </summary>
    public unsafe byte NetPlayerIndex
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 889); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 889); }
    }

    public unsafe BmSDK.Engine.Actor ViewTarget
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 892); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 892); }
    }

    public unsafe BmSDK.Engine.PlayerReplicationInfo RealViewTarget
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.PlayerReplicationInfo>(Ptr + 896); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 896); }
    }

    /// <summary>
    /// Director track that's currently possessing this player controller, or none if not possessed.
    /// </summary>
    public unsafe BmSDK.Engine.InterpTrackInstDirector ControllingDirTrackInst
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.InterpTrackInstDirector>(Ptr + 900); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 900); }
    }

    /// <summary>
    /// field of view angle in degrees
    /// </summary>
    public unsafe float FOVAngle
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 904); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 904); }
    }

    public unsafe float DesiredFOV
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 908); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 908); }
    }

    public unsafe float DefaultFOV
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 912); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 912); }
    }

    /// <summary>
    /// last used FOV based multiplier to distance to an object when determining if it exceeds the object's cull distance
    /// <br/>Note: only valid on client
    /// </summary>
    public unsafe float LODDistanceFactor
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 916); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 916); }
    }

    public unsafe ref BmSDK.Rotator TargetViewRotation
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Rotator>(Ptr + 920);

    public unsafe float TargetEyeHeight
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 932); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 932); }
    }

    /// <summary>
    /// used for smoothing the viewrotation of spectated players
    /// </summary>
    public unsafe ref BmSDK.Rotator BlendedTargetViewRotation
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Rotator>(Ptr + 936);

    /// <summary>
    /// heads up display info
    /// </summary>
    public unsafe BmSDK.Engine.HUD myHUD
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.HUD>(Ptr + 948); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 948); }
    }

    /// <summary>
    /// SavedMoveClass should be changed for network player move replication where different properties need to be replicated from the base engine implementation.
    /// </summary>
    public unsafe BmSDK.Class SavedMoveClass
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 952); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 952); }
    }

    /// <summary>
    /// buffered moves pending position updates
    /// </summary>
    public unsafe BmSDK.Engine.SavedMove SavedMoves
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SavedMove>(Ptr + 956); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 956); }
    }

    /// <summary>
    /// freed moves, available for buffering
    /// </summary>
    public unsafe BmSDK.Engine.SavedMove FreeMoves
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SavedMove>(Ptr + 960); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 960); }
    }

    /// <summary>
    /// PendingMove already processed on client - waiting to combine with next movement to reduce client to server bandwidth
    /// </summary>
    public unsafe BmSDK.Engine.SavedMove PendingMove
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SavedMove>(Ptr + 964); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 964); }
    }

    /// <summary>
    /// last acknowledged sent acceleration
    /// </summary>
    public unsafe ref System.Numerics.Vector3 LastAckedAccel
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 968);

    /// <summary>
    /// Timestamp on server of most recent servermove() processed for this playercontroller
    /// </summary>
    public unsafe float CurrentTimeStamp
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 980); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 980); }
    }

    /// <summary>
    /// Last time server updated client with a move correction or confirmation
    /// </summary>
    public unsafe float LastUpdateTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 984); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 984); }
    }

    /// <summary>
    /// Server clock time when last servermove was received
    /// </summary>
    public unsafe float ServerTimeStamp
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 988); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 988); }
    }

    /// <summary>
    /// Difference between server's clock and time of received servermoves - used for speedhack detection
    /// </summary>
    public unsafe float TimeMargin
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 992); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 992); }
    }

    /// <summary>
    /// Client timestamp of last time it sent a servermove() to the server. Used for holding off on sending movement updates to save bandwidth.
    /// </summary>
    public unsafe float ClientUpdateTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 996); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 996); }
    }

    /// <summary>
    /// Max time difference before detecting speedhack. . Calculated from GameInfo speedhack detection configurable settings.
    /// </summary>
    public unsafe float MaxTimeMargin
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1000); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1000); }
    }

    /// <summary>
    /// used to kick idlers
    /// </summary>
    public unsafe float LastActiveTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1004); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1004); }
    }

    /// <summary>
    /// Cap set by server on bandwidth from client to server in bytes/sec (only has impact if &gt;=2600)
    /// </summary>
    public unsafe int ClientCap
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1008); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1008); }
    }

    /// <summary>
    /// ping replication and netspeed adjustment based on ping
    /// </summary>
    public unsafe float DynamicPingThreshold
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1012); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1012); }
    }

    /// <summary>
    /// Client time when last ping update was sent to server.
    /// </summary>
    public unsafe float LastPingUpdate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1016); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1016); }
    }

    /// <summary>
    /// Last time possible speedhack was logged in server log.
    /// </summary>
    public unsafe float LastSpeedHackLog
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1020); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1020); }
    }

    public unsafe ref BmSDK.Engine.PlayerController.FClientAdjustment PendingAdjustment
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Engine.PlayerController.FClientAdjustment>(Ptr + 1024);

    public unsafe int GroundPitch
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1076); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1076); }
    }

    /// <summary>
    /// Object within playercontroller that manages "cheat" commands
    /// </summary>
    public unsafe BmSDK.Engine.CheatManager CheatManager
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.CheatManager>(Ptr + 1080); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1080); }
    }

    /// <summary>
    /// class of my CheatManager
    /// </summary>
    public unsafe BmSDK.Class CheatClass
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 1084); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1084); }
    }

    /// <summary>
    /// Object within playercontroller that manages player input.
    /// </summary>
    public unsafe BmSDK.Engine.PlayerInput PlayerInput
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.PlayerInput>(Ptr + 1088); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1088); }
    }

    /// <summary>
    /// class of my PlayerInput
    /// </summary>
    public unsafe BmSDK.Class InputClass
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 1092); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1092); }
    }

    public unsafe ref System.Numerics.Vector3 FailedPathStart
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 1096);

    public unsafe BmSDK.Engine.CylinderComponent CylinderComponent
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.CylinderComponent>(Ptr + 1108); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1108); }
    }

    public unsafe BmSDK.FString ForceFeedbackManagerClassName
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 1112); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1112); }
    }

    public unsafe BmSDK.Engine.ForceFeedbackManager ForceFeedbackManager
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ForceFeedbackManager>(Ptr + 1124); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1124); }
    }

    public unsafe BmSDK.TArray<BmSDK.Engine.Interaction> Interactions
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.Interaction>>(Ptr + 1128); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1128); }
    }

    /// <summary>
    /// List of players that are explicitly muted (outside of gameplay)
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.OnlineSubsystem.FUniqueNetId> VoiceMuteList
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.OnlineSubsystem.FUniqueNetId>>(Ptr + 1140); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1140); }
    }

    /// <summary>
    /// List of players muted via gameplay
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.OnlineSubsystem.FUniqueNetId> GameplayVoiceMuteList
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.OnlineSubsystem.FUniqueNetId>>(Ptr + 1152); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1152); }
    }

    /// <summary>
    /// The list of combined players to filter voice packets for
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.OnlineSubsystem.FUniqueNetId> VoicePacketFilter
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.OnlineSubsystem.FUniqueNetId>>(Ptr + 1164); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1164); }
    }

    /// <summary>
    /// List of net ids for peer connections relative to this player. If a player is missing a connected peer then voice packets are routed through server.
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.PlayerController.FConnectedPeerInfo> ConnectedPeers
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.PlayerController.FConnectedPeerInfo>>(Ptr + 1176); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1176); }
    }

    /// <summary>
    /// Sorted list of peers to be the next host. Client peers will determine if they are the new host by looking at this list.
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.OnlineSubsystem.FUniqueNetId> BestNextHostPeers
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.OnlineSubsystem.FUniqueNetId>>(Ptr + 1188); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1188); }
    }

    /// <summary>
    /// Holds the migrated session sent by the new host. Client peers will join this migrated session.
    /// </summary>
    public unsafe BmSDK.Engine.OnlineGameSearch MigratedSearchToJoin
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.OnlineGameSearch>(Ptr + 1200); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1200); }
    }

    /// <summary>
    /// Cached online subsystem variable
    /// </summary>
    public unsafe BmSDK.Engine.OnlineSubsystem OnlineSub
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.OnlineSubsystem>(Ptr + 1204); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1204); }
    }

    /// <summary>
    /// Cached online voice interface variable
    /// </summary>
    public unsafe BmSDK.Engine.OnlineVoiceInterface VoiceInterface
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.OnlineVoiceInterface>(Ptr + 1208); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1208); }
    }

    /// <summary>
    /// The data store that holds any online player data
    /// </summary>
    public unsafe BmSDK.Engine.UIDataStore_OnlinePlayerData OnlinePlayerData
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.UIDataStore_OnlinePlayerData>(Ptr + 1216); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1216); }
    }

    /// <summary>
    /// Maximum distance to search for interactable actors
    /// </summary>
    public unsafe float InteractDistance
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1220); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1220); }
    }

    /// <summary>
    /// Used to cache the session name to join until the timer fires
    /// </summary>
    public unsafe BmSDK.FName DelayedJoinSessionName
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 1224); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1224); }
    }

    public unsafe BmSDK.TArray<BmSDK.Engine.PlayerController.FInputMatchRequest> InputRequests
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.PlayerController.FInputMatchRequest>>(Ptr + 1232); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1232); }
    }

    public unsafe float LastBroadcastTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1244); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1244); }
    }

    public InlineArray<BmSDK.FString> LastBroadcastString => new(4, Ptr + 1248, 12, this);

    public unsafe BmSDK.FString LastBroadcastString_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 1248); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1248); }
    }
    public unsafe BmSDK.FString LastBroadcastString_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 1260); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1260); }
    }
    public unsafe BmSDK.FString LastBroadcastString_2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 1272); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1272); }
    }
    public unsafe BmSDK.FString LastBroadcastString_3
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 1284); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1284); }
    }

    /// <summary>
    /// list of names of levels the server is in the middle of sending us for a PrepareMapChange() call
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.FName> PendingMapChangeLevelNames
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FName>>(Ptr + 1296); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1296); }
    }

    public unsafe BmSDK.TArray<BmSDK.Engine.PlayerController.FDebugTextInfo> DebugTextList
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.PlayerController.FDebugTextInfo>>(Ptr + 1308); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1308); }
    }

    /// <summary>
    /// How fast spectator camera is allowed to move
    /// </summary>
    public unsafe float SpectatorCameraSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1320); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1320); }
    }

    /// <summary>
    /// this is set on the OLD PlayerController when performing a swap over a network connection so we know what connection we're waiting on acknowledgement from to finish destroying this PC (or when the connection is closed)
    /// <br/>See: GameInfo::SwapPlayerControllers()
    /// </summary>
    public unsafe BmSDK.Engine.NetConnection PendingSwapConnection
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.NetConnection>(Ptr + 1324); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1324); }
    }

    /// <summary>
    /// minimum time before can respawn after dying
    /// </summary>
    public unsafe float MinRespawnDelay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1328); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1328); }
    }

    /// <summary>
    /// component pooling for sounds played through PlaySound()/ClientHearSound()
    /// </summary>
    public unsafe int MaxConcurrentHearSounds
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1332); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1332); }
    }

    public unsafe BmSDK.TArray<BmSDK.Engine.AudioComponent> HearSoundActiveComponents
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.AudioComponent>>(Ptr + 1336); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1336); }
    }

    public unsafe BmSDK.TArray<BmSDK.Engine.AudioComponent> HearSoundPoolComponents
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.AudioComponent>>(Ptr + 1348); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1348); }
    }

    /// <summary>
    /// the actors which the camera shouldn't see - e.g. used to hide actors which the camera penetrates
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.Actor> HiddenActors
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.Actor>>(Ptr + 1360); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1360); }
    }

    public unsafe BmSDK.TArray<BmSDK.Engine.PlayerController.FAmbientSoundStruct> AmbientSoundStack
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.PlayerController.FAmbientSoundStruct>>(Ptr + 1372); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1372); }
    }

    public unsafe BmSDK.Engine.AudioComponent AmbCurrentSoundPtr
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AudioComponent>(Ptr + 1384); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1384); }
    }

    public unsafe BmSDK.Engine.AudioComponent AmbOtherSoundPtr
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AudioComponent>(Ptr + 1388); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1388); }
    }

    /// <summary>
    /// Used to make sure the client is kept synchronized when in a spectator state
    /// </summary>
    public unsafe float LastSpectatorStateSynchTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1392); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1392); }
    }

    public unsafe BmSDK.Engine.SeqAct_Latent ActiveDialogueOptions
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SeqAct_Latent>(Ptr + 1396); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1396); }
    }

    public unsafe System.IntPtr __CanUnpause__Delegate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 1400); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1400); }
    }

    public unsafe System.IntPtr __InputMatchDelegate__Delegate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 1412); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1412); }
    }
}
