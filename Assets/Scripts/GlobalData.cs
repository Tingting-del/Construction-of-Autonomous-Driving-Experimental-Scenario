using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GlobalData
{
    private static string subjectID;

    public static int trial = 0;

    public static int condition = 0;

    public static bool regenerate = true;

    public static bool recordData = true;

    private const string DEFAULT_SUBJECT_ID = "";

    public const string PREF_BRAKE_INVERT = "BrakeInvert";

    public const string PREF_BRAKE_EXPAND = "BrakeExpand";

    public const string PREF_THROTTLE_INVERT = "ThrottleInvert";

    public const string PREF_THROTTLE_EXPAND = "ThrottleExpand";

    public static string SubjectID
    {
        get
        {
            if (string.IsNullOrEmpty(subjectID))
            {
                return DEFAULT_SUBJECT_ID;
            }
            else
            {
                return subjectID;
            }
        }
        set => subjectID = value;
    }
}
