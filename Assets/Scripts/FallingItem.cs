using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class FallingItem : MonoBehaviour
{
    public float destroyY = -3f;
    private bool removed;

    public void SetSpeed(float speed)
    {
        GetComponent<Rigidbody>().linearVelocity = Vector3.down * speed;
    }

    public bool TryCatch()
    {
        if (removed || (!CompareTag("Apple") && !CompareTag("Bomb"))) return false;
        removed = true;
        Destroy(gameObject);
        return true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ground"))
        {
            removed = true;
            Destroy(gameObject);
        }
    }

    void Update()
    {
        if (transform.position.y < destroyY) Destroy(gameObject);
    }
}
