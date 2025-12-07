using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TMT
{
    public class IndexMain : MonoBehaviour
    {
        [SerializeField] TMP_InputField idInput;
        [SerializeField] TMP_InputField trialInput;
        [SerializeField] GameObject warningText;
        [SerializeField] TMP_Text conditionText;
        [SerializeField] int conditionNum = 16;
        Coroutine warningTextDisable;
        List<int> arrangement;

        const float MPS_TO_KMPH = 3.6f;

        void Start()
        {
            UpdateArrangement();
            idInput.onValueChanged.AddListener(x =>
            {
                GlobalData.SubjectID = x;
                arrangement = null;
                UpdateArrangement();
                UpdateCondition();
            });
            trialInput.onValueChanged.AddListener(x =>
            {
                if (!string.IsNullOrEmpty(x))
                {
                    GlobalData.trial = int.Parse(x);
                }
                else
                {
                    GlobalData.trial = 0;
                }
                UpdateCondition();
            });
            idInput.text = GlobalData.SubjectID;
            if (GlobalData.trial > 0) trialInput.text = GlobalData.trial.ToString();
            warningText.SetActive(false);
        }

        public bool CheckInfo()
        {
            bool result = (!string.IsNullOrEmpty(idInput.text)) && (!string.IsNullOrEmpty(trialInput.text)) && (!string.IsNullOrEmpty(conditionText.text));
            if (!result)
            {
                warningText.SetActive(true);
                warningText.transform.DOShakePosition(0.25f, new Vector3(16, 0, 0), 25, 0);
                if (warningTextDisable != null)
                {
                    StopCoroutine(warningTextDisable);
                }
                warningTextDisable = StartCoroutine(ActionDelay(() => warningText.SetActive(false), 2));
            }
            return result;
        }

        public void ToExperiment()
        {
            if (CheckInfo())
            {
                GlobalData.recordData = true;
                GlobalData.regenerate = true;
                SceneManager.LoadScene(1);
            }
        }
        public void ToPractice()
        {
            if (CheckInfo())
            {
                GlobalData.recordData = false;
                GlobalData.regenerate = true;
                SceneManager.LoadScene(1);
            }
        }

        IEnumerator ActionDelay(System.Action action, float delay)
        {
            yield return new WaitForSeconds(delay);
            action.Invoke();
        }

        private void UpdateCondition()
        {
            if (GlobalData.trial > 0 && GlobalData.trial <= conditionNum)
            {
                GlobalData.condition = arrangement[GlobalData.trial - 1];
                float takeoverInterval = (GlobalData.condition / 2) switch
                {
                    0 => 0.5f,
                    1 => 3f,
                    _ => 0f,
                };
                float trafficDensity = (GlobalData.condition % 2) switch
                {
                    0 => 10,
                    1 => 30,
                    _ => 0,
                };
                conditionText.text = $"{takeoverInterval:F1}min, {trafficDensity}pcu";
            }
            else
            {
                conditionText.text = string.Empty;
            }
        }

        private void UpdateArrangement()
        {
            Random.InitState(GlobalData.SubjectID.GetHashCode());
            arrangement = Enumerable.Range(0, conditionNum).ToList();
        }
    }
}
