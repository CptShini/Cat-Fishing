using Assets.Scripts.Audio.SFX;
using Assets.Scripts.Diving.Bars;
using Assets.Scripts.Diving.Managers;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Rigidbody2D))]
public class DamagedScript : MonoBehaviour, IDamageable
{
    [SerializeField] private float invincibleDuration;
    [SerializeField] private StatBar oxygenBar;

    private float _invincibleTimer;

    private Rigidbody2D _rb;

    public readonly UnityEvent OnDamaged = new();
    
    private void Start() => _rb = GetComponent<Rigidbody2D>();

    public void Damaged(float amount, Vector2 knockback)
    {
        OnDamaged.Invoke();
        if (_invincibleTimer < invincibleDuration)
            return;

        oxygenBar.CurrentValue -= amount;
        _invincibleTimer = 0;

        if (knockback == Vector2.zero)
            return;

        _rb.linearVelocity = knockback;
        SFXManager.Instance.Play(SFXId.Hurt);
    }

    private void Update() => 
        _invincibleTimer += Time.deltaTime * TimeManager.Instance.catchingTimeScale;
}
