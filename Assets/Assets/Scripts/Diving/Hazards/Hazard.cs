using Assets.Scripts.Audio.SFX;
using UnityEngine;

namespace Assets.Scripts.Diving.Hazards
{
    public class Hazard : MonoBehaviour
    {
        [SerializeField] public int damage;
        [SerializeField] public int power;

        private void OnCollisionEnter2D(Collision2D other)
        {
            print($"Spike: {other.gameObject.name}");
            if (!other.gameObject.TryGetComponent(out IDamageable damageable)) return;
            print($"Spike Hit: {other.gameObject.name}");
            
            damageable.Damaged(damage, -other.GetContact(0).normal * power);
            SFXManager.Instance.Play(SFXId.Hurt);
        }
    }
}
