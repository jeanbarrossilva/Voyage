using UnityEngine;

public class Camera: MonoBehaviour {
  [Header("Target")]
  [SerializeField] private Transform target;

  [Header("Camera Settings")]
  [SerializeField] private float distance = 15f;
  [SerializeField] private float yOffset = 5f;
  [SerializeField] private float smoothSpeed = 5f;

  private Vector3 velocity;

  void LateUpdate() {
    if (target == null)
      return;
    Vector3 position =
      target.position - target.forward * distance + target.up * yOffset;
    transform.position = Vector3.SmoothDamp(
      transform.position,
      position,
      ref velocity,
      1f / smoothSpeed
    );
    transform.LookAt(target.position);
  }
}
