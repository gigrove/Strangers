using UnityEngine;

public class headTracker : MonoBehaviour
{
    public Transform playerHead;
    Transform self;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        self = GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        self.LookAt(playerHead);
    }
}
