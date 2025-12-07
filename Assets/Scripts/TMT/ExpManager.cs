using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TMT
{
    public class ExpManager : MonoBehaviour
    {
        public struct TrialData : ICSVConvertible
        {
            public string subjectID;

            public float takeoverInterval;

            public float trafficDensity;

            public float takeoverTime;

            public float maxAccel;

            public float timeToCollision;

            public string GetCSVHeader() => "被试编号,持续时间,交通密度,接管反应时间,最大合加速度,最小碰撞时间";

            public string ToCSV() => $"{subjectID},{takeoverInterval / 60f:F1}分钟,每公里{trafficDensity:F0}辆车,{takeoverTime:F3},{maxAccel:F3},{timeToCollision:F3}";
        }

        public int condition = -1;

        [SerializeField] float[] takeoverIntervals;

        private int takeoverIntervalIndex;

        public float TakeoverInterval => takeoverIntervals[takeoverIntervalIndex];

        [SerializeField] float takeoverDistance = 150f;

        [SerializeField] float[] trafficDensities;

        private int trafficDensityIndex;

        public float TrafficDensity => trafficDensities[trafficDensityIndex];

        [SerializeField] GameObject[] traffics;

        public Transform hazard;

        // 数据记录

        private TrialData trialData = new() { timeToCollision = -1f, takeoverTime = -1f };

        private float takeoverStartTime = -1f;

        private bool isRecording = false;

        [SerializeField] CarController selfController;

        [SerializeField] AutoCarController frontController;

        [SerializeField] Transform detector;

        private RaycastHit[] detectionHits = new RaycastHit[10];

        private void Start()
        {
            if (condition >= 0)
            {
                GlobalData.condition = condition;
            }
            SetupConditions();
            Time.timeScale = 0f;
        }

        private void FixedUpdate()
        {
            if (isRecording)
            {
                UpdateTrialData();
            }
        }

        private void SetupConditions()
        {
            takeoverIntervalIndex = GlobalData.condition / trafficDensities.Length;
            trafficDensityIndex = GlobalData.condition % trafficDensities.Length;
            var hazardPosition = hazard.position;
            hazardPosition.z = TakeoverInterval * 25f + takeoverDistance;
            hazard.position = hazardPosition;
            for (int i = 0; i < traffics.Length; i++)
            {
                traffics[i].SetActive(i == trafficDensityIndex);
            }
            trialData.subjectID = GlobalData.SubjectID;
            trialData.takeoverInterval = TakeoverInterval;
            trialData.trafficDensity = TrafficDensity;
            // frontController.Distance = Mathf.Max(-1000f / TrafficDensity, -60f);
            frontController.Distance = -1000f / TrafficDensity;
            var frontPosition = frontController.transform.position;
            frontPosition.z = -frontController.Distance;
            frontController.transform.position = frontPosition;
        }

        public void StartRecord()
        {
            if (!isRecording)
            {
                takeoverStartTime = Time.time;
                isRecording = true;
            }
        }

        public void FinishRecord()
        {
            if (isRecording)
            {
                if (GlobalData.recordData)
                {
                    SaveData();
                }
                isRecording = false;
            }
        }

        public void OnTakeover()
        {
            if (takeoverStartTime > 0 && trialData.takeoverTime < 0f)
            {
                trialData.takeoverTime = Time.time - takeoverStartTime;
            }
        }

        private void UpdateTrialData()
        {
            int hitCount = Physics.BoxCastNonAlloc(detector.position, detector.lossyScale * 0.5f, detector.forward, detectionHits, detector.rotation, 160f);
            for (int i = 0; i < hitCount; i++)
            {
                if (detectionHits[i].collider.CompareTag("Obstacle"))
                {
                    float timeToCollision = detectionHits[i].distance / selfController.Velocity.magnitude;
                    if (timeToCollision < trialData.timeToCollision || trialData.timeToCollision < 0)
                    {
                        trialData.timeToCollision = timeToCollision;
                    }
                    break;
                }
            }
            float accel = selfController.Accel.magnitude;
            if (accel > trialData.maxAccel)
            {
                trialData.maxAccel = accel;
            }
        }

        public void SaveData()
        {
            string dataFilePath = Path.Combine(Application.dataPath, "实验数据", "data.csv");
            if (!Directory.Exists(Path.GetDirectoryName(dataFilePath)))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(dataFilePath));
            }
            if (!File.Exists(dataFilePath))
            {
                File.AppendAllText(dataFilePath, trialData.GetCSVHeader() + "\r\n", System.Text.Encoding.UTF8);
            }
            File.AppendAllText(dataFilePath, trialData.ToCSV() + "\r\n", System.Text.Encoding.UTF8);
        }

        private void OnDestroy()
        {
            Time.timeScale = 1f;
        }

        public void StartExp()
        {
            Time.timeScale = 1f;
        }

        public void StopExp()
        {
            Time.timeScale = 0f;
        }

        public void ToIndex()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(0);
        }
    }
}
