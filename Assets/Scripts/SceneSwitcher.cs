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
                /*
                nextScene = SceneManager.GetSceneByName(nextSceneName);
                if (nextScene == null)
                {
                    Debug.LogWarning($"Name {nextSceneName} did not result in a valid scene...");
                    return;
                }
                else
                {
                    Debug.Log($"Switching scene to {nextScene.name}...");
                    SceneManager.SetActiveScene(nextScene);
                }
                */

                SceneManager.LoadScene(nextSceneName);
                    
            }
        }

    }

}
