using UnityEngine;
using System.Collections;

public class Flash : MonoBehaviour
{
    private Renderer objectRenderer;
    private Color originalColor;
    private Coroutine flashCoroutine;

    void Start()
    {
        objectRenderer = GetComponent<Renderer>();

        if (objectRenderer != null)
        {
            originalColor = objectRenderer.material.color;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (flashCoroutine != null)
                StopCoroutine(flashCoroutine);

            flashCoroutine = StartCoroutine(FlashWhite());
        }
    }

    private IEnumerator FlashWhite()
    {
        objectRenderer.material.color = Color.white;

        yield return new WaitForSeconds(0.1f);

        objectRenderer.material.color = originalColor;

        flashCoroutine = null;
    }
}
