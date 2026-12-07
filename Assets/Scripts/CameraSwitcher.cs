using UnityEngine;

public class CameraSwitcher : MonoBehaviour
{
    public GameObject ThirdPersonCamera;
    public GameObject FirstPersonCamera;

    public KeyCode switchKey = KeyCode.F;

    void Update()
    {
        if (Input.GetKeyDown(switchKey))
        {
            bool thirdIsOn = ThirdPersonCamera.activeSelf;
            ThirdPersonCamera.SetActive(!thirdIsOn);
            FirstPersonCamera.SetActive(thirdIsOn);
        }
    }
}