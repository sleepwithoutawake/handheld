using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class BoardMarkerInteraction : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private ARTrackedImageManager trackedImageManager;
    [SerializeField] private BoardPlacement boardPlacement;
    [SerializeField] private GameObject energyCorePrefab;

    [Header("Behavior")]
    [SerializeField] private bool hideOnExit = true;
    [SerializeField] private float yOffsetOnBoard = 0.01f;
    [SerializeField] private Vector2 scaleRange = new Vector2(0.05f, 0.15f);

    private GameObject energyInstance;
    private BoxCollider boardCollider;

    private void OnEnable()
    {
        if (trackedImageManager != null)
            trackedImageManager.trackedImagesChanged += OnTrackedImagesChanged;
    }

    private void OnDisable()
    {
        if (trackedImageManager != null)
            trackedImageManager.trackedImagesChanged -= OnTrackedImagesChanged;
    }

    private void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs args)
    {
        foreach (var img in args.updated)
            HandleTrackedImage(img);

        // 如果 marker 被移除，按“离开区域”处理
        if (args.removed.Count > 0)
            HandleExit();
    }

    private void HandleTrackedImage(ARTrackedImage img)
    {
        // 1) 必须先放置 GameBoard
        var board = boardPlacement != null ? boardPlacement.BoardInstance : null;
        if (board == null) return;

        // 2) 缓存 collider
        if (boardCollider == null)
        {
            boardCollider = board.GetComponentInChildren<BoxCollider>();
            if (boardCollider == null)
            {
                Debug.LogError("[BoardMarkerInteraction] GameBoard prefab needs a BoxCollider.");
                return;
            }
        }

        // 3) marker tracking 状态
        if (img.trackingState != TrackingState.Tracking)
        {
            HandleExit();
            return;
        }

        Vector3 markerPos = img.transform.position;

        // 4) 是否在区域内
        bool inside = boardCollider.bounds.Contains(markerPos);
        if (!inside)
        {
            HandleExit();
            return;
        }

        // 5) 在区域内：生成或显示 energy core
        EnsureEnergy();

        // 投影到 board 平面（固定 y）
        float boardY = board.transform.position.y;
        energyInstance.transform.position = new Vector3(markerPos.x, boardY + yOffsetOnBoard, markerPos.z);

        // 6) yaw -> 0..1
        float yaw = img.transform.eulerAngles.y;
        float t = yaw / 360f;

        // 7) t 映射到 scale
        float s = Mathf.Lerp(scaleRange.x, scaleRange.y, t);
        energyInstance.transform.localScale = Vector3.one * s;

        // 8) t 映射到颜色（青 -> 红）
        var r = energyInstance.GetComponentInChildren<Renderer>();
        if (r != null)
        {
            r.material.color = Color.Lerp(new Color(0f, 1f, 1f, 1f), new Color(1f, 0f, 0f, 1f), t);
        }
    }

    private void EnsureEnergy()
    {
        if (energyInstance == null)
        {
            energyInstance = Instantiate(energyCorePrefab);
        }
        if (!energyInstance.activeSelf)
        {
            energyInstance.SetActive(true);
        }
    }

    private void HandleExit()
    {
        if (energyInstance == null) return;

        if (hideOnExit) energyInstance.SetActive(false);
        else Destroy(energyInstance);
    }
}