using UnityEngine;

public class VehicleControls : MonoBehaviour
{
    public KeyCode forwardKey = KeyCode.W;
    public KeyCode backKey = KeyCode.S;
    public KeyCode leftKey = KeyCode.A;
    public KeyCode rightKey = KeyCode.D;

    public float speed = 25f;
    public float traverseSpeed = 100f;

    void Update()
    {
        float move = 0f;
        float turn = 0f;

        if (Input.GetKey(forwardKey)) move += 1f;
        if (Input.GetKey(backKey))    move -= 1f;
        if (Input.GetKey(rightKey))   turn += 1f;
        if (Input.GetKey(leftKey))    turn -= 1f;

        transform.Translate(Vector3.forward * move * speed * Time.deltaTime);
        transform.Rotate(Vector3.up, turn * traverseSpeed * Time.deltaTime);
    }
}