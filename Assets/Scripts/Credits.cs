using UnityEngine;
using UnityEngine.SceneManagement;

public class Credits: MonoBehaviour {
  // well; there's no back stack. but let's pretend there is.
  public void PopBackStack() {
    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
  }
}
