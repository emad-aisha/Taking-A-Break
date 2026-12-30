using UnityEngine;

[RequireComponent(typeof(Task))]
public class Hover : MonoBehaviour {

    // turns these on and off
    [SerializeField] GameObject greenOutline;
    [SerializeField] GameObject redOutline;
    Task taskComponent;

    void Start() {
        if (greenOutline == null && redOutline == null) {
            Debug.Log("Deleting Hover on " + gameObject);
            Destroy(this);
        }
        else {
            taskComponent = GetComponent<Task>();
            taskComponent.OnStatusChanged += UpdateOutline;
        }
    }

    void OnMouseEnter() {
        if (taskComponent.GetStatus()) {
            if (redOutline) redOutline.SetActive(true);
            if (greenOutline) greenOutline.SetActive(false);
        }
        else {
            if (greenOutline) greenOutline.SetActive(true);
            if (redOutline) redOutline.SetActive(false);
        }
    }

    void OnMouseExit() {
        if (greenOutline) greenOutline.SetActive(false);
        if (redOutline) redOutline.SetActive(false);
    }


    void UpdateOutline(bool done) {
        if (redOutline && redOutline.activeSelf) redOutline.SetActive(done);
        if (greenOutline && greenOutline.activeSelf) greenOutline.SetActive(!done);

    }

    #region Try 1

#if false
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
#endif
    #endregion
}
