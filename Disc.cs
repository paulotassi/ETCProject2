using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using static GameManager;

public class Disc : MonoBehaviour
{
    public int myDiscNumber = 1;
    public Transform discSpawnTransform;

    private void OnEnable()
    {
        EventManager.OnTrayOpen += TurnSelfOn;
        EventManager.OnDiscInserted += HandleSelfInserted;
        EventManager.OnDiscDestroyed += HandleSelfDestroyed;
    }

    private void OnDisable()
    {
        EventManager.OnTrayOpen -= TurnSelfOn;
        EventManager.OnDiscInserted -= HandleSelfInserted;
        EventManager.OnDiscDestroyed -= HandleSelfDestroyed;
    }

    private void Start()
    {
        this.gameObject.SetActive(true);
        OnEnable();
        SetVisible(false);
    }


    private void SetVisible(bool visible)
    {
        Renderer renderer = GetComponent<Renderer>();
        renderer.enabled = visible;

        Collider collider = GetComponent<Collider>();
        collider.enabled = visible;

        Rigidbody rigidbody = GetComponent<Rigidbody>();
        rigidbody.useGravity = visible;


    }

    private bool ShouldActivateForDisc(int discNumber)
    {
        return GameManager.Instance._levelState == (LevelState)(discNumber - 1);
    }

    private void TurnSelfOn()
    {

            gameObject.SetActive(true);
            StartCoroutine(DelayedTurnOn());

    }

    private IEnumerator DelayedTurnOn()
    {
        yield return new WaitForSeconds(0.1f); // small delay to let GameManager update

        if (ShouldActivateForDisc(myDiscNumber))
        {
            SetVisible(true);
        }
    }
    private void HandleSelfInserted(int discNumber)
    {

        if (ShouldActivateForDisc(myDiscNumber))
        {
            Debug.LogWarning(gameObject.name + " is turning off because I was inserted");
            OnDisable();
            Destroy(this.gameObject);
        }

    }

    private void HandleSelfDestroyed(int discNumber)
    {

        if (ShouldActivateForDisc(discNumber))
        {
            EventManager.DiscDestroyed(discNumber);
            ResetSelf();
        }

    }

    private void ResetSelf()
    {
        this.transform.position = discSpawnTransform.position;
        this.gameObject.SetActive(false);
    }
}

