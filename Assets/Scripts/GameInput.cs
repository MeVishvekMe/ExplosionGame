using UnityEngine;
using UnityEngine.InputSystem;

public static class GameInput {
    public static bool Pressed(Key key) => Keyboard.current?[key].wasPressedThisFrame == true;
    public static bool Held(Key key) => Keyboard.current?[key].isPressed == true;
    public static bool FireHeld => Mouse.current?.leftButton.isPressed == true;
    public static bool FirePressed => Mouse.current?.leftButton.wasPressedThisFrame == true;
    public static bool DashHeld => Mouse.current?.rightButton.isPressed == true;
    public static bool DashPressed => Mouse.current?.rightButton.wasPressedThisFrame == true;
    public static Vector2 Pointer => Mouse.current?.position.ReadValue() ?? Vector2.zero;
    public static bool PointerMoved => (Mouse.current?.delta.ReadValue() ?? Vector2.zero) != Vector2.zero;

    public static Vector2 Movement {
        get {
            int x = (Held(Key.D) || Held(Key.RightArrow) ? 1 : 0) - (Held(Key.A) || Held(Key.LeftArrow) ? 1 : 0);
            int y = (Held(Key.W) || Held(Key.UpArrow) ? 1 : 0) - (Held(Key.S) || Held(Key.DownArrow) ? 1 : 0);
            return new Vector2(x, y).normalized;
        }
    }
}
