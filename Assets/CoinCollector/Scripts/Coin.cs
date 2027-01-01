using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class Coin : MonoBehaviour
{
    public float rotateSpeed = 150f;
    bool collected;

    void Reset() { GetComponent<SphereCollider>().isTrigger = true; }

    void Update()
    {
        transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        if (collected || !other.CompareTag("Player")) return;
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying) return;
        collected = true;
        GameManager.Instance.CollectCoin();
        Destroy(gameObject);
    }
}
