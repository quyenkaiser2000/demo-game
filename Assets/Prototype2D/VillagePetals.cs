// PROTOTYPE - NOT FOR PRODUCTION
// Animated petals for the village art experiment.
using UnityEngine;

public class VillagePetals : MonoBehaviour
{
    private Transform[] petals;
    private float[] phase;

    void Start()
    {
        var texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();
        var sprite = Sprite.Create(texture, new Rect(0, 0, 1, 1), Vector2.one * 0.5f, 1);
        petals = new Transform[28];
        phase = new float[petals.Length];
        Random.InitState(31);
        for (int i = 0; i < petals.Length; i++)
        {
            var petal = new GameObject("Petal " + i);
            petal.transform.SetParent(transform);
            var sr = petal.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = new Color(1f, 0.68f + Random.value * 0.2f, 0.76f, 0.85f);
            sr.sortingOrder = 10;
            petal.transform.localScale = new Vector3(0.07f, 0.04f, 1);
            phase[i] = Random.value * 20;
            petals[i] = petal.transform;
        }
    }

    void Update()
    {
        for (int i = 0; i < petals.Length; i++)
        {
            float t = Time.time * 0.45f + phase[i];
            float y = 4.5f - Mathf.Repeat(t, 9f);
            float x = -3.2f + Mathf.Repeat(phase[i] * 1.7f + t * 0.35f, 7f) + Mathf.Sin(t * 1.3f) * 0.3f;
            petals[i].localPosition = new Vector3(x, y, 0);
            petals[i].localRotation = Quaternion.Euler(0, 0, t * 60);
        }
    }
}
