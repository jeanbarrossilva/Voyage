using UnityEngine;

public class ThirdPersonCamera: MonoBehaviour {
  [Header("Target")]
  [SerializeField] private Transform target;

  [Header("Camera Settings")]
  [SerializeField] private float distance = 15f;
  [SerializeField] private float yOffset = 5f;
  [SerializeField] private float lookAhead = 10f;
  [SerializeField] private float smoothSpeed = 5f;

  private Quaternion rotation;

  void Start() {
    if (target != null)
      rotation = target.rotation;
  }

  void LateUpdate() {
    if (target == null)
      return;
    rotation = Quaternion.Slerp(
      rotation,
      target.rotation,
      1f - Mathf.Exp(-smoothSpeed * Time.deltaTime)
    );
    transform.position =
      target.position + rotation * new Vector3(0f, yOffset, -distance);
    Vector3 focus = target.position + rotation * Vector3.forward * lookAhead;
    transform.rotation = Quaternion.LookRotation(
      focus - transform.position,
      rotation * Vector3.up
    );
  }
}
