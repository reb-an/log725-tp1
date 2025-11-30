using UnityEngine;

public class MovementSystem : MonoBehaviour
{
    private Movement _movement;
    private Rigidbody2D _movementRigidbody;

    void Start()
    {
        _movement = FindFirstObjectByType<Movement>();
        _movementRigidbody = _movement.GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        _movement.mouvement = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));

        if (_movement.mouvement.sqrMagnitude >= 0.01f)
        {
            _movement.direction = _movement.mouvement;
        }

        _movement.gameObject.transform.right = _movement.direction;
    }

    private void FixedUpdate()
    {
        _movementRigidbody.AddForce(_movement.mouvement * (_movement.vitesse * 10f));
    }
}
