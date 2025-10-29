using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class restartGame : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(LoadNextSceneAfterDelay());
    }

    private IEnumerator LoadNextSceneAfterDelay()
    {
        yield return new WaitForSeconds(2f); // wait 2 seconds
        SceneManager.LoadScene(0);           // load scene by index (from Build Settings)
    }
}
