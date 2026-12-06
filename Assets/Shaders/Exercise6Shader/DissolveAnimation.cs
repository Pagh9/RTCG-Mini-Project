using UnityEngine;

public class DissolveAnimation : MonoBehaviour
{
    [SerializeField] private float dissolveDuration = 5f;

    private Material material;

    void Start()
    {
        material = GetComponent<Renderer>().material;
    }

    void Update()
    {
        float dissolveAmount = Mathf.PingPong(
            Time.time / dissolveDuration, 1f
        );

        material.SetFloat("_DissolveAmount", dissolveAmount);
    }
}