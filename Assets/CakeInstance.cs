using UnityEngine;
using UnityEngine.InputSystem;

public class CakeInstance : MonoBehaviour
{
    public CakeData cakeData;
    public MeshRenderer meshRenderer;

    AudioSource audioSource;
    Quaternion lastRotation;

    void Start()
    {
        // Apply material
        if (cakeData != null && meshRenderer != null)
        {
            meshRenderer.material = cakeData.cakeMaterial;
        }

        audioSource = GetComponent<AudioSource>();
        lastRotation = transform.rotation;

        if (audioSource != null)
            audioSource.Stop();
    }

    void Update()
    {
        HandleRotation();
        HandleAnomalySound();
    }

    void HandleRotation()
    {
        if (Mouse.current == null) return;
        if (!Mouse.current.leftButton.isPressed) return;

        Vector2 delta = Mouse.current.delta.ReadValue();

        transform.Rotate(Vector3.up, -delta.x * 0.2f, Space.World);
        transform.Rotate(Vector3.right, delta.y * 0.2f, Space.World);
    }

    void HandleAnomalySound()
    {
        if (cakeData == null || !cakeData.hasParasite) return;
        if (audioSource == null) return;

        float rotationDelta = Quaternion.Angle(lastRotation, transform.rotation);

        if (rotationDelta > 0.1f)
        {
            if (!audioSource.isPlaying)
                audioSource.Play();
        }
        else
        {
            if (audioSource.isPlaying)
                audioSource.Stop();
        }

        lastRotation = transform.rotation;
    }
}
