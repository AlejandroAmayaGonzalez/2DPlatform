using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitLevel : MonoBehaviour
{
    [SerializeField] private float exitDelay = 1f;

    bool isLoading = false;

    void OnTriggerEnter2D(Collider2D collision){
        if (collision.CompareTag("Player")){
            isLoading = true;
            StartCoroutine(LoadNextLevel());
        }
    }

    IEnumerator LoadNextLevel(){
        yield return new WaitForSeconds(exitDelay);

        // Load next level
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;

        SceneManager.LoadScene(nextSceneIndex);
    }
}
