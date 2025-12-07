using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace NHCIUtils.UI
{
    [RequireComponent(typeof(TMP_Dropdown))]
    public class DropdownEventWrapper : MonoBehaviour
    {
        TMP_Dropdown dropdown;
        public List<UnityEvent> events;

        void Start()
        {
            dropdown = GetComponent<TMP_Dropdown>();
            dropdown.onValueChanged.AddListener(x => { if (x < events.Count) events[x].Invoke(); });
        }
    }
}
