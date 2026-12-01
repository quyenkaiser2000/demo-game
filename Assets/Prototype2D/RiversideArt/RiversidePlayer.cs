// PROTOTYPE - NOT FOR PRODUCTION
// Question: Does this riverside route read well from the gameplay camera?
// Date: 2026-12-01
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public sealed class RiversidePlayer : MonoBehaviour
{
    public Camera gameplayCamera;
    public SpriteRenderer character;
    public float River(float x) => -7f + Mathf.Sin(x * .23f) * 1.15f;

    private void Update()
    {
#if ENABLE_INPUT_SYSTEM
        var keyboard = Keyboard.current;
        if (keyboard == null) return;
        float x = Axis(keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed, keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed);
        float y = Axis(keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed, keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed);
#else
        float x = Axis(Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow), Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow));
        float y = Axis(Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow), Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow));
#endif
        Vector2 direction = Vector2.ClampMagnitude(new Vector2(x, y), 1f);
        Vector2 step = direction * (2.65f * Time.deltaTime);
        Vector2 p = transform.position;
        if (CanWalk(p + new Vector2(step.x, 0))) p.x += step.x;
        if (CanWalk(p + new Vector2(0, step.y))) p.y += step.y;
        transform.position = p;
        character.sortingOrder = 100 - Mathf.RoundToInt(p.y * 10);
        if (x != 0) character.flipX = x < 0;
        character.transform.localPosition = Vector3.up * (direction.sqrMagnitude > 0 ? Mathf.Abs(Mathf.Sin(Time.time * 17f)) * .055f : 0f);

        float halfWidth = gameplayCamera.orthographicSize * gameplayCamera.aspect;
        float horizontalLimit = Mathf.Max(0, 20f - halfWidth);
        float verticalLimit = 12f - gameplayCamera.orthographicSize;
        Vector3 target = new Vector3(Mathf.Clamp(p.x, -horizontalLimit, horizontalLimit),
            Mathf.Clamp(p.y + 1.5f, -verticalLimit, verticalLimit), -10);
        gameplayCamera.transform.position = Vector3.Lerp(gameplayCamera.transform.position, target, 1 - Mathf.Exp(-8 * Time.deltaTime));
    }

    private bool CanWalk(Vector2 p)
    {
        if (Mathf.Abs(p.x) > 18 || p.y < -11 || p.y > 10) return false;
        if (Mathf.Abs(p.y - River(p.x)) < 1.28f && Mathf.Abs(p.x + 7) > 1.04f) return false;
        if (new Rect(4.3f, 4.7f, 4.5f, 2.8f).Contains(p)) return false;
        return (p - new Vector2(-1.5f, -.7f)).sqrMagnitude > .45f;
    }

    private static int Axis(bool positive, bool negative) => (positive ? 1 : 0) - (negative ? 1 : 0);
}
