#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmGame;

/// <summary>
/// Class: RBMDialogueCoordinator<br/>
/// (size = 576)
/// (flags = 142606482)
/// </summary>
public partial class RBMDialogueCoordinator : BmSDK.Engine.Actor, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RBMDialogueCoordinator", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RBMDialogueCoordinator.
    /// </summary>
    public static RBMDialogueCoordinator DefaultObject => (RBMDialogueCoordinator)StaticClass().DefaultObject;

    internal RBMDialogueCoordinator() { }

    /// <summary>
    /// Constructs a new RBMDialogueCoordinator
    /// </summary>
    public RBMDialogueCoordinator(System.Numerics.Vector3 Location = default, BmSDK.Rotator Rotation = default, BmSDK.Engine.Actor Template = null, BmSDK.GameObject Owner = null, BmSDK.GameObject Instigator = null, BmSDK.Engine.Level Level = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => BmSDK.Framework.Game.SpawnActorInternal(StaticClass(), default, Location, Rotation, Template, Owner, Instigator, Level)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RBMDialogueCoordinator(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RBMDialogueCoordinator>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RBMDialogueCoordinator>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RBMDialogueCoordinator>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RBMDialogueCoordinator>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RBMDialogueCoordinator>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RBMDialogueCoordinator>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RBMDialogueCoordinator>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RBMDialogueCoordinator>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_DecreaseDialogueFrequency;
    /// <summary>
    /// Function: DecreaseDialogueFrequency
    /// </summary>
    public unsafe virtual void DecreaseDialogueFrequency()
    {
        if (__fn_DecreaseDialogueFrequency?.IsValid != true) __fn_DecreaseDialogueFrequency = this.FindFunction("DecreaseDialogueFrequency", true);
        var funcManaged = __fn_DecreaseDialogueFrequency;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ResetRoomSpecificBias;
    /// <summary>
    /// Function: ResetRoomSpecificBias
    /// </summary>
    public unsafe virtual void ResetRoomSpecificBias()
    {
        if (__fn_ResetRoomSpecificBias?.IsValid != true) __fn_ResetRoomSpecificBias = this.FindFunction("ResetRoomSpecificBias", true);
        var funcManaged = __fn_ResetRoomSpecificBias;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetMinRandomBarkTime;
    /// <summary>
    /// Function: SetMinRandomBarkTime
    /// </summary>
    public unsafe virtual void SetMinRandomBarkTime(float NewMin)
    {
        if (__fn_SetMinRandomBarkTime?.IsValid != true) __fn_SetMinRandomBarkTime = this.FindFunction("SetMinRandomBarkTime", true);
        var funcManaged = __fn_SetMinRandomBarkTime;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewMin, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetDeadGuyBark;
    /// <summary>
    /// Function: GetDeadGuyBark
    /// </summary>
    public unsafe virtual BmSDK.Engine.RDialogueLine GetDeadGuyBark(BmSDK.BmGame.RPawnVillain DeadGuy)
    {
        if (__fn_GetDeadGuyBark?.IsValid != true) __fn_GetDeadGuyBark = this.FindFunction("GetDeadGuyBark", true);
        var funcManaged = __fn_GetDeadGuyBark;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeadGuy, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.RDialogueLine>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_InstigateRandomBark;
    /// <summary>
    /// Function: InstigateRandomBark
    /// </summary>
    public unsafe virtual void InstigateRandomBark()
    {
        if (__fn_InstigateRandomBark?.IsValid != true) __fn_InstigateRandomBark = this.FindFunction("InstigateRandomBark", true);
        var funcManaged = __fn_InstigateRandomBark;
        byte* paramsPtr = stackalloc byte[48];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FunctionalityTest;
    /// <summary>
    /// Function: FunctionalityTest
    /// </summary>
    public unsafe virtual void FunctionalityTest()
    {
        if (__fn_FunctionalityTest?.IsValid != true) __fn_FunctionalityTest = this.FindFunction("FunctionalityTest", true);
        var funcManaged = __fn_FunctionalityTest;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DumpQueueStateToLog;
    /// <summary>
    /// Function: DumpQueueStateToLog
    /// </summary>
    public unsafe virtual void DumpQueueStateToLog()
    {
        if (__fn_DumpQueueStateToLog?.IsValid != true) __fn_DumpQueueStateToLog = this.FindFunction("DumpQueueStateToLog", true);
        var funcManaged = __fn_DumpQueueStateToLog;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InitialiseSpeakers;
    /// <summary>
    /// Function: InitialiseSpeakers
    /// </summary>
    public unsafe virtual void InitialiseSpeakers()
    {
        if (__fn_InitialiseSpeakers?.IsValid != true) __fn_InitialiseSpeakers = this.FindFunction("InitialiseSpeakers", true);
        var funcManaged = __fn_InitialiseSpeakers;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PawnDied;
    /// <summary>
    /// Function: PawnDied
    /// </summary>
    public unsafe virtual void PawnDied(BmSDK.BmGame.RPawnVillain DeadPawn)
    {
        if (__fn_PawnDied?.IsValid != true) __fn_PawnDied = this.FindFunction("PawnDied", true);
        var funcManaged = __fn_PawnDied;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeadPawn, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetReplyBarkType;
    /// <summary>
    /// Function: GetReplyBarkType
    /// </summary>
    public unsafe virtual BmSDK.BmGame.RBarkSet.EConvoBarkType GetReplyBarkType(BmSDK.BmGame.RBarkSet.EConvoBarkType CurrentState)
    {
        if (__fn_GetReplyBarkType?.IsValid != true) __fn_GetReplyBarkType = this.FindFunction("GetReplyBarkType", true);
        var funcManaged = __fn_GetReplyBarkType;
        byte* paramsPtr = stackalloc byte[2];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CurrentState, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBarkSet.EConvoBarkType>(paramsPtr + 1);
    }

    private static BmSDK.Function __fn_GetFollowOnBarkType;
    /// <summary>
    /// Function: GetFollowOnBarkType
    /// </summary>
    public unsafe virtual BmSDK.BmGame.RBarkSet.EConvoBarkType GetFollowOnBarkType(BmSDK.BmGame.RBarkSet.EConvoBarkType CurrentState)
    {
        if (__fn_GetFollowOnBarkType?.IsValid != true) __fn_GetFollowOnBarkType = this.FindFunction("GetFollowOnBarkType", true);
        var funcManaged = __fn_GetFollowOnBarkType;
        byte* paramsPtr = stackalloc byte[2];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CurrentState, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBarkSet.EConvoBarkType>(paramsPtr + 1);
    }

    private static BmSDK.Function __fn_ContinuePercentage;
    /// <summary>
    /// Function: ContinuePercentage
    /// </summary>
    public unsafe virtual float ContinuePercentage(BmSDK.BmGame.RBarkSet.EConvoBarkType CurrentState)
    {
        if (__fn_ContinuePercentage?.IsValid != true) __fn_ContinuePercentage = this.FindFunction("ContinuePercentage", true);
        var funcManaged = __fn_ContinuePercentage;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CurrentState, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_ContinueConversation;
    /// <summary>
    /// Function: ContinueConversation
    /// </summary>
    public unsafe virtual bool ContinueConversation()
    {
        if (__fn_ContinueConversation?.IsValid != true) __fn_ContinueConversation = this.FindFunction("ContinueConversation", true);
        var funcManaged = __fn_ContinueConversation;
        byte* paramsPtr = stackalloc byte[52];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_FreeLock;
    /// <summary>
    /// Function: FreeLock
    /// </summary>
    public unsafe virtual void FreeLock(BmSDK.BmGame.RAlertEventCoordinatorBase ExLockee)
    {
        if (__fn_FreeLock?.IsValid != true) __fn_FreeLock = this.FindFunction("FreeLock", true);
        var funcManaged = __fn_FreeLock;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ExLockee, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetLock;
    /// <summary>
    /// Function: SetLock
    /// </summary>
    public unsafe virtual void SetLock(BmSDK.BmGame.RAlertEventCoordinatorBase NewLockee)
    {
        if (__fn_SetLock?.IsValid != true) __fn_SetLock = this.FindFunction("SetLock", true);
        var funcManaged = __fn_SetLock;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewLockee, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DialogueLockedByEvent;
    /// <summary>
    /// Function: DialogueLockedByEvent
    /// </summary>
    public unsafe virtual bool DialogueLockedByEvent()
    {
        if (__fn_DialogueLockedByEvent?.IsValid != true) __fn_DialogueLockedByEvent = this.FindFunction("DialogueLockedByEvent", true);
        var funcManaged = __fn_DialogueLockedByEvent;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_CanPlayBark;
    /// <summary>
    /// Function: CanPlayBark
    /// </summary>
    public unsafe virtual bool CanPlayBark()
    {
        if (__fn_CanPlayBark?.IsValid != true) __fn_CanPlayBark = this.FindFunction("CanPlayBark", true);
        var funcManaged = __fn_CanPlayBark;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_StopCurrentConversationIfPawnInvolved;
    /// <summary>
    /// Function: StopCurrentConversationIfPawnInvolved
    /// </summary>
    public unsafe virtual void StopCurrentConversationIfPawnInvolved(BmSDK.BmGame.RPawnVillain Pawn)
    {
        if (__fn_StopCurrentConversationIfPawnInvolved?.IsValid != true) __fn_StopCurrentConversationIfPawnInvolved = this.FindFunction("StopCurrentConversationIfPawnInvolved", true);
        var funcManaged = __fn_StopCurrentConversationIfPawnInvolved;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Pawn, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StopCurrentConversation;
    /// <summary>
    /// Function: StopCurrentConversation
    /// </summary>
    public unsafe virtual void StopCurrentConversation()
    {
        if (__fn_StopCurrentConversation?.IsValid != true) __fn_StopCurrentConversation = this.FindFunction("StopCurrentConversation", true);
        var funcManaged = __fn_StopCurrentConversation;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PlayCurrentLine;
    /// <summary>
    /// Function: PlayCurrentLine
    /// </summary>
    public unsafe virtual void PlayCurrentLine()
    {
        if (__fn_PlayCurrentLine?.IsValid != true) __fn_PlayCurrentLine = this.FindFunction("PlayCurrentLine", true);
        var funcManaged = __fn_PlayCurrentLine;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AddFollowOnConversation;
    /// <summary>
    /// Function: AddFollowOnConversation
    /// </summary>
    public unsafe virtual bool AddFollowOnConversation(BmSDK.BmGame.RPawnVillain Speaker, BmSDK.BmGame.RBarkFlagBase ContextFlags)
    {
        if (__fn_AddFollowOnConversation?.IsValid != true) __fn_AddFollowOnConversation = this.FindFunction("AddFollowOnConversation", true);
        var funcManaged = __fn_AddFollowOnConversation;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Speaker, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ContextFlags, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_QueueBarkConversation;
    /// <summary>
    /// Function: QueueBarkConversation
    /// </summary>
    public unsafe virtual bool QueueBarkConversation(BmSDK.BmGame.RPawnVillain Speaker, int Priority, BmSDK.BmGame.RBarkFlagBase ContextFlags)
    {
        if (__fn_QueueBarkConversation?.IsValid != true) __fn_QueueBarkConversation = this.FindFunction("QueueBarkConversation", true);
        var funcManaged = __fn_QueueBarkConversation;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Speaker, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Priority, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ContextFlags, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_PawnPlayBark;
    /// <summary>
    /// Function: PawnPlayBark
    /// </summary>
    public unsafe virtual void PawnPlayBark(BmSDK.BmGame.RPawnVillain Speaker, BmSDK.BmGame.RBarkFlagBase ContextFlags)
    {
        if (__fn_PawnPlayBark?.IsValid != true) __fn_PawnPlayBark = this.FindFunction("PawnPlayBark", true);
        var funcManaged = __fn_PawnPlayBark;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Speaker, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ContextFlags, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PawnIsCurrentSpeaker;
    /// <summary>
    /// Function: PawnIsCurrentSpeaker
    /// </summary>
    public unsafe virtual bool PawnIsCurrentSpeaker(BmSDK.BmGame.RPawnVillain TestPawn)
    {
        if (__fn_PawnIsCurrentSpeaker?.IsValid != true) __fn_PawnIsCurrentSpeaker = this.FindFunction("PawnIsCurrentSpeaker", true);
        var funcManaged = __fn_PawnIsCurrentSpeaker;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestPawn, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_HasBarksToPlay;
    /// <summary>
    /// Function: HasBarksToPlay
    /// </summary>
    public unsafe virtual bool HasBarksToPlay()
    {
        if (__fn_HasBarksToPlay?.IsValid != true) __fn_HasBarksToPlay = this.FindFunction("HasBarksToPlay", true);
        var funcManaged = __fn_HasBarksToPlay;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_ResetLastSpeechTime;
    /// <summary>
    /// Function: ResetLastSpeechTime
    /// </summary>
    public unsafe virtual void ResetLastSpeechTime()
    {
        if (__fn_ResetLastSpeechTime?.IsValid != true) __fn_ResetLastSpeechTime = this.FindFunction("ResetLastSpeechTime", true);
        var funcManaged = __fn_ResetLastSpeechTime;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GameInfoTick;
    /// <summary>
    /// Function: GameInfoTick
    /// </summary>
    public unsafe virtual void GameInfoTick(float DeltaTime)
    {
        if (__fn_GameInfoTick?.IsValid != true) __fn_GameInfoTick = this.FindFunction("GameInfoTick", true);
        var funcManaged = __fn_GameInfoTick;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AddScriptedConversationBehaviour;
    /// <summary>
    /// Function: AddScriptedConversationBehaviour
    /// </summary>
    public unsafe virtual void AddScriptedConversationBehaviour(BmSDK.BmGame.RBMBehaviour_StartConversation Conversation)
    {
        if (__fn_AddScriptedConversationBehaviour?.IsValid != true) __fn_AddScriptedConversationBehaviour = this.FindFunction("AddScriptedConversationBehaviour", true);
        var funcManaged = __fn_AddScriptedConversationBehaviour;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Conversation, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RemoveScriptedConversationBehaviour;
    /// <summary>
    /// Function: RemoveScriptedConversationBehaviour
    /// </summary>
    public unsafe virtual void RemoveScriptedConversationBehaviour(BmSDK.BmGame.RBMBehaviour_StartConversation Conversation)
    {
        if (__fn_RemoveScriptedConversationBehaviour?.IsValid != true) __fn_RemoveScriptedConversationBehaviour = this.FindFunction("RemoveScriptedConversationBehaviour", true);
        var funcManaged = __fn_RemoveScriptedConversationBehaviour;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Conversation, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetSpeakersScriptedConversation;
    /// <summary>
    /// Function: GetSpeakersScriptedConversation
    /// </summary>
    public unsafe virtual BmSDK.BmGame.RBMBehaviour_StartConversation GetSpeakersScriptedConversation(BmSDK.Engine.Pawn Speaker)
    {
        if (__fn_GetSpeakersScriptedConversation?.IsValid != true) __fn_GetSpeakersScriptedConversation = this.FindFunction("GetSpeakersScriptedConversation", true);
        var funcManaged = __fn_GetSpeakersScriptedConversation;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Speaker, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMBehaviour_StartConversation>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_IsInBarkConversation;
    /// <summary>
    /// Function: IsInBarkConversation
    /// </summary>
    public unsafe virtual bool IsInBarkConversation(BmSDK.Engine.Pawn Speaker)
    {
        if (__fn_IsInBarkConversation?.IsValid != true) __fn_IsInBarkConversation = this.FindFunction("IsInBarkConversation", true);
        var funcManaged = __fn_IsInBarkConversation;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Speaker, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetBark;
    /// <summary>
    /// Function: GetBark
    /// </summary>
    public unsafe virtual BmSDK.BmGame.RBarkSet.FBarkDefinition GetBark(BmSDK.BmGame.RPawnVillain Barker, BmSDK.BmGame.RBarkSet.EConvoBarkType BarkType, BmSDK.BmGame.RBarkFlagBase ContextFlags)
    {
        if (__fn_GetBark?.IsValid != true) __fn_GetBark = this.FindFunction("GetBark", true);
        var funcManaged = __fn_GetBark;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Barker, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BarkType, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ContextFlags, paramsPtr + 8);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBarkSet.FBarkDefinition>(paramsPtr + 12);
    }

    /// <summary>
    /// StructProperty: CurrentConversation
    /// </summary>
    public unsafe ref BmSDK.BmGame.RBMDialogueCoordinator.FDialogueInstance CurrentConversation
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RBMDialogueCoordinator.FDialogueInstance>(Ptr + 428);

    /// <summary>
    /// StructProperty: FollowupConversation
    /// </summary>
    public unsafe ref BmSDK.BmGame.RBMDialogueCoordinator.FDialogueInstance FollowupConversation
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RBMDialogueCoordinator.FDialogueInstance>(Ptr + 472);

    /// <summary>
    /// ArrayProperty: ScriptedConversationBehaviour
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RBMBehaviour_StartConversation> ScriptedConversationBehaviour
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RBMBehaviour_StartConversation>>(Ptr + 516); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 516); }
    }

    /// <summary>
    /// FloatProperty: TimeWithoutBark
    /// </summary>
    public unsafe float TimeWithoutBark
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 528); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 528); }
    }

    /// <summary>
    /// BoolProperty: bBarksEnabled
    /// </summary>
    public unsafe bool bBarksEnabled
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 532) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 532); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 532); }
    }

    /// <summary>
    /// BoolProperty: bRandomBarksEnabled
    /// </summary>
    public unsafe bool bRandomBarksEnabled
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 532) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 532); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 532); }
    }

    /// <summary>
    /// BoolProperty: bReactiveBarksOnly
    /// </summary>
    public unsafe bool bReactiveBarksOnly
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 532) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 532); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 532); }
    }

    /// <summary>
    /// BoolProperty: bPredIdleConfigSpeaking
    /// </summary>
    public unsafe bool bPredIdleConfigSpeaking
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 532) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 532); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 532); }
    }

    /// <summary>
    /// FloatProperty: MinRandomBarkTime
    /// </summary>
    public unsafe float MinRandomBarkTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 536); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 536); }
    }

    /// <summary>
    /// FloatProperty: CurrRandomBarkTime
    /// </summary>
    public unsafe float CurrRandomBarkTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 540); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 540); }
    }

    /// <summary>
    /// ObjectProperty: Tannoy
    /// </summary>
    public unsafe BmSDK.BmGame.RJokerTannoy Tannoy
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RJokerTannoy>(Ptr + 544); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 544); }
    }

    /// <summary>
    /// FloatProperty: TimeWithoutTannoyBark
    /// </summary>
    public unsafe float TimeWithoutTannoyBark
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 548); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 548); }
    }

    /// <summary>
    /// FloatProperty: MinTannoyTime
    /// </summary>
    public unsafe float MinTannoyTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 552); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 552); }
    }

    /// <summary>
    /// ArrayProperty: LockList
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RAlertEventCoordinatorBase> LockList
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RAlertEventCoordinatorBase>>(Ptr + 556); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 556); }
    }

    /// <summary>
    /// IntProperty: RoomSpecificBias
    /// </summary>
    public unsafe int RoomSpecificBias
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 568); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 568); }
    }

    /// <summary>
    /// IntProperty: SteelA1SpecialCaseCounter
    /// </summary>
    public unsafe int SteelA1SpecialCaseCounter
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 572); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 572); }
    }

    /// <summary>
    /// Struct: FDialogueInstance
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 44)]
    public partial record struct FDialogueInstance
    {
        /// <summary>
        /// ArrayProperty: DialogueParticipant
        /// </summary>
        public unsafe BmSDK.TArray<BmSDK.BmGame.RBMDialogueCoordinator.FParticipantInfo> DialogueParticipant
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RBMDialogueCoordinator.FParticipantInfo>>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        /// <summary>
        /// StructProperty: BarkToPlay
        /// </summary>
        public unsafe BmSDK.BmGame.RBarkSet.FBarkDefinition BarkToPlay
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBarkSet.FBarkDefinition>(Ptr + 12); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 12); }; }
        }

        /// <summary>
        /// IntProperty: Priority
        /// </summary>
        public unsafe int Priority
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 32); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 32); }; }
        }

        /// <summary>
        /// ObjectProperty: ContextFlags
        /// </summary>
        public unsafe BmSDK.BmGame.RBarkFlagBase ContextFlags
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBarkFlagBase>(Ptr + 36); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 36); }; }
        }

        /// <summary>
        /// IntProperty: CurrentSpeaker
        /// </summary>
        public unsafe int CurrentSpeaker
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 40); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 40); }; }
        }
    }

    /// <summary>
    /// Struct: FParticipantInfo
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 4)]
    public partial record struct FParticipantInfo
    {
        /// <summary>
        /// ObjectProperty: TalkPawn
        /// </summary>
        public unsafe BmSDK.BmGame.RPawnVillain TalkPawn
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnVillain>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }
    }
}
