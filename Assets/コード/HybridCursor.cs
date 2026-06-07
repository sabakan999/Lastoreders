using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class HybridCursor : MonoBehaviour
{
    [Header("疑似カーソル")]
    public RectTransform virtualCursor;

    [Header("設定")]
    public float cursorSpeed = 1200f;
    public float stickDeadZone = 0.2f;
    public float scrollPower = 300f;

    bool controllerMode = false;

    Vector2 cursorPosition;

    void Start()
    {
        cursorPosition = Input.mousePosition;

        if (virtualCursor != null)
            virtualCursor.gameObject.SetActive(false);
    }

    void Update()
    {
        DetectInputMode();

        if (controllerMode)
        {
            MoveCursor();
            ControllerClick();
            ScrollInput();
        }
    }

    void DetectInputMode()
    {
        // マウス入力
        if (Input.GetAxis("Mouse X") != 0 ||
            Input.GetAxis("Mouse Y") != 0 ||
            Input.GetMouseButtonDown(0))
        {
            SetMouseMode();
        }

        // コントローラー入力
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        if (Mathf.Abs(h) > stickDeadZone ||
            Mathf.Abs(v) > stickDeadZone ||
            Input.GetKeyDown(KeyCode.Joystick1Button0))
        {
            SetControllerMode();
        }
    }

    void SetMouseMode()
    {
        if (!controllerMode) return;

        controllerMode = false;

        Cursor.visible = true;

        if (virtualCursor != null)
            virtualCursor.gameObject.SetActive(false);
    }

    void SetControllerMode()
    {
        if (controllerMode) return;

        controllerMode = true;

        cursorPosition = Input.mousePosition;

        Cursor.visible = false;

        if (virtualCursor != null)
        {
            virtualCursor.gameObject.SetActive(true);
            virtualCursor.position = cursorPosition;
        }
    }

    void MoveCursor()
    {
        float h = Input.GetAxis("Horizontal");
        float v =-Input.GetAxis("Vertical");

        Vector2 stick = new Vector2(h, v);

        if (stick.magnitude < stickDeadZone)
            return;

        cursorPosition += stick * cursorSpeed * Time.deltaTime;

        cursorPosition.x = Mathf.Clamp(cursorPosition.x, 0, Screen.width);
        cursorPosition.y = Mathf.Clamp(cursorPosition.y, 0, Screen.height);

        virtualCursor.position = cursorPosition;
    }

    void ControllerClick()
    {
        if (Input.GetKeyDown(KeyCode.Joystick1Button0))
        {
            PointerEventData pointerData = new PointerEventData(EventSystem.current);
            pointerData.position = cursorPosition;

            List<RaycastResult> results = new List<RaycastResult>();

            EventSystem.current.RaycastAll(pointerData, results);

            if (results.Count > 0)
            {
                ExecuteEvents.Execute(
                    results[0].gameObject,
                    pointerData,
                    ExecuteEvents.pointerClickHandler
                );
            }
        }
    }

    void ScrollInput()
    {
        float scroll = 0f;

        if (Input.GetKey(KeyCode.Joystick1Button4)) // L
        {
            scroll = 1f;
        }

        if (Input.GetKey(KeyCode.Joystick1Button5)) // R
        {
            scroll = -1f;
        }

        if (scroll != 0)
        {
            SendScroll(scroll * scrollPower * Time.deltaTime);
        }
    }

    void SendScroll(float amount)
    {
        PointerEventData pointerData = new PointerEventData(EventSystem.current);
        pointerData.position = cursorPosition;
        pointerData.scrollDelta = new Vector2(0, amount);

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointerData, results);

        if (results.Count > 0)
        {
            ExecuteEvents.ExecuteHierarchy(
                results[0].gameObject,
                pointerData,
                ExecuteEvents.scrollHandler
            );
        }
    }
}