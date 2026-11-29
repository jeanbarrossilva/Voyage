using UnityEngine;

public class RingSpawner: MonoBehaviour {
  [Header("References")]
  [SerializeField] private RingThrespassingDetector prefab;
  [SerializeField] private Transform player;
  [SerializeField] private ScoreBoard scoreBoard;

  [Header("Spawning")]
  [SerializeField] private int ringCount = 20;
  [SerializeField] private float playerToRingDistance = 60f;
  [SerializeField] private float ringToRingDistance = 40f;

  [Header("Positioning")]
  [SerializeField] private float xRange = 25f;
  [SerializeField] private float yRange = 15f;

  void Start() {
    for (int index = 0; index < ringCount; index++) {
      float distance = playerToRingDistance + index * ringToRingDistance;
      float xOffset = Random.Range(-xRange, xRange);
      float yOffset = Random.Range(-yRange, yRange);
      Vector3 position = player.position
        + player.forward
        * distance
        + player.right
        * xOffset
        + player.up
        * yOffset;
      Quaternion rotation = Quaternion.LookRotation(player.forward, player.up);
      RingThrespassingDetector ring = Instantiate(prefab, position, rotation);
      ring.SetScoreBoard(scoreBoard);
    }
  }
}
