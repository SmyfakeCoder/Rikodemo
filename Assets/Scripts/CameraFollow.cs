using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;        // 玩家
    public Transform lockTarget;    // 锁定的敌人
    public float sensitivity = 2f;
    public float distance = 5f;
    public float minDistance = 2f;
    public float maxDistance = 8f;
    public float minY = -40f;
    public float maxY = 60f;
    public float smoothTime = 0.1f;

    private float yaw;
    private float pitch;
    private Vector3 currentVelocity;
    private bool cameraControlEnabled = true; // 是否启用相机控制
    private bool isLocked = false;             // 是否锁定敌人

    void Start()
    {
        yaw = transform.eulerAngles.y;
        pitch = transform.eulerAngles.x;
        SetCursorLock(true);
    }

    void LateUpdate()
    {
        // ESC 切 UI 模式
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            cameraControlEnabled = !cameraControlEnabled;
            SetCursorLock(cameraControlEnabled);
        }

        if (!cameraControlEnabled)
            return;

        // TAB 切换锁定模式
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            if (lockTarget != null)
                isLocked = !isLocked;
        }

        if (isLocked && lockTarget != null)
        {
            LockOnCamera();
        }
        else
        {
            FreeCamera();
        }
    }

    void FreeCamera()
    {
        yaw += Input.GetAxis("Mouse X") * sensitivity;
        pitch -= Input.GetAxis("Mouse Y") * sensitivity;
        pitch = Mathf.Clamp(pitch, minY, maxY);

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        distance = Mathf.Clamp(distance - scroll * 2f, minDistance, maxDistance);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        Vector3 desiredPosition = target.position - rotation * Vector3.forward * distance;

        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref currentVelocity, smoothTime);
        transform.LookAt(target.position + Vector3.up * 1.5f);
    }

    void LockOnCamera()
    {
        // 玩家和敌人中点
        Vector3 midPoint = (target.position + lockTarget.position) / 2f;

        // 锁定时距离保持不变
        Quaternion rotation = Quaternion.LookRotation(midPoint - target.position);
        Vector3 desiredPosition = target.position - rotation * Vector3.forward * distance + Vector3.up * 2f;

        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref currentVelocity, smoothTime);
        transform.LookAt(midPoint);
    }

    void SetCursorLock(bool isLocked)
    {
        Cursor.lockState = isLocked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !isLocked;
    }
}
