using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Dreamteck.Splines;
using UnityEngine.Events;

public class PathSetter : MonoBehaviour
{
    public AutoCarController[] vehicles;
    
    public SplineComputer currentPath;

    private SplineComputer pathToSet;

    // public UnityEvent OnPathUpdate;

    private void Start()
    {
        pathToSet = currentPath;
        UpdatePath();
    }

    public void SetPath(SplineComputer path)
    {
        pathToSet = path;
        // if (currentPath)
        // {
        //     currentPath.gameObject.SetActive(false);
        // }
        // currentPath = path;
        // path.gameObject.SetActive(true);
        // foreach (AutoCarController vehicle in vehicles)
        // {
        //     vehicle.path = path;
        // }
    }

    public void UpdatePath()
    {
        if (currentPath)
        {
            currentPath.gameObject.SetActive(false);
        }
        currentPath = pathToSet;
        pathToSet.gameObject.SetActive(true);
        foreach (AutoCarController vehicle in vehicles)
        {
            vehicle.path = pathToSet;
        }

        // OnPathUpdate.Invoke();
        // OnPathUpdate.RemoveAllListeners();
    }
}
