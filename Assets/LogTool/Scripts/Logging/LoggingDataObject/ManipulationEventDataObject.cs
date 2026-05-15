public class ManipulationEventDataObject : BaseLoggingDataObject
{
    public override LoggingDataType Type => LoggingDataType.ManipulationEvent;

    public string EventStartTime;

    //public double Time;

    //public double Duration;

    public string LogCounter;

    public string EventName;

    public string ActionValue;

    public string ActionValueType;

    public string TargetedVrtlObjId;

    public string IsTargetedVrtlObjSelected;

    public string TargetedVrtlObjPosition;

    public string TargetedVrtlObjRotation;

    public string TargetedVrtlObjScale;

    public string CameraPosition;

    public string CameraRotation;

    public string CapturedSreenshot;


    public ManipulationEventDataObject() : base() { }

    public ManipulationEventDataObject(StudyManager a_studyManager) :
        base(a_studyManager)
    {

    }
}
