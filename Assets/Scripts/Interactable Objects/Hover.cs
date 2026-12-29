using UnityEngine;

public class Hover : MonoBehaviour {
    SpriteRenderer spriteRenderer;

    Material originalMaterial;
    [SerializeField] Material outlineMaterial;
    [SerializeField] SpriteRenderer overridenSpriteHighlighter;

    void Start() {
        if (!overridenSpriteHighlighter) spriteRenderer = transform.Find("Outline Visual").GetComponentInChildren<SpriteRenderer>();
        else spriteRenderer = overridenSpriteHighlighter;

        originalMaterial = spriteRenderer.material;
    }


    void OnMouseEnter() {
        spriteRenderer.material = outlineMaterial;
    }

    void OnMouseExit() {
        spriteRenderer.material = originalMaterial;
    }

}
