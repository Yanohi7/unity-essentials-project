using UnityEngine;

public class Collectible : MonoBehaviour
{

    public float rotationSpeed; // Degrees per second
    public GameObject onCollectEffect; // Optional effect to play on pickup

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, rotationSpeed, 0); // Rotate around Y-axis for a spinning effect
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Destroy the collectible when the player collides with it
            Destroy(gameObject);

            // Instantiate the onCollectEffect at the collectible's position
            Instantiate(onCollectEffect, transform.position, transform.rotation);
        }

    }
}
