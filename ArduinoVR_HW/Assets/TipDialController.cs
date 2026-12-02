using UnityEngine;

public class TipDialController : MonoBehaviour
{
    public Transform tipTransform;
    public Transform tipGrabTarget;

    private bool _isGrabbed = false;

    void Start()
    {
        SnapTargetToTip();
    }

    void Update()
    {
        if (tipGrabTarget == null || tipTransform == null) return;

        if (_isGrabbed)
        {
            // 計算抓取點相對於旋轉軸心在 XY 平面的角度
            Vector3 dir = tipGrabTarget.position - transform.position;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

            // 限制在 0°(右) ~ 90°(上) ~ 180°(左)，避免拉到下方時亂跳
            if (angle < -90f) angle = 180f;
            else angle = Mathf.Clamp(angle, 0f, 180f);

            transform.localRotation = Quaternion.Euler(0f, 0f, angle);
        }
        else
        {
            SnapTargetToTip();
        }
    }

    public void OnGrab()
    {
        _isGrabbed = true;
    }

    public void OnRelease()
    {
        _isGrabbed = false;
        SnapTargetToTip();
    }

    private void SnapTargetToTip()
    {
        if (tipGrabTarget != null && tipTransform != null)
        {
            tipGrabTarget.position = tipTransform.position;
        }
    }
}