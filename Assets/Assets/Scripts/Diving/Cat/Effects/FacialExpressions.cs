using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Diving.Cat.Effects
{
    public class FacialExpressions : MonoBehaviour
    {
        [SerializeField] private List<FacialExpression> expressionsInitializer;
        [SerializeField] private SpriteRenderer face;
        [SerializeField] private InteractionDetector interactionDetector;
        
        private readonly Dictionary<Emotion, Sprite> _expressions = new();

        private float _duration;

        private float _curDuration;
        private int _curPriority;
        private bool _finished = true;

        private Emotion _curEmotion, _queuedEmotion;
    
        private void Awake() => expressionsInitializer.ForEach(e => _expressions.Add(e.emotion, e.sprite));

        private void Start()
        {
            DivingController.Instance.OnStateChanged.AddListener(SetExpression);
            GetComponent<DamagedScript>().OnDamaged.AddListener(() => SetExpressionWithDuration(Emotion.HURT, 1f, 10));
        
            face.sprite = _expressions[Emotion.DEFAULT];
            _queuedEmotion = Emotion.DEFAULT;
            _curEmotion = Emotion.DEFAULT;
       
            interactionDetector.OnInteractableEntered.AddListener(() => SetExpression(Emotion.CURIOUS, 5));
            interactionDetector.OnInteractableExited.AddListener(() => ResetPriorityUsingState(5));
        }
        
        private void Update()
        {
            if (_curDuration > _duration && !_finished)
            {
                ResetPriority(10);
                _finished = true;
            }
            
            if (_curDuration > _duration)
                return;
            
            _curDuration += Time.deltaTime;
        }

        private void SetExpression(PlayerState.PlayerState state)
        {
            switch (state)
            {
                case PlayerState.PlayerState.STEALTH:
                    SetExpression(Emotion.CURIOUS);
                    break;
                case PlayerState.PlayerState.POUNCE:
                    SetExpression(Emotion.CURIOUS);
                    break;
                case PlayerState.PlayerState.STUN:
                    SetExpressionWithDuration(Emotion.HURT, DivingPlayerStats.Instance.stunDuration, 10);
                    break;
                default:
                    SetExpression(Emotion.DEFAULT);
                    break;
            }
        }

        private void ResetPriority(int priority)
        {
            if (priority < _curPriority)
                return;

            _curPriority = -10;
            SetExpression(_queuedEmotion, 0, false);
        }
    
        private void ResetPriorityUsingState(int priority)
        {
            if (priority >= _curPriority) 
                _curPriority = -10;
        
            SetExpression(DivingController.Instance.state);
        }

        private bool SetExpression(Emotion emotion, int priority = 0, bool setQueued = true)
        {
            if (priority < _curPriority)
            {
                _queuedEmotion = emotion;
                return false;
            }
            
            if (setQueued && priority > _curPriority) 
                _queuedEmotion = _curEmotion;

            _curPriority = priority;
            _curEmotion = emotion;
            face.sprite = _expressions[emotion];

            return true;
        }

        private void SetExpressionWithDuration(Emotion emotion, float duration, int priority)
        {
            if (!SetExpression(emotion, priority)) return;
        
            _curDuration = 0;
            _duration = duration;
            _finished = false;
        }
    }
}
