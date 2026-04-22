using UnityEngine;

namespace IndieGame.Enemis
{
    public class EnemiesBase : MonoBehaviour
    {
        [Header("Atribut Dasar Enemies")]

        [SerializeField] private int maxHealth = 50;

        public int CurrentHealth { get; protected set; }

        protected virtual void Awake()
        {
            CurrentHealth = maxHealth;
        }

        public virtual void TakeDamage(int damage)
        {
            CurrentHealth -= damage;
            Debug.Log($"Musuh terkena {damage} damage. Sisa HP: {CurrentHealth}");

            if (CurrentHealth <= 0)
            {
                Die();
            }
        }

        protected virtual void Die()
        {
            Debug.Log("Musuh mati.");
            Destroy(gameObject);
        }
    }
}