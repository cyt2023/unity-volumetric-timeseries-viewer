using System.Collections.Generic;
using UnityEngine;

public class LoggingManager : MonoBehaviour
{
    [SerializeField]
    private StudyManager m_studyManager;

    public StudyManager StudyManager { get => m_studyManager; private set => m_studyManager = value; }

    [SerializeField]
    private ManipulationEventLogger m_manipulationEventLogger;

    [SerializeField]
    private CameraEventLogger m_cameraEventLogger;

    //[SerializeField]
    //private bool m_debugMode;

    private static LoggingManager m_instance;
    public static LoggingManager Instance { get { return m_instance; } }

    private List<ManipulationEventDataObject> m_manipulationEventDataPoints = new List<ManipulationEventDataObject>();


    // Here Need a NetworkObject

    private void Awake()
    {
        // 单例模式
        if (m_instance != null && m_instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            m_instance = this;
            // m_instance.StartLogging();
        }

        m_cameraEventLogger.gameObject.SetActive(false);
    }


    public void StartLogging() {
        m_manipulationEventLogger?.StartListening();
        m_cameraEventLogger.gameObject.SetActive(true);
        //StartCoroutine(Loop());
    }


    public void StopLogging() {
        Debug.Log("<pf> LoggingManager start logging.");
        Debug.Log(m_manipulationEventLogger);
        m_manipulationEventLogger?.StopListening();
        m_cameraEventLogger.gameObject.SetActive(false);

        //StopCoroutine(Loop());
    }

    //IEnumerator Loop()
    //{
    //    while (true)
    //    {
    //        yield return new WaitForSeconds(2);
    //        if (m_manipulationEventDataPoints.Count != 0) {

    //            // organize (maybe serielize the objects) that can be sent via UnityHttpServer
    //            // send via httpserver
    //            //m_manipulationEventDataPoints.Clear();               
    //        }
    //    }
    //}


    public void InvokeManipulationEvent(ManipulationEventArgs a_args)
    {
        if (m_manipulationEventLogger != null)
        {
            Debug.Log("<pf> LoggingManager invoking manipulation event.");
            m_manipulationEventLogger.InvokeCustomEvent(a_args);
        }
        else
        {
            Debug.Log("<pf> Could not log manipulation event. Manipulation event logger not initialized.");
        }
    }


    //public void OnEventTriggered<T>(T a_event) where T : BaseLoggingDataObject
    //{

    //       // use network to send data
    //       // maybe can store first, and send together

    //}

    public void OnManipulationEventTriggered(ManipulationEventDataObject dataPoint) {
        //m_manipulationEventDataPoints.Add(dataPoint);
        Debug.Log("准备发送数据到后端");
        StartCoroutine(NetworkSupporter.Instance.RecordManipulationEvent(dataPoint));
    }

    public void OnCameraEventTriggered(CameraEventDataObject dataPoint) {
        StartCoroutine(NetworkSupporter.Instance.RecordCameraEvent(dataPoint));
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
