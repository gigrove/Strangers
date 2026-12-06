using System.Collections;
using Oculus.Haptics;
using UnityEngine;

public class DontLook : MonoBehaviour
{
    public Collider startLookTrigger;
    public Collider selfCollider;
    public Transform gazeTarget;
    public Transform rotationTarget;
    public GameObject indicator;
    public HapticSource hapticSource;
    public float delay = 1f;
    public float maxRadianDelta = 0.0174533f;
    bool isLookingAway = false;
    public bool doTurn = false;
    bool CoRoActive = false;
    bool getStarted = false;
    public bool doIndicator = false;
    float timer = 0f;
    public float timerThreshold = 1;
    public float radiansPerSecond = 0.0872665f;
    Quaternion desiredRotation = Quaternion.identity;

    AudioSource AudioSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        selfCollider = GetComponent<CapsuleCollider>();
        AudioSource = GetComponent<AudioSource>();
        hapticSource = GetComponent<HapticSource>();

        if (!selfCollider || !gazeTarget || !AudioSource || !hapticSource)
        {
            Debug.LogWarning("Components missing!");
        }
    }

    

    // Update is called once per frame
    void Update()
    {

        if (doIndicator) 
            indicator.SetActive(isLookingAway);

 
        if(timer > timerThreshold)
        {
            if (doTurn && isLookingAway)
            {
                
                StartCoroutine(SlowlyLookAt(gazeTarget, rotationTarget, delay, maxRadianDelta));
                
                //ProcessMovement();

                timer = 0f;
            }
        }
        else
        {
            timer += 0.01f;
        }

        if (CoRoActive && !isLookingAway)
        {
            StopCoroutine("SlowlyLookAt");
            Debug.Log("Attempting to stop coroutine...");
        }
        

        /*
        if (isLookingAway)
        {
            ProcessMovement();
        }

        rotationTarget.transform.rotation = desiredRotation;
        */

    }
    /*
    void ProcessMovement()
    {

        Vector3 pointsTowardsTarget = rotationTarget.transform.position - gazeTarget.transform.position;

        Quaternion finalRotation = Quaternion.LookRotation(pointsTowardsTarget);

        Quaternion currentRotation = Quaternion.RotateTowards(gazeTarget.rotation, finalRotation, radiansPerSecond * Time.deltaTime);

        desiredRotation = currentRotation;

    }
    */

    IEnumerator SlowlyLookAt(Transform gazeTarget, Transform rotationTarget, float delay, float maxRadianDelta)
    {
        if (!CoRoActive)
        {
            CoRoActive = true;
        }
        else
        {
            yield return null;
        }

        Debug.Log("SlowlyLookAt started...");
        doTurn = false;
        AudioSource.Play();
        hapticSource.Play();
        yield return new WaitForSeconds(delay);
        
        //float deltaAngle = Vector3.Angle(rotationTarget.eulerAngles, pointsTowardsTarget);
        //int iterations = Mathf.RoundToInt(((Mathf.Deg2Rad * deltaAngle) / maxRadianDelta) + 1);
        //Debug.Log($"{iterations} needed to look towards target...");

        

        /*
        for(int i = iterations; i > 0; i--)
        {
            Debug.Log($"Iteration {i}.");
            Vector3 newDirection = Vector3.RotateTowards(rotationTarget.rotation.eulerAngles, pointsTowardsTarget, maxRadianDelta, 1f);
            rotationTarget.rotation = Quaternion.Euler(newDirection);
        }
        */
        rotationTarget.transform.LookAt(gazeTarget);

        //yield return new WaitForSeconds(delay);

        doTurn = true;
        Debug.Log("SlowlyLookAt done.");
        CoRoActive = false;
        yield return null;
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"DontLook enter detected on {this.name}, by {other.tag}");
        if (other.CompareTag("gaze"))
        {
            isLookingAway = false;
        }

        if (other.CompareTag("Player"))
        {
            if (!getStarted)
            {
                Debug.Log("Floor touched!");
                getStarted = true;
                doTurn = true;
                StartCoroutine(SlowlyLookAt(gazeTarget, rotationTarget, delay, maxRadianDelta));

            }
            else
            {
                return;
            }
        }       
    }

    private void OnTriggerExit(Collider other)
    {
        Debug.Log($"DontLook exit detected on {this.name}, by {other.tag}");
        if (other.CompareTag("gaze"))
        {
            isLookingAway = true;   
        }
    }
}
