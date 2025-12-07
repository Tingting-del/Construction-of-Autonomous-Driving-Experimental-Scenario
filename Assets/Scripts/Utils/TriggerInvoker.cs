using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class TriggerInvoker : MonoBehaviour
{
    public GameObject target;

    public UnityEvent onTriggerEnterEvent;

    public UnityEvent onTriggerExitEvent;

    private void OnTriggerEnter(Collider other)
    {
        // Transform t = other.transform;
        // while (t != null && t.gameObject != target)
        // {
        //     t = t.parent;
        // }
        // if (t != null && t.gameObject == target)
        // {
        //     onTriggerEnterEvent.Invoke();
        // }
        if (CheckTarget(other.transform))
        {
            onTriggerEnterEvent.Invoke();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // Transform t = other.transform;
        // while (t != null && t.gameObject != target)
        // {
        //     t = t.parent;
        // }
        // if (t != null && t.gameObject == target)
        // {
        //     onTriggerExitEvent.Invoke();
        // }
        if (CheckTarget(other.transform))
        {
            onTriggerExitEvent.Invoke();
        }
    }

    private bool CheckTarget(Transform t)
    {
        Transform temp = t;
        while (temp != null && temp.gameObject != target)
        {
            temp = temp.parent;
        }
        return temp != null && temp.gameObject == target;
    }
}
