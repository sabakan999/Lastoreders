using UnityEngine;
using UnityEngine.InputSystem;

public class GamepadTest : MonoBehaviour
{
    public GameObject testImage;

    void Update()
    {
        if (Gamepad.all.Count == 0) return;

        var pad = Gamepad.all[0];

        if (pad.buttonSouth.wasPressedThisFrame)
        {
            testImage.SetActive(true);
            Debug.Log("A button pressed");
        }
    }
}