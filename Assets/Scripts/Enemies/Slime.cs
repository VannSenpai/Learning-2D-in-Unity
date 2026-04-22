using UnityEngine;

namespace IndieGame.Enemis
{
    public class Slime : EnemiesBase
    {
        public override void TakeDamage(int damage)
        {
            base.TakeDamage(damage);

            Debug.Log("Slime bergetar karena terkena pukulan!");
        }

        protected override void Die()
        {
            // base.Die();

            Debug.Log("Slime meledak dan membelah diri menjadi 2 Slime kecil!");
            Destroy(gameObject);
        }
    }
}