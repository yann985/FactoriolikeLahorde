using UnityEngine;

public class S_FreeCamera : MonoBehaviour
{
    [Header("Déplacement")]
    public float MoveSpeed = 10f;
    public float SprintMultiplier = 2f;

    [Header("Zoom")]
    public float ZoomSpeed = 20f;
    public float MinHeight = 5f;
    public float MaxHeight = 50f;

    [Header("Rotation")]
    public bool EnableRotation = true;
    public float RotateSpeed = 100f;

    private Vector3 dragOrigin;

    void Update()
    {
        HandleMovement();
        HandleZoom();
        HandleRotation();
    }

    void HandleMovement()
    {
        float speed = MoveSpeed;
        if (Input.GetKey(KeyCode.LeftShift)) speed *= SprintMultiplier;

        float horizontal = Input.GetAxis("Horizontal"); // A/D ou flèches
        float vertical = Input.GetAxis("Vertical");     // W/S ou flèches

        Vector3 move = new Vector3(horizontal, 0, vertical) * speed * Time.deltaTime;
        transform.Translate(move, Space.World);
    }

    void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0f)
        {
            Vector3 pos = transform.position;
            pos.y -= scroll * ZoomSpeed;
            pos.y = Mathf.Clamp(pos.y, MinHeight, MaxHeight);
            transform.position = pos;
        }
    }

    void HandleRotation()
    {
        if (!EnableRotation) return;

        if (Input.GetMouseButton(1)) // clic droit pour tourner
        {
            float h = Input.GetAxis("Mouse X") * RotateSpeed * Time.deltaTime;
            float v = Input.GetAxis("Mouse Y") * RotateSpeed * Time.deltaTime;

            transform.Rotate(Vector3.up, h, Space.World);
            transform.Rotate(Vector3.left, v, Space.Self);
        }
    }
}
