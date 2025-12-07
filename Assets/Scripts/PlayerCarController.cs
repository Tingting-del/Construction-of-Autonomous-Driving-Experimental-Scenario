using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CarController))]
public class PlayerCarController : MonoBehaviour
{
    private CarController carController;
    private AutoCarController autoCarController;

    private float brakeValue = 0f;

    private float throttleValue = 0f;

    private float startTime = Mathf.Infinity;

    public UnityEvent onBrakeStart;

    private bool brakeStarted;

    public UnityEvent onThrottleStart;

    private bool throttleStarted;

    public UnityEvent onSteeringStart;

    private bool steeringStarted;

    public UnityEvent<bool> onSetAuto;

    public UnityEvent<Collision> onCollisionEnter;

    // private void OnGUI()
    // {
    //     GUIStyle labelStyle = new(GUI.skin.label);
    //     labelStyle.fontSize = 24;
    //     labelStyle.alignment = TextAnchor.MiddleCenter;
    //     GUILayout.BeginArea(new Rect(Screen.width / 2 - 100, 16, 200, 32));
    //     GUILayout.Label($"刹车：{brakeValue:f2}", labelStyle);
    //     GUILayout.EndArea();
    // }

    private void Start()
    {
        carController = GetComponent<CarController>();
        autoCarController = GetComponent<AutoCarController>();
        startTime = Time.time;
    }

    public void OnSteering(InputAction.CallbackContext context)
    {
        if (context.phase == InputActionPhase.Canceled)
        {
            steeringStarted = false;
        }
        if (Time.time - 1f < startTime)
        {
            return;
        }
        float value = context.ReadValue<float>();
        if (autoCarController.enabled && Mathf.Abs(value) < 0.004f)
        {
            return;
        }
        autoCarController.enabled = false;
        if (!steeringStarted)
        {
            onSteeringStart.Invoke();
            steeringStarted = true;
        }
        carController.steering = value;
    }

    public void OnBrake(InputAction.CallbackContext context)
    {
        if (context.phase == InputActionPhase.Canceled)
        {
            brakeStarted = false;
        }
        if (Time.time - 1f < startTime)
        {
            return;
        }
        float value = context.ReadValue<float>();
        if (autoCarController.enabled && value < 0.01f)
        {
            return;
        }
        if (!brakeStarted)
        {
            onBrakeStart.Invoke();
            brakeStarted = true;
        }
        brakeValue = value;
        autoCarController.enabled = false;
        carController.brake = value;
    }

    public void OnThrottle(InputAction.CallbackContext context)
    {
        if (context.phase == InputActionPhase.Canceled)
        {
            throttleStarted = false;
        }
        if (Time.time - 1f < startTime)
        {
            return;
        }
        float value = context.ReadValue<float>();
        if (autoCarController.enabled && value < 0.01f)
        {
            return;
        }
        autoCarController.enabled = false;
        if (!throttleStarted)
        {
            onThrottleStart.Invoke();
            throttleStarted = true;
        }
        if (carController.motor + value - throttleValue > 1)
        {
            throttleValue += 1 - carController.motor;
            carController.motor = 1;
        }
        else
        {
            carController.motor += value - throttleValue;
            throttleValue = value;
        }
    }

    public void OnSetAuto(InputAction.CallbackContext context)
    {
        if (context.performed && context.ReadValueAsButton())
        {
            autoCarController.enabled = !autoCarController.enabled;
            onSetAuto.Invoke(autoCarController.enabled);
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        onCollisionEnter.Invoke(other);
    }
}
