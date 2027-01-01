using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
public class PlayerMovement : MonoBehaviour
{
    public float walkSpeed = 5f, runSpeed = 9f, jumpForce = 7f, turnSpeed = 12f;
    public Transform cameraTransform;
    public AudioSource audioSource;
    public AudioClip jumpSound;

    public bool IsGrounded { get; private set; }
    public float CurrentSpeed { get; private set; }

    Rigidbody rb;
    Vector3 input;
    bool running, jumpQueued;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    void Update()
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
        {
            input = Vector3.zero;
            jumpQueued = false;
            return;
        }
        // GetAxisRaw sudah mencakup WASD dan tombol panah
        input = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical")).normalized;
        running = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded) jumpQueued = true;
    }

    void FixedUpdate()
    {
        IsGrounded = Physics.SphereCast(transform.position + Vector3.up, 0.3f, Vector3.down,
            out _, 0.8f, ~0, QueryTriggerInteraction.Ignore);

        float yaw = cameraTransform != null ? cameraTransform.eulerAngles.y : 0f;
        Vector3 dir = Quaternion.Euler(0, yaw, 0) * input;
        Vector3 move = dir * (running ? runSpeed : walkSpeed);
        CurrentSpeed = move.magnitude;

#if UNITY_6000_0_OR_NEWER
        float vy = rb.linearVelocity.y;
        rb.linearVelocity = new Vector3(move.x, vy, move.z);
#else
        float vy = rb.velocity.y;
        rb.velocity = new Vector3(move.x, vy, move.z);
#endif
        if (dir.sqrMagnitude > 0.01f)
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, Quaternion.LookRotation(dir), turnSpeed * Time.fixedDeltaTime));

        if (jumpQueued)
        {
            jumpQueued = false;
            rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
            if (audioSource && jumpSound) audioSource.PlayOneShot(jumpSound);
        }
    }
}
