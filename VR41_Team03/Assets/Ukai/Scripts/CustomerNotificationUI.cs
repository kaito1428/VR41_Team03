
using System.Collections;
using UnityEngine;
using TMPro;

/// <summary>
/// 迷惑客の頭上に通知を表示するクラス
/// </summary>
public class CustomerNotificationUI : MonoBehaviour
{
    [Header("通知UI")]

    [SerializeField]
    private TMP_Text m_NotificationText;

    [SerializeField]
    private CanvasGroup m_CanvasGroup;

    [Header("表示設定")]

    [SerializeField]
    private float m_DisplayDuration = 2.0f;

    [Header("ビルボード設定")]

    [SerializeField]
    [Tooltip("プレイヤーのHMDカメラ")]
    private Transform m_TargetCamera;

    private Coroutine m_DisplayCoroutine;

    private void Awake()
    {
        if (m_TargetCamera == null)
        {
            Camera mainCamera = Camera.main;

            if (mainCamera != null)
            {
                m_TargetCamera = mainCamera.transform;
            }
        }

        m_CanvasGroup.alpha = 0.0f;
    }

    private void LateUpdate()
    {
        UpdateBillboard();
    }

    /// <summary>
    /// カメラに正対させる
    /// </summary>
    private void UpdateBillboard()
    {
        if (m_TargetCamera == null)
        {
            return;
        }

        // カメラの正面方向を向く
        transform.rotation = Quaternion.LookRotation(
            transform.position - m_TargetCamera.position,
            Vector3.up
        );
    }

    /// <summary>
    /// 通知を表示する
    /// </summary>
    public void ShowNotification(string message)
    {
        if (m_DisplayCoroutine != null)
        {
            StopCoroutine(m_DisplayCoroutine);
        }

        m_DisplayCoroutine = StartCoroutine(DisplayNotification(message));
    }

    private IEnumerator DisplayNotification(string message)
    {
        m_NotificationText.text = message;
        m_CanvasGroup.alpha = 1.0f;

        yield return new WaitForSeconds(m_DisplayDuration);

        m_CanvasGroup.alpha = 0.0f;
        m_DisplayCoroutine = null;
    }
}
