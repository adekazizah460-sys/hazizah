using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float distance = 8f, height = 1.5f, pitch = 22f, rotateSpeed = 100f, smooth = 10f;

    float yaw;

    void LateUpdate()
    {
        if (target == null) return;

        // Putar kamera: Q / E atau tahan klik kanan + geser mouse
        if (Input.GetKey(KeyCode.Q)) yaw -= rotateSpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.E)) yaw += rotateSpeed * Time.deltaTime;
        if (Input.GetMouseButton(1)) yaw += Input.GetAxis("Mouse X") * 3f;

        Quaternion rot = Quaternion.Euler(pitch, yaw, 0);
        Vector3 focus = target.position + Vector3.up * height;
        Vector3 wanted = focus - rot * Vector3.forward * distance;

        transform.position = Vector3.Lerp(transform.position, wanted, 1f - Mathf.Exp(-smooth * Time.deltaTime));
        transform.rotation = Quaternion.LookRotation(focus - transform.position);
    }
}
