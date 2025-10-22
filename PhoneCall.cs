using System.Collections;
using Oculus.Interaction;
using Unity.VisualScripting;
using UnityEngine;

public class PhoneCall : MonoBehaviour
{
    /// Reference to the event wrapper that handles interaction events
    private InteractableUnityEventWrapper interactableUnityEvent;

    public AudioSource phoneCallSound;

    public GameObject callAnimation;

    public float timeSincedDeclined = 5f;

    public bool AnwserButton = true;


    private void OnEnable()
    {
        // Get the InteractableUnityEventWrapper component
        interactableUnityEvent = GetComponent<InteractableUnityEventWrapper>();
        EventManager.OnPhoneCall += TurnSelfOn;
        EventManager.OnPhoneAnswered += TurnSelfOff;
        EventManager.OnPhoneDeclined += TurnSelfOff;
        if (interactableUnityEvent != null)
        {
            // Subscribe to the select event
            interactableUnityEvent.WhenSelect.AddListener(OnInteract);
        }
        else
        {
            Debug.LogWarning("InteractableUnityEventWrapper component not found!");
        }
    }

    private void OnDisable()
    {
        EventManager.OnPhoneCall -= TurnSelfOn;
        EventManager.OnPhoneAnswered -= TurnSelfOff;
        EventManager.OnPhoneDeclined -= TurnSelfOff;
        // Unsubscribe from the unselect event
        if (interactableUnityEvent != null)
        {
            interactableUnityEvent.WhenUnselect.RemoveListener(DebugEvent);
        }
    }
    private void Start()
    {
        OnEnable();
        gameObject.SetActive(false);

    }
    private void TurnSelfOn()
    {
        Debug.LogWarning("Turning on Anwser Buttons");
        gameObject.SetActive(true);
        PlaySound();
    }

    private void TurnSelfOff()
    {
        phoneCallSound.Stop();
        
        Debug.LogWarning("I'm Turning Off");
        gameObject.SetActive(false);
    }
    // Debug method called when unselected
    private void DebugEvent()
    {
    }

    private void PlaySound()
    {
        if (phoneCallSound != null && !phoneCallSound.isPlaying)
        {
            phoneCallSound.Play();
        }
    }

    // Action performed when the object is selected/interacted with
    private void OnInteract()
    {
        if (AnwserButton)
        {
            if (callAnimation != null) callAnimation.SetActive(true);
            EventManager.PhoneAnswered();
        }
        else if (!AnwserButton) EventManager.PhoneDeclined();
        else
        {

        }
       
    }
}