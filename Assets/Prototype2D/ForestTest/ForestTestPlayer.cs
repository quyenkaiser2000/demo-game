// PROTOTYPE - NOT FOR PRODUCTION
// Question: How does the forest tileset read with the Dark Knight at gameplay scale?
// Date: 2026-12-01
using UnityEngine;
using UnityEngine.Rendering;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public sealed class ForestTestPlayer : MonoBehaviour
{
    [SerializeField] private float walkSpeed = 3.15f;
    [SerializeField] private float runSpeed = 5.3f;
    public Camera gameplayCamera;
    public Animator animator;
    public Transform appearance;
    public SortingGroup sorting;
    public Rect terrainBounds;

    private Rigidbody2D body;
    private Vector2 direction;
    private bool running;
    private static readonly int Speed = Animator.StringToHash("Speed");

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        gameplayCamera.transform.position = CameraPosition(gameplayCamera, terrainBounds, transform.position);
    }

    private void Update()
    {
#if ENABLE_INPUT_SYSTEM
        var keyboard = Keyboard.current;
        if (keyboard == null)
        {
            direction = Vector2.zero;
            running = false;
        }
        else
        {
            direction = new Vector2(
                Axis(keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed, keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed),
                Axis(keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed, keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed));
            running = keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed;
        }
#else
        direction = new Vector2(
            Axis(Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow), Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)),
            Axis(Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow), Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)));
        running = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
#endif
        direction = Vector2.ClampMagnitude(direction, 1f);
        if (direction.x != 0f)
        {
            var scale = appearance.localScale;
            scale.x = Mathf.Abs(scale.x) * Mathf.Sign(direction.x);
            appearance.localScale = scale;
        }

        float animationSpeed = direction.sqrMagnitude == 0 ? 0f : running ? 4f : 1.5f;
        animator.SetFloat(Speed, animationSpeed);
    }

    private void FixedUpdate()
    {
        body.linearVelocity = direction * (running ? runSpeed : walkSpeed);
    }

    private void LateUpdate()
    {
        sorting.sortingOrder = Mathf.RoundToInt(-transform.position.y * 32f);
        Vector3 target = CameraPosition(gameplayCamera, terrainBounds, transform.position);
        gameplayCamera.transform.position = Vector3.Lerp(
            gameplayCamera.transform.position, target, 1f - Mathf.Exp(-8f * Time.deltaTime));
    }

    public static Vector3 CameraPosition(Camera camera, Rect bounds, Vector2 player)
    {
        float halfHeight = camera.orthographicSize;
        float halfWidth = halfHeight * camera.aspect;
        float x = halfWidth * 2 >= bounds.width ? bounds.center.x :
            Mathf.Clamp(player.x, bounds.xMin + halfWidth, bounds.xMax - halfWidth);
        float y = halfHeight * 2 >= bounds.height ? bounds.center.y :
            Mathf.Clamp(player.y + .7f, bounds.yMin + halfHeight, bounds.yMax - halfHeight);
        return new Vector3(x, y, -10f);
    }

    private static int Axis(bool positive, bool negative) => (positive ? 1 : 0) - (negative ? 1 : 0);
}
