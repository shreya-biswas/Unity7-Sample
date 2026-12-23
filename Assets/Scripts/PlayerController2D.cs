using UnityEngine;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class PlayerController2D : MonoBehaviour
{
    [SerializeField] float moveSpeed = 6f;
    [SerializeField] float jumpForce = 11f;

    Rigidbody2D body;
    Collider2D ownCollider;
    readonly Collider2D[] hits = new Collider2D[4];
    float horizontal;
    bool jumpQueued;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        ownCollider = GetComponent<Collider2D>();
    }

    void Update()
    {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        var kb = Keyboard.current;
        if (kb == null) return;
        horizontal = (kb.dKey.isPressed || kb.rightArrowKey.isPressed ? 1f : 0f)
                   - (kb.aKey.isPressed || kb.leftArrowKey.isPressed ? 1f : 0f);
        if (kb.spaceKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame || kb.upArrowKey.wasPressedThisFrame)
            jumpQueued = true;
#else
        horizontal = Input.GetAxisRaw("Horizontal");
        if (Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            jumpQueued = true;
#endif
    }

    void FixedUpdate()
    {
        var v = body.linearVelocity;
        v.x = horizontal * moveSpeed;
        if (jumpQueued && IsGrounded()) v.y = jumpForce;
        jumpQueued = false;
        body.linearVelocity = v;
    }

    bool IsGrounded()
    {
        var b = ownCollider.bounds;
        var center = new Vector2(b.center.x, b.min.y - 0.05f);
        var size = new Vector2(b.size.x * 0.9f, 0.1f);
        var filter = new ContactFilter2D { useTriggers = false };
        int count = Physics2D.OverlapBox(center, size, 0f, filter, hits);
        for (int i = 0; i < count; i++)
            if (hits[i] != ownCollider) return true;
        return false;
    }
}
