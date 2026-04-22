using System;
using UnityEngine;

namespace IndieGame.PlayerMechanics
{
    public class PlayerStats : MonoBehaviour
    {
        [Header("Atribut Dasar")]
        [SerializeField] private string playerName = "The Chosen one";
        [SerializeField] private int maxHealth = 100;
        [SerializeField] private float moveSpeed = 5.5f;

        public int CurrentHealth {get; private set;}

        public void Awake()
        {
            CurrentHealth = maxHealth;
        }

        private void Start()
        {
            Debug.Log("Fase START: Semua orang sudah bangun, saya siap bertarung!");
        }
        
        public void TakeDamage(int damage)
        {
            Debug.Log($"HP {playerName} Adalah: {CurrentHealth}");

            CurrentHealth -= damage;

            Debug.Log($"{playerName} menerima {damage} damage! Sisa HP: {CurrentHealth}");
        }

    }
}
