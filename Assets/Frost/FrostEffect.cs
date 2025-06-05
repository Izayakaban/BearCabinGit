using System.Collections;
using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("Image Effects/Frost")]
public class FrostEffect : MonoBehaviour
{
    public float FrostAmount = 0.5f; //0-1 (0=minimum Frost, 1=maximum frost)
    public float EdgeSharpness = 1; //>=1
    public float minFrost = 0; //0-1
    public float maxFrost = 1; //0-1
    [SerializeField] private float seethroughness = 0.8f; //blends between 2 ways of applying the frost effect: 0=normal blend mode, 1="overlay" blend mode
    public float distortion = 0.1f; //how much the original image is distorted through the frost (value depends on normal map)
    public Texture2D Frost; //RGBA
    public Texture2D FrostNormals; //normalmap
    public Shader Shader; //ImageBlendEffect.shader

    private Material material;

    [SerializeField] private SceneManagement scene;

    private void Awake()
    {
        material = new Material(Shader);
        material.SetTexture("_BlendTex", Frost);
        material.SetTexture("_BumpMap", FrostNormals);
        seethroughness = 0.95f;
    }

    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        if (!Application.isPlaying)
        {
            material.SetTexture("_BlendTex", Frost);
            material.SetTexture("_BumpMap", FrostNormals);
            EdgeSharpness = Mathf.Max(1, EdgeSharpness);
        }
        material.SetFloat("_BlendAmount", Mathf.Clamp01(Mathf.Clamp01(FrostAmount) * (maxFrost - minFrost) + minFrost));
        material.SetFloat("_EdgeSharpness", EdgeSharpness);
        material.SetFloat("_SeeThroughness", seethroughness);
        material.SetFloat("_Distortion", distortion);
        //Debug.Log("_Distortion: "+ distortion);

        Graphics.Blit(source, destination, material);
    }





    public IEnumerator ManageFrost(bool warming)
    {
        while (warming)
        {
            if (!warming)
            {
                break;
            }
            yield return new WaitForSeconds(0.30f);
            if (FrostAmount > 0 && warming)
            {
                FrostAmount -= 0.04f;
                
            }
            else
            {
                warming = false;
            }
            //Debug.Log("Got Warmer");
        }
        while (!warming)
        {
            if (warming)
            {
                break;
            }
            yield return new WaitForSeconds(4);
            FrostAmount += 0.04f;
            //Debug.Log("Colder");
            if (FrostAmount >= 0.48f)
            {
                scene.LoadLoseScene();
            }
        }
    }
}