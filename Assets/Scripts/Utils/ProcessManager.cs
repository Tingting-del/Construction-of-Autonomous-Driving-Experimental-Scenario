using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class Process
{
    public GameObject ProcessObject;

    // 流程持续时间，单位秒，0表示无限长（需要手动结束）
    public float Duration;

    public UnityEvent OnProcessBegin;

    public UnityEvent OnProcessFinish;
}

public class ProcessManager : MonoBehaviour
{
    public bool AutoStart = false;

    // 流程重复执行次数，设为0表示无限重复
    public int Replications = 1;

    // 退出流程时触发，包括流程结束和流程中途退出
    public UnityEvent OnExit;

    public List<Process> Processes = new();

    private float _processCountdown = 0f;

    private int _currentReplication = 0;

    private int _currentProcess = 0;

    public int CurrentProcess => _currentProcess;

    private bool _markedToNextProcess = false;

    private void OnEnable()
    {
        if (AutoStart)
        {
            StartProcess();
        }
        else
        {
            ResetProcess();
        }
    }

    private void Update()
    {
        if (_processCountdown > 0f)
        {
            _processCountdown -= Time.deltaTime;
            if (_processCountdown <= 0f)
            {
                ToNextProcess();
            }
        }
        else if (_markedToNextProcess)
        {
            ToNextProcess();
            _markedToNextProcess = false;
        }
    }

    public void ResetProcess()
    {
        foreach (var process in Processes)
        {
            if (process.ProcessObject) process.ProcessObject.SetActive(false);
        }
        _currentReplication = 0;
        _currentProcess = 0;
        _processCountdown = 0f;
    }

    public void StartProcess()
    {
        ResetProcess();
        _processCountdown = Processes[_currentProcess].Duration;
        if (Processes[_currentProcess].ProcessObject) Processes[_currentProcess].ProcessObject.SetActive(true);
        Processes[_currentProcess].OnProcessBegin.Invoke();
    }

    // 标记流程结束，在下次Update时自动执行下一个流程（防止过早进入下一个流程导致本流程的事件在进入下一个流程后才执行）
    public void MarkToNextProcess()
    {
        _markedToNextProcess = true;
    }

    public void ToNextProcess()
    {
        if (Processes[_currentProcess].ProcessObject) Processes[_currentProcess].ProcessObject.SetActive(false);
        Processes[_currentProcess].OnProcessFinish.Invoke();
        _currentProcess++;

        // 如果当前进程索引大于等于进程列表的长度
        if (_currentProcess >= Processes.Count)
        {
            _currentProcess = 0;
            _currentReplication++;
            // 如果当前重复次数大于等于设定的重复次数
            if (_currentReplication >= Replications && Replications > 0)
            {
                OnExit.Invoke();
                return;
            }
        }
        // 考虑倒计时小于0产生的总体误差
        _processCountdown = Processes[_currentProcess].Duration;
        if (Processes[_currentProcess].ProcessObject) Processes[_currentProcess].ProcessObject.SetActive(true);
        Processes[_currentProcess].OnProcessBegin.Invoke();
    }

    public void Break()
    {
        if (Processes[_currentProcess].ProcessObject) Processes[_currentProcess].ProcessObject.SetActive(false);
        OnExit.Invoke();
    }

    public void SetReplications(int replications)
    {
        Replications = replications;
    }
}