using UnityEngine;

public class AnimalsController : MonoBehaviour
{
    [SerializeField] private float speed;

    private Rigidbody2D rb2DAnimals;


    void Awake()
    {
        rb2DAnimals = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        Vector2 movementAnimal = new Vector2(Mathf.Sin(Time.time), 0.0f);
        rb2DAnimals.linearVelocity = movementAnimal * speed;
    }
}
