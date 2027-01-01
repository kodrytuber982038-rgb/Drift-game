// language: C#, file: DriftCar.cs, target: Unity 2021 LTS, Android
// Машина целиком из кода: кузов-примитив, 4 колеса WheelCollider, дрифт-физика.
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class DriftCar : MonoBehaviour
{
    [Header("Wheel")]
    public float wheelRadius = 0.35f;
    public float wheelBase = 2.6f;
    public float trackWidth = 1.6f;

    [Header("Engine")]
    public float motorTorque = 2500f;
    public float brakeTorque = 3000f;
    public float maxSteerAngle = 35f;
    public float steerSpeed = 120f;

    [Header("Drift")]
    public float rearGrip = 0.7f;
    public float frontGrip = 1.4f;

    private Rigidbody _rb;
    private WheelCollider[] _wheels = new WheelCollider[4];
    private Transform[] _wheelMeshes = new Transform[4];
    private float _steer;

    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.mass = 1200f;
        _rb.centerOfMass = new Vector3(0f, -0.4f, 0.1f);
        BuildCar();
    }

    void BuildCar()
    {
        var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
        body.transform.SetParent(transform, false);
        body.transform.localScale = new Vector3(1.8f, 0.6f, 4.2f);
        body.transform.localPosition = new Vector3(0f, 0.7f, 0f);
        var mat = new Material(Shader.Find("Standard"));
        mat.color = Color.red;
        body.GetComponent<Renderer>().material = mat;

        Vector3[] pos = {
            new Vector3(-trackWidth/2, 0.35f,  wheelBase/2),
            new Vector3( trackWidth/2, 0.35f,  wheelBase/2),
            new Vector3(-trackWidth/2, 0.35f, -wheelBase/2),
            new Vector3( trackWidth/2, 0.35f, -wheelBase/2),
        };
        for (int i = 0; i < 4; i++)
        {
            var w = new GameObject("Wheel" + i);
            w.transform.SetParent(transform, false);
            w.transform.localPosition = pos[i];
            var wc = w.AddComponent<WheelCollider>();
            wc.radius = wheelRadius;
            wc.suspensionDistance = 0.15f;
            wc.mass = 25f;
            var fwd = wc.forwardFriction;
            fwd.stiffness = (i < 2) ? frontGrip : rearGrip;
            wc.forwardFriction = fwd;
            var side = wc.sidewaysFriction;
            side.stiffness = (i < 2) ? frontGrip : rearGrip;
            wc.sidewaysFriction = side;
            _wheels[i] = wc;

            var m = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            m.transform.SetParent(w.transform, false);
            m.transform.localRotation = Quaternion.Euler(0, 0, 90);
            m.transform.localScale = new Vector3(wheelRadius * 2, 0.12f, wheelRadius * 2);
            _wheelMeshes[i] = m.transform;
        }
    }

    void Update()
    {
        float steerInput = 0f, throttle = 0f;
        foreach (var t in Input.touches)
        {
            if (t.position.x < Screen.width * 0.5f)
                steerInput = Mathf.Clamp((t.position.x / (Screen.width * 0.5f)) * 2f - 1f, -1f, 1f);
            else
                throttle = (t.position.y > Screen.height * 0.5f) ? 1f : -1f;
        }
        steerInput += Input.GetAxis("Horizontal");
        throttle += Input.GetAxis("Vertical");

        _steer = Mathf.MoveTowards(_steer, steerInput * maxSteerAngle, steerSpeed * Time.deltaTime);

        _wheels[0].steerAngle = _steer;
        _wheels[1].steerAngle = _steer;

        bool handbrake = Input.GetKey(KeyCode.Space) || (throttle == 0 && Mathf.Abs(steerInput) > 0.5f);
        for (int i = 0; i < 4; i++)
        {
            if (i < 2)
            {
                _wheels[i].motorTorque = throttle * motorTorque;
                _wheels[i].brakeTorque = handbrake ? brakeTorque : 0f;
            }
            else
            {
                _wheels[i].motorTorque = throttle * motorTorque * 0.6f;
                _wheels[i].brakeTorque = handbrake ? brakeTorque * 1.5f : 0f;
            }
        }
        SyncWheels();
    }

    void SyncWheels()
    {
        for (int i = 0; i < 4; i++)
        {
            _wheels[i].GetWorldPose(out Vector3 p, out Quaternion q);
            _wheelMeshes[i].position = p;
            _wheelMeshes[i].rotation = q;
        }
    }
}
