using UnityEngine;
using UnityEngine.Rendering.Universal;

public class SceneLighting : MonoBehaviour
{
    [SerializeField] private Light2D _globalLight;

    private void FixedUpdate()
    {
        _globalLight.intensity = 0.03f;
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
