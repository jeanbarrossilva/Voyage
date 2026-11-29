using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ShipController: MonoBehaviour {
  [Header("Movement")]
  [SerializeField] private float maxSpeed = 80f;
  [SerializeField] private float reverseSpeed = 20f;
  [SerializeField] private float strafeSpeed = 25f;
  [SerializeField] private float liftSpeed = 25f;
  [SerializeField] private float acceleration = 40f;

  [Header("Rotation")]
  [SerializeField] private float pitchSpeed = 60f;
  [SerializeField] private float yawSpeed = 60f;
  [SerializeField] private float rollSpeed = 80f;
  [SerializeField] private float angularAcceleration = 6f;
  [SerializeField] private float levelingSpeed = 2f;

  private Rigidbody body;
  private float thrust;
  private float strafe;
  private float lift;
  private float pitch;
  private float yaw;
  private float roll;

  void Awake() {
    body = GetComponent<Rigidbody>();
  }

  void Update() {
    thrust = Axis(KeyCode.S, KeyCode.W);
    strafe = Axis(KeyCode.A, KeyCode.D);
    lift = Axis(KeyCode.LeftShift, KeyCode.Space);
    pitch = Axis(KeyCode.UpArrow, KeyCode.DownArrow);
    yaw = Axis(KeyCode.LeftArrow, KeyCode.RightArrow);
    roll = Axis(KeyCode.E, KeyCode.Q);
  }

  void FixedUpdate() {
    Move();
    Rotate();
  }

  private float Axis(KeyCode negative, KeyCode positive) {
    float value = 0f;
    if (Input.GetKey(negative))
      value -= 1f;
    if (Input.GetKey(positive))
      value += 1f;
    return value;
  }

  private void Move() {
    float forward = thrust >= 0 ? thrust * maxSpeed : thrust * reverseSpeed;
    Vector3 velocity = body.rotation * new Vector3(
      strafe * strafeSpeed,
      lift * liftSpeed,
      forward
    );
    body.linearVelocity = Vector3.MoveTowards(
      body.linearVelocity,
      velocity,
      acceleration * Time.fixedDeltaTime
    );
  }

  private void Rotate() {
    Vector3 velocity = new Vector3(
      pitch * pitchSpeed,
      yaw * yawSpeed,
      roll * rollSpeed + Level()
    ) * Mathf.Deg2Rad;
    body.angularVelocity = Vector3.Lerp(
      body.angularVelocity,
      body.rotation * velocity,
      1f - Mathf.Exp(-angularAcceleration * Time.fixedDeltaTime)
    );
  }

  private float Level() {
    if (roll != 0f)
      return 0f;
    Vector3 forward = body.rotation * Vector3.forward;
    Vector3 up = Vector3.ProjectOnPlane(Vector3.up, forward);
    if (up.sqrMagnitude < .01f)
      return 0f;
    return Vector3.SignedAngle(body.rotation * Vector3.up, up, forward)
      * levelingSpeed;
  }
}
