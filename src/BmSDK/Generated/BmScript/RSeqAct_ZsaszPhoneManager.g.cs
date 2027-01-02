namespace BmSDK.BmScript;

public partial class RSeqAct_ZsaszPhoneManager : BmSDK.Engine.SeqAct_Latent, BmSDK.BmGame.RHUDInterface, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmScript.RSeqAct_ZsaszPhoneManager", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RSeqAct_ZsaszPhoneManager.
    /// </summary>
    public static RSeqAct_ZsaszPhoneManager DefaultObject => (RSeqAct_ZsaszPhoneManager)StaticClass().DefaultObject;

    internal RSeqAct_ZsaszPhoneManager() { }

    /// <summary>
    /// Constructs a new RSeqAct_ZsaszPhoneManager
    /// </summary>
    public RSeqAct_ZsaszPhoneManager(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, RSeqAct_ZsaszPhoneManager Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RSeqAct_ZsaszPhoneManager(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RSeqAct_ZsaszPhoneManager>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_ZsaszPhoneManager>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RSeqAct_ZsaszPhoneManager>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_ZsaszPhoneManager>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_ZsaszPhoneManager>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_ZsaszPhoneManager>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RSeqAct_ZsaszPhoneManager>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RSeqAct_ZsaszPhoneManager>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_GetObjClassVersion;
    public unsafe static int GetObjClassVersion()
    {
        if (__fn_GetObjClassVersion?.IsValid != true) __fn_GetObjClassVersion = StaticClass().DefaultObject.FindFunction("GetObjClassVersion", true);
        var funcManaged = __fn_GetObjClassVersion;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(StaticClass().DefaultObject.Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_CheckInputs;
    public unsafe virtual void CheckInputs()
    {
        if (__fn_CheckInputs?.IsValid != true) __fn_CheckInputs = this.FindFunction("CheckInputs", true);
        var funcManaged = __fn_CheckInputs;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PhoneStoppedRinging;
    public unsafe virtual void PhoneStoppedRinging(BmSDK.BmScript.RZsaszPhone Phone)
    {
        if (__fn_PhoneStoppedRinging?.IsValid != true) __fn_PhoneStoppedRinging = this.FindFunction("PhoneStoppedRinging", true);
        var funcManaged = __fn_PhoneStoppedRinging;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Phone, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PhoneStartedRinging;
    public unsafe virtual void PhoneStartedRinging(BmSDK.BmScript.RZsaszPhone Phone)
    {
        if (__fn_PhoneStartedRinging?.IsValid != true) __fn_PhoneStartedRinging = this.FindFunction("PhoneStartedRinging", true);
        var funcManaged = __fn_PhoneStartedRinging;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Phone, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ClearSurvillanceTargetPhone;
    public unsafe virtual void ClearSurvillanceTargetPhone(BmSDK.BmScript.RZsaszPhone Phone)
    {
        if (__name_ClearSurvillanceTargetPhone.Index == 0) __name_ClearSurvillanceTargetPhone = new("ClearSurvillanceTargetPhone");
        var funcManaged = this.FindFunction(__name_ClearSurvillanceTargetPhone, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Phone, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetSurveillanceTargetPhone;
    public unsafe virtual void SetSurveillanceTargetPhone(BmSDK.BmScript.RZsaszPhone Phone)
    {
        if (__name_SetSurveillanceTargetPhone.Index == 0) __name_SetSurveillanceTargetPhone = new("SetSurveillanceTargetPhone");
        var funcManaged = this.FindFunction(__name_SetSurveillanceTargetPhone, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Phone, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HasRaceBeenCompleted;
    public unsafe virtual bool HasRaceBeenCompleted(int race)
    {
        if (__fn_HasRaceBeenCompleted?.IsValid != true) __fn_HasRaceBeenCompleted = this.FindFunction("HasRaceBeenCompleted", true);
        var funcManaged = __fn_HasRaceBeenCompleted;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(race, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetNumRacesAvailable;
    public unsafe virtual int GetNumRacesAvailable()
    {
        if (__fn_GetNumRacesAvailable?.IsValid != true) __fn_GetNumRacesAvailable = this.FindFunction("GetNumRacesAvailable", true);
        var funcManaged = __fn_GetNumRacesAvailable;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_SetNumRacesAvailable;
    public unsafe virtual void SetNumRacesAvailable(int NumAvailable)
    {
        if (__fn_SetNumRacesAvailable?.IsValid != true) __fn_SetNumRacesAvailable = this.FindFunction("SetNumRacesAvailable", true);
        var funcManaged = __fn_SetNumRacesAvailable;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NumAvailable, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetNumRacesCompleted;
    public unsafe virtual int GetNumRacesCompleted()
    {
        if (__fn_GetNumRacesCompleted?.IsValid != true) __fn_GetNumRacesCompleted = this.FindFunction("GetNumRacesCompleted", true);
        var funcManaged = __fn_GetNumRacesCompleted;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_ClearMapMarker;
    public unsafe virtual void ClearMapMarker()
    {
        if (__fn_ClearMapMarker?.IsValid != true) __fn_ClearMapMarker = this.FindFunction("ClearMapMarker", true);
        var funcManaged = __fn_ClearMapMarker;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetMapMarker;
    public unsafe virtual void SetMapMarker(BmSDK.BmScript.RZsaszPhone Phone)
    {
        if (__fn_SetMapMarker?.IsValid != true) __fn_SetMapMarker = this.FindFunction("SetMapMarker", true);
        var funcManaged = __fn_SetMapMarker;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Phone, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UndoRaceRejections;
    public unsafe virtual void UndoRaceRejections()
    {
        if (__fn_UndoRaceRejections?.IsValid != true) __fn_UndoRaceRejections = this.FindFunction("UndoRaceRejections", true);
        var funcManaged = __fn_UndoRaceRejections;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ResetReadyToStartRace;
    public unsafe virtual void ResetReadyToStartRace()
    {
        if (__fn_ResetReadyToStartRace?.IsValid != true) __fn_ResetReadyToStartRace = this.FindFunction("ResetReadyToStartRace", true);
        var funcManaged = __fn_ResetReadyToStartRace;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PhoneDecidedToRing;
    public unsafe virtual void PhoneDecidedToRing(BmSDK.BmScript.RZsaszPhone Phone)
    {
        if (__fn_PhoneDecidedToRing?.IsValid != true) __fn_PhoneDecidedToRing = this.FindFunction("PhoneDecidedToRing", true);
        var funcManaged = __fn_PhoneDecidedToRing;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Phone, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CompleteCurrentRace;
    public unsafe virtual void CompleteCurrentRace()
    {
        if (__fn_CompleteCurrentRace?.IsValid != true) __fn_CompleteCurrentRace = this.FindFunction("CompleteCurrentRace", true);
        var funcManaged = __fn_CompleteCurrentRace;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FailCurrentRace;
    public unsafe virtual void FailCurrentRace()
    {
        if (__fn_FailCurrentRace?.IsValid != true) __fn_FailCurrentRace = this.FindFunction("FailCurrentRace", true);
        var funcManaged = __fn_FailCurrentRace;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartCurrentRace;
    public unsafe virtual void StartCurrentRace()
    {
        if (__fn_StartCurrentRace?.IsValid != true) __fn_StartCurrentRace = this.FindFunction("StartCurrentRace", true);
        var funcManaged = __fn_StartCurrentRace;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetupRace;
    public unsafe virtual void SetupRace(int race, BmSDK.BmScript.RZsaszPhone Phone)
    {
        if (__fn_SetupRace?.IsValid != true) __fn_SetupRace = this.FindFunction("SetupRace", true);
        var funcManaged = __fn_SetupRace;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(race, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Phone, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EnablePhones;
    public unsafe virtual void EnablePhones()
    {
        if (__fn_EnablePhones?.IsValid != true) __fn_EnablePhones = this.FindFunction("EnablePhones", true);
        var funcManaged = __fn_EnablePhones;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DisablePhones;
    public unsafe virtual void DisablePhones()
    {
        if (__fn_DisablePhones?.IsValid != true) __fn_DisablePhones = this.FindFunction("DisablePhones", true);
        var funcManaged = __fn_DisablePhones;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RequestEnable;
    public unsafe virtual void RequestEnable(bool bEnable)
    {
        if (__fn_RequestEnable?.IsValid != true) __fn_RequestEnable = this.FindFunction("RequestEnable", true);
        var funcManaged = __fn_RequestEnable;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bEnable, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Deactivated;
    public unsafe override void Deactivated()
    {
        if (__name_Deactivated.Index == 0) __name_Deactivated = new("Deactivated");
        var funcManaged = this.FindFunction(__name_Deactivated, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Activated;
    public unsafe override void Activated()
    {
        if (__name_Activated.Index == 0) __name_Activated = new("Activated");
        var funcManaged = this.FindFunction(__name_Activated, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnInteract;
    public unsafe virtual void OnInteract(BmSDK.BmScript.RZsaszPhone Phone)
    {
        if (__fn_OnInteract?.IsValid != true) __fn_OnInteract = this.FindFunction("OnInteract", true);
        var funcManaged = __fn_OnInteract;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Phone, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DbgPrintState;
    public unsafe virtual void DbgPrintState()
    {
        if (__fn_DbgPrintState?.IsValid != true) __fn_DbgPrintState = this.FindFunction("DbgPrintState", true);
        var funcManaged = __fn_DbgPrintState;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetLikelihoodOfEligiblePhoneRinging;
    public unsafe virtual float GetLikelihoodOfEligiblePhoneRinging()
    {
        if (__fn_GetLikelihoodOfEligiblePhoneRinging?.IsValid != true) __fn_GetLikelihoodOfEligiblePhoneRinging = this.FindFunction("GetLikelihoodOfEligiblePhoneRinging", true);
        var funcManaged = __fn_GetLikelihoodOfEligiblePhoneRinging;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetNumEligiblePhones;
    public unsafe virtual int GetNumEligiblePhones()
    {
        if (__fn_GetNumEligiblePhones?.IsValid != true) __fn_GetNumEligiblePhones = this.FindFunction("GetNumEligiblePhones", true);
        var funcManaged = __fn_GetNumEligiblePhones;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_BMInPhoneVolume;
    public unsafe virtual void BMInPhoneVolume(BmSDK.BmScript.RZsaszPhone Phone)
    {
        if (__fn_BMInPhoneVolume?.IsValid != true) __fn_BMInPhoneVolume = this.FindFunction("BMInPhoneVolume", true);
        var funcManaged = __fn_BMInPhoneVolume;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Phone, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InterruptPhoneRinging;
    public unsafe virtual bool InterruptPhoneRinging()
    {
        if (__fn_InterruptPhoneRinging?.IsValid != true) __fn_InterruptPhoneRinging = this.FindFunction("InterruptPhoneRinging", true);
        var funcManaged = __fn_InterruptPhoneRinging;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_CheckForInterruption;
    public unsafe virtual void CheckForInterruption()
    {
        if (__fn_CheckForInterruption?.IsValid != true) __fn_CheckForInterruption = this.FindFunction("CheckForInterruption", true);
        var funcManaged = __fn_CheckForInterruption;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CheckForRaceAbandonmentPrompt;
    public unsafe virtual bool CheckForRaceAbandonmentPrompt()
    {
        if (__fn_CheckForRaceAbandonmentPrompt?.IsValid != true) __fn_CheckForRaceAbandonmentPrompt = this.FindFunction("CheckForRaceAbandonmentPrompt", true);
        var funcManaged = __fn_CheckForRaceAbandonmentPrompt;
        byte* paramsPtr = stackalloc byte[76];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_CheckForStoppingRinging;
    public unsafe virtual void CheckForStoppingRinging()
    {
        if (__fn_CheckForStoppingRinging?.IsValid != true) __fn_CheckForStoppingRinging = this.FindFunction("CheckForStoppingRinging", true);
        var funcManaged = __fn_CheckForStoppingRinging;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PollPhoneVolumes;
    public unsafe virtual void PollPhoneVolumes()
    {
        if (__fn_PollPhoneVolumes?.IsValid != true) __fn_PollPhoneVolumes = this.FindFunction("PollPhoneVolumes", true);
        var funcManaged = __fn_PollPhoneVolumes;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsBMInPhonesVolume;
    public unsafe virtual bool IsBMInPhonesVolume(BmSDK.BmScript.RZsaszPhone Phone)
    {
        if (__fn_IsBMInPhonesVolume?.IsValid != true) __fn_IsBMInPhonesVolume = this.FindFunction("IsBMInPhonesVolume", true);
        var funcManaged = __fn_IsBMInPhonesVolume;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Phone, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_CheckForRace5Fakeout;
    public unsafe virtual void CheckForRace5Fakeout()
    {
        if (__fn_CheckForRace5Fakeout?.IsValid != true) __fn_CheckForRace5Fakeout = this.FindFunction("CheckForRace5Fakeout", true);
        var funcManaged = __fn_CheckForRace5Fakeout;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StopPhonesRinging;
    public unsafe virtual void StopPhonesRinging()
    {
        if (__fn_StopPhonesRinging?.IsValid != true) __fn_StopPhonesRinging = this.FindFunction("StopPhonesRinging", true);
        var funcManaged = __fn_StopPhonesRinging;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartPhoneRinging;
    public unsafe virtual void StartPhoneRinging(BmSDK.BmScript.RZsaszPhone Phone)
    {
        if (__fn_StartPhoneRinging?.IsValid != true) __fn_StartPhoneRinging = this.FindFunction("StartPhoneRinging", true);
        var funcManaged = __fn_StartPhoneRinging;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Phone, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetPhoneFromIndex;
    public unsafe virtual BmSDK.BmScript.RZsaszPhone GetPhoneFromIndex(int Index)
    {
        if (__fn_GetPhoneFromIndex?.IsValid != true) __fn_GetPhoneFromIndex = this.FindFunction("GetPhoneFromIndex", true);
        var funcManaged = __fn_GetPhoneFromIndex;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Index, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RZsaszPhone>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetPhoneIndex;
    public unsafe virtual int GetPhoneIndex(BmSDK.BmScript.RZsaszPhone inPhone)
    {
        if (__fn_GetPhoneIndex?.IsValid != true) __fn_GetPhoneIndex = this.FindFunction("GetPhoneIndex", true);
        var funcManaged = __fn_GetPhoneIndex;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(inPhone, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetPhoneRace;
    public unsafe virtual int GetPhoneRace(BmSDK.BmScript.RZsaszPhone inPhone)
    {
        if (__fn_GetPhoneRace?.IsValid != true) __fn_GetPhoneRace = this.FindFunction("GetPhoneRace", true);
        var funcManaged = __fn_GetPhoneRace;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(inPhone, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_ShutdownHUD;
    public unsafe virtual void ShutdownHUD()
    {
        if (__fn_ShutdownHUD?.IsValid != true) __fn_ShutdownHUD = this.FindFunction("ShutdownHUD", true);
        var funcManaged = __fn_ShutdownHUD;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InitHUD;
    public unsafe virtual void InitHUD()
    {
        if (__fn_InitHUD?.IsValid != true) __fn_InitHUD = this.FindFunction("InitHUD", true);
        var funcManaged = __fn_InitHUD;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DrawHUD;
    public unsafe virtual void DrawHUD(BmSDK.Engine.Canvas Canvas)
    {
        if (__fn_DrawHUD?.IsValid != true) __fn_DrawHUD = this.FindFunction("DrawHUD", true);
        var funcManaged = __fn_DrawHUD;
        byte* paramsPtr = stackalloc byte[56];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Canvas, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CheckAutoDisable;
    public unsafe virtual void CheckAutoDisable()
    {
        if (__fn_CheckAutoDisable?.IsValid != true) __fn_CheckAutoDisable = this.FindFunction("CheckAutoDisable", true);
        var funcManaged = __fn_CheckAutoDisable;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DoesRaceExclusionAffectRace;
    public unsafe virtual bool DoesRaceExclusionAffectRace(int exclusion, int race)
    {
        if (__fn_DoesRaceExclusionAffectRace?.IsValid != true) __fn_DoesRaceExclusionAffectRace = this.FindFunction("DoesRaceExclusionAffectRace", true);
        var funcManaged = __fn_DoesRaceExclusionAffectRace;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(exclusion, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(race, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_IsRaceExclusionActive;
    public unsafe virtual bool IsRaceExclusionActive(int exclusion)
    {
        if (__fn_IsRaceExclusionActive?.IsValid != true) __fn_IsRaceExclusionActive = this.FindFunction("IsRaceExclusionActive", true);
        var funcManaged = __fn_IsRaceExclusionActive;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(exclusion, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_dbgPrintExclusions;
    public unsafe virtual void dbgPrintExclusions()
    {
        if (__fn_dbgPrintExclusions?.IsValid != true) __fn_dbgPrintExclusions = this.FindFunction("dbgPrintExclusions", true);
        var funcManaged = __fn_dbgPrintExclusions;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_dbgGetExclusionString;
    public unsafe virtual void dbgGetExclusionString(int exclusion, out BmSDK.FString Str)
    {
        if (__fn_dbgGetExclusionString?.IsValid != true) __fn_dbgGetExclusionString = this.FindFunction("dbgGetExclusionString", true);
        var funcManaged = __fn_dbgGetExclusionString;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(exclusion, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        Str = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 4);
        return;
    }

    private static BmSDK.Function __fn_SpecialPhoneOnly;
    public unsafe virtual bool SpecialPhoneOnly()
    {
        if (__fn_SpecialPhoneOnly?.IsValid != true) __fn_SpecialPhoneOnly = this.FindFunction("SpecialPhoneOnly", true);
        var funcManaged = __fn_SpecialPhoneOnly;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_Update;
    public unsafe override bool Update(float DeltaTime)
    {
        if (__name_Update.Index == 0) __name_Update = new("Update");
        var funcManaged = this.FindFunction(__name_Update, false);
        byte* paramsPtr = stackalloc byte[52];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_BlockLevelName;
    public unsafe virtual bool BlockLevelName()
    {
        if (__name_BlockLevelName.Index == 0) __name_BlockLevelName = new("BlockLevelName");
        var funcManaged = this.FindFunction(__name_BlockLevelName, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    [StructLayout(LayoutKind.Explicit, Size = 36)]
    public partial record struct FraceFlagExclusion
    {
        public unsafe BmSDK.TArray<BmSDK.FString> excludeIfSet
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FString>>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        public unsafe BmSDK.TArray<BmSDK.FString> excludeIfNotSet
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FString>>(Ptr + 12); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 12); }; }
        }

        public unsafe BmSDK.TArray<int> races
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<int>>(Ptr + 24); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 24); }; }
        }

        public readonly bool Equals(FraceFlagExclusion other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    [StructLayout(LayoutKind.Explicit, Size = 24)]
    public partial record struct FPhoneRace
    {
        public unsafe BmSDK.BmScript.RZsaszPhone Phones_0
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RZsaszPhone>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }
        public unsafe BmSDK.BmScript.RZsaszPhone Phones_1
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RZsaszPhone>(Ptr + 4); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4); }; }
        }

        public unsafe float TimeLimit
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8); }; }
        }

        public unsafe int startPhone
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 12); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 12); }; }
        }

        public unsafe float lastRejectionTime_0
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 16); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 16); }; }
        }
        public unsafe float lastRejectionTime_1
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 20); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 20); }; }
        }

        public readonly bool Equals(FPhoneRace other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    public unsafe BmSDK.Engine.RInteractionClass PhoneVolumeArray
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.RInteractionClass>(Ptr + 220); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 220); }
    }

    public InlineArray<BmSDK.BmScript.RSeqAct_ZsaszPhoneManager.FPhoneRace> phoneRaces => new(8, Ptr + 224, 24, this);

    public unsafe ref BmSDK.BmScript.RSeqAct_ZsaszPhoneManager.FPhoneRace phoneRaces_0
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_ZsaszPhoneManager.FPhoneRace>(Ptr + 224);
    public unsafe ref BmSDK.BmScript.RSeqAct_ZsaszPhoneManager.FPhoneRace phoneRaces_1
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_ZsaszPhoneManager.FPhoneRace>(Ptr + 248);
    public unsafe ref BmSDK.BmScript.RSeqAct_ZsaszPhoneManager.FPhoneRace phoneRaces_2
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_ZsaszPhoneManager.FPhoneRace>(Ptr + 272);
    public unsafe ref BmSDK.BmScript.RSeqAct_ZsaszPhoneManager.FPhoneRace phoneRaces_3
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_ZsaszPhoneManager.FPhoneRace>(Ptr + 296);
    public unsafe ref BmSDK.BmScript.RSeqAct_ZsaszPhoneManager.FPhoneRace phoneRaces_4
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_ZsaszPhoneManager.FPhoneRace>(Ptr + 320);
    public unsafe ref BmSDK.BmScript.RSeqAct_ZsaszPhoneManager.FPhoneRace phoneRaces_5
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_ZsaszPhoneManager.FPhoneRace>(Ptr + 344);
    public unsafe ref BmSDK.BmScript.RSeqAct_ZsaszPhoneManager.FPhoneRace phoneRaces_6
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_ZsaszPhoneManager.FPhoneRace>(Ptr + 368);
    public unsafe ref BmSDK.BmScript.RSeqAct_ZsaszPhoneManager.FPhoneRace phoneRaces_7
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RSeqAct_ZsaszPhoneManager.FPhoneRace>(Ptr + 392);

    public unsafe float timeBetweenRaces
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 416); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 416); }
    }

    public unsafe float phoneRejectionDuration
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 420); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 420); }
    }

    public unsafe float stopRingingDistance
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 424); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 424); }
    }

    public unsafe float stopRingingTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 428); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 428); }
    }

    public unsafe float volumePollInterval
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 432); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 432); }
    }

    public unsafe float race5Fakeout_DistOutOfRangeToStart
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 436); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 436); }
    }

    public unsafe float race5Fakeout_DistOutOfRangeToFinish
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 440); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 440); }
    }

    public unsafe float lastVolumePollTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 444); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 444); }
    }

    public unsafe float lastRaceCompletionTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 448); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 448); }
    }

    public unsafe float lastPhoneIgnoredTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 452); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 452); }
    }

    public unsafe bool bPhonesDisabled_ByRequest
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 456); }
    }

    public unsafe bool bPhonesDisabled_Auto
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 456); }
    }

    public unsafe bool bRegisteredWithPhones
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 456); }
    }

    public unsafe bool bDrawDebug
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 456); }
    }

    public unsafe bool startedRace5FakeOut
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 456); }
    }

    public unsafe bool finishedRace5FakeOut
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456) & 32) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456); var newMask = value ? (currentMask | 32) : (currentMask & ~32); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 456); }
    }

    public unsafe bool bRace1IntroInProgress
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456) & 64) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456); var newMask = value ? (currentMask | 64) : (currentMask & ~64); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 456); }
    }

    public unsafe bool bmPreviouslyInRingingPhoneVolume
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456) & 128) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456); var newMask = value ? (currentMask | 128) : (currentMask & ~128); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 456); }
    }

    public unsafe bool bNeedsToBeInvisibleToHelicopters
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456) & 256) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456); var newMask = value ? (currentMask | 256) : (currentMask & ~256); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 456); }
    }

    public unsafe bool bHasSetInvisibleToHelicopters
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456) & 512) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456); var newMask = value ? (currentMask | 512) : (currentMask & ~512); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 456); }
    }

    public unsafe bool bRaceInProgressFlagSet
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456) & 1024) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456); var newMask = value ? (currentMask | 1024) : (currentMask & ~1024); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 456); }
    }

    public unsafe bool bRaceInProgressFlagVal
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456) & 2048) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456); var newMask = value ? (currentMask | 2048) : (currentMask & ~2048); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 456); }
    }

    public unsafe bool bWasInInteractRange
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456) & 4096) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456); var newMask = value ? (currentMask | 4096) : (currentMask & ~4096); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 456); }
    }

    public unsafe bool bShowingRaceAbandonmentPrompt
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456) & 8192) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456); var newMask = value ? (currentMask | 8192) : (currentMask & ~8192); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 456); }
    }

    public unsafe bool bRaceStarted
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456) & 16384) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456); var newMask = value ? (currentMask | 16384) : (currentMask & ~16384); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 456); }
    }

    public unsafe int currentRace
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 460); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 460); }
    }

    public unsafe int numRejections
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 464); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 464); }
    }

    public unsafe BmSDK.BmGame.RSeqAct_HUDTimer raceTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RSeqAct_HUDTimer>(Ptr + 468); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 468); }
    }

    public unsafe BmSDK.BmGame.RPersistentData PData
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPersistentData>(Ptr + 472); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 472); }
    }

    public unsafe float lastPhoneApproachTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 476); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 476); }
    }

    public unsafe float phoneStartedRingingTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 480); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 480); }
    }

    public unsafe float distFromPhone
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 484); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 484); }
    }

    public unsafe float noApproachGracePeriod
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 488); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 488); }
    }

    public unsafe float noApproachTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 492); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 492); }
    }

    public unsafe BmSDK.BmGame.RObjectiveMarker PhoneWaypoint
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RObjectiveMarker>(Ptr + 496); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 496); }
    }

    public unsafe BmSDK.BmScript.RZsaszPhone suppressedPhone
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RZsaszPhone>(Ptr + 500); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 500); }
    }

    public unsafe BmSDK.BmScript.RZsaszPhone deferredSavePhone
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RZsaszPhone>(Ptr + 504); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 504); }
    }

    public unsafe float deferredSaveTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 508); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 508); }
    }

    public unsafe float deferredSaveDelay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 512); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 512); }
    }

    public unsafe BmSDK.TArray<BmSDK.BmScript.RSeqAct_ZsaszPhoneManager.FraceFlagExclusion> raceFlagExclusions
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmScript.RSeqAct_ZsaszPhoneManager.FraceFlagExclusion>>(Ptr + 516); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 516); }
    }

    public unsafe BmSDK.BmScript.RZsaszPhone specialPrequelPhone
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RZsaszPhone>(Ptr + 528); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 528); }
    }

    public unsafe float difficultyTimeModifier_Easy
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 532); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 532); }
    }

    public InlineArray<float> difficultyTimeModifiers_Normal => new(8, Ptr + 536, 4, this);

    public unsafe float difficultyTimeModifiers_Normal_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 536); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 536); }
    }
    public unsafe float difficultyTimeModifiers_Normal_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 540); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 540); }
    }
    public unsafe float difficultyTimeModifiers_Normal_2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 544); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 544); }
    }
    public unsafe float difficultyTimeModifiers_Normal_3
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 548); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 548); }
    }
    public unsafe float difficultyTimeModifiers_Normal_4
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 552); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 552); }
    }
    public unsafe float difficultyTimeModifiers_Normal_5
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 556); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 556); }
    }
    public unsafe float difficultyTimeModifiers_Normal_6
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 560); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 560); }
    }
    public unsafe float difficultyTimeModifiers_Normal_7
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 564); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 564); }
    }

    public unsafe float lastRacePhoneApproachTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 568); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 568); }
    }

    public unsafe float noPromptDist
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 572); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 572); }
    }

    public unsafe float timeBeforeFirstRaceAbandonPrompt
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 576); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 576); }
    }

    public unsafe float timeBeforeRaceAbandonPrompt
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 580); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 580); }
    }

    public unsafe float dontWantPromptTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 584); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 584); }
    }

    public unsafe float timeBeforeRaceAbandonPromptDisable
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 588); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 588); }
    }

    public unsafe float interactedWithPhoneTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 592); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 592); }
    }

    public unsafe int race5FakeOutPhoneIndex
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 596); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 596); }
    }
}
