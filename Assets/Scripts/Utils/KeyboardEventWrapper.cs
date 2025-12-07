using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class KeyboardEventWrapper : MonoBehaviour
{
    [System.Serializable]
    public class KeyboardEvent
    {
        public KeyCode keyCode;
        public UnityEvent eventToTrigger;
    }

    public List<KeyboardEvent> keyboardEvents;

    public void Update()
    {
        foreach (KeyboardEvent keyboardEvent in keyboardEvents)
        {
            if (Input.GetKeyDown(keyboardEvent.keyCode))
            {
                keyboardEvent.eventToTrigger.Invoke();
            }
        }
    }
}
