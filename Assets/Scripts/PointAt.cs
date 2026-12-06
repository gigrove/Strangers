using UnityEngine;

public class PointAt : MonoBehaviour
{
    public Transform directionReference;
    Transform self;
    public bool updatePosition = false;
    public Transform positionReference;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        self = GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        if (updatePosition)
        {
            if (positionReference == null)
            {
                Debug.LogWarning("No position reference specified!");
                return;
            }
            else
            {
                self.position = positionReference.position;
            }
        }
        self.LookAt(directionReference);
    }
}
