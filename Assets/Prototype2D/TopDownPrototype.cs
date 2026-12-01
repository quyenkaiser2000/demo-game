// PROTOTYPE - NOT FOR PRODUCTION
// Question: Does moving through a top-down 2D space feel suitable for Tien Lo Ky Duyen?
// Date: 2026-11-30
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class TopDownPrototype : MonoBehaviour
{
    private Transform hero;

    private void Start()
    {
        Camera camera = Camera.main;
        camera.orthographic = true;
        camera.orthographicSize = 5.5f;
        camera.backgroundColor = new Color(0.13f, 0.22f, 0.18f);

        Sprite sprite = CreateSprite();
        MakeSprite("Ground", sprite, new Vector2(0, 0), new Vector2(16, 10), new Color(0.39f, 0.55f, 0.34f), 0);
        MakeSprite("Path", sprite, new Vector2(0, -0.4f), new Vector2(2.4f, 9.2f), new Color(0.67f, 0.59f, 0.40f), 1);
        MakeSprite("Clearing", sprite, new Vector2(0, 0), new Vector2(8, 3), new Color(0.67f, 0.59f, 0.40f), 1);
        for (int i = 0; i < 6; i++)
        {
            float x = -6.5f + i * 2.6f;
            MakeSprite("North tree", sprite, new Vector2(x, 3.7f), new Vector2(1.3f, 1.3f), new Color(0.16f, 0.35f, 0.20f), 2);
            MakeSprite("South tree", sprite, new Vector2(x, -3.7f), new Vector2(1.3f, 1.3f), new Color(0.16f, 0.35f, 0.20f), 2);
        }

        hero = MakeSprite("Hero", sprite, Vector2.zero, new Vector2(0.55f, 0.75f), new Color(0.90f, 0.87f, 0.71f), 3).transform;
        GameObject direction = MakeSprite("Facing", sprite, new Vector2(0, -0.23f), new Vector2(0.19f, 0.12f), new Color(0.31f, 0.20f, 0.20f), 4);
        direction.transform.SetParent(hero, false);
        direction.transform.localScale = new Vector3(0.35f, 0.16f, 1);
        direction.transform.localPosition = new Vector3(0, -0.3f, 0);
    }

    private void Update()
    {
        if (hero == null) return;
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current == null) return;
        Keyboard keyboard = Keyboard.current;
        float x = (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed ? 1 : 0) - (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed ? 1 : 0);
        float y = (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed ? 1 : 0) - (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed ? 1 : 0);
#else
        float x = (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) ? 1 : 0) - (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) ? 1 : 0);
        float y = (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) ? 1 : 0) - (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow) ? 1 : 0);
#endif
        Vector2 input = Vector2.ClampMagnitude(new Vector2(x, y), 1);
        Vector3 next = hero.position + (Vector3)(input * (3f * Time.deltaTime));
        hero.position = new Vector3(Mathf.Clamp(next.x, -7.5f, 7.5f), Mathf.Clamp(next.y, -4.5f, 4.5f), 0);
        if (input.sqrMagnitude > 0) hero.GetChild(0).localPosition = new Vector3(input.x * 0.32f, input.y * 0.32f, 0);
    }

    private static Sprite CreateSprite()
    {
        Texture2D texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1);
    }

    private static GameObject MakeSprite(string name, Sprite sprite, Vector2 position, Vector2 size, Color color, int order)
    {
        GameObject item = new GameObject(name);
        item.transform.position = position;
        item.transform.localScale = new Vector3(size.x, size.y, 1);
        SpriteRenderer renderer = item.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = color;
        renderer.sortingOrder = order;
        return item;
    }
}
