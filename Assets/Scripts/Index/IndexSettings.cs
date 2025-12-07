using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class IndexSettings : MonoBehaviour
{
    [SerializeField] Toggle brakeInvert;
    [SerializeField] Toggle brakeExpand;
    [SerializeField] Toggle throttleInvert;
    [SerializeField] Toggle throttleExpand;

    // Start is called before the first frame update
    void Start()
    {
        if (PlayerPrefs.GetInt(GlobalData.PREF_BRAKE_INVERT, 0) == 1)
        {
            brakeInvert.isOn = true;
        }
        if (PlayerPrefs.GetInt(GlobalData.PREF_BRAKE_EXPAND, 0) == 1)
        {
            brakeExpand.isOn = true;
        }
        if (PlayerPrefs.GetInt(GlobalData.PREF_THROTTLE_INVERT, 0) == 1)
        {
            throttleInvert.isOn = true;
        }
        if (PlayerPrefs.GetInt(GlobalData.PREF_THROTTLE_EXPAND, 0) == 1)
        {
            throttleExpand.isOn = true;
        }
        brakeInvert.onValueChanged.AddListener(SetBrakeInvert);
        brakeExpand.onValueChanged.AddListener(SetBrakeExpand);
        throttleInvert.onValueChanged.AddListener(SetThrottleInvert);
        throttleExpand.onValueChanged.AddListener(SetThrottleExpand);
    }

    public void SetBrakeInvert(bool isOn)
    {
        PlayerPrefs.SetInt(GlobalData.PREF_BRAKE_INVERT, isOn ? 1 : 0);
    }

    public void SetBrakeExpand(bool isOn)
    {
        PlayerPrefs.SetInt(GlobalData.PREF_BRAKE_EXPAND, isOn ? 1 : 0);
    }

    public void SetThrottleInvert(bool isOn)
    {
        PlayerPrefs.SetInt(GlobalData.PREF_THROTTLE_INVERT, isOn ? 1 : 0);
    }

    public void SetThrottleExpand(bool isOn)
    {
        PlayerPrefs.SetInt(GlobalData.PREF_THROTTLE_EXPAND, isOn ? 1 : 0);
    }
}
