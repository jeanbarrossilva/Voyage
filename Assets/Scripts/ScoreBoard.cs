using TMPro;
using UnityEngine;

public class ScoreBoard: MonoBehaviour {
  [SerializeField] private TMP_Text text;

  private int score = 0;

  public void IncrementScore() {
    score++;
    UpdateText();
  }

  void Start() {
    UpdateText();
  }

  private void UpdateText() {
    text.text = "Score: " + score;
  }
}
