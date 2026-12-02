using Assets.Scripts.Audio.SFX;
using Assets.Scripts.Diving.Managers;
using UnityEngine;

namespace Assets.Scripts.Diving.Hazards
{
    public class ThermalVent : MonoBehaviour
    {
        [SerializeField] public int damage;
        [SerializeField] public int power;

        private Collider2D _collider;
        [SerializeField] private ParticleSystem _ps;
        [SerializeField] private SpriteRenderer _warningSprite;
        [SerializeField] private Animator animator;
        [SerializeField] private float cooldownDuration;
        [SerializeField] private float activeDuration;
        [SerializeField] private float offset = 0;
        [SerializeField] private bool isActive = false;
        private float curTimer;
        

        private void Start()
        {
            _collider = gameObject.GetComponent<Collider2D>();

            animator.SetFloat("speed", 1 / cooldownDuration);

            SetActive(isActive);
            
            curTimer = offset;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            print($"Gas: {other.gameObject.name}");
            if (!other.gameObject.TryGetComponent(out IDamageable damageable)) return;
            print($"Gas Hit: {other.gameObject.name}");
            
            damageable.Damaged(damage, new Vector2(gameObject.transform.up.x, gameObject.transform.up.y) * power);
            SFXManager.Instance.Play(SFXId.Hurt);
        }

        private void SetActive(bool isActive)
        {
            curTimer = 0;

            if (isActive)
            {
                animator.SetBool("exit", false);
                this.isActive = true;
                _collider.enabled = true;
                var emission = _ps.emission;
                emission.enabled = true;
            }
            else
            {
                animator.SetBool("exit", true);
                this.isActive = false;
                _collider.enabled = false;
                var emission = _ps.emission;
                emission.enabled = false;
                animator.Play("WarningClip");
            }
        }

        private void Update()
        {

            if(TimeManager.Instance.catchingTimeScale == 0 && !_ps.isPaused) {_ps.Pause(); animator.speed = 0;}
            else if(TimeManager.Instance.catchingTimeScale != 0 && _ps.isPaused) {_ps.Play(); animator.speed = TimeManager.Instance.catchingTimeScale;}
        
            if (isActive)
            {
                curTimer += Time.deltaTime * TimeManager.Instance.catchingTimeScale;
                if(curTimer < activeDuration)
                {
                    return;
                }
                SetActive(false);
            }
            else
            {
                curTimer += Time.deltaTime * TimeManager.Instance.catchingTimeScale;
                if(curTimer < cooldownDuration)
                {
                    return;
                }
                SetActive(true);
            }
        }
    }
}
