// PROTOTYPE - NOT FOR PRODUCTION
// Pixel art village style experiment.
using UnityEngine;

public class PixelVillage : MonoBehaviour
{
    public Texture2D sheet;
    public Texture2D props;

    void Start()
    {
        float w = sheet.width, h = sheet.height;
        Sprite grass = Sprite.Create(sheet, new Rect(0, h * 0.56f, w * 0.5f, h * 0.44f), Vector2.one * 0.5f, 100);
        Sprite path = Sprite.Create(sheet, new Rect(w * 0.5f, h * 0.56f, w * 0.5f, h * 0.44f), Vector2.one * 0.5f, 100);
        Sprite tree = Sprite.Create(sheet, new Rect(0, 0, w * 0.5f, h * 0.56f), Vector2.one * 0.5f, 100);
        Sprite lantern = Sprite.Create(sheet, new Rect(w * 0.5f, 0, w * 0.5f, h * 0.56f), Vector2.one * 0.5f, 100);
        float pw = props.width, ph = props.height;
        Sprite house = Sprite.Create(props, new Rect(0, ph * 0.5f, pw * 0.5f, ph * 0.5f), Vector2.one * 0.5f, 100);
        Sprite bamboo = Sprite.Create(props, new Rect(pw * 0.5f, ph * 0.5f, pw * 0.5f, ph * 0.5f), Vector2.one * 0.5f, 100);
        Sprite rocks = Sprite.Create(props, new Rect(0, 0, pw * 0.5f, ph * 0.5f), Vector2.one * 0.5f, 100);
        Sprite stall = Sprite.Create(props, new Rect(pw * 0.5f, 0, pw * 0.5f, ph * 0.5f), Vector2.one * 0.5f, 100);
        Random.InitState(27);
        for (int y = -4; y <= 4; y++)
            for (int x = -6; x <= 6; x++)
            {
                var grassTile = Place("Grass", grass, new Vector2(x * 1.52f, y * 1.25f), 2.45f, 0);
                grassTile.flipX = Random.value > 0.5f;
                grassTile.flipY = Random.value > 0.5f;
            }
        for (int y = -4; y <= 4; y++)
        {
            float center = Mathf.Sin(y * 0.5f) * 0.45f;
            for (int x = -1; x <= 1; x++)
            {
                var road = Place("Stone path", path, new Vector2(center + x * 1.4f, y * 1.18f), 2.25f, 1);
                road.flipX = Random.value > 0.5f;
                road.flipY = Random.value > 0.5f;
            }
        }
        Place("Village house", house, new Vector2(-5.6f, 2.4f), 5f, 3);
        Place("Market stall", stall, new Vector2(5.4f, 1.9f), 3.3f, 3);
        Place("Peach tree left", tree, new Vector2(-6.8f, -1.2f), 3.1f, 4);
        var rightTree = Place("Peach tree right", tree, new Vector2(7.1f, -0.8f), 3f, 4);
        rightTree.flipX = true;
        Place("Bamboo", bamboo, new Vector2(-3.8f, 1.8f), 2.2f, 4);
        Place("Mossy rocks", rocks, new Vector2(4.3f, -2.2f), 2.3f, 4);
        Place("Lantern left", lantern, new Vector2(-2.6f, -0.9f), 1.45f, 4);
        Place("Lantern right", lantern, new Vector2(2.7f, 1f), 1.35f, 4);
        new GameObject("Falling blossoms").AddComponent<VillagePetals>();
    }

    static SpriteRenderer Place(string name, Sprite sprite, Vector2 position, float width, int order)
    {
        GameObject go = new GameObject(name);
        go.transform.position = position;
        go.transform.localScale = Vector3.one * (width / sprite.bounds.size.x);
        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = order;
        return renderer;
    }
}
