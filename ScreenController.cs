using Oculus.Interaction.Body.Input;
using UnityEngine;
using static GameManager;

public class ScreenController : MonoBehaviour
{
    public GameObject[] targets;


    private void OnEnable()
    {
        EventManager.OnDiscInserted += turnOnManager;
        EventManager.OnTargetFound += turnOnManager;
    }

    private void OnDisable()
    {
        EventManager.OnDiscInserted -= turnOnManager;
        EventManager.OnTargetFound += turnOnManager;
    }


    private void turnOnManager(int discNumber)
    {
        Debug.LogWarning("Heard the disc inseer");
        targets[discNumber -1].SetActive(true);
        for (int i = 0; i < targets.Length; i++)
        {
            if (targets[i] != targets[discNumber-1])
            {
                targets[i].SetActive(false);
            }
        }
    }
   
}
