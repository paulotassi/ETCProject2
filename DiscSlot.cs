using UnityEngine;

public class DiscSlot : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;

    private void Start()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.GetComponent<Disc>()) return;
        audioSource.Play();
        EventManager.DiscInserted(other.gameObject.GetComponent<Disc>().myDiscNumber);

        Debug.Log($"Disc {other.gameObject.GetComponent<Disc>().myDiscNumber} inserted into slot");
    }
}