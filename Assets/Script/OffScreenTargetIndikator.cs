using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(100)]
public class OffScreenTargetIndikator : MonoBehaviour
{
    public GameObject[] targets;
    public GameObject indikatorFab;

    [SerializeField] private SpriteRenderer indikatorRenderer;
    [SerializeField] private float spriteWidth;
    [SerializeField] private float spriteHeight;

    [SerializeField] private Camera _camera;

    private Dictionary<GameObject, GameObject> targetIndicators = new Dictionary<GameObject, GameObject>();

    private void Start()
    {
        if (indikatorFab == null)
        {
            Debug.LogWarning("Indikator fab belum diassign di OffScreenTargetIndikator.");
            enabled = false;
            return;
        }

        _camera = Camera.main;
        indikatorRenderer = indikatorFab.GetComponent<SpriteRenderer>();

        if (indikatorRenderer != null)
        {
            var bounds = indikatorRenderer.bounds;
            spriteWidth = bounds.size.x / 2f;
            spriteHeight = bounds.size.y / 2f;
        }

        if (targets == null)
        {
            return;
        }

        foreach (var target in targets)
        {
            if (target == null)
            {
                continue;
            }

            if (targetIndicators.ContainsKey(target))
            {
                continue;
            }

            var indikator = Instantiate(indikatorFab);
            indikator.SetActive(false);
            targetIndicators.Add(target, indikator);
        }
    }

    private void LateUpdate()
    {
        if (targetIndicators == null || targetIndicators.Count == 0)
        {
            return;
        }

        foreach (KeyValuePair<GameObject, GameObject> entry in targetIndicators)
        {
            var target = entry.Key;
            var indikator = entry.Value;

            if (target == null || !target.activeInHierarchy)
            {
                if (indikator != null)
                {
                    indikator.SetActive(false);
                }
                continue;
            }

            UpdateTarget(target, indikator);
        }
    }

    private void UpdateTarget(GameObject target, GameObject indikator)
    {
        if (target == null || indikator == null)
        {
            return;
        }

        if (_camera == null)
        {
            _camera = Camera.main;
            if (_camera == null)
            {
                indikator.SetActive(false);
                return;
            }
        }

        Vector3 viewportPos = _camera.WorldToViewportPoint(target.transform.position);
        bool isOffScreen = viewportPos.z <= 0f
            || viewportPos.x < 0f || viewportPos.x > 1f
            || viewportPos.y < 0f || viewportPos.y > 1f;

        if (isOffScreen)
        {
            indikator.SetActive(true);

            Vector2 direction = new Vector2(viewportPos.x - 0.5f, viewportPos.y - 0.5f);
            if (direction.sqrMagnitude < Mathf.Epsilon)
            {
                indikator.SetActive(false);
                return;
            }

            direction.Normalize();

            float paddingX = 0.02f;
            float paddingY = 0.02f;
            if (_camera.orthographic)
            {
                float halfHeight = _camera.orthographicSize;
                float halfWidth = halfHeight * _camera.aspect;
                paddingX += spriteWidth / (2f * halfWidth);
                paddingY += spriteHeight / (2f * halfHeight);
            }
            paddingX = Mathf.Min(paddingX, 0.49f);
            paddingY = Mathf.Min(paddingY, 0.49f);

            float distanceX = Mathf.Abs(direction.x) > Mathf.Epsilon
                ? (0.5f - paddingX) / Mathf.Abs(direction.x)
                : float.PositiveInfinity;
            float distanceY = Mathf.Abs(direction.y) > Mathf.Epsilon
                ? (0.5f - paddingY) / Mathf.Abs(direction.y)
                : float.PositiveInfinity;
            Vector2 indicatorViewportPos = new Vector2(0.5f, 0.5f) + direction * Mathf.Min(distanceX, distanceY);

            float cameraDepth = _camera.WorldToScreenPoint(new Vector3(0f, 0f, indikator.transform.position.z)).z;
            Vector3 indicatorWorldPos = _camera.ViewportToWorldPoint(
                new Vector3(indicatorViewportPos.x, indicatorViewportPos.y, cameraDepth));
            indikator.transform.position = indicatorWorldPos;

            indikator.transform.rotation = Quaternion.identity;
        }
        else
        {
            indikator.SetActive(false);
        }
    }
}
