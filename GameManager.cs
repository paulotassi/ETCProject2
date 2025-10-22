using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using Oculus.Interaction;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : SingletonBase<GameManager>
{

    public enum GameState
    {
        PRE,
        GAME_START,
        GAME_TargetSelection,
        GAME_END
    }

    public enum LevelState
    { 
        Level_1, 
        Level_2, 
        Level_3
    }

    //public static event System.Action OnGameStateChange;

    public GameState _gameState { get; private set; } = GameState.PRE;
    public LevelState _levelState { get; private set; } = LevelState.Level_1;
    protected bool gameStarted = false; 
    protected bool calledBackStarted = false;
    [SerializeField]public float _variableIntroductionTime = 10f;
    protected float _timeInCurrentState = 0f;
    protected float _timeEnterState = 0f;
    protected float _timeEventThreshold = 0f;
    public float _EventThreshold = 1f;

    protected int _playerSelectionScore;
    protected int _currentEnemyAgressionLevel = 1;

    private void OnEnable()
    {
        EventManager.OnPhoneAnswered += HandlePhoneAnswer;
        EventManager.OnPhoneDeclined += HandlePhoneDeclined;
        EventManager.OnDiscInserted += HandleDiscInserted;
        EventManager.OnTargetFound += HandleTargetFound;
        EventManager.OnIncorrectTargetFound += HandleIncorrectTargetFound;
    }

    private void OnDisable()
    {
        EventManager.OnPhoneAnswered -= HandlePhoneAnswer;
        EventManager.OnPhoneDeclined -= HandlePhoneDeclined;
        EventManager.OnDiscInserted -= HandleDiscInserted;
        EventManager.OnTargetFound -= HandleTargetFound;
        EventManager.OnIncorrectTargetFound -= HandleIncorrectTargetFound;
    }

    private void Update()
    {
        HandleTimer();
    }
    #region Game State and Events

    private void startGameSequence()
    { 
        _gameState = GameState.GAME_START;
        gameStarted = true;
        //Start PhoneCall
        EventManager.PhoneCalled();
    }

    private void HandlePhoneAnswer()
    {
        Debug.Log("GameManager detected phone was answered.");
        // Transition state, play sound, etc.
        // Begin the audio timeline
    }

    private void HandlePhoneDeclined()
    {
        if (!calledBackStarted)
        {
            calledBackStarted = true;

            // Reduce the event threshold, but clamp it so it doesn’t get too small
            if (_EventThreshold >= 0) _EventThreshold -= _EventThreshold;
            Debug.LogWarning("Calling Back");
            StartCoroutine(CallBackOnDelay());
        }
    }
 
    private IEnumerator CallBackOnDelay()
    {
        Debug.LogWarning("IVE CALLED BACK COROUTINE STARTED");
        yield return new WaitForSeconds(3f);

        EventManager.PhoneCalled();
        calledBackStarted = false;
    }

    public void CallEnded()
    {
        EventManager.PhoneEnded();
    }
    private void HandleDiscInserted(int disc)
    {
        _gameState = GameState.GAME_TargetSelection;
    }

    private void HandleTargetFound(int targetNumber)
    {

        int nextLevelIndex = (int)_levelState + 1;

        _currentEnemyAgressionLevel--;

        if (Enum.IsDefined(typeof(LevelState), nextLevelIndex))
        {
            _levelState = (LevelState)nextLevelIndex;
            Debug.LogWarning($"Level advanced to {_levelState}");
        }
        else
        {
            Debug.Log("Already at the last level. No further advancement.");
        }
    }

    private void HandleIncorrectTargetFound()
    {
        _currentEnemyAgressionLevel++;
    }

    #endregion
    #region Timer
    protected virtual void HandleTimer()
    {

        _timeEnterState = Time.time;

        if (_timeEnterState >= _variableIntroductionTime && gameStarted == false)
        {
            startGameSequence();
        }

        if (_gameState is GameState.PRE) return;

        _timeInCurrentState = Time.time - _timeEnterState;
        _timeEventThreshold += Time.deltaTime;

        if (_gameState is not GameState.GAME_END)
        {
            if (_timeEventThreshold > _EventThreshold)
            {

                //Sounds from an Array of sounds based on _currentEnemyAgressionLevel for players to be encouraged to progress.
                _timeEventThreshold = 0f;

            }
        }
    }
    #endregion
}
