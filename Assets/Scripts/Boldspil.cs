using UnityEngine;
using TMPro;

public class Boldspil : MonoBehaviour
{
    public GameObject ScoreText;
    TMP_Text text;
    int score;

    public GameObject BallPrefab;
    public GameObject respawnPoint;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        score = 0;
        text = ScoreText.GetComponent<TMP_Text>();
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("OOh what's this o.o");

        if (other.gameObject.tag == "ball")
        {
            Destroy(other.gameObject);
            Debug.Log("It's a ball!");
            score++;
            UpdateScore();
            Instantiate(BallPrefab, respawnPoint.transform.position, respawnPoint.transform.rotation);
        }
    }

    void UpdateScore()
    {
        text.text = $"Score: {score}";
    }
}
