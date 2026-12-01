using UnityEngine;

// Keeps the hanging paper, canopy shape and projected canopy shadow in the same breeze.
public sealed class AncientTreeMotion : MonoBehaviour
{
    [SerializeField] private Transform[] talismans;
    [SerializeField] private MeshRenderer[] spiritMotes;
    [SerializeField] private MeshRenderer canopy;
    [SerializeField] private MeshRenderer projectedShadow;

    private const float TwoPi = 2f * Mathf.PI;
    private Quaternion[] talismanRestRotations;

    private void Awake()
    {
        EntranceBreeze.ApplyWind(canopy, new Vector4(1f, 0f, 0f, 0f));
        EntranceBreeze.ApplyWind(projectedShadow, new Vector4(1f, 0f, 0f, 0f));
        talismanRestRotations = new Quaternion[talismans.Length];
        for (int index = 0; index < talismans.Length; index++)
            talismanRestRotations[index] = talismans[index].localRotation;
    }

    private void LateUpdate()
    {
        float time = Time.time;
        // Same broad gust as the canopy shader, plus a small delay on each string.
        for (int index = 0; index < talismans.Length; index++)
        {
            float lag = index * .71f;
            float angle = 7.2f * Mathf.Sin(time * 1.18f - lag)
                + 2.8f * Mathf.Sin(time * 2.23f + .8f - lag);
            talismans[index].localRotation = talismanRestRotations[index] * Quaternion.Euler(0f, 0f, angle);
        }

        for (int index = 0; index < spiritMotes.Length; index++)
        {
            float turn = time * (.49f + index * .037f) + index * 2.4f;
            float lift = time * 1.21f + index * .91f;
            float radius = 1.55f + index % 4 * .35f;
            float depth = Mathf.Sin(turn);
            var mote = spiritMotes[index];
            mote.transform.localPosition = new Vector3(Mathf.Cos(turn) * radius,
                .9f + index % 3 * .48f + depth * .52f + Mathf.Sin(lift) * .16f, 0f);
            // Near motes cross the bark. Far ones remain behind it.
            mote.sortingOrder = depth > .1f ? -1 : 7;
            float pulse = .80f + .18f * Mathf.Sin(lift + TwoPi * .25f);
            mote.transform.localScale = Vector3.one * pulse * (.66f + index % 4 * .12f);
        }
    }
}
