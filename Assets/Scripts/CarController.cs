using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class AxleInfo
{
    public WheelCollider leftWheel;
    public Transform leftWheelVisual;
    public WheelCollider rightWheel;
    public Transform rightWheelVisual;
    public bool isMotor;
    public bool isSteering;
}

public class CarController : MonoBehaviour
{
    public List<AxleInfo> axleInfos;
    public float maxMotorTorque;
    public float maxSteeringAngle;
    public float maxBrakeTorque;
    public Vector3 massCenterOffset;
    public Vector3 initVelocity;

    public GameObject brakeLight;
    public Transform steeringWheel;
    public float steeringWheelMaxAngle;
    Quaternion steeringWheelInit;
    Rigidbody rb;

    public float steering;

    public float motor;

    public float brake;

    public float Brake { get => brake; set => brake = value; }

    public bool reverse;

    public Vector3 Velocity { get; private set; }
    public Vector3 Accel { get; private set; }

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass += massCenterOffset;
        steeringWheelInit = steeringWheel.localRotation;
        rb.velocity = transform.TransformVector(initVelocity);
    }

    private void Update()
    {
        if (brake > 0.01f)
        {
            brakeLight.SetActive(true);
        }
        else
        {
            brakeLight.SetActive(false);
        }
    }

    private void FixedUpdate()
    {
        steering = Mathf.Clamp(steering, -1f, 1f);
        motor = Mathf.Clamp(motor, -1f, 1f);

        steeringWheel.localRotation = steeringWheelInit * Quaternion.Euler(steering * steeringWheelMaxAngle * Vector3.back);

        foreach (AxleInfo axleInfo in axleInfos)
        {
            if (axleInfo.isSteering)
            {
                axleInfo.leftWheel.steerAngle = steering * maxSteeringAngle;
                axleInfo.rightWheel.steerAngle = steering * maxSteeringAngle;
            }
            if (axleInfo.isMotor)
            {
                float torque = motor * maxMotorTorque * (reverse ? -1 : 1) * (brake == 0 ? 1 : 0);
                axleInfo.leftWheel.motorTorque = torque;
                axleInfo.rightWheel.motorTorque = torque;
            }
            axleInfo.leftWheel.brakeTorque = brake * maxBrakeTorque;
            axleInfo.rightWheel.brakeTorque = brake * maxBrakeTorque;
            UpdateColliderVisual(axleInfo.leftWheel, axleInfo.leftWheelVisual);
            UpdateColliderVisual(axleInfo.rightWheel, axleInfo.rightWheelVisual);
        }

        Accel = (rb.velocity - Velocity) / Time.deltaTime;
        Velocity = rb.velocity;
    }

    void UpdateColliderVisual(WheelCollider collider, Transform visual)
    {
        collider.GetWorldPose(out Vector3 position, out Quaternion rotation);

        visual.transform.position = position;
        visual.transform.rotation = rotation;
    }
}
