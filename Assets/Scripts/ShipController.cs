using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ShipController: MonoBehaviour {
  [Header("Movement")]
  [SerializeField] private float forwardThrust = 30f;
  [SerializeField] private float reverseThrust = 15f;
  [SerializeField] private float strafeThrust = 15f;
  [SerializeField] private float maxSpeed = 80f;

  [Header("Rotation")]
  [SerializeField] private float pitchSpeed = 60f;
  [SerializeField] private float yawSpeed = 60f;
  [SerializeField] private float rollSpeed = 80f;

  private Rigidbody body;
  private float pitch;
  private float yaw;
  private float roll;
  private float thrust;
  private float strafe;

  void Awake() {
    body = GetComponent<Rigidbody>();
  }

  void Update() {
    thrust = Input.GetAxisRaw("Vertical");
    strafe = Input.GetAxisRaw("Horizontal");
    pitch = 0f;
    if (Input.GetKey(KeyCode.DownArrow))
      pitch = -1f;
    if (Input.GetKey(KeyCode.UpArrow))
      pitch = 1f;
    yaw = 0f;
    if (Input.GetKey(KeyCode.LeftArrow))
      yaw = -1f;
    if (Input.GetKey(KeyCode.RightArrow))
      yaw = 1f;
    roll = 0f;
    if (Input.GetKey(KeyCode.E))
      roll = -1f;
    if (Input.GetKey(KeyCode.Q))
      roll = 1f;
  }

  void FixedUpdate() {
    Accelerate();
    Rotate();
  }

  private void Accelerate() {
    body.AddForce(
      transform.forward
        * (thrust >= 0 ? thrust * forwardThrust : thrust * reverseThrust),
      ForceMode.Acceleration
    );
    body.AddForce(
      transform.right * strafe * strafeThrust,
      ForceMode.Acceleration
    );
    if (body.linearVelocity.magnitude > maxSpeed)
      body.linearVelocity = body.linearVelocity.normalized * maxSpeed;
  }

  private void Rotate() {
    Vector3 rotation = new Vector3(
      pitch * pitchSpeed,
      yaw * yawSpeed,
      roll * rollSpeed
    );
    body.AddRelativeTorque(rotation, ForceMode.Acceleration);
  }
}
