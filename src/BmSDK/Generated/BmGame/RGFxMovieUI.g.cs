#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmGame;

/// <summary>
/// Class: RGFxMovieUI<br/>
/// (size = 660)
/// (flags = 134217874)
/// </summary>
public partial class RGFxMovieUI : BmSDK.BmGame.RGFxMovie, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RGFxMovieUI", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RGFxMovieUI.
    /// </summary>
    public static RGFxMovieUI DefaultObject => (RGFxMovieUI)StaticClass().DefaultObject;

    internal RGFxMovieUI() { }

    /// <summary>
    /// Constructs a new RGFxMovieUI
    /// </summary>
    public RGFxMovieUI(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, RGFxMovieUI Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RGFxMovieUI(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGFxMovieUI>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieUI>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGFxMovieUI>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieUI>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieUI>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieUI>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGFxMovieUI>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieUI>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_UpdateCharacterViewerDLCState;
    /// <summary>
    /// Function: UpdateCharacterViewerDLCState
    /// </summary>
    public unsafe virtual void UpdateCharacterViewerDLCState()
    {
        if (__fn_UpdateCharacterViewerDLCState?.IsValid != true) __fn_UpdateCharacterViewerDLCState = this.FindFunction("UpdateCharacterViewerDLCState", true);
        var funcManaged = __fn_UpdateCharacterViewerDLCState;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CreateNewBlankGame;
    /// <summary>
    /// Function: CreateNewBlankGame
    /// </summary>
    public unsafe virtual void CreateNewBlankGame()
    {
        if (__name_CreateNewBlankGame.Index == 0) __name_CreateNewBlankGame = new("CreateNewBlankGame");
        var funcManaged = this.FindFunction(__name_CreateNewBlankGame, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Game_Replay1stCatwoman;
    /// <summary>
    /// Function: Game_Replay1stCatwoman
    /// </summary>
    public unsafe virtual void Game_Replay1stCatwoman(BmSDK.FString CharacterName = default)
    {
        if (__fn_Game_Replay1stCatwoman?.IsValid != true) __fn_Game_Replay1stCatwoman = this.FindFunction("Game_Replay1stCatwoman", true);
        var funcManaged = __fn_Game_Replay1stCatwoman;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CharacterName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CheckCatwomanOffer;
    /// <summary>
    /// Function: CheckCatwomanOffer
    /// </summary>
    public unsafe virtual bool CheckCatwomanOffer()
    {
        if (__fn_CheckCatwomanOffer?.IsValid != true) __fn_CheckCatwomanOffer = this.FindFunction("CheckCatwomanOffer", true);
        var funcManaged = __fn_CheckCatwomanOffer;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_DLC_IsScanActive;
    /// <summary>
    /// Function: DLC_IsScanActive
    /// </summary>
    public unsafe virtual bool DLC_IsScanActive()
    {
        if (__fn_DLC_IsScanActive?.IsValid != true) __fn_DLC_IsScanActive = this.FindFunction("DLC_IsScanActive", true);
        var funcManaged = __fn_DLC_IsScanActive;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_DLC_RemoveScanNotifyComplete;
    /// <summary>
    /// Function: DLC_RemoveScanNotifyComplete
    /// </summary>
    public unsafe virtual void DLC_RemoveScanNotifyComplete()
    {
        if (__fn_DLC_RemoveScanNotifyComplete?.IsValid != true) __fn_DLC_RemoveScanNotifyComplete = this.FindFunction("DLC_RemoveScanNotifyComplete", true);
        var funcManaged = __fn_DLC_RemoveScanNotifyComplete;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DLC_AddScanNotifyComplete;
    /// <summary>
    /// Function: DLC_AddScanNotifyComplete
    /// </summary>
    public unsafe virtual void DLC_AddScanNotifyComplete()
    {
        if (__fn_DLC_AddScanNotifyComplete?.IsValid != true) __fn_DLC_AddScanNotifyComplete = this.FindFunction("DLC_AddScanNotifyComplete", true);
        var funcManaged = __fn_DLC_AddScanNotifyComplete;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_RefreshDLCEnumComplete;
    /// <summary>
    /// Function: RefreshDLCEnumComplete
    /// </summary>
    public unsafe virtual void RefreshDLCEnumComplete()
    {
        if (__name_RefreshDLCEnumComplete.Index == 0) __name_RefreshDLCEnumComplete = new("RefreshDLCEnumComplete");
        var funcManaged = this.FindFunction(__name_RefreshDLCEnumComplete, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetPlayerChosenSkinName;
    /// <summary>
    /// Function: SetPlayerChosenSkinName
    /// </summary>
    public unsafe virtual void SetPlayerChosenSkinName(BmSDK.FString ChosenSkinName)
    {
        if (__fn_SetPlayerChosenSkinName?.IsValid != true) __fn_SetPlayerChosenSkinName = this.FindFunction("SetPlayerChosenSkinName", true);
        var funcManaged = __fn_SetPlayerChosenSkinName;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ChosenSkinName, paramsPtr + 0);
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

    private static BmSDK.Function __fn_GetRetriesLeft;
    /// <summary>
    /// Function: GetRetriesLeft
    /// </summary>
    public unsafe virtual int GetRetriesLeft()
    {
        if (__fn_GetRetriesLeft?.IsValid != true) __fn_GetRetriesLeft = this.FindFunction("GetRetriesLeft", true);
        var funcManaged = __fn_GetRetriesLeft;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsCampaign;
    /// <summary>
    /// Function: IsCampaign
    /// </summary>
    public unsafe virtual bool IsCampaign()
    {
        if (__fn_IsCampaign?.IsValid != true) __fn_IsCampaign = this.FindFunction("IsCampaign", true);
        var funcManaged = __fn_IsCampaign;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_SendLeaderBoardToFlash;
    /// <summary>
    /// Function: SendLeaderBoardToFlash
    /// </summary>
    public unsafe virtual void SendLeaderBoardToFlash(int Total, BmSDK.TArray<int> FriendIndex, BmSDK.TArray<int> Ranks, BmSDK.TArray<BmSDK.FString> NickNames, BmSDK.TArray<int> Stars, BmSDK.TArray<float> Scores)
    {
        if (__name_SendLeaderBoardToFlash.Index == 0) __name_SendLeaderBoardToFlash = new("SendLeaderBoardToFlash");
        var funcManaged = this.FindFunction(__name_SendLeaderBoardToFlash, false);
        byte* paramsPtr = stackalloc byte[64];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Total, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FriendIndex, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Ranks, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NickNames, paramsPtr + 28);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Stars, paramsPtr + 40);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Scores, paramsPtr + 52);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetDeviceName;
    /// <summary>
    /// Function: SetDeviceName
    /// </summary>
    public unsafe virtual void SetDeviceName(BmSDK.FString DeviceName)
    {
        if (__fn_SetDeviceName?.IsValid != true) __fn_SetDeviceName = this.FindFunction("SetDeviceName", true);
        var funcManaged = __fn_SetDeviceName;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeviceName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetControlType;
    /// <summary>
    /// Function: SetControlType
    /// </summary>
    public unsafe virtual void SetControlType(bool bPlayer2, int Value)
    {
        if (__fn_SetControlType?.IsValid != true) __fn_SetControlType = this.FindFunction("SetControlType", true);
        var funcManaged = __fn_SetControlType;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Value, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetSixAxis;
    /// <summary>
    /// Function: SetSixAxis
    /// </summary>
    public unsafe virtual void SetSixAxis(bool bPlayer2, int Value)
    {
        if (__fn_SetSixAxis?.IsValid != true) __fn_SetSixAxis = this.FindFunction("SetSixAxis", true);
        var funcManaged = __fn_SetSixAxis;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Value, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetCameraAssist;
    /// <summary>
    /// Function: SetCameraAssist
    /// </summary>
    public unsafe virtual void SetCameraAssist(bool bPlayer2, int Value)
    {
        if (__fn_SetCameraAssist?.IsValid != true) __fn_SetCameraAssist = this.FindFunction("SetCameraAssist", true);
        var funcManaged = __fn_SetCameraAssist;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Value, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetVibration;
    /// <summary>
    /// Function: SetVibration
    /// </summary>
    public unsafe virtual void SetVibration(bool bPlayer2, int Value)
    {
        if (__fn_SetVibration?.IsValid != true) __fn_SetVibration = this.FindFunction("SetVibration", true);
        var funcManaged = __fn_SetVibration;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Value, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetInvertBatarang;
    /// <summary>
    /// Function: SetInvertBatarang
    /// </summary>
    public unsafe virtual void SetInvertBatarang(bool bPlayer2, int Value)
    {
        if (__fn_SetInvertBatarang?.IsValid != true) __fn_SetInvertBatarang = this.FindFunction("SetInvertBatarang", true);
        var funcManaged = __fn_SetInvertBatarang;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Value, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetInvertGlide;
    /// <summary>
    /// Function: SetInvertGlide
    /// </summary>
    public unsafe virtual void SetInvertGlide(bool bPlayer2, int Value)
    {
        if (__fn_SetInvertGlide?.IsValid != true) __fn_SetInvertGlide = this.FindFunction("SetInvertGlide", true);
        var funcManaged = __fn_SetInvertGlide;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Value, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetInvertRotation;
    /// <summary>
    /// Function: SetInvertRotation
    /// </summary>
    public unsafe virtual void SetInvertRotation(bool bPlayer2, int Value)
    {
        if (__fn_SetInvertRotation?.IsValid != true) __fn_SetInvertRotation = this.FindFunction("SetInvertRotation", true);
        var funcManaged = __fn_SetInvertRotation;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Value, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetInvertLook;
    /// <summary>
    /// Function: SetInvertLook
    /// </summary>
    public unsafe virtual void SetInvertLook(bool bPlayer2, int Value)
    {
        if (__fn_SetInvertLook?.IsValid != true) __fn_SetInvertLook = this.FindFunction("SetInvertLook", true);
        var funcManaged = __fn_SetInvertLook;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Value, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetIntensity3D;
    /// <summary>
    /// Function: SetIntensity3D
    /// </summary>
    public unsafe virtual void SetIntensity3D(bool bPlayer2, int Value)
    {
        if (__fn_SetIntensity3D?.IsValid != true) __fn_SetIntensity3D = this.FindFunction("SetIntensity3D", true);
        var funcManaged = __fn_SetIntensity3D;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Value, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetVolumeDialogue;
    /// <summary>
    /// Function: SetVolumeDialogue
    /// </summary>
    public unsafe virtual void SetVolumeDialogue(bool bPlayer2, int Value)
    {
        if (__fn_SetVolumeDialogue?.IsValid != true) __fn_SetVolumeDialogue = this.FindFunction("SetVolumeDialogue", true);
        var funcManaged = __fn_SetVolumeDialogue;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Value, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetVolumeMusic;
    /// <summary>
    /// Function: SetVolumeMusic
    /// </summary>
    public unsafe virtual void SetVolumeMusic(bool bPlayer2, int Value)
    {
        if (__fn_SetVolumeMusic?.IsValid != true) __fn_SetVolumeMusic = this.FindFunction("SetVolumeMusic", true);
        var funcManaged = __fn_SetVolumeMusic;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Value, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetVolumeSFX;
    /// <summary>
    /// Function: SetVolumeSFX
    /// </summary>
    public unsafe virtual void SetVolumeSFX(bool bPlayer2, int Value)
    {
        if (__fn_SetVolumeSFX?.IsValid != true) __fn_SetVolumeSFX = this.FindFunction("SetVolumeSFX", true);
        var funcManaged = __fn_SetVolumeSFX;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Value, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetGamma;
    /// <summary>
    /// Function: SetGamma
    /// </summary>
    public unsafe virtual void SetGamma(bool bPlayer2, int Value)
    {
        if (__fn_SetGamma?.IsValid != true) __fn_SetGamma = this.FindFunction("SetGamma", true);
        var funcManaged = __fn_SetGamma;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Value, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetEyeInversion3D;
    /// <summary>
    /// Function: SetEyeInversion3D
    /// </summary>
    public unsafe virtual void SetEyeInversion3D(bool bPlayer2, int Value)
    {
        if (__fn_SetEyeInversion3D?.IsValid != true) __fn_SetEyeInversion3D = this.FindFunction("SetEyeInversion3D", true);
        var funcManaged = __fn_SetEyeInversion3D;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Value, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetRender3D;
    /// <summary>
    /// Function: SetRender3D
    /// </summary>
    public unsafe virtual void SetRender3D(bool bPlayer2, int Value)
    {
        if (__fn_SetRender3D?.IsValid != true) __fn_SetRender3D = this.FindFunction("SetRender3D", true);
        var funcManaged = __fn_SetRender3D;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Value, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetPCControlsPage;
    /// <summary>
    /// Function: SetPCControlsPage
    /// </summary>
    public unsafe virtual void SetPCControlsPage(bool bPlayer2, int Value)
    {
        if (__fn_SetPCControlsPage?.IsValid != true) __fn_SetPCControlsPage = this.FindFunction("SetPCControlsPage", true);
        var funcManaged = __fn_SetPCControlsPage;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Value, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetHints;
    /// <summary>
    /// Function: SetHints
    /// </summary>
    public unsafe virtual void SetHints(bool bPlayer2, int Value)
    {
        if (__fn_SetHints?.IsValid != true) __fn_SetHints = this.FindFunction("SetHints", true);
        var funcManaged = __fn_SetHints;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Value, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetTutorial;
    /// <summary>
    /// Function: SetTutorial
    /// </summary>
    public unsafe virtual void SetTutorial(bool bPlayer2, int Value)
    {
        if (__fn_SetTutorial?.IsValid != true) __fn_SetTutorial = this.FindFunction("SetTutorial", true);
        var funcManaged = __fn_SetTutorial;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Value, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetSubtitles;
    /// <summary>
    /// Function: SetSubtitles
    /// </summary>
    public unsafe virtual void SetSubtitles(bool bPlayer2, int Value)
    {
        if (__fn_SetSubtitles?.IsValid != true) __fn_SetSubtitles = this.FindFunction("SetSubtitles", true);
        var funcManaged = __fn_SetSubtitles;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Value, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetDifficulty;
    /// <summary>
    /// Function: SetDifficulty
    /// </summary>
    public unsafe virtual void SetDifficulty(bool bPlayer2, int Value)
    {
        if (__fn_SetDifficulty?.IsValid != true) __fn_SetDifficulty = this.FindFunction("SetDifficulty", true);
        var funcManaged = __fn_SetDifficulty;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Value, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetControlType;
    /// <summary>
    /// Function: GetControlType
    /// </summary>
    public unsafe virtual int GetControlType(bool bPlayer2)
    {
        if (__fn_GetControlType?.IsValid != true) __fn_GetControlType = this.FindFunction("GetControlType", true);
        var funcManaged = __fn_GetControlType;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetSixAxis;
    /// <summary>
    /// Function: GetSixAxis
    /// </summary>
    public unsafe virtual int GetSixAxis(bool bPlayer2)
    {
        if (__fn_GetSixAxis?.IsValid != true) __fn_GetSixAxis = this.FindFunction("GetSixAxis", true);
        var funcManaged = __fn_GetSixAxis;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetCameraAssist;
    /// <summary>
    /// Function: GetCameraAssist
    /// </summary>
    public unsafe virtual int GetCameraAssist(bool bPlayer2)
    {
        if (__fn_GetCameraAssist?.IsValid != true) __fn_GetCameraAssist = this.FindFunction("GetCameraAssist", true);
        var funcManaged = __fn_GetCameraAssist;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetVibration;
    /// <summary>
    /// Function: GetVibration
    /// </summary>
    public unsafe virtual int GetVibration(bool bPlayer2)
    {
        if (__fn_GetVibration?.IsValid != true) __fn_GetVibration = this.FindFunction("GetVibration", true);
        var funcManaged = __fn_GetVibration;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetInvertBatarang;
    /// <summary>
    /// Function: GetInvertBatarang
    /// </summary>
    public unsafe virtual int GetInvertBatarang(bool bPlayer2)
    {
        if (__fn_GetInvertBatarang?.IsValid != true) __fn_GetInvertBatarang = this.FindFunction("GetInvertBatarang", true);
        var funcManaged = __fn_GetInvertBatarang;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetInvertGlide;
    /// <summary>
    /// Function: GetInvertGlide
    /// </summary>
    public unsafe virtual int GetInvertGlide(bool bPlayer2)
    {
        if (__fn_GetInvertGlide?.IsValid != true) __fn_GetInvertGlide = this.FindFunction("GetInvertGlide", true);
        var funcManaged = __fn_GetInvertGlide;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetInvertRotation;
    /// <summary>
    /// Function: GetInvertRotation
    /// </summary>
    public unsafe virtual int GetInvertRotation(bool bPlayer2)
    {
        if (__fn_GetInvertRotation?.IsValid != true) __fn_GetInvertRotation = this.FindFunction("GetInvertRotation", true);
        var funcManaged = __fn_GetInvertRotation;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetInvertLook;
    /// <summary>
    /// Function: GetInvertLook
    /// </summary>
    public unsafe virtual int GetInvertLook(bool bPlayer2)
    {
        if (__fn_GetInvertLook?.IsValid != true) __fn_GetInvertLook = this.FindFunction("GetInvertLook", true);
        var funcManaged = __fn_GetInvertLook;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetIntensity3D;
    /// <summary>
    /// Function: GetIntensity3D
    /// </summary>
    public unsafe virtual int GetIntensity3D(bool bPlayer2)
    {
        if (__fn_GetIntensity3D?.IsValid != true) __fn_GetIntensity3D = this.FindFunction("GetIntensity3D", true);
        var funcManaged = __fn_GetIntensity3D;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetVolumeDialogue;
    /// <summary>
    /// Function: GetVolumeDialogue
    /// </summary>
    public unsafe virtual int GetVolumeDialogue(bool bPlayer2)
    {
        if (__fn_GetVolumeDialogue?.IsValid != true) __fn_GetVolumeDialogue = this.FindFunction("GetVolumeDialogue", true);
        var funcManaged = __fn_GetVolumeDialogue;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetVolumeMusic;
    /// <summary>
    /// Function: GetVolumeMusic
    /// </summary>
    public unsafe virtual int GetVolumeMusic(bool bPlayer2)
    {
        if (__fn_GetVolumeMusic?.IsValid != true) __fn_GetVolumeMusic = this.FindFunction("GetVolumeMusic", true);
        var funcManaged = __fn_GetVolumeMusic;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetVolumeSFX;
    /// <summary>
    /// Function: GetVolumeSFX
    /// </summary>
    public unsafe virtual int GetVolumeSFX(bool bPlayer2)
    {
        if (__fn_GetVolumeSFX?.IsValid != true) __fn_GetVolumeSFX = this.FindFunction("GetVolumeSFX", true);
        var funcManaged = __fn_GetVolumeSFX;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetGamma;
    /// <summary>
    /// Function: GetGamma
    /// </summary>
    public unsafe virtual int GetGamma(bool bPlayer2)
    {
        if (__fn_GetGamma?.IsValid != true) __fn_GetGamma = this.FindFunction("GetGamma", true);
        var funcManaged = __fn_GetGamma;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetEyeInversion3D;
    /// <summary>
    /// Function: GetEyeInversion3D
    /// </summary>
    public unsafe virtual int GetEyeInversion3D(bool bPlayer2)
    {
        if (__fn_GetEyeInversion3D?.IsValid != true) __fn_GetEyeInversion3D = this.FindFunction("GetEyeInversion3D", true);
        var funcManaged = __fn_GetEyeInversion3D;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetRender3D;
    /// <summary>
    /// Function: GetRender3D
    /// </summary>
    public unsafe virtual int GetRender3D(bool bPlayer2)
    {
        if (__fn_GetRender3D?.IsValid != true) __fn_GetRender3D = this.FindFunction("GetRender3D", true);
        var funcManaged = __fn_GetRender3D;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetPCControlsPage;
    /// <summary>
    /// Function: GetPCControlsPage
    /// </summary>
    public unsafe virtual int GetPCControlsPage(bool bPlayer2)
    {
        if (__fn_GetPCControlsPage?.IsValid != true) __fn_GetPCControlsPage = this.FindFunction("GetPCControlsPage", true);
        var funcManaged = __fn_GetPCControlsPage;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetHints;
    /// <summary>
    /// Function: GetHints
    /// </summary>
    public unsafe virtual int GetHints(bool bPlayer2)
    {
        if (__fn_GetHints?.IsValid != true) __fn_GetHints = this.FindFunction("GetHints", true);
        var funcManaged = __fn_GetHints;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetTutorial;
    /// <summary>
    /// Function: GetTutorial
    /// </summary>
    public unsafe virtual int GetTutorial(bool bPlayer2)
    {
        if (__fn_GetTutorial?.IsValid != true) __fn_GetTutorial = this.FindFunction("GetTutorial", true);
        var funcManaged = __fn_GetTutorial;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetSubtitles;
    /// <summary>
    /// Function: GetSubtitles
    /// </summary>
    public unsafe virtual int GetSubtitles(bool bPlayer2)
    {
        if (__fn_GetSubtitles?.IsValid != true) __fn_GetSubtitles = this.FindFunction("GetSubtitles", true);
        var funcManaged = __fn_GetSubtitles;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetDifficulty;
    /// <summary>
    /// Function: GetDifficulty
    /// </summary>
    public unsafe virtual int GetDifficulty(bool bPlayer2)
    {
        if (__fn_GetDifficulty?.IsValid != true) __fn_GetDifficulty = this.FindFunction("GetDifficulty", true);
        var funcManaged = __fn_GetDifficulty;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetDefaultControlType;
    /// <summary>
    /// Function: GetDefaultControlType
    /// </summary>
    public unsafe virtual int GetDefaultControlType(bool bPlayer2)
    {
        if (__fn_GetDefaultControlType?.IsValid != true) __fn_GetDefaultControlType = this.FindFunction("GetDefaultControlType", true);
        var funcManaged = __fn_GetDefaultControlType;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetDefaultSixAxis;
    /// <summary>
    /// Function: GetDefaultSixAxis
    /// </summary>
    public unsafe virtual int GetDefaultSixAxis(bool bPlayer2)
    {
        if (__fn_GetDefaultSixAxis?.IsValid != true) __fn_GetDefaultSixAxis = this.FindFunction("GetDefaultSixAxis", true);
        var funcManaged = __fn_GetDefaultSixAxis;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetDefaultCameraAssist;
    /// <summary>
    /// Function: GetDefaultCameraAssist
    /// </summary>
    public unsafe virtual int GetDefaultCameraAssist(bool bPlayer2)
    {
        if (__fn_GetDefaultCameraAssist?.IsValid != true) __fn_GetDefaultCameraAssist = this.FindFunction("GetDefaultCameraAssist", true);
        var funcManaged = __fn_GetDefaultCameraAssist;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetDefaultVibration;
    /// <summary>
    /// Function: GetDefaultVibration
    /// </summary>
    public unsafe virtual int GetDefaultVibration(bool bPlayer2)
    {
        if (__fn_GetDefaultVibration?.IsValid != true) __fn_GetDefaultVibration = this.FindFunction("GetDefaultVibration", true);
        var funcManaged = __fn_GetDefaultVibration;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetDefaultInvertBatarang;
    /// <summary>
    /// Function: GetDefaultInvertBatarang
    /// </summary>
    public unsafe virtual int GetDefaultInvertBatarang(bool bPlayer2)
    {
        if (__fn_GetDefaultInvertBatarang?.IsValid != true) __fn_GetDefaultInvertBatarang = this.FindFunction("GetDefaultInvertBatarang", true);
        var funcManaged = __fn_GetDefaultInvertBatarang;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetDefaultInvertGlide;
    /// <summary>
    /// Function: GetDefaultInvertGlide
    /// </summary>
    public unsafe virtual int GetDefaultInvertGlide(bool bPlayer2)
    {
        if (__fn_GetDefaultInvertGlide?.IsValid != true) __fn_GetDefaultInvertGlide = this.FindFunction("GetDefaultInvertGlide", true);
        var funcManaged = __fn_GetDefaultInvertGlide;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetDefaultInvertRotation;
    /// <summary>
    /// Function: GetDefaultInvertRotation
    /// </summary>
    public unsafe virtual int GetDefaultInvertRotation(bool bPlayer2)
    {
        if (__fn_GetDefaultInvertRotation?.IsValid != true) __fn_GetDefaultInvertRotation = this.FindFunction("GetDefaultInvertRotation", true);
        var funcManaged = __fn_GetDefaultInvertRotation;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetDefaultInvertLook;
    /// <summary>
    /// Function: GetDefaultInvertLook
    /// </summary>
    public unsafe virtual int GetDefaultInvertLook(bool bPlayer2)
    {
        if (__fn_GetDefaultInvertLook?.IsValid != true) __fn_GetDefaultInvertLook = this.FindFunction("GetDefaultInvertLook", true);
        var funcManaged = __fn_GetDefaultInvertLook;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetDefaultIntensity3D;
    /// <summary>
    /// Function: GetDefaultIntensity3D
    /// </summary>
    public unsafe virtual int GetDefaultIntensity3D(bool bPlayer2)
    {
        if (__fn_GetDefaultIntensity3D?.IsValid != true) __fn_GetDefaultIntensity3D = this.FindFunction("GetDefaultIntensity3D", true);
        var funcManaged = __fn_GetDefaultIntensity3D;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetDefaultVolumeDialogue;
    /// <summary>
    /// Function: GetDefaultVolumeDialogue
    /// </summary>
    public unsafe virtual int GetDefaultVolumeDialogue(bool bPlayer2)
    {
        if (__fn_GetDefaultVolumeDialogue?.IsValid != true) __fn_GetDefaultVolumeDialogue = this.FindFunction("GetDefaultVolumeDialogue", true);
        var funcManaged = __fn_GetDefaultVolumeDialogue;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetDefaultVolumeMusic;
    /// <summary>
    /// Function: GetDefaultVolumeMusic
    /// </summary>
    public unsafe virtual int GetDefaultVolumeMusic(bool bPlayer2)
    {
        if (__fn_GetDefaultVolumeMusic?.IsValid != true) __fn_GetDefaultVolumeMusic = this.FindFunction("GetDefaultVolumeMusic", true);
        var funcManaged = __fn_GetDefaultVolumeMusic;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetDefaultVolumeSFX;
    /// <summary>
    /// Function: GetDefaultVolumeSFX
    /// </summary>
    public unsafe virtual int GetDefaultVolumeSFX(bool bPlayer2)
    {
        if (__fn_GetDefaultVolumeSFX?.IsValid != true) __fn_GetDefaultVolumeSFX = this.FindFunction("GetDefaultVolumeSFX", true);
        var funcManaged = __fn_GetDefaultVolumeSFX;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetDefaultGamma;
    /// <summary>
    /// Function: GetDefaultGamma
    /// </summary>
    public unsafe virtual int GetDefaultGamma(bool bPlayer2)
    {
        if (__fn_GetDefaultGamma?.IsValid != true) __fn_GetDefaultGamma = this.FindFunction("GetDefaultGamma", true);
        var funcManaged = __fn_GetDefaultGamma;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetDefaultEyeInversion3D;
    /// <summary>
    /// Function: GetDefaultEyeInversion3D
    /// </summary>
    public unsafe virtual int GetDefaultEyeInversion3D(bool bPlayer2)
    {
        if (__fn_GetDefaultEyeInversion3D?.IsValid != true) __fn_GetDefaultEyeInversion3D = this.FindFunction("GetDefaultEyeInversion3D", true);
        var funcManaged = __fn_GetDefaultEyeInversion3D;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetDefaultRender3D;
    /// <summary>
    /// Function: GetDefaultRender3D
    /// </summary>
    public unsafe virtual int GetDefaultRender3D(bool bPlayer2)
    {
        if (__fn_GetDefaultRender3D?.IsValid != true) __fn_GetDefaultRender3D = this.FindFunction("GetDefaultRender3D", true);
        var funcManaged = __fn_GetDefaultRender3D;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetDefaultPCControlsPage;
    /// <summary>
    /// Function: GetDefaultPCControlsPage
    /// </summary>
    public unsafe virtual int GetDefaultPCControlsPage(bool bPlayer2)
    {
        if (__fn_GetDefaultPCControlsPage?.IsValid != true) __fn_GetDefaultPCControlsPage = this.FindFunction("GetDefaultPCControlsPage", true);
        var funcManaged = __fn_GetDefaultPCControlsPage;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetDefaultHints;
    /// <summary>
    /// Function: GetDefaultHints
    /// </summary>
    public unsafe virtual int GetDefaultHints(bool bPlayer2)
    {
        if (__fn_GetDefaultHints?.IsValid != true) __fn_GetDefaultHints = this.FindFunction("GetDefaultHints", true);
        var funcManaged = __fn_GetDefaultHints;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetDefaultTutorial;
    /// <summary>
    /// Function: GetDefaultTutorial
    /// </summary>
    public unsafe virtual int GetDefaultTutorial(bool bPlayer2)
    {
        if (__fn_GetDefaultTutorial?.IsValid != true) __fn_GetDefaultTutorial = this.FindFunction("GetDefaultTutorial", true);
        var funcManaged = __fn_GetDefaultTutorial;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetDefaultSubtitles;
    /// <summary>
    /// Function: GetDefaultSubtitles
    /// </summary>
    public unsafe virtual int GetDefaultSubtitles(bool bPlayer2)
    {
        if (__fn_GetDefaultSubtitles?.IsValid != true) __fn_GetDefaultSubtitles = this.FindFunction("GetDefaultSubtitles", true);
        var funcManaged = __fn_GetDefaultSubtitles;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetDefaultDifficulty;
    /// <summary>
    /// Function: GetDefaultDifficulty
    /// </summary>
    public unsafe virtual int GetDefaultDifficulty(bool bPlayer2)
    {
        if (__fn_GetDefaultDifficulty?.IsValid != true) __fn_GetDefaultDifficulty = this.FindFunction("GetDefaultDifficulty", true);
        var funcManaged = __fn_GetDefaultDifficulty;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayer2, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetSaveGameInfoArray;
    /// <summary>
    /// Function: GetSaveGameInfoArray
    /// </summary>
    public unsafe virtual void GetSaveGameInfoArray(int Id, out BmSDK.TArray<BmSDK.FString> OutSaveInfo)
    {
        if (__fn_GetSaveGameInfoArray?.IsValid != true) __fn_GetSaveGameInfoArray = this.FindFunction("GetSaveGameInfoArray", true);
        var funcManaged = __fn_GetSaveGameInfoArray;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Id, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        OutSaveInfo = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FString>>(paramsPtr + 4);
        return;
    }

    private static BmSDK.Function __fn_SetPrompts;
    /// <summary>
    /// Function: SetPrompts
    /// </summary>
    public unsafe virtual void SetPrompts(BmSDK.BmGame.RGFxMovieUI.UIPromptType PromptType = default)
    {
        if (__fn_SetPrompts?.IsValid != true) __fn_SetPrompts = this.FindFunction("SetPrompts", true);
        var funcManaged = __fn_SetPrompts;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PromptType, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetPlatformStr;
    /// <summary>
    /// Function: GetPlatformStr
    /// </summary>
    public unsafe virtual BmSDK.FString GetPlatformStr()
    {
        if (__fn_GetPlatformStr?.IsValid != true) __fn_GetPlatformStr = this.FindFunction("GetPlatformStr", true);
        var funcManaged = __fn_GetPlatformStr;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_SetupScreenPrompts;
    /// <summary>
    /// Function: SetupScreenPrompts
    /// </summary>
    public unsafe virtual void SetupScreenPrompts()
    {
        if (__name_SetupScreenPrompts.Index == 0) __name_SetupScreenPrompts = new("SetupScreenPrompts");
        var funcManaged = this.FindFunction(__name_SetupScreenPrompts, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnEvent;
    /// <summary>
    /// Function: OnEvent
    /// </summary>
    public unsafe virtual void OnEvent(BmSDK.BmGame.RGFxMovieUI.UIEVENT_ActionType ActionType)
    {
        if (__fn_OnEvent?.IsValid != true) __fn_OnEvent = this.FindFunction("OnEvent", true);
        var funcManaged = __fn_OnEvent;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ActionType, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnLoginLost;
    /// <summary>
    /// Function: OnLoginLost
    /// </summary>
    public unsafe virtual void OnLoginLost()
    {
        if (__fn_OnLoginLost?.IsValid != true) __fn_OnLoginLost = this.FindFunction("OnLoginLost", true);
        var funcManaged = __fn_OnLoginLost;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnAltF4;
    /// <summary>
    /// Function: OnAltF4
    /// </summary>
    public unsafe virtual void OnAltF4()
    {
        if (__fn_OnAltF4?.IsValid != true) __fn_OnAltF4 = this.FindFunction("OnAltF4", true);
        var funcManaged = __fn_OnAltF4;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnBackCustom;
    /// <summary>
    /// Function: OnBackCustom
    /// </summary>
    public unsafe virtual void OnBackCustom()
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
    public unsafe virtual void OnBack()
    {
        if (__name_OnBack.Index == 0) __name_OnBack = new("OnBack");
        var funcManaged = this.FindFunction(__name_OnBack, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnLostFocus;
    /// <summary>
    /// Function: OnLostFocus
    /// </summary>
    public unsafe virtual void OnLostFocus(int Id)
    {
        if (__name_OnLostFocus.Index == 0) __name_OnLostFocus = new("OnLostFocus");
        var funcManaged = this.FindFunction(__name_OnLostFocus, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Id, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnFocus;
    /// <summary>
    /// Function: OnFocus
    /// </summary>
    public unsafe virtual void OnFocus(int Id)
    {
        if (__name_OnFocus.Index == 0) __name_OnFocus = new("OnFocus");
        var funcManaged = this.FindFunction(__name_OnFocus, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Id, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnClosed;
    /// <summary>
    /// Function: OnClosed
    /// </summary>
    public unsafe virtual void OnClosed()
    {
        if (__name_OnClosed.Index == 0) __name_OnClosed = new("OnClosed");
        var funcManaged = this.FindFunction(__name_OnClosed, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnClicked;
    /// <summary>
    /// Function: OnClicked
    /// </summary>
    public unsafe virtual void OnClicked(int Id)
    {
        if (__name_OnClicked.Index == 0) __name_OnClicked = new("OnClicked");
        var funcManaged = this.FindFunction(__name_OnClicked, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Id, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnTick;
    /// <summary>
    /// Function: OnTick
    /// </summary>
    public unsafe virtual void OnTick()
    {
        if (__name_OnTick.Index == 0) __name_OnTick = new("OnTick");
        var funcManaged = this.FindFunction(__name_OnTick, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_TransitionForwards;
    /// <summary>
    /// Function: TransitionForwards
    /// </summary>
    public unsafe virtual void TransitionForwards(BmSDK.FString EventName, bool bClose)
    {
        if (__name_TransitionForwards.Index == 0) __name_TransitionForwards = new("TransitionForwards");
        var funcManaged = this.FindFunction(__name_TransitionForwards, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(EventName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bClose, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TransitionBack;
    /// <summary>
    /// Function: TransitionBack
    /// </summary>
    public unsafe virtual void TransitionBack(BmSDK.FString EventName, bool bSilent = default)
    {
        if (__fn_TransitionBack?.IsValid != true) __fn_TransitionBack = this.FindFunction("TransitionBack", true);
        var funcManaged = __fn_TransitionBack;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(EventName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bSilent, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CloseScreen;
    /// <summary>
    /// Function: CloseScreen
    /// </summary>
    public unsafe virtual void CloseScreen()
    {
        if (__name_CloseScreen.Index == 0) __name_CloseScreen = new("CloseScreen");
        var funcManaged = this.FindFunction(__name_CloseScreen, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsInputBlocked;
    /// <summary>
    /// Function: IsInputBlocked
    /// </summary>
    public unsafe virtual bool IsInputBlocked()
    {
        if (__fn_IsInputBlocked?.IsValid != true) __fn_IsInputBlocked = this.FindFunction("IsInputBlocked", true);
        var funcManaged = __fn_IsInputBlocked;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_SetMouseCursorEnabled;
    /// <summary>
    /// Function: SetMouseCursorEnabled
    /// </summary>
    public unsafe virtual void SetMouseCursorEnabled(bool is_enabled)
    {
        if (__fn_SetMouseCursorEnabled?.IsValid != true) __fn_SetMouseCursorEnabled = this.FindFunction("SetMouseCursorEnabled", true);
        var funcManaged = __fn_SetMouseCursorEnabled;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(is_enabled, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_BlockInput;
    /// <summary>
    /// Function: BlockInput
    /// </summary>
    public unsafe virtual void BlockInput(bool bBlocked)
    {
        if (__fn_BlockInput?.IsValid != true) __fn_BlockInput = this.FindFunction("BlockInput", true);
        var funcManaged = __fn_BlockInput;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bBlocked, paramsPtr + 0);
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

    private static BmSDK.FName __name_SpecialInit;
    /// <summary>
    /// Function: SpecialInit
    /// </summary>
    public unsafe virtual bool SpecialInit(BmSDK.BmGame.RPlayerController PC)
    {
        if (__name_SpecialInit.Index == 0) __name_SpecialInit = new("SpecialInit");
        var funcManaged = this.FindFunction(__name_SpecialInit, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PC, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_SaveCurrentMenu;
    /// <summary>
    /// Function: SaveCurrentMenu
    /// </summary>
    public unsafe virtual void SaveCurrentMenu(BmSDK.FString MenuName)
    {
        if (__name_SaveCurrentMenu.Index == 0) __name_SaveCurrentMenu = new("SaveCurrentMenu");
        var funcManaged = this.FindFunction(__name_SaveCurrentMenu, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MenuName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RequestMenuData;
    /// <summary>
    /// Function: RequestMenuData
    /// </summary>
    public unsafe virtual int RequestMenuData(BmSDK.FString TargetBasePath)
    {
        if (__fn_RequestMenuData?.IsValid != true) __fn_RequestMenuData = this.FindFunction("RequestMenuData", true);
        var funcManaged = __fn_RequestMenuData;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TargetBasePath, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 12);
    }

    private static BmSDK.FName __name_GetGridButtonContext;
    /// <summary>
    /// Function: GetGridButtonContext
    /// </summary>
    public unsafe virtual BmSDK.FString GetGridButtonContext(int ButtonId)
    {
        if (__name_GetGridButtonContext.Index == 0) __name_GetGridButtonContext = new("GetGridButtonContext");
        var funcManaged = this.FindFunction(__name_GetGridButtonContext, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ButtonId, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_IsCatwomanAvailable;
    /// <summary>
    /// Function: IsCatwomanAvailable
    /// </summary>
    public unsafe virtual bool IsCatwomanAvailable()
    {
        if (__fn_IsCatwomanAvailable?.IsValid != true) __fn_IsCatwomanAvailable = this.FindFunction("IsCatwomanAvailable", true);
        var funcManaged = __fn_IsCatwomanAvailable;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsNewGamePlusStarted;
    /// <summary>
    /// Function: IsNewGamePlusStarted
    /// </summary>
    public unsafe virtual bool IsNewGamePlusStarted()
    {
        if (__fn_IsNewGamePlusStarted?.IsValid != true) __fn_IsNewGamePlusStarted = this.FindFunction("IsNewGamePlusStarted", true);
        var funcManaged = __fn_IsNewGamePlusStarted;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsNewGamePlusUnlocked;
    /// <summary>
    /// Function: IsNewGamePlusUnlocked
    /// </summary>
    public unsafe virtual bool IsNewGamePlusUnlocked()
    {
        if (__fn_IsNewGamePlusUnlocked?.IsValid != true) __fn_IsNewGamePlusUnlocked = this.FindFunction("IsNewGamePlusUnlocked", true);
        var funcManaged = __fn_IsNewGamePlusUnlocked;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_CountCharacters;
    /// <summary>
    /// Function: CountCharacters
    /// </summary>
    public unsafe virtual int CountCharacters(BmSDK.FString CharacterWanted)
    {
        if (__fn_CountCharacters?.IsValid != true) __fn_CountCharacters = this.FindFunction("CountCharacters", true);
        var funcManaged = __fn_CountCharacters;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CharacterWanted, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_EndRow;
    /// <summary>
    /// Function: EndRow
    /// </summary>
    public unsafe virtual void EndRow()
    {
        if (__fn_EndRow?.IsValid != true) __fn_EndRow = this.FindFunction("EndRow", true);
        var funcManaged = __fn_EndRow;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AddGridItem;
    /// <summary>
    /// Function: AddGridItem
    /// </summary>
    public unsafe virtual void AddGridItem(int inID, BmSDK.FString inItemName, BmSDK.FString inPackageName, BmSDK.FString inDisplayNameRef, bool inPlatformSpecific, bool inLocked, bool inNew = default)
    {
        if (__fn_AddGridItem?.IsValid != true) __fn_AddGridItem = this.FindFunction("AddGridItem", true);
        var funcManaged = __fn_AddGridItem;
        byte* paramsPtr = stackalloc byte[56];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(inID, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(inItemName, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(inPackageName, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(inDisplayNameRef, paramsPtr + 28);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(inPlatformSpecific, paramsPtr + 40);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(inLocked, paramsPtr + 44);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(inNew, paramsPtr + 48);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StoreButtonId;
    /// <summary>
    /// Function: StoreButtonId
    /// </summary>
    public unsafe virtual void StoreButtonId(int ButtonId)
    {
        if (__fn_StoreButtonId?.IsValid != true) __fn_StoreButtonId = this.FindFunction("StoreButtonId", true);
        var funcManaged = __fn_StoreButtonId;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ButtonId, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ShowWBIDOnMainMenu;
    /// <summary>
    /// Function: ShowWBIDOnMainMenu
    /// </summary>
    public unsafe virtual bool ShowWBIDOnMainMenu()
    {
        if (__name_ShowWBIDOnMainMenu.Index == 0) __name_ShowWBIDOnMainMenu = new("ShowWBIDOnMainMenu");
        var funcManaged = this.FindFunction(__name_ShowWBIDOnMainMenu, false);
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

    private static BmSDK.Function __fn_ClearMenuState;
    /// <summary>
    /// Function: ClearMenuState
    /// </summary>
    public unsafe virtual void ClearMenuState(BmSDK.FString StorageName)
    {
        if (__fn_ClearMenuState?.IsValid != true) __fn_ClearMenuState = this.FindFunction("ClearMenuState", true);
        var funcManaged = __fn_ClearMenuState;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StorageName, paramsPtr + 0);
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

    private static BmSDK.Function __fn_RestoreMenuState;
    /// <summary>
    /// Function: RestoreMenuState
    /// </summary>
    public unsafe virtual void RestoreMenuState(BmSDK.FString StorageName)
    {
        if (__fn_RestoreMenuState?.IsValid != true) __fn_RestoreMenuState = this.FindFunction("RestoreMenuState", true);
        var funcManaged = __fn_RestoreMenuState;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StorageName, paramsPtr + 0);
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

    private static BmSDK.Function __fn_SaveMenuState;
    /// <summary>
    /// Function: SaveMenuState
    /// </summary>
    public unsafe virtual void SaveMenuState(BmSDK.FString StorageName)
    {
        if (__fn_SaveMenuState?.IsValid != true) __fn_SaveMenuState = this.FindFunction("SaveMenuState", true);
        var funcManaged = __fn_SaveMenuState;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StorageName, paramsPtr + 0);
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

    private static BmSDK.Function __fn_ClearAllMenuStates;
    /// <summary>
    /// Function: ClearAllMenuStates
    /// </summary>
    public unsafe virtual void ClearAllMenuStates()
    {
        if (__fn_ClearAllMenuStates?.IsValid != true) __fn_ClearAllMenuStates = this.FindFunction("ClearAllMenuStates", true);
        var funcManaged = __fn_ClearAllMenuStates;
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

    private static BmSDK.Function __fn_CancelLoadControllerImagePackageSF;
    /// <summary>
    /// Function: CancelLoadControllerImagePackageSF
    /// </summary>
    public unsafe virtual void CancelLoadControllerImagePackageSF()
    {
        if (__fn_CancelLoadControllerImagePackageSF?.IsValid != true) __fn_CancelLoadControllerImagePackageSF = this.FindFunction("CancelLoadControllerImagePackageSF", true);
        var funcManaged = __fn_CancelLoadControllerImagePackageSF;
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

    private static BmSDK.Function __fn_LoadControllerImagePackageSF;
    /// <summary>
    /// Function: LoadControllerImagePackageSF
    /// </summary>
    public unsafe virtual void LoadControllerImagePackageSF()
    {
        if (__fn_LoadControllerImagePackageSF?.IsValid != true) __fn_LoadControllerImagePackageSF = this.FindFunction("LoadControllerImagePackageSF", true);
        var funcManaged = __fn_LoadControllerImagePackageSF;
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

    private static BmSDK.FName __name_ControllerImageLoaded_CB;
    /// <summary>
    /// Function: ControllerImageLoaded_CB
    /// </summary>
    public unsafe virtual void ControllerImageLoaded_CB()
    {
        if (__name_ControllerImageLoaded_CB.Index == 0) __name_ControllerImageLoaded_CB = new("ControllerImageLoaded_CB");
        var funcManaged = this.FindFunction(__name_ControllerImageLoaded_CB, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SimpleLoadPackage;
    /// <summary>
    /// Function: SimpleLoadPackage
    /// </summary>
    public unsafe virtual void SimpleLoadPackage(BmSDK.FString SwfRef)
    {
        if (__fn_SimpleLoadPackage?.IsValid != true) __fn_SimpleLoadPackage = this.FindFunction("SimpleLoadPackage", true);
        var funcManaged = __fn_SimpleLoadPackage;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SwfRef, paramsPtr + 0);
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
    /// StructProperty: MenuIndex
    /// </summary>
    public unsafe ref BmSDK.BmGame.RGFxMovieUI.FMenuState MenuIndex
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RGFxMovieUI.FMenuState>(Ptr + 496);

    /// <summary>
    /// StrProperty: IconSetPackage
    /// </summary>
    public unsafe BmSDK.FString IconSetPackage
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 512); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 512); }
    }

    /// <summary>
    /// StrProperty: NameBaseRef
    /// </summary>
    public unsafe BmSDK.FString NameBaseRef
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 524); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 524); }
    }

    /// <summary>
    /// IntProperty: SavedButtonId
    /// </summary>
    public unsafe int SavedButtonId
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 536); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 536); }
    }

    /// <summary>
    /// IntProperty: rowCounter
    /// </summary>
    public unsafe int rowCounter
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 540); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 540); }
    }

    /// <summary>
    /// IntProperty: rowsUsed
    /// </summary>
    public unsafe int rowsUsed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 544); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 544); }
    }

    /// <summary>
    /// IntProperty: ButtonsX
    /// </summary>
    public unsafe int ButtonsX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 548); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 548); }
    }

    /// <summary>
    /// IntProperty: ButtonsY
    /// </summary>
    public unsafe int ButtonsY
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 552); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 552); }
    }

    /// <summary>
    /// ArrayProperty: ButtonIds
    /// </summary>
    public unsafe BmSDK.TArray<int> ButtonIds
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<int>>(Ptr + 556); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 556); }
    }

    /// <summary>
    /// ArrayProperty: ButtonStates
    /// </summary>
    public unsafe BmSDK.TArray<int> ButtonStates
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<int>>(Ptr + 568); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 568); }
    }

    /// <summary>
    /// ArrayProperty: ButtonIconNames
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.FString> ButtonIconNames
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FString>>(Ptr + 580); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 580); }
    }

    /// <summary>
    /// ArrayProperty: ButtonIconPkgNames
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.FString> ButtonIconPkgNames
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FString>>(Ptr + 592); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 592); }
    }

    /// <summary>
    /// ArrayProperty: ButtonStringRefs
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.FString> ButtonStringRefs
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FString>>(Ptr + 604); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 604); }
    }

    /// <summary>
    /// StrProperty: MovieName
    /// </summary>
    public unsafe BmSDK.FString MovieName
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 616); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 616); }
    }

    /// <summary>
    /// StrProperty: OnBackCmd
    /// </summary>
    public unsafe BmSDK.FString OnBackCmd
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 628); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 628); }
    }

    /// <summary>
    /// BoolProperty: bInputBlocked
    /// </summary>
    public unsafe bool bInputBlocked
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 640) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 640); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 640); }
    }

    /// <summary>
    /// BoolProperty: bNoMenuSave
    /// </summary>
    public unsafe bool bNoMenuSave
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 640) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 640); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 640); }
    }

    /// <summary>
    /// BoolProperty: bInTransition
    /// </summary>
    public unsafe bool bInTransition
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 640) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 640); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 640); }
    }

    /// <summary>
    /// ObjectProperty: ControllerImageRef
    /// </summary>
    public unsafe BmSDK.GFxUI.SwfMovie ControllerImageRef
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.GFxUI.SwfMovie>(Ptr + 644); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 644); }
    }

    /// <summary>
    /// ArrayProperty: SwfRefs
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.GFxUI.SwfMovie> SwfRefs
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.GFxUI.SwfMovie>>(Ptr + 648); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 648); }
    }

    /// <summary>
    /// Struct: FMenuState
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 16)]
    public partial record struct FMenuState
    {
        /// <summary>
        /// IntProperty: ActiveColumn
        /// </summary>
        public unsafe int ActiveColumn
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        /// <summary>
        /// ArrayProperty: ActiveColumnIndexs
        /// </summary>
        public unsafe BmSDK.TArray<int> ActiveColumnIndexs
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<int>>(Ptr + 4); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4); }; }
        }
    }

    /// <summary>
    /// Enum: UIEVENT_ActionType
    /// </summary>
    public enum UIEVENT_ActionType : byte
    {
        UIEVENT_AT_Forward = 0,
        UIEVENT_AT_Back = 1,
        UIEVENT_AT_MAX = 2,
    }

    /// <summary>
    /// Enum: UIPromptType
    /// </summary>
    public enum UIPromptType : byte
    {
        UIPT_None = 0,
        UIPT_MenuA = 1,
        UIPT_MenuB = 2,
        UIPT_MenuAB = 3,
        UIPT_MenuABY = 4,
        UIPT_MainABY = 5,
        UIPT_MainAY = 6,
        UIPT_MenuB_UD = 7,
        UIPT_OptionABY = 8,
        UIPT_OptionBY = 9,
        UIPT_OptionAB = 10,
        UIPT_SlotsABDel = 11,
        UIPT_LobbyMapLocal = 12,
        UIPT_LobbyMap = 13,
        UIPT_MapInterrogate = 14,
        UIPT_LobbyCharacterLocal = 15,
        UIPT_LobbyCharacter = 16,
        UIPT_LobbyLeaderboard = 17,
        UIPT_MapSelectRanked = 18,
        UIPT_MapSelectCustom = 19,
        UIPT_MapSelectCampaign = 20,
        UIPT_MapCampaignInfo = 21,
        UIPT_MapLeaderboard = 22,
        UIPT_MapLeaderboard_NoY = 23,
        UIPT_MAX = 24,
    }
}
