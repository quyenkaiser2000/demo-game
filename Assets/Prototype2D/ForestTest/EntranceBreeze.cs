using UnityEngine;

public sealed class EntranceBreeze : MonoBehaviour
{
    [SerializeField] private MeshRenderer dapples;
    [SerializeField] private MeshRenderer mist;
    [SerializeField] private MeshRenderer shafts;

    private static readonly int BreezeProperty = Shader.PropertyToID("_CanopyBreeze");

    public void SetLayers(MeshRenderer dappledLight, MeshRenderer farMist, MeshRenderer canopyLight)
    {
        dapples = dappledLight;
        mist = farMist;
        shafts = canopyLight;
    }

    private void Awake()
    {
        ApplyWind(dapples, new Vector4(0f, 0f, 1f, 0f));
        ApplyWind(mist, new Vector4(0f, 1f, 0f, 0f));
        ApplyWind(shafts, new Vector4(0f, 0f, 0f, 1f));
    }

    internal static void ApplyWind(Renderer target, Vector4 influence)
    {
        if (target == null) return;

        var block = new MaterialPropertyBlock();
        target.GetPropertyBlock(block);
        block.SetVector(BreezeProperty, influence);
        target.SetPropertyBlock(block);
    }
}
