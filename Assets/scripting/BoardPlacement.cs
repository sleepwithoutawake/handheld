using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class BoardPlacement : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private ARRaycastManager raycastManager;
    [SerializeField] private GameObject gameBoardPrefab;

    [Header("Options")]
    [SerializeField] private bool allowMoveAfterPlaced = true;

    private GameObject boardInstance;
    private static readonly List<ARRaycastHit> hits = new();

    public GameObject BoardInstance => boardInstance;

    private void OnEnable()
    {
        EnhancedTouchSupport.Enable();
        TouchSimulation.Enable();
    }

    private void OnDisable()
    {
        TouchSimulation.Disable();
        EnhancedTouchSupport.Disable();
    }

    private void Update()
    {
        var touches = Touch.activeTouches;
        if (touches.Count == 0) return;

        var t = touches[0];
        if (t.phase != UnityEngine.InputSystem.TouchPhase.Began) return;

        if (!raycastManager.Raycast(t.screenPosition, hits, TrackableType.PlaneWithinPolygon))
            return;

        Pose pose = hits[0].pose;

        if (boardInstance == null)
            boardInstance = Instantiate(gameBoardPrefab, pose.position, pose.rotation);
        else if (allowMoveAfterPlaced)
            boardInstance.transform.SetPositionAndRotation(pose.position, pose.rotation);
    }
}