using System.Collections;
using UnityEngine;
using Oculus.Interaction;

public class TriggerHaptics : MonoBehaviour
{
    public float duration;
    public float amplitude;
    public float frequency;

    public GrabInteractable grabInteractable;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TriggerHapticPulse(OVRInput.Controller controller)
    {
        StartCoroutine(TriggerHapticsRoutine(controller));
    }

    public IEnumerator TriggerHapticsRoutine(OVRInput.Controller controller)
    {
        OVRInput.SetControllerVibration(frequency, amplitude, controller);
        yield return new WaitForSeconds(duration);
        OVRInput.SetControllerVibration(0, 0, controller);

    }
}
