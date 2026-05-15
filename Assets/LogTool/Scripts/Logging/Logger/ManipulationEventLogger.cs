using UnityEngine;
using UnityEngine.Events;

public class ManipulationEventLogger : BaseEventLogger
{
    [SerializeField]
    private LoggingManager m_loggingManager; // This can be omitted and replaced by LoggingManager.Instance

    private readonly UnityEvent<ManipulationEventArgs> m_customEvent = new UnityEvent<ManipulationEventArgs>();

    public override void StartListening()
    {
        m_customEvent.AddListener(OnManipulationEventReceived);
    }

    public override void StopListening()
    {
        m_customEvent.RemoveAllListeners();
    }

    public void InvokeCustomEvent(ManipulationEventArgs a_args) {
        m_customEvent.Invoke(a_args);
    }

    private void OnManipulationEventReceived(ManipulationEventArgs a_args)
    {
        ManipulationEventDataObject customEventDataObject = new ManipulationEventDataObject(m_loggingManager.StudyManager)
        {
            LogCounter = a_args.LogCounter,
            EventStartTime = a_args.StartTime,
            EventName = a_args.EventName,
            ActionValue = a_args.ActionValue,
            ActionValueType = a_args.ActionValueType,
            TargetedVrtlObjId = a_args.TargetedVrtlObjId,
            IsTargetedVrtlObjSelected = a_args.IsTargetedVrtlObjSelected,
            TargetedVrtlObjPosition = a_args.TargetedVrtlObjPosition,
            TargetedVrtlObjRotation = a_args.TargetedVrtlObjRotation,
            TargetedVrtlObjScale = a_args.TargetedVrtlObjScale,
            CameraPosition = a_args.CameraPosition,
            CameraRotation = a_args.CameraRotation,
            CapturedSreenshot = a_args.CapturedSreenshot
        };
    m_loggingManager.OnManipulationEventTriggered(customEventDataObject);
    }
}



public class ManipulationEventArgs
{

    // Is it ok to omit {get; set;}?
    public string LogCounter { get; set; }

    public string StartTime { get; set; }

    public string EventName { get; set; }

    public string ActionValue { get; set; }

    public string ActionValueType { get; set; }

    public string TargetedVrtlObjId { get; set; }

    public string IsTargetedVrtlObjSelected { get; set; }

    public string TargetedVrtlObjPosition { get; set; }

    public string TargetedVrtlObjRotation { get; set; }

    public string TargetedVrtlObjScale { get; set; }

    public string CameraPosition { get; set; }

    public string CameraRotation { get; set; }

    public string CapturedSreenshot { get; set; }


    public ManipulationEventArgs(

     string a_logCounter,

     string a_startTime,

     string a_eventName,

     string a_actionValue,

     string a_actionValueType,

     string a_targetedVirtualObjectId,

     string a_isSelected,

     string a_position,

     string a_rotation,

     string a_scale,

     string a_cameraPosition,

     string a_cameraRotation,

     string a_capturedScreenshot)
    {
        LogCounter = a_logCounter;
        StartTime = a_startTime;
        EventName = a_eventName;
        ActionValue = a_actionValue;
        ActionValueType = a_actionValueType;
        TargetedVrtlObjId = a_targetedVirtualObjectId;
        IsTargetedVrtlObjSelected = a_isSelected;
        TargetedVrtlObjPosition = a_position;
        TargetedVrtlObjRotation = a_rotation;
        TargetedVrtlObjScale = a_scale;
        CameraPosition = a_cameraPosition;
        CameraRotation = a_cameraRotation;
        CapturedSreenshot = a_capturedScreenshot;
    }
}