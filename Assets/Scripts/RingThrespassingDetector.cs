using UnityEngine;

public class RingThrespassingDetector: MonoBehaviour {
  private ScoreBoard scoreBoard;

  public void SetScoreBoard(ScoreBoard scoreBoard) {
    this.scoreBoard = scoreBoard;
  }

  void OnTriggerEnter(Collider other) {
    scoreBoard.IncrementScore();
    Destroy(gameObject);
  }
}

