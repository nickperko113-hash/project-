using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float moveSpeed = 50.0f;

    public float lifeTime = 3.0f;

    [SerializeField] private Rigidbody rigBody;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigBody.linearVelocity = transform.forward * moveSpeed;

        Destroy(gameObject, lifeTime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Enemy"))
        {
            collision.gameObject.GetComponent<Enemy>().TakeDamage(3);
        }
    }
    
}
