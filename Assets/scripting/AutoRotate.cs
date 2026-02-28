using UnityEngine;

public class AutoRotate : MonoBehaviour
{
    [SerializeField] private float speedDegPerSec = 90f;

    private void Update()
    {
        transform.Rotate(Vector3.up, speedDegPerSec * Time.deltaTime, Space.World);
    }
}