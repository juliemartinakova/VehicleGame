using UnityEngine;

public class OncomingCar : MonoBehaviour
{
    public float speed = 20f; // speed of the car in units per second; v = 72km/h = 20 m/s
    public float lifetime = 15f;  // seconds before it deletes itself
    public float launchForce = 12f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, lifetime);
    }
    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    void OnCollisionEnter(Collision collision)
    {
        Rigidbody other = collision.rigidbody;
        if (other != null)
        {
            Vector3 away = (collision.transform.position - transform.position).normalized;
            Vector3 launch = (away + Vector3.up * 1.5f) * launchForce;
            other.AddForce(launch, ForceMode.VelocityChange);
        }
    }
}
