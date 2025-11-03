using UnityEngine;

[RequireComponent(typeof(Camera))]
public class PostProcessController : MonoBehaviour
{

    [SerializeField] private Camera targetCamera;


    
    public Material postProcessMaterial;

    [Header("TintSettings")]
    [Range(0f, 1f)] public float tintStrength = 0.05f;
    public Color tintColor = Color.blue;

    [Header("RimLightingSettings")]
    [Range(0f, 1f)] public float rimStrength = 0.1f;
    public Color rimColor = Color.white;

    
    private void OnRenderImage(RenderTexture src, RenderTexture dest)
    {
        if (postProcessMaterial != null)
        {
            
            postProcessMaterial.SetFloat("_TintStrength", tintStrength);
            postProcessMaterial.SetColor("_TintColor", tintColor);
            postProcessMaterial.SetFloat("_RimStrength", rimStrength);
            postProcessMaterial.SetColor("_RimColor", rimColor);

            
            Graphics.Blit(src, dest, postProcessMaterial);
        }
        else
        {
            
            Graphics.Blit(src, dest);
        }
    }
}
