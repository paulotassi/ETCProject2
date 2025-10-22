using System;
using UnityEngine;

public static class EventManager
{
    // Events (subscriptions)
    public static event Action OnPhoneCall;
    public static event Action OnPhoneAnswered;
    public static event Action OnPhoneDeclined;
    public static event Action OnPhoneEnded;
    public static event Action OnTrayOpen;
    public static event Action OnIncorrectTargetFound;
    public static event Action<int> OnDiscInserted; 
    public static event Action<int> OnDiscDelivered;
    public static event Action<int> OnDiscDestroyed;
    public static event Action<int> OnTargetDisplayed;
    public static event Action<int> OnTargetFound;
    

    // Method calls to raise events

    public static void PhoneCalled()
    {
        Debug.LogWarning("Phone call event raised");
        OnPhoneCall?.Invoke();
    }
    public static void PhoneAnswered()
    {
        Debug.LogWarning("Phone answered event raised");
        OnPhoneAnswered?.Invoke();
    }

    public static void PhoneDeclined()
    {
        Debug.LogWarning("Phone Declined! event raised");
        OnPhoneDeclined?.Invoke();
    }

    public static void PhoneEnded()
    {
        OnPhoneEnded?.Invoke();
        Debug.LogWarning("Phone Call Ended");
    }
    public static void DiscInserted(int discNumber)
    {
        Debug.LogWarning($"Disc {discNumber} inserted");
        OnDiscInserted?.Invoke(discNumber);
    }

    public static void TrayOpened()
    {
        Debug.LogWarning($"Tray is Open");
        OnTrayOpen?.Invoke();
    }
    public static void DiscDelivered(int discNumber)
    {
        Debug.LogWarning($"Disc {discNumber} delivered");
        OnDiscDelivered?.Invoke(discNumber);
    }

    public static void DiscDestroyed(int discNumber)
    {
        Debug.LogWarning($"Disc {discNumber} destroyed");
        OnDiscDestroyed?.Invoke(discNumber);
    }
    public static void TargetDisplayed(int targetNumber)
    {
        Debug.LogWarning($"Target {targetNumber+1} Displayed");
        OnTargetDisplayed?.Invoke(targetNumber+1);
    }
    public static void TargetFound(int targetNumber)
    {
        Debug.LogWarning($"Target {targetNumber + 1} found");
        OnTargetFound?.Invoke(targetNumber+1);
    }

    public static void IncorrectTargetFound()
    {
        Debug.LogWarning("Incorrect Target found");
        OnIncorrectTargetFound?.Invoke();
    }
}