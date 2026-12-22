#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmScript;

/// <summary>
/// Class: RSeqAct_InformantManager<br/>
/// (size = 2728)
/// (flags = 8210)
/// </summary>
public partial class RSeqAct_InformantManager : BmSDK.Engine.SeqAct_Latent, BmSDK.BmGame.RHUDInterface, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmScript.RSeqAct_InformantManager", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RSeqAct_InformantManager.
    /// </summary>
    public static RSeqAct_InformantManager DefaultObject => (RSeqAct_InformantManager)StaticClass().DefaultObject;

    internal RSeqAct_InformantManager() { }

    /// <summary>
    /// Constructs a new RSeqAct_InformantManager
    /// </summary>
    public RSeqAct_InformantManager(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, RSeqAct_InformantManager Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RSeqAct_InformantManager(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RSeqAct_InformantManager>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_InformantManager>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RSeqAct_InformantManager>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_InformantManager>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_InformantManager>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_InformantManager>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RSeqAct_InformantManager>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_InformantManager>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_GetObjClassVersion;
    /// <summary>
    /// Function: GetObjClassVersion
    /// </summary>
    public unsafe static int GetObjClassVersion()
    {
        if (__fn_GetObjClassVersion?.IsValid != true) __fn_GetObjClassVersion = StaticClass().DefaultObject.FindFunction("GetObjClassVersion", true);
        var funcManaged = __fn_GetObjClassVersion;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(StaticClass().DefaultObject.Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_CheckInputs;
    /// <summary>
    /// Function: CheckInputs
    /// </summary>
    public unsafe virtual void CheckInputs()
    {
        if (__fn_CheckInputs?.IsValid != true) __fn_CheckInputs = this.FindFunction("CheckInputs", true);
        var funcManaged = __fn_CheckInputs;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShutdownHUD;
    /// <summary>
    /// Function: ShutdownHUD
    /// </summary>
    public unsafe virtual void ShutdownHUD()
    {
        if (__fn_ShutdownHUD?.IsValid != true) __fn_ShutdownHUD = this.FindFunction("ShutdownHUD", true);
        var funcManaged = __fn_ShutdownHUD;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InitHUD;
    /// <summary>
    /// Function: InitHUD
    /// </summary>
    public unsafe virtual void InitHUD()
    {
        if (__fn_InitHUD?.IsValid != true) __fn_InitHUD = this.FindFunction("InitHUD", true);
        var funcManaged = __fn_InitHUD;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DrawHUD;
    /// <summary>
    /// Function: DrawHUD
    /// </summary>
    public unsafe virtual void DrawHUD(BmSDK.Engine.Canvas Canvas)
    {
        if (__fn_DrawHUD?.IsValid != true) __fn_DrawHUD = this.FindFunction("DrawHUD", true);
        var funcManaged = __fn_DrawHUD;
        byte* paramsPtr = stackalloc byte[44];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Canvas, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PrintStatus;
    /// <summary>
    /// Function: PrintStatus
    /// </summary>
    public unsafe virtual void PrintStatus()
    {
        if (__fn_PrintStatus?.IsValid != true) __fn_PrintStatus = this.FindFunction("PrintStatus", true);
        var funcManaged = __fn_PrintStatus;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FindFlagIndexByPriority;
    /// <summary>
    /// Function: FindFlagIndexByPriority
    /// </summary>
    public unsafe virtual int FindFlagIndexByPriority(BmSDK.BmScript.RSeqAct_InformantManager.eInformantZone Zone, int Priority)
    {
        if (__fn_FindFlagIndexByPriority?.IsValid != true) __fn_FindFlagIndexByPriority = this.FindFunction("FindFlagIndexByPriority", true);
        var funcManaged = __fn_FindFlagIndexByPriority;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Zone, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Priority, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_SetAllFlags;
    /// <summary>
    /// Function: SetAllFlags
    /// </summary>
    public unsafe virtual void SetAllFlags()
    {
        if (__fn_SetAllFlags?.IsValid != true) __fn_SetAllFlags = this.FindFunction("SetAllFlags", true);
        var funcManaged = __fn_SetAllFlags;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetNeededFlags;
    /// <summary>
    /// Function: SetNeededFlags
    /// </summary>
    public unsafe virtual void SetNeededFlags()
    {
        if (__fn_SetNeededFlags?.IsValid != true) __fn_SetNeededFlags = this.FindFunction("SetNeededFlags", true);
        var funcManaged = __fn_SetNeededFlags;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnsetAllFlags;
    /// <summary>
    /// Function: UnsetAllFlags
    /// </summary>
    public unsafe virtual void UnsetAllFlags()
    {
        if (__fn_UnsetAllFlags?.IsValid != true) __fn_UnsetAllFlags = this.FindFunction("UnsetAllFlags", true);
        var funcManaged = __fn_UnsetAllFlags;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SanitiseFlagPriorities;
    /// <summary>
    /// Function: SanitiseFlagPriorities
    /// </summary>
    public unsafe virtual void SanitiseFlagPriorities()
    {
        if (__fn_SanitiseFlagPriorities?.IsValid != true) __fn_SanitiseFlagPriorities = this.FindFunction("SanitiseFlagPriorities", true);
        var funcManaged = __fn_SanitiseFlagPriorities;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetInitialFlagPrioritiesReversed;
    /// <summary>
    /// Function: SetInitialFlagPrioritiesReversed
    /// </summary>
    public unsafe virtual void SetInitialFlagPrioritiesReversed()
    {
        if (__fn_SetInitialFlagPrioritiesReversed?.IsValid != true) __fn_SetInitialFlagPrioritiesReversed = this.FindFunction("SetInitialFlagPrioritiesReversed", true);
        var funcManaged = __fn_SetInitialFlagPrioritiesReversed;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetInitialFlagPriorities;
    /// <summary>
    /// Function: SetInitialFlagPriorities
    /// </summary>
    public unsafe virtual void SetInitialFlagPriorities()
    {
        if (__fn_SetInitialFlagPriorities?.IsValid != true) __fn_SetInitialFlagPriorities = this.FindFunction("SetInitialFlagPriorities", true);
        var funcManaged = __fn_SetInitialFlagPriorities;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HaveFlagPrioritiesBeenSet;
    /// <summary>
    /// Function: HaveFlagPrioritiesBeenSet
    /// </summary>
    public unsafe virtual bool HaveFlagPrioritiesBeenSet()
    {
        if (__fn_HaveFlagPrioritiesBeenSet?.IsValid != true) __fn_HaveFlagPrioritiesBeenSet = this.FindFunction("HaveFlagPrioritiesBeenSet", true);
        var funcManaged = __fn_HaveFlagPrioritiesBeenSet;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_UpdateFlagPriorities;
    /// <summary>
    /// Function: UpdateFlagPriorities
    /// </summary>
    public unsafe virtual void UpdateFlagPriorities()
    {
        if (__fn_UpdateFlagPriorities?.IsValid != true) __fn_UpdateFlagPriorities = this.FindFunction("UpdateFlagPriorities", true);
        var funcManaged = __fn_UpdateFlagPriorities;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InformantInterrogated;
    /// <summary>
    /// Function: InformantInterrogated
    /// </summary>
    public unsafe virtual void InformantInterrogated()
    {
        if (__fn_InformantInterrogated?.IsValid != true) __fn_InformantInterrogated = this.FindFunction("InformantInterrogated", true);
        var funcManaged = __fn_InformantInterrogated;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnsetMaintainPriorityFlags;
    /// <summary>
    /// Function: UnsetMaintainPriorityFlags
    /// </summary>
    public unsafe virtual void UnsetMaintainPriorityFlags()
    {
        if (__fn_UnsetMaintainPriorityFlags?.IsValid != true) __fn_UnsetMaintainPriorityFlags = this.FindFunction("UnsetMaintainPriorityFlags", true);
        var funcManaged = __fn_UnsetMaintainPriorityFlags;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AdjustPrioritiesForNewChapter;
    /// <summary>
    /// Function: AdjustPrioritiesForNewChapter
    /// </summary>
    public unsafe virtual void AdjustPrioritiesForNewChapter()
    {
        if (__fn_AdjustPrioritiesForNewChapter?.IsValid != true) __fn_AdjustPrioritiesForNewChapter = this.FindFunction("AdjustPrioritiesForNewChapter", true);
        var funcManaged = __fn_AdjustPrioritiesForNewChapter;
        byte* paramsPtr = stackalloc byte[68];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetNewFlagPriority;
    /// <summary>
    /// Function: GetNewFlagPriority
    /// </summary>
    public unsafe virtual int GetNewFlagPriority(BmSDK.BmScript.RSeqAct_InformantManager.eInformantZone Zone)
    {
        if (__fn_GetNewFlagPriority?.IsValid != true) __fn_GetNewFlagPriority = this.FindFunction("GetNewFlagPriority", true);
        var funcManaged = __fn_GetNewFlagPriority;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Zone, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_OnLevelLoaded;
    /// <summary>
    /// Function: OnLevelLoaded
    /// </summary>
    public unsafe virtual void OnLevelLoaded()
    {
        if (__fn_OnLevelLoaded?.IsValid != true) __fn_OnLevelLoaded = this.FindFunction("OnLevelLoaded", true);
        var funcManaged = __fn_OnLevelLoaded;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ActiveInPreviousChapter;
    /// <summary>
    /// Function: ActiveInPreviousChapter
    /// </summary>
    public unsafe virtual bool ActiveInPreviousChapter(BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag flag)
    {
        if (__fn_ActiveInPreviousChapter?.IsValid != true) __fn_ActiveInPreviousChapter = this.FindFunction("ActiveInPreviousChapter", true);
        var funcManaged = __fn_ActiveInPreviousChapter;
        byte* paramsPtr = stackalloc byte[56];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(flag, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 52);
    }

    private static BmSDK.Function __fn_ActiveInCurrentChapter;
    /// <summary>
    /// Function: ActiveInCurrentChapter
    /// </summary>
    public unsafe virtual bool ActiveInCurrentChapter(BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag flag)
    {
        if (__fn_ActiveInCurrentChapter?.IsValid != true) __fn_ActiveInCurrentChapter = this.FindFunction("ActiveInCurrentChapter", true);
        var funcManaged = __fn_ActiveInCurrentChapter;
        byte* paramsPtr = stackalloc byte[56];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(flag, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 52);
    }

    private static BmSDK.Function __fn_ActiveInChapter;
    /// <summary>
    /// Function: ActiveInChapter
    /// </summary>
    public unsafe virtual bool ActiveInChapter(BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag flag, int Chapter)
    {
        if (__fn_ActiveInChapter?.IsValid != true) __fn_ActiveInChapter = this.FindFunction("ActiveInChapter", true);
        var funcManaged = __fn_ActiveInChapter;
        byte* paramsPtr = stackalloc byte[60];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(flag, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Chapter, paramsPtr + 52);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 56);
    }

    private static BmSDK.FName __name_Deactivated;
    /// <summary>
    /// Function: Deactivated
    /// </summary>
    public unsafe override void Deactivated()
    {
        if (__name_Deactivated.Index == 0) __name_Deactivated = new("Deactivated");
        var funcManaged = this.FindFunction(__name_Deactivated, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Activated;
    /// <summary>
    /// Function: Activated
    /// </summary>
    public unsafe override void Activated()
    {
        if (__name_Activated.Index == 0) __name_Activated = new("Activated");
        var funcManaged = this.FindFunction(__name_Activated, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Update;
    /// <summary>
    /// Function: Update
    /// </summary>
    public unsafe override bool Update(float DeltaTime)
    {
        if (__name_Update.Index == 0) __name_Update = new("Update");
        var funcManaged = this.FindFunction(__name_Update, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_BlockLevelName;
    /// <summary>
    /// Function: BlockLevelName
    /// </summary>
    public unsafe virtual bool BlockLevelName()
    {
        if (__name_BlockLevelName.Index == 0) __name_BlockLevelName = new("BlockLevelName");
        var funcManaged = this.FindFunction(__name_BlockLevelName, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    /// <summary>
    /// Struct: FInformantFlag
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 52)]
    public partial record struct FInformantFlag
    {
        /// <summary>
        /// StrProperty: FlagName
        /// </summary>
        public unsafe BmSDK.FString FlagName
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        /// <summary>
        /// IntProperty: availableInChapters
        /// </summary>
        public unsafe int availableInChapters_0
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 12); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 12); }; }
        }
        /// <summary>
        /// IntProperty: availableInChapters
        /// </summary>
        public unsafe int availableInChapters_1
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 16); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 16); }; }
        }
        /// <summary>
        /// IntProperty: availableInChapters
        /// </summary>
        public unsafe int availableInChapters_2
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 20); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 20); }; }
        }
        /// <summary>
        /// IntProperty: availableInChapters
        /// </summary>
        public unsafe int availableInChapters_3
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 24); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 24); }; }
        }
        /// <summary>
        /// IntProperty: availableInChapters
        /// </summary>
        public unsafe int availableInChapters_4
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 28); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 28); }; }
        }
        /// <summary>
        /// IntProperty: availableInChapters
        /// </summary>
        public unsafe int availableInChapters_5
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 32); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 32); }; }
        }
        /// <summary>
        /// IntProperty: availableInChapters
        /// </summary>
        public unsafe int availableInChapters_6
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 36); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 36); }; }
        }
        /// <summary>
        /// IntProperty: availableInChapters
        /// </summary>
        public unsafe int availableInChapters_7
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 40); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 40); }; }
        }
        /// <summary>
        /// IntProperty: availableInChapters
        /// </summary>
        public unsafe int availableInChapters_8
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 44); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 44); }; }
        }
        /// <summary>
        /// IntProperty: availableInChapters
        /// </summary>
        public unsafe int availableInChapters_9
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 48); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 48); }; }
        }
    }

    /// <summary>
    /// Enum: eInformantZone
    /// </summary>
    public enum eInformantZone : byte
    {
        eInformantZone_OW_A = 0,
        eInformantZone_OW_C = 1,
        eInformantZone_OW_E = 2,
        eInformantZone_ALL = 3,
        eInformantZone_MAX = 4,
    }

    /// <summary>
    /// ObjectProperty: PData
    /// </summary>
    public unsafe BmSDK.BmGame.RPersistentData PData
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPersistentData>(Ptr + 220); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 220); }
    }

    /// <summary>
    /// ObjectProperty: FlagMan
    /// </summary>
    public unsafe BmSDK.BmGame.RFlagManager FlagMan
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RFlagManager>(Ptr + 224); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 224); }
    }

    /// <summary>
    /// InlineArray{StructProperty}: OW_A_InformantFlags
    /// </summary>
    public InlineArray<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag> OW_A_InformantFlags => new(16, Ptr + 228, 52, this);

    /// <summary>
    /// StructProperty: OW_A_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_A_InformantFlags_0
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 228);
    /// <summary>
    /// StructProperty: OW_A_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_A_InformantFlags_1
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 280);
    /// <summary>
    /// StructProperty: OW_A_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_A_InformantFlags_2
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 332);
    /// <summary>
    /// StructProperty: OW_A_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_A_InformantFlags_3
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 384);
    /// <summary>
    /// StructProperty: OW_A_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_A_InformantFlags_4
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 436);
    /// <summary>
    /// StructProperty: OW_A_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_A_InformantFlags_5
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 488);
    /// <summary>
    /// StructProperty: OW_A_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_A_InformantFlags_6
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 540);
    /// <summary>
    /// StructProperty: OW_A_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_A_InformantFlags_7
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 592);
    /// <summary>
    /// StructProperty: OW_A_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_A_InformantFlags_8
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 644);
    /// <summary>
    /// StructProperty: OW_A_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_A_InformantFlags_9
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 696);
    /// <summary>
    /// StructProperty: OW_A_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_A_InformantFlags_10
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 748);
    /// <summary>
    /// StructProperty: OW_A_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_A_InformantFlags_11
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 800);
    /// <summary>
    /// StructProperty: OW_A_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_A_InformantFlags_12
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 852);
    /// <summary>
    /// StructProperty: OW_A_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_A_InformantFlags_13
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 904);
    /// <summary>
    /// StructProperty: OW_A_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_A_InformantFlags_14
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 956);
    /// <summary>
    /// StructProperty: OW_A_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_A_InformantFlags_15
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 1008);

    /// <summary>
    /// InlineArray{StructProperty}: OW_C_InformantFlags
    /// </summary>
    public InlineArray<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag> OW_C_InformantFlags => new(16, Ptr + 1060, 52, this);

    /// <summary>
    /// StructProperty: OW_C_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_C_InformantFlags_0
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 1060);
    /// <summary>
    /// StructProperty: OW_C_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_C_InformantFlags_1
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 1112);
    /// <summary>
    /// StructProperty: OW_C_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_C_InformantFlags_2
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 1164);
    /// <summary>
    /// StructProperty: OW_C_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_C_InformantFlags_3
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 1216);
    /// <summary>
    /// StructProperty: OW_C_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_C_InformantFlags_4
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 1268);
    /// <summary>
    /// StructProperty: OW_C_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_C_InformantFlags_5
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 1320);
    /// <summary>
    /// StructProperty: OW_C_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_C_InformantFlags_6
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 1372);
    /// <summary>
    /// StructProperty: OW_C_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_C_InformantFlags_7
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 1424);
    /// <summary>
    /// StructProperty: OW_C_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_C_InformantFlags_8
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 1476);
    /// <summary>
    /// StructProperty: OW_C_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_C_InformantFlags_9
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 1528);
    /// <summary>
    /// StructProperty: OW_C_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_C_InformantFlags_10
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 1580);
    /// <summary>
    /// StructProperty: OW_C_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_C_InformantFlags_11
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 1632);
    /// <summary>
    /// StructProperty: OW_C_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_C_InformantFlags_12
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 1684);
    /// <summary>
    /// StructProperty: OW_C_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_C_InformantFlags_13
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 1736);
    /// <summary>
    /// StructProperty: OW_C_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_C_InformantFlags_14
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 1788);
    /// <summary>
    /// StructProperty: OW_C_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_C_InformantFlags_15
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 1840);

    /// <summary>
    /// InlineArray{StructProperty}: OW_E_InformantFlags
    /// </summary>
    public InlineArray<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag> OW_E_InformantFlags => new(16, Ptr + 1892, 52, this);

    /// <summary>
    /// StructProperty: OW_E_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_E_InformantFlags_0
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 1892);
    /// <summary>
    /// StructProperty: OW_E_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_E_InformantFlags_1
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 1944);
    /// <summary>
    /// StructProperty: OW_E_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_E_InformantFlags_2
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 1996);
    /// <summary>
    /// StructProperty: OW_E_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_E_InformantFlags_3
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 2048);
    /// <summary>
    /// StructProperty: OW_E_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_E_InformantFlags_4
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 2100);
    /// <summary>
    /// StructProperty: OW_E_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_E_InformantFlags_5
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 2152);
    /// <summary>
    /// StructProperty: OW_E_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_E_InformantFlags_6
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 2204);
    /// <summary>
    /// StructProperty: OW_E_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_E_InformantFlags_7
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 2256);
    /// <summary>
    /// StructProperty: OW_E_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_E_InformantFlags_8
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 2308);
    /// <summary>
    /// StructProperty: OW_E_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_E_InformantFlags_9
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 2360);
    /// <summary>
    /// StructProperty: OW_E_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_E_InformantFlags_10
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 2412);
    /// <summary>
    /// StructProperty: OW_E_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_E_InformantFlags_11
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 2464);
    /// <summary>
    /// StructProperty: OW_E_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_E_InformantFlags_12
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 2516);
    /// <summary>
    /// StructProperty: OW_E_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_E_InformantFlags_13
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 2568);
    /// <summary>
    /// StructProperty: OW_E_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_E_InformantFlags_14
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 2620);
    /// <summary>
    /// StructProperty: OW_E_InformantFlags
    /// </summary>
    public unsafe ref BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag OW_E_InformantFlags_15
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_InformantManager.FInformantFlag>(Ptr + 2672);

    /// <summary>
    /// BoolProperty: bDrawDebug
    /// </summary>
    public unsafe bool bDrawDebug
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 2724) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 2724); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 2724); }
    }

    /// <summary>
    /// BoolProperty: bDebugSetAllFlags
    /// </summary>
    public unsafe bool bDebugSetAllFlags
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 2724) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 2724); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 2724); }
    }

    /// <summary>
    /// BoolProperty: bDebugImmediatelySetFlagsOnInterrogate
    /// </summary>
    public unsafe bool bDebugImmediatelySetFlagsOnInterrogate
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 2724) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 2724); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 2724); }
    }

    /// <summary>
    /// BoolProperty: bActivated
    /// </summary>
    public unsafe bool bActivated
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 2724) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 2724); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 2724); }
    }
}
