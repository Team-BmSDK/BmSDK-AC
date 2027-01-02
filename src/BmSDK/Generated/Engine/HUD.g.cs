namespace BmSDK.Engine;

/// <summary>
/// Superclass of the heads-up display.
/// </summary>
public partial class HUD : BmSDK.Engine.Actor, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "Engine.HUD", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as HUD.
    /// </summary>
    public static HUD DefaultObject => (HUD)StaticClass().DefaultObject;

    internal HUD() { }

    /// <summary>
    /// Constructs a new HUD
    /// </summary>
    public HUD(System.Numerics.Vector3 Location = default, BmSDK.Rotator Rotation = default, BmSDK.Engine.Actor Template = null, BmSDK.GameObject Owner = null, BmSDK.GameObject Instigator = null, BmSDK.Engine.Level Level = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => BmSDK.Framework.Game.SpawnActorInternal(StaticClass(), default, Location, Rotation, Template, Owner, Instigator, Level)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected HUD(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<HUD>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<HUD>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<HUD>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<HUD>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<HUD>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<HUD>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<HUD>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<HUD>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_PlayerOwnerDied;
    /// <summary>
    /// Called when the player owner has died.
    /// </summary>
    public unsafe virtual void PlayerOwnerDied()
    {
        if (__name_PlayerOwnerDied.Index == 0) __name_PlayerOwnerDied = new("PlayerOwnerDied");
        var funcManaged = this.FindFunction(__name_PlayerOwnerDied, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetFontSizeIndex;
    public unsafe static BmSDK.Engine.Font GetFontSizeIndex(int FontSize)
    {
        if (__fn_GetFontSizeIndex?.IsValid != true) __fn_GetFontSizeIndex = StaticClass().DefaultObject.FindFunction("GetFontSizeIndex", true);
        var funcManaged = __fn_GetFontSizeIndex;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FontSize, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(StaticClass().DefaultObject.Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Font>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_DrawText;
    public unsafe virtual void DrawText(BmSDK.FString Text, System.Numerics.Vector2 Position, BmSDK.Engine.Font TextFont, System.Numerics.Vector2 FontScale, BmSDK.GameObject.FColor TextColor)
    {
        if (__fn_DrawText?.IsValid != true) __fn_DrawText = this.FindFunction("DrawText", true);
        var funcManaged = __fn_DrawText;
        byte* paramsPtr = stackalloc byte[44];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Text, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Position, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TextFont, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FontScale, paramsPtr + 24);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TextColor, paramsPtr + 32);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DisplayKismetMessages;
    public unsafe virtual void DisplayKismetMessages()
    {
        if (__fn_DisplayKismetMessages?.IsValid != true) __fn_DisplayKismetMessages = this.FindFunction("DisplayKismetMessages", true);
        var funcManaged = __fn_DisplayKismetMessages;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DisplayLocalMessages;
    public unsafe virtual void DisplayLocalMessages()
    {
        if (__fn_DisplayLocalMessages?.IsValid != true) __fn_DisplayLocalMessages = this.FindFunction("DisplayLocalMessages", true);
        var funcManaged = __fn_DisplayLocalMessages;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DrawMessageText;
    public unsafe virtual void DrawMessageText(BmSDK.Engine.HUD.FHudLocalizedMessage LocalMessage, float ScreenX, float ScreenY)
    {
        if (__fn_DrawMessageText?.IsValid != true) __fn_DrawMessageText = this.FindFunction("DrawMessageText", true);
        var funcManaged = __fn_DrawMessageText;
        byte* paramsPtr = stackalloc byte[112];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LocalMessage, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ScreenX, paramsPtr + 64);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ScreenY, paramsPtr + 68);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DrawMessage;
    public unsafe virtual void DrawMessage(int I, float PosY, out float DX, out float DY)
    {
        if (__fn_DrawMessage?.IsValid != true) __fn_DrawMessage = this.FindFunction("DrawMessage", true);
        var funcManaged = __fn_DrawMessage;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(I, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PosY, paramsPtr + 4);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out DX);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DX, paramsPtr + 8);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out DY);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DY, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        DX = BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 8);
        DY = BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 12);
        return;
    }

    private static BmSDK.Function __fn_GetScreenCoords;
    public unsafe virtual void GetScreenCoords(float PosY, out float ScreenX, out float ScreenY, out BmSDK.Engine.HUD.FHudLocalizedMessage InMessage)
    {
        if (__fn_GetScreenCoords?.IsValid != true) __fn_GetScreenCoords = this.FindFunction("GetScreenCoords", true);
        var funcManaged = __fn_GetScreenCoords;
        byte* paramsPtr = stackalloc byte[76];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PosY, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out ScreenX);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ScreenX, paramsPtr + 4);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out ScreenY);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ScreenY, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        ScreenX = BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 4);
        ScreenY = BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 8);
        InMessage = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.HUD.FHudLocalizedMessage>(paramsPtr + 12);
        return;
    }

    private static BmSDK.Function __fn_AddLocalizedMessage;
    /// <summary>
    /// Add the actual message to the array. Made easier to tweak in a subclass
    /// </summary>
    /// <param name="Index">
    /// The index in to the LocalMessages array to place it.
    /// </param>
    /// <param name="InMessageClass">
    /// Class of the message
    /// </param>
    /// <param name="Switch">
    /// The message switch
    /// </param>
    /// <param name="Position">
    /// Where on the screen is the message
    /// </param>
    /// <param name="Lifetime">
    /// How long does this message live
    /// </param>
    /// <param name="FontSize">
    /// How big is the message
    /// </param>
    /// <param name="DrawColor">
    /// The Color of the message
    /// </param>
    public unsafe virtual void AddLocalizedMessage(int Index, BmSDK.Class InMessageClass, BmSDK.FString CriticalString, int Switch, float Position, float Lifetime, int FontSize, BmSDK.GameObject.FColor DrawColor, int MessageCount = default, BmSDK.GameObject OptionalObject = default)
    {
        if (__fn_AddLocalizedMessage?.IsValid != true) __fn_AddLocalizedMessage = this.FindFunction("AddLocalizedMessage", true);
        var funcManaged = __fn_AddLocalizedMessage;
        byte* paramsPtr = stackalloc byte[48];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Index, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InMessageClass, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CriticalString, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Switch, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Position, paramsPtr + 24);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Lifetime, paramsPtr + 28);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FontSize, paramsPtr + 32);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DrawColor, paramsPtr + 36);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MessageCount, paramsPtr + 40);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(OptionalObject, paramsPtr + 44);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_LocalizedMessage;
    public unsafe virtual void LocalizedMessage(BmSDK.Class InMessageClass, BmSDK.Engine.PlayerReplicationInfo RelatedPRI_1, BmSDK.Engine.PlayerReplicationInfo RelatedPRI_2, BmSDK.FString CriticalString, int Switch, float Position, float Lifetime, int FontSize, BmSDK.GameObject.FColor DrawColor, BmSDK.GameObject OptionalObject = default)
    {
        if (__fn_LocalizedMessage?.IsValid != true) __fn_LocalizedMessage = this.FindFunction("LocalizedMessage", true);
        var funcManaged = __fn_LocalizedMessage;
        byte* paramsPtr = stackalloc byte[60];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InMessageClass, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RelatedPRI_1, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RelatedPRI_2, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CriticalString, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Switch, paramsPtr + 24);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Position, paramsPtr + 28);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Lifetime, paramsPtr + 32);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FontSize, paramsPtr + 36);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DrawColor, paramsPtr + 40);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(OptionalObject, paramsPtr + 44);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AddConsoleMessage;
    /// <summary>
    /// Add a new console message to display.
    /// </summary>
    public unsafe virtual void AddConsoleMessage(BmSDK.FString M, BmSDK.Class InMessageClass, BmSDK.Engine.PlayerReplicationInfo PRI, float Lifetime = default)
    {
        if (__fn_AddConsoleMessage?.IsValid != true) __fn_AddConsoleMessage = this.FindFunction("AddConsoleMessage", true);
        var funcManaged = __fn_AddConsoleMessage;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(M, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InMessageClass, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PRI, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Lifetime, paramsPtr + 20);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DisplayConsoleMessages;
    /// <summary>
    /// Display current messages
    /// </summary>
    public unsafe virtual void DisplayConsoleMessages()
    {
        if (__fn_DisplayConsoleMessages?.IsValid != true) __fn_DisplayConsoleMessages = this.FindFunction("DisplayConsoleMessages", true);
        var funcManaged = __fn_DisplayConsoleMessages;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Message;
    public unsafe virtual void Message(BmSDK.Engine.PlayerReplicationInfo PRI, BmSDK.FString msg, BmSDK.FName MsgType, float Lifetime = default)
    {
        if (__fn_Message?.IsValid != true) __fn_Message = this.FindFunction("Message", true);
        var funcManaged = __fn_Message;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PRI, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(msg, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MsgType, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Lifetime, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearMessage;
    public unsafe virtual void ClearMessage(out BmSDK.Engine.HUD.FHudLocalizedMessage M)
    {
        if (__fn_ClearMessage?.IsValid != true) __fn_ClearMessage = this.FindFunction("ClearMessage", true);
        var funcManaged = __fn_ClearMessage;
        byte* paramsPtr = stackalloc byte[64];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        M = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.HUD.FHudLocalizedMessage>(paramsPtr + 0);
        return;
    }

    private static BmSDK.FName __name_DisplayBadConnectionAlert;
    /// <summary>
    /// Subclass Me
    /// </summary>
    public unsafe virtual void DisplayBadConnectionAlert()
    {
        if (__name_DisplayBadConnectionAlert.Index == 0) __name_DisplayBadConnectionAlert = new("DisplayBadConnectionAlert");
        var funcManaged = this.FindFunction(__name_DisplayBadConnectionAlert, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DrawHUD;
    /// <summary>
    /// The Main Draw loop for the hud. Gets called before any messaging. Should be subclassed
    /// </summary>
    public unsafe virtual void DrawHUD()
    {
        if (__name_DrawHUD.Index == 0) __name_DrawHUD = new("DrawHUD");
        var funcManaged = this.FindFunction(__name_DrawHUD, false);
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PostRender;
    /// <summary>
    /// PostRender is the main draw loop.
    /// </summary>
    public unsafe virtual void PostRender()
    {
        if (__name_PostRender.Index == 0) __name_PostRender = new("PostRender");
        var funcManaged = this.FindFunction(__name_PostRender, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PreCalcValues;
    /// <summary>
    /// Pre-Calculate most common values, to avoid doing 1200 times the same operations
    /// </summary>
    public unsafe virtual void PreCalcValues()
    {
        if (__fn_PreCalcValues?.IsValid != true) __fn_PreCalcValues = this.FindFunction("PreCalcValues", true);
        var funcManaged = __fn_PreCalcValues;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowDebugInfo;
    /// <summary>
    /// Entry point for basic debug rendering on the HUD. Activated and controlled via the "showdebug" console command. Can be overridden to display custom debug per-game.
    /// </summary>
    public unsafe virtual void ShowDebugInfo(out float out_YL, out float out_YPos)
    {
        if (__fn_ShowDebugInfo?.IsValid != true) __fn_ShowDebugInfo = this.FindFunction("ShowDebugInfo", true);
        var funcManaged = __fn_ShowDebugInfo;
        byte* paramsPtr = stackalloc byte[8];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out out_YL);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(out_YL, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out out_YPos);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(out_YPos, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        out_YL = BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
        out_YPos = BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 4);
        return;
    }

    private static BmSDK.Function __fn_ShouldDisplayDebug;
    public unsafe virtual bool ShouldDisplayDebug(BmSDK.FName DebugType)
    {
        if (__fn_ShouldDisplayDebug?.IsValid != true) __fn_ShouldDisplayDebug = this.FindFunction("ShouldDisplayDebug", true);
        var funcManaged = __fn_ShouldDisplayDebug;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DebugType, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_ShowDebug;
    /// <summary>
    /// Toggles displaying properties of player's current ViewTarget
    /// <br/>DebugType input values supported by base engine include "AI", "physics", "weapon", "net", "camera", and "collision"
    /// </summary>
    public unsafe virtual void ShowDebug(BmSDK.FName DebugType = default)
    {
        if (__fn_ShowDebug?.IsValid != true) __fn_ShowDebug = this.FindFunction("ShowDebug", true);
        var funcManaged = __fn_ShowDebug;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DebugType, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetShowScores;
    /// <summary>
    /// sets bShowScores to a specific value (not toggle)
    /// </summary>
    public unsafe virtual void SetShowScores(bool bNewValue)
    {
        if (__fn_SetShowScores?.IsValid != true) __fn_SetShowScores = this.FindFunction("SetShowScores", true);
        var funcManaged = __fn_SetShowScores;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bNewValue, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowScores;
    /// <summary>
    /// toggles displaying scoreboard
    /// </summary>
    public unsafe virtual void ShowScores()
    {
        if (__fn_ShowScores?.IsValid != true) __fn_ShowScores = this.FindFunction("ShowScores", true);
        var funcManaged = __fn_ShowScores;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowHUD;
    public unsafe virtual void ShowHUD()
    {
        if (__fn_ShowHUD?.IsValid != true) __fn_ShowHUD = this.FindFunction("ShowHUD", true);
        var funcManaged = __fn_ShowHUD;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ToggleHUD;
    /// <summary>
    /// hides or shows HUD
    /// </summary>
    public unsafe virtual void ToggleHUD()
    {
        if (__fn_ToggleHUD?.IsValid != true) __fn_ToggleHUD = this.FindFunction("ToggleHUD", true);
        var funcManaged = __fn_ToggleHUD;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DrawActorOverlays;
    /// <summary>
    /// draw overlays for actors that were rendered this tick and have added themselves to the PostRenderedActors array
    /// </summary>
    public unsafe virtual void DrawActorOverlays(System.Numerics.Vector3 ViewPoint, BmSDK.Rotator ViewRotation)
    {
        if (__fn_DrawActorOverlays?.IsValid != true) __fn_DrawActorOverlays = this.FindFunction("DrawActorOverlays", true);
        var funcManaged = __fn_DrawActorOverlays;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ViewPoint, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ViewRotation, paramsPtr + 12);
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

    private static BmSDK.FName __name_PostBeginPlay;
    public unsafe override void PostBeginPlay()
    {
        if (__name_PostBeginPlay.Index == 0) __name_PostBeginPlay = new("PostBeginPlay");
        var funcManaged = this.FindFunction(__name_PostBeginPlay, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    [StructLayout(LayoutKind.Explicit, Size = 52)]
    public partial record struct FKismetDrawTextInfo
    {
        public unsafe BmSDK.FString MessageText
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        public unsafe BmSDK.FString AppendedText
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 12); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 12); }; }
        }

        public unsafe BmSDK.Engine.Font MessageFont
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Font>(Ptr + 24); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 24); }; }
        }

        public unsafe System.Numerics.Vector2 MessageFontScale
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector2>(Ptr + 28); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 28); }; }
        }

        public unsafe System.Numerics.Vector2 MessageOffset
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector2>(Ptr + 36); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 36); }; }
        }

        public unsafe BmSDK.GameObject.FColor MessageColor
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.GameObject.FColor>(Ptr + 44); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 44); }; }
        }

        public unsafe float MessageEndTime
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 48); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 48); }; }
        }

        public readonly bool Equals(FKismetDrawTextInfo other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    /// <summary>
    /// Localized Messages
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 64)]
    public partial record struct FHudLocalizedMessage
    {
        public unsafe BmSDK.Class Message
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        public unsafe BmSDK.FString StringMessage
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 4); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4); }; }
        }

        public unsafe int Switch
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 16); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 16); }; }
        }

        public unsafe float EndOfLife
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 20); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 20); }; }
        }

        public unsafe float Lifetime
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 24); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 24); }; }
        }

        public unsafe float PosY
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 28); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 28); }; }
        }

        public unsafe BmSDK.GameObject.FColor DrawColor
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.GameObject.FColor>(Ptr + 32); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 32); }; }
        }

        public unsafe int FontSize
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 36); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 36); }; }
        }

        public unsafe BmSDK.Engine.Font StringFont
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Font>(Ptr + 40); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 40); }; }
        }

        public unsafe float DX
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 44); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 44); }; }
        }

        public unsafe float DY
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 48); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 48); }; }
        }

        public unsafe bool Drawn
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 52) & 1) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 52); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 52); }; }
        }

        public unsafe int Count
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 56); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 56); }; }
        }

        public unsafe BmSDK.GameObject OptionalObject
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.GameObject>(Ptr + 60); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 60); }; }
        }

        public readonly bool Equals(FHudLocalizedMessage other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    [StructLayout(LayoutKind.Explicit, Size = 24)]
    public partial record struct FConsoleMessage
    {
        public unsafe BmSDK.FString Text
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        public unsafe BmSDK.GameObject.FColor TextColor
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.GameObject.FColor>(Ptr + 12); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 12); }; }
        }

        public unsafe float MessageLife
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 16); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 16); }; }
        }

        public unsafe BmSDK.Engine.PlayerReplicationInfo PRI
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.PlayerReplicationInfo>(Ptr + 20); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 20); }; }
        }

        public readonly bool Equals(FConsoleMessage other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    public unsafe ref BmSDK.GameObject.FColor WhiteColor
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.GameObject.FColor>(Ptr + 428);

    public unsafe ref BmSDK.GameObject.FColor GreenColor
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.GameObject.FColor>(Ptr + 432);

    public unsafe ref BmSDK.GameObject.FColor RedColor
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.GameObject.FColor>(Ptr + 436);

    /// <summary>
    /// always the actual owner
    /// </summary>
    public unsafe BmSDK.Engine.PlayerController PlayerOwner
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.PlayerController>(Ptr + 440); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 440); }
    }

    /// <summary>
    /// Tells whether the game was paused due to lost focus
    /// </summary>
    public unsafe bool bLostFocusPaused
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 444) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 444); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 444); }
    }

    /// <summary>
    /// Is the hud visible
    /// </summary>
    public unsafe bool bShowHUD
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 444) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 444); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 444); }
    }

    /// <summary>
    /// Is the Scoreboard visible
    /// </summary>
    public unsafe bool bShowScores
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 444) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 444); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 444); }
    }

    /// <summary>
    /// If true, show properties of current ViewTarget
    /// </summary>
    public unsafe bool bShowDebugInfo
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 444) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 444); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 444); }
    }

    /// <summary>
    /// Display indication of bad connection (set in C++ based on lag and packetloss).
    /// </summary>
    public unsafe bool bShowBadConnectionAlert
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 444) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 444); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 444); }
    }

    /// <summary>
    /// If true, any console messages will make a beep
    /// </summary>
    public unsafe bool bMessageBeep
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 444) & 32) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 444); var newMask = value ? (currentMask | 32) : (currentMask & ~32); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 444); }
    }

    /// <summary>
    /// If true, render actor overlays
    /// </summary>
    public unsafe bool bShowOverlays
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 444) & 64) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 444); var newMask = value ? (currentMask | 64) : (currentMask & ~64); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 444); }
    }

    /// <summary>
    /// Specifies amount of screen-space to use (for TV's).
    /// </summary>
    public unsafe float HudCanvasScale
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 448); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 448); }
    }

    /// <summary>
    /// Holds a list of Actors that need PostRender calls
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.Actor> PostRenderedActors
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.Actor>>(Ptr + 452); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 452); }
    }

    public unsafe BmSDK.TArray<BmSDK.Engine.HUD.FConsoleMessage> ConsoleMessages
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.HUD.FConsoleMessage>>(Ptr + 464); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 464); }
    }

    public unsafe ref BmSDK.GameObject.FColor ConsoleColor
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.GameObject.FColor>(Ptr + 476);

    public unsafe int ConsoleMessageCount
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 480); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 480); }
    }

    public unsafe int ConsoleFontSize
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 484); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 484); }
    }

    public unsafe int MessageFontOffset
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 488); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 488); }
    }

    public unsafe int MaxHUDAreaMessageCount
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 492); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 492); }
    }

    public InlineArray<BmSDK.Engine.HUD.FHudLocalizedMessage> LocalMessages => new(8, Ptr + 496, 64, this);

    public unsafe ref BmSDK.Engine.HUD.FHudLocalizedMessage LocalMessages_0
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Engine.HUD.FHudLocalizedMessage>(Ptr + 496);
    public unsafe ref BmSDK.Engine.HUD.FHudLocalizedMessage LocalMessages_1
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Engine.HUD.FHudLocalizedMessage>(Ptr + 560);
    public unsafe ref BmSDK.Engine.HUD.FHudLocalizedMessage LocalMessages_2
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Engine.HUD.FHudLocalizedMessage>(Ptr + 624);
    public unsafe ref BmSDK.Engine.HUD.FHudLocalizedMessage LocalMessages_3
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Engine.HUD.FHudLocalizedMessage>(Ptr + 688);
    public unsafe ref BmSDK.Engine.HUD.FHudLocalizedMessage LocalMessages_4
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Engine.HUD.FHudLocalizedMessage>(Ptr + 752);
    public unsafe ref BmSDK.Engine.HUD.FHudLocalizedMessage LocalMessages_5
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Engine.HUD.FHudLocalizedMessage>(Ptr + 816);
    public unsafe ref BmSDK.Engine.HUD.FHudLocalizedMessage LocalMessages_6
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Engine.HUD.FHudLocalizedMessage>(Ptr + 880);
    public unsafe ref BmSDK.Engine.HUD.FHudLocalizedMessage LocalMessages_7
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Engine.HUD.FHudLocalizedMessage>(Ptr + 944);

    /// <summary>
    /// DP_LowerLeft
    /// </summary>
    public unsafe float ConsoleMessagePosX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1008); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1008); }
    }

    /// <summary>
    /// DP_LowerLeft
    /// </summary>
    public unsafe float ConsoleMessagePosY
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1012); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1012); }
    }

    /// <summary>
    /// Canvas to Draw HUD on.
    /// <br/>NOTE: a new Canvas is given every frame, only draw on it from the HUD::PostRender() event
    /// </summary>
    public unsafe BmSDK.Engine.Canvas Canvas
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Canvas>(Ptr + 1016); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1016); }
    }

    /// <summary>
    /// Used to create DeltaTime
    /// </summary>
    public unsafe float LastHUDRenderTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1020); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1020); }
    }

    /// <summary>
    /// Time since last render
    /// </summary>
    public unsafe float RenderDelta
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1024); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1024); }
    }

    /// <summary>
    /// Size of ViewPort in pixels
    /// </summary>
    public unsafe float SizeX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1028); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1028); }
    }

    /// <summary>
    /// Size of ViewPort in pixels
    /// </summary>
    public unsafe float SizeY
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1032); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1032); }
    }

    /// <summary>
    /// Center of Viewport
    /// </summary>
    public unsafe float CenterX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1036); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1036); }
    }

    /// <summary>
    /// Center of Viewport
    /// </summary>
    public unsafe float CenterY
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1040); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1040); }
    }

    /// <summary>
    /// Ratio of viewport compared to native resolution 1024x768
    /// </summary>
    public unsafe float RatioX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1044); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1044); }
    }

    /// <summary>
    /// Ratio of viewport compared to native resolution 1024x768
    /// </summary>
    public unsafe float RatioY
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1048); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1048); }
    }

    /// <summary>
    /// array of strings specifying what debug info to display for viewtarget actor base engine types include "AI", "physics", "weapon", "net", "camera", and "collision"
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.FName> DebugDisplay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FName>>(Ptr + 1052); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1052); }
    }

    public unsafe BmSDK.TArray<BmSDK.Engine.HUD.FKismetDrawTextInfo> KismetTextInfo
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.HUD.FKismetDrawTextInfo>>(Ptr + 1064); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1064); }
    }
}
