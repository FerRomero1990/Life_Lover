using TreeEditor;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float _speed = 5f;
    private Rigidbody2D _rb2D;
    private Vector2 _movementInput;

    void Awake()
    {
        _rb2D = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        _movementInput.x = Input.GetAxisRaw("Horizontal");
        _movementInput.y = Input.GetAxisRaw("Vertical");

        _movementInput = _movementInput.normalized;
        
    }

    void FixedUpdate()
    {
        _rb2D.linearVelocity = _movementInput * _speed;
    }
}
