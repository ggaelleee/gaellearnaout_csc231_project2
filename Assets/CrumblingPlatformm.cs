using System.Collections;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class CrumblingPlatform : MonoBehaviour
{
    [SerializeField] private Transform visual;
    [SerializeField] private float warningTime = 0.6f;
    [SerializeField] private float resetTime = 2f;

    private BoxCollider2D platformCollider;
    private bool crumbling;

    private void Awake()
    {
        platformCollider = GetComponent<BoxCollider2D>();
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (crumbling || collision.collider.GetComponentInParent<PlayerMovement>() == null)
            return;

        if (visual == null)
        {
            Debug.LogError("Assign GroundArt to the crumble platform's Visual field.", this);
            enabled = false;
            return;
        }

        crumbling = true;
        StartCoroutine(Crumble());
    }

    private IEnumerator Crumble()
    {
        Vector3 start = visual.position;

        for (float elapsed = 0f; elapsed < warningTime; elapsed += Time.deltaTime)
        {
            float shake = Mathf.Sin(elapsed * 65f) * 0.05f;
            visual.position = start + Vector3.right * shake;
            yield return null;
        }

        platformCollider.enabled = false;

        for (float elapsed = 0f; elapsed < 0.4f; elapsed += Time.deltaTime)
        {
            visual.position = start + Vector3.down * (8f * elapsed * elapsed);
            yield return null;
        }

        visual.gameObject.SetActive(false);
        yield return new WaitForSeconds(resetTime);

        visual.position = start;
        visual.gameObject.SetActive(true);
        platformCollider.enabled = true;
        crumbling = false;
    }
}