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

    private Coroutine m_DisplayCoroutine;

    private void Awake()
    {
        m_CanvasGroup.alpha = 0.0f;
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
        Debug.Log(message);

        m_NotificationText.text = message;
        m_CanvasGroup.alpha = 1.0f;

        yield return new WaitForSeconds(m_DisplayDuration);

        m_CanvasGroup.alpha = 0.0f;
        m_DisplayCoroutine = null;
    }
}
