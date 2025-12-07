using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Dreamteck.Splines;

[System.Serializable]
public class PIDController
{
    /// <summary>
    /// 比例器
    /// </summary>
    public float Kp = 1.0f;

    /// <summary>
    /// 积分器
    /// </summary>
    public float Ki = 0.0f;

    /// <summary>
    /// 微分器
    /// </summary>
    public float Kd = 0.0f;

    private float[] errs = new float[3];

    public float GetDelta(float err, bool resetAll = false)
    {
        if (resetAll)
        {
            errs[0] = errs[1] = errs[2] = err;
        }
        else
        {
            errs[0] = errs[1];
            errs[1] = errs[2];
            errs[2] = err;
        }
        // Debug.Log($"P: {Kp * (errs[2] - errs[1])} / I: {Ki * errs[2]} / D: {Kd * (errs[2] - 2 * errs[1] + errs[0])}");
        return Kp * (errs[2] - errs[1]) + Ki * errs[2] + Kd * (errs[2] - 2 * errs[1] + errs[0]);
    }
}

[RequireComponent(typeof(CarController))]
public class AutoCarController : MonoBehaviour
{
    public enum ControlMode
    {
        Speed, Distance
    }

    public SplineComputer path;

    [SerializeField] private float offset;

    public float Offset { get => offset; set => offset = value; }

    [SerializeField] private bool reverse;

    public bool Reverse { get => reverse; set => reverse = value; }

    [SerializeField] private ControlMode motorControlMode;

    public ControlMode MotorControlMode { get => motorControlMode; set => motorControlMode = value; }

    [SerializeField] private float speed;

    public float Speed { get => speed; set => speed = value; }

    [SerializeField] private Transform targetToFollow;

    public Transform TargetToFollow { get => targetToFollow; set => targetToFollow = value; }

    [SerializeField] private float distance;

    public float Distance { get => distance; set => distance = value; }

    public float predict = 1f;

    public PIDController motorPID;

    public void SetMotorPID(float kp, float ki, float kd)
    {
        motorPID.Kp = kp;
        motorPID.Ki = ki;
        motorPID.Kd = kd;
    }

    public PIDController steeringPID;

    private CarController carController;

    private float prevOffset = 0f;

    private Rigidbody rb;
    public float Brake { get; private set; }
    public float Steering { get; private set; }

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        carController = GetComponent<CarController>();
    }

    private void FixedUpdate()
    {
        if (path)
        {
            float velocity = rb.velocity.magnitude * Mathf.Sign(Vector3.Dot(rb.velocity, transform.forward));
            float length = path.CalculateLength();
            var current = path.Project(transform.position);
            var target = path.Evaluate(current.percent + (predict * velocity + 1f) / length * (reverse ? -1 : 1));
            Vector3 targetPosition = target.position + target.right * offset * target.size;

            switch (motorControlMode)
            {
                case ControlMode.Speed:
                    float speedDelta = speed - velocity;
                    carController.motor += motorPID.GetDelta(speedDelta);
                    // Debug.Log(speedDelta);
                    break;
                case ControlMode.Distance:
                    // float distanceDelta = Vector3.Distance(transform.position, targetToFollow.position) - distance;
                    var follow = path.Project(targetToFollow.position);
                    // float distanceDelta = Vector3.Dot(targetToFollow.position - transform.position, target.forward) - distance;
                    float distanceDelta = (float)(follow.percent - current.percent) * length - distance;
                    carController.motor += motorPID.GetDelta(distanceDelta);
                    // Debug.Log(distanceDelta);
                    break;
            }

            float longitude = Vector3.Dot(transform.right, targetPosition - transform.position);
            // Debug.Log(longitude);
            carController.steering += steeringPID.GetDelta(longitude, offset != prevOffset);
            // Debug.Log(longitude);

            prevOffset = offset;
        }
    }

    private void OnDisable()
    {
        prevOffset = 0;
    }
}
