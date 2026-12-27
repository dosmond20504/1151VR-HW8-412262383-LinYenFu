using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace CloudSteps
{
    [RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D), typeof(Animator))]
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField] float speed = 5f, jumpImpulse = 11.5f;
        Rigidbody2D body;
        Animator anim;
        readonly ContactPoint2D[] contacts = new ContactPoint2D[12];
        float axis, jumpUntil = -1f;
        bool leaving, walking;
        void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            anim = GetComponent<Animator>();
        }
        void Update()
        {
            var k = Keyboard.current;
            axis = k == null ? 0 : (k.rightArrowKey.isPressed || k.dKey.isPressed ? 1 : 0)
                                  - (k.leftArrowKey.isPressed || k.aKey.isPressed ? 1 : 0);
            if (k != null && k.spaceKey.wasPressedThisFrame) jumpUntil = Time.time + .13f;
            if (axis != 0) transform.localScale = new Vector3(Mathf.Sign(axis), 1, 1);
            if (transform.position.y < -5 && !leaving)
            {
                leaving = true;
                SceneManager.LoadScene("GameScene");
            }
        }
        void FixedUpdate()
        {
            int count = body.GetContacts(contacts);
            bool grounded = false;
            for (int i = 0; i < count; i++) grounded |= contacts[i].normal.y > .65f;
            body.linearVelocity = new Vector2(axis * speed, body.linearVelocity.y);
            if (grounded && Time.time <= jumpUntil && body.linearVelocity.y <= .1f)
            {
                body.AddForce(Vector2.up * jumpImpulse, ForceMode2D.Impulse);
                jumpUntil = -1f;
                grounded = false;
            }
            bool move = grounded && axis != 0;
            if (move != walking)
            {
                walking = move;
                anim.Play(move ? "Walk" : "Idle", 0, 0f);
            }
        }
        void OnTriggerEnter2D(Collider2D other)
        {
            if (leaving || !other.TryGetComponent<GoalFlag>(out _)) return;
            leaving = true;
            SceneManager.LoadScene("ClearScene");
        }
    }
}
