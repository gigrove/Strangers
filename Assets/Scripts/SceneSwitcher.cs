using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSwitcher : MonoBehaviour
{
    public string nextSceneName;
    Scene nextScene;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (nextSceneName == null)
            {
                Debug.LogWarning("No scene name assigned, cannot switch scene!");
            }
            else
            {

                SceneManager.LoadScene(nextSceneName);
                    
            }
        }

    }

}


