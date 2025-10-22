using System.Collections;
using UnityEditor;
using UnityEngine;

public class DoorTrayManager : MonoBehaviour
{
    [SerializeField] private Transform closedPos;
    [SerializeField] private Transform openPos;
    private void OnEnable()
    {
        EventManager.OnPhoneEnded += HandleOpening;
        EventManager.OnDiscDestroyed += HandleDiscDestroyed;
        EventManager.OnDiscInserted += HandleDiscInserted;
        EventManager.OnTargetFound += HandleDifferentLevels;
    }

    private void OnDisable()
    {
        EventManager.OnPhoneEnded -= HandleOpening;
        EventManager.OnDiscDestroyed -= HandleDiscDestroyed;
        EventManager.OnDiscInserted -= HandleDiscInserted;
        EventManager.OnTargetFound -= HandleDifferentLevels;
    }

    private void HandleDiscDestroyed(int discNumber)
    {
        TrayPositionChanger(false);
    }

    private void HandleDiscInserted(int discNumber)
    {
        TrayPositionChanger(true);
    }

    private void HandleOpening()
    {
        Debug.LogWarning("I heard the phone end and should open");
        TrayPositionChanger(false);
    }

    private void HandleDifferentLevels(int targetNumber)
    {

        StartCoroutine(LevelDelayHandler());
    }
    
    private IEnumerator LevelDelayHandler()
    {
        yield return new WaitForSeconds(4f);
        Debug.LogWarning("Different Level was initiated");
        TrayPositionChanger(false);
    }
    private void TrayPositionChanger(bool closed = true, int discDefault = 1)
    {
        if (closed == false)
        {
            Debug.LogWarning("Opening Tray");
            EventManager.TrayOpened();
            transform.rotation = openPos.rotation;
            transform.position = openPos.position;

        }
        else if (closed == true)
        {
            transform.rotation = closedPos.rotation;
            transform.position = closedPos.position;
        }
        
    }
}
