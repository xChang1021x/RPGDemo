using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("跟随对象")]
    public Transform target;

    [Header("平滑速度")]
    public float smoothSpeed = 5f;

    [Header("偏移量")]
    public Vector3 offset = new Vector3(0, 0, -10);


    void LateUpdate()
    {
        if (target == null) return;

        Vector3 targetPosition = target.position + offset;

        transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);
    }
}
