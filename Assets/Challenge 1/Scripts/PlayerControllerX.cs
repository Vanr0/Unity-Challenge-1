using UnityEngine;

public class PlayerControllerX : MonoBehaviour
{
    private float speedAcceleration = 0.1f;
    private float maxSpeed = 100;
    private float defaultSpeed = 5;
    private float speed = 5;
    private float rotationSpeed = 80;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        movePlane();
        adjustPlane();
    }

    private void adjustPlane()
    {
        float verticalInput = Input.GetAxis("Vertical");

        transform.Rotate(Vector3.right * rotationSpeed * Time.deltaTime * verticalInput);
    }

    private void movePlane()
    {
        bool isAccelerating = Input.GetKey(KeyCode.Space);

        if (isAccelerating)
        {
            speed = speed <= maxSpeed ? speed + speedAcceleration : maxSpeed;
        }
        else
        {
            speed = speed >= defaultSpeed ? speed - speedAcceleration : defaultSpeed;
        }

        transform.Translate(Vector3.forward * Time.deltaTime * speed);
    }
}
