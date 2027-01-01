using UnityEngine;

// Animasi prosedural: diam, berjalan, berlari, melompat
public class PlayerAnimator : MonoBehaviour
{
    public PlayerMovement movement;
    public Transform body, leftArm, rightArm, leftLeg, rightLeg;

    float phase;

    void Update()
    {
        if (movement == null) return;
        float speed = movement.CurrentSpeed;
        bool run = speed > movement.walkSpeed + 0.1f;
        float leg = 0, armL = 0, armR = 0, lean = 0;
        float legR = 0;

        if (!movement.IsGrounded)
        {
            leg = -35; legR = 20; armL = armR = -150;
        }
        else if (speed > 0.1f)
        {
            phase += Time.deltaTime * speed * 1.8f;
            float s = Mathf.Sin(phase);
            leg = s * (run ? 60 : 35);
            legR = -leg;
            armL = -leg;
            armR = leg;
            lean = run ? 15 : 4;
        }

        Rotate(leftLeg, leg);
        Rotate(rightLeg, legR);
        Rotate(leftArm, armL);
        Rotate(rightArm, armR);
        Rotate(body, lean);
    }

    static void Rotate(Transform t, float x)
    {
        if (t) t.localRotation = Quaternion.Slerp(t.localRotation, Quaternion.Euler(x, 0, 0), 15f * Time.deltaTime);
    }
}
