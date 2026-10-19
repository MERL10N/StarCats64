using UnityEngine;
using UnityEngine.InputSystem;

public class ShipMovement : MonoBehaviour
{
    InputAction move;
    public float speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        move = InputSystem.actions.FindAction("Move");
        speed = 2.2f;
    }

    // Update is called once per frame
    void Update()
    {
        if (move.IsPressed())
        {
            transform.Translate(new Vector3(move.ReadValue<Vector2>().x, move.ReadValue<Vector2>().y, 0) * Time.deltaTime * speed);
        }
    }

    public float GetSpeed()
    {
        return speed;
    }

    public void ChangeSpeed(float change)
    {
        speed += change;
    }

    public void SetSpeed(float speed_val)
    {
        speed = speed_val;
    }
}
