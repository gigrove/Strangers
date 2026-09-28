using UnityEngine;
using UnityEngine.UIElements;

public class rotatingSphere : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float radius = 3f;
    public float rotateSpeed = 0.5f;

    public GameObject sphere;
    AudioSource audioS;
    Transform Centransform;

    public float yAmp = 0.01f;
    float yOffset = 0f;
    bool isRising = true;

    void Start()
    {
        Centransform = GetComponent<Transform>();
        if (!transform)
        {
            Debug.LogWarning("no transform!");
        }
    }

    void FixedUpdate()
    {
        Vector3 distance = Vector3.forward * radius;
        sphere.GetComponent<Transform>().position = Centransform.position + Centransform.rotation * distance;

        if (isRising)
        {
            if(yOffset < 1)
            {
                yOffset += yAmp;
            }
            else
            {
                isRising = false;
            }
        }
        else
        {
            if (yOffset > -1f)
            {
                yOffset -= yAmp;
            }
            else
                isRising = true;
        }

        //Debug.Log(yOffset);

        sphere.GetComponent<Transform>().position += Vector3.up * yOffset;

            //sphere.GetComponent<Transform>().RotateAround(Centransform.position, rotateSpeed * 3.6f);


        float angle = 3.6f * rotateSpeed;
        Centransform.Rotate(0f, angle, 0f, Space.World);


    }
}
