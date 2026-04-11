using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class VehicleController : MonoBehaviour
{
    float desired_acceleration = 0f;
    float desired_sideways = 0f;
    float starttime;

    public float impulse = 20f;
    public float turnrate = 5000f;
    public CheckpointController target;
    public TextMeshProUGUI timelbl;

    void Start()
    {
        starttime = Time.time;

        if (target != null)
        {
            target.left.materials[0].color = Color.red;
            target.right.materials[0].color = Color.red;
        }
    }

    void OnMove(InputValue action)
    {
        Vector2 movement = action.Get<Vector2>();
        desired_acceleration = movement.y;
        desired_sideways = movement.x;
    }

    void Update()
    {
        Rigidbody rb = GetComponent<Rigidbody>();

        rb.AddRelativeForce(desired_sideways * impulse, 0, desired_acceleration * impulse);

        float dx = (Mouse.current.position.x.value - Screen.width / 2f) / turnrate;
        dx = Mathf.Clamp(dx, -1f, 1f);

        if (Mathf.Abs(dx) > 0.01f)
        {
            transform.Rotate(0, dx, 0);
        }

        if (timelbl != null)
        {
            timelbl.text = string.Format("Current time: {0:F2} seconds", Time.time - starttime);
        }
    }
}