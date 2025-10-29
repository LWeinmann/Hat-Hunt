using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class isTrigger : MonoBehaviour
{
    public GameObject playerHatObject;
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            this.GetComponent<MeshRenderer>().enabled = false;
            playerHatObject.GetComponent<MeshRenderer>().enabled = true;
            // start a coroutine to handle the delay + scene load
            StartCoroutine(LoadNextSceneAfterDelay());
        }
    }

    private IEnumerator LoadNextSceneAfterDelay()
    {
        yield return new WaitForSeconds(2f); // wait 2 seconds
        SceneManager.LoadScene(2);           // load scene by index (from Build Settings)
    }
}
