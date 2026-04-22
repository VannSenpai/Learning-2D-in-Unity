using UnityEngine;

namespace IndieGame.PlayerMechanics
{
    public class PlayerMovement : MonoBehaviour
    {
        private Rigidbody2D rb;
        [SerializeField] private float speedWalk = 5f;
        private float horizontalInput;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();

            if (rb == null)
            {
                Debug.LogError("Gawat! Komponen Rigidbody2D belum dipasang di Unity Inspector!");
            }
        }

        private void Update()
        {
            horizontalInput = Input.GetAxisRaw("Horizontal");
        }

        private void FixedUpdate()
        {
            rb.linearVelocity = new Vector2(horizontalInput * speedWalk, rb.linearVelocity.y);
        }
    }
}
