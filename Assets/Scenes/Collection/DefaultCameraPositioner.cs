using UnityEngine;

public class DefaultCameraPositioner: MonoBehaviour {
    void Update() {
      GameObject player = GameObject.FindWithTag("Player");
      transform.position = new Vector3(
        transform.position.x,
        -(player.transform.position.y
          + player.GetComponent<Collider>().bounds.size.y
          / 2),
        transform.position.y
      );
    }
}
