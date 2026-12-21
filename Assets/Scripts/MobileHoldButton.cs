
using UnityEngine;
using UnityEngine.EventSystems;

public class MobileHoldButton : MonoBehaviour,
    IPointerDownHandler, IPointerUpHandler,
    IPointerExitHandler
{
    public enum ControlType
    {
        Gas,
        Reverse,
        Brake,
        Left,
        Right
    }

    public ControlType controlType;
    public CarController car;

    public void OnPointerDown(PointerEventData eventData)
    {
        ApplyControl(true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        ApplyControl(false);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ApplyControl(false);
    }

    private void ApplyControl(bool pressed)
    {
        if (car == null) return;

        switch (controlType)
        {
            case ControlType.Gas:
                car.SetThrottle(pressed ? 1f : 0f);
                break;

            case ControlType.Reverse:
                car.SetThrottle(pressed ? -1f : 0f);
                break;

            case ControlType.Brake:
                car.SetBrake(pressed);
                break;

            case ControlType.Left:
                car.SetSteering(pressed ? -1f : 0f);
                break;

            case ControlType.Right:
                car.SetSteering(pressed ? 1f : 0f);
                break;
        }
    }
}
