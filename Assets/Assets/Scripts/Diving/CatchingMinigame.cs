using System;
using System.Collections.Generic;
using Assets.Scripts.Audio.SFX;
using Assets.Scripts.Diving.Bars;
using Assets.Scripts.Diving.DivingInventory;
using Assets.Scripts.Diving.Managers;
using Assets.Scripts.Fishies.Domain;
using Assets.Scripts.Fishies.Movement;
using Assets.Scripts.PlayerState;
using Assets.Scripts.Tutorial;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class CatchingMinigame : MonoBehaviour
{
    public static CatchingMinigame Instance { get; private set; }

    private float angleRad = 0;
    private float wiggleRad = 0;

    [SerializeField] private float inaccuracyPenalty = 3;

    [SerializeField] private float wiggleRange = 25;
    [SerializeField] private float wiggleSpeed = 500;
    [SerializeField] private float movingBubblesSpeed = 0.5f;
    [SerializeField] private float movingBackgroundSpeed = 0.1f;

    float wiggleTime = 0;
    private bool flipped = false;
    private Fish _fish;
    private FishCaughtMovement _movement;

    [SerializeField] private StatBar catchBar;
    [SerializeField] private GameObject minigameCanvas;
    [SerializeField] private RectTransform catAndFish;
    [SerializeField] private Image fishImage;
    [SerializeField] private RawImage MovingBubbles;
    [SerializeField] private RawImage MovingBackground;

    [SerializeField] private List<GameObject> toggledUI = new();

    private float contestThreshold = 5; // The value that contest must be to catch a fish succesfully
    private float fishAngle;

    private float contest;
    private float contestMod;
    private float contestAngle;
    private Vector2 playerContest;



    public readonly UnityEvent<bool> OnEnded = new();
    public readonly UnityEvent OnStarted = new();

    public readonly UnityEvent<Fish> OnWin = new();

    private bool _waitingForTutorial;
    
    void Awake()
    {
        if (Instance != null && Instance != this) 
            Destroy(gameObject);
        else
            Instance = this;
    }

    void Start()
    {
        OnStarted.AddListener(() => ToggleUI(false));
        OnEnded.AddListener(_ => ToggleUI(true));
    }

    public void Init(Fish fish, FishCaughtMovement caughtMovement)
    {
        _fish = fish;
        _movement = caughtMovement;
        
        fishImage.sprite = fish.Species.Icon;
        fishImage.transform.localScale = Vector3.one * fish.Size;
        minigameCanvas.SetActive(true);

        catchBar.MaxVal = contestThreshold;
        catchBar.CurrentValue = contestThreshold / 2;
        angleRad = ((Mathf.Atan2(_movement.Direction.y, _movement.Direction.x) * Mathf.Rad2Deg) + 360f) % 360f;
        wiggleTime = 0;
        wiggleRad = 0;
        
        _waitingForTutorial = TutorialDivingUIController.Instance.ShowCatchingTutorial();
        if (_waitingForTutorial) return;

        StartMinigameAfterTutorial();
    }

    public void StartMinigameAfterTutorial()
    {
        _waitingForTutorial = false;

        SFXManager.Instance.Play(SFXId.BattleBGM);
        TimeManager.Instance.SetCatchingScaledTime(true);
        OnStarted.Invoke();
    }

    public void Grab(Vector2 velocityVector)
    {
        if (_waitingForTutorial)
            return;

        playerContest = velocityVector;
        contestAngle = Vector2.Angle(playerContest, _movement.Direction);
        contestMod = Mathf.Pow(contestAngle / 180, inaccuracyPenalty);
        float power = DivingPlayerStats.Instance.strength * contestMod;
        float targetContest = Math.Clamp((power - _fish.Strength) / _fish.Strength, -10, 5);

        float towardsAcceleration = targetContest < 0 ? 15 : 10;

        float newContest = Mathf.MoveTowardsAngle(
            contest,
            targetContest,
            Time.deltaTime * towardsAcceleration
        );

        contest = newContest;

        catchBar.CurrentValue += contest * Time.deltaTime;

        if (catchBar.CurrentValue >= contestThreshold)
        {
            //CATCH FISH
            FishCollectible fishCol = new(_fish);
            if (DivingInventory.Instance.Add(fishCol)) // Checks if putting in inventory is successful
            {
                Destroy(_movement.gameObject);
                DivingController.Instance.SetPlayerState(PlayerState.SWIM);
                OnEnded.Invoke(true);
                OnWin.Invoke(_fish);
            }
            else // Cat cannot win, if their inventory is full
            {
                DivingController.Instance.SetPlayerState(PlayerState.STUN);
                _movement.Lose(DivingController.Instance.gameObject.transform.position);
                OnEnded.Invoke(false);
            }
            minigameCanvas.SetActive(false);
            SFXManager.Instance.FadeOutLoop(SFXId.BattleBGM);
            TimeManager.Instance.SetCatchingScaledTime(false);

        } else if (catchBar.CurrentValue <= 0)
        {
            //LOSE FISH
            DivingController.Instance.SetPlayerState(PlayerState.STUN);
            _movement.Lose(DivingController.Instance.gameObject.transform.position);
            minigameCanvas.SetActive(false);
            OnEnded.Invoke(false);
            SFXManager.Instance.FadeOutLoop(SFXId.BattleBGM);
            TimeManager.Instance.SetCatchingScaledTime(false);
        }
    }

    private void ToggleUI(bool show)
    {
        foreach (var UIObject in toggledUI)
        {
            UIObject.SetActive(show);
        }
        
    }
    
    private void Rotate()
    {
        float targetRotation = ((Mathf.Atan2(_movement.Direction.y, _movement.Direction.x) * Mathf.Rad2Deg) + 360f) % 360f;

        float newRotation = Mathf.MoveTowardsAngle(
            angleRad,
            targetRotation,
            Time.deltaTime * 500
        );

        angleRad += Mathf.DeltaAngle(angleRad, newRotation) + 360f;

        float wrappedRotation = (angleRad + 360f) % 360f;
        switch (flipped)
        {
            case false when wrappedRotation is > 90f and <= 268f:
                flipped = true;
                catAndFish.transform.localScale = new(1f, -1f, 1);
                return;
            case true when wrappedRotation is <= 90f or > 272f:
                flipped = false;
                catAndFish.transform.localScale = new(1f, 1f, 1);
                break;
        }
    }

    private void Move()
    {
        Vector2 targetPos = _movement.Direction + playerContest * (1.2f * contestMod);
        Vector2 newPos = Vector2.MoveTowards(
            catAndFish.anchoredPosition, 
            targetPos * 150, 
            Time.deltaTime * 500);
            
        catAndFish.anchoredPosition = newPos;
        MovingBubbles.uvRect = new(MovingBubbles.uvRect.position + targetPos * (Time.deltaTime * movingBubblesSpeed), MovingBubbles.uvRect.size);
        MovingBackground.uvRect = new(MovingBackground.uvRect.position + targetPos * (Time.deltaTime * movingBackgroundSpeed), MovingBackground.uvRect.size);
    }

    private void Wiggle()
    {
        wiggleTime += Time.deltaTime * wiggleSpeed;
        wiggleRad = Mathf.Cos(wiggleTime) * wiggleRange;
    }

    private void SetAngle(float angle)
    {
        catAndFish.transform.eulerAngles = new(0,0, angle);
    }

    private void Update()
    {
        if (_waitingForTutorial)
            return;
            
        if (DivingController.Instance.state != PlayerState.GRAB)
            return;
        
        Rotate();
        Wiggle();
        SetAngle(wiggleRad + angleRad);
        Move();
    }
}
