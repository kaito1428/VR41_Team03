
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// <summary>
/// ボールの投擲と衝突処理を管理するクラス
/// </summary>
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(XRGrabInteractable))]
public class BallThrowController : MonoBehaviour
{
    [Header("投擲設定")]

    [SerializeField]
    [Tooltip("投擲速度に掛ける倍率")]
    private float m_ThrowSpeedMultiplier = 1.5f;

    [SerializeField]
    [Tooltip("投擲速度の最大値")]
    private float m_MaxThrowSpeed = 10.0f;

    [Header("速度計算設定")]

    [SerializeField]
    [Tooltip("速度計算に使用する時間")]
    private float m_SampleDuration = 0.15f;

    [SerializeField]
    [Tooltip("投擲に必要な最低速度")]
    private float m_MinThrowSpeed = 0.1f;

    // コンポーネント
    private Rigidbody m_Rigidbody;
    private XRGrabInteractable m_GrabInteractable;

    // 掴んでいるコントローラーのTransform
    private Transform m_InteractorTransform;

    // 位置と時間の記録
    private struct PositionSample
    {
        public Vector3 Position;
        public float Time;

        public PositionSample(Vector3 position, float time)
        {
            Position = position;
            Time = time;
        }
    }

    private readonly List<PositionSample> m_PositionSamples =
        new List<PositionSample>();

    // 掴み状態
    private bool m_IsGrabbed = false;

    // 投擲後の通知済みフラグ
    private bool m_HasNotified = false;

    private void Awake()
    {
        m_Rigidbody = GetComponent<Rigidbody>();
        m_GrabInteractable = GetComponent<XRGrabInteractable>();

        // XRI標準の投擲処理を無効化
        m_GrabInteractable.throwOnDetach = false;
    }

    private void OnEnable()
    {
        m_GrabInteractable.selectEntered.AddListener(OnGrab);
        m_GrabInteractable.selectExited.AddListener(OnRelease);
    }

    private void OnDisable()
    {
        m_GrabInteractable.selectEntered.RemoveListener(OnGrab);
        m_GrabInteractable.selectExited.RemoveListener(OnRelease);
    }

    private void Update()
    {
        if (!m_IsGrabbed || m_InteractorTransform == null)
        {
            return;
        }

        // コントローラーの位置を記録
        RecordPosition();

        // 古い位置情報を削除
        RemoveOldSamples();
    }

    /// <summary>
    /// ボールを掴んだときの処理
    /// </summary>
    private void OnGrab(SelectEnterEventArgs args)
    {
        // 掴んだコントローラーのTransformを取得
        m_InteractorTransform =
            args.interactorObject.GetAttachTransform(m_GrabInteractable);

        m_IsGrabbed = true;

        // 位置情報を初期化
        m_PositionSamples.Clear();

        // 通知フラグをリセット
        m_HasNotified = false;

        // 掴んだ瞬間の位置を記録
        RecordPosition();

        // 速度をリセット
        m_Rigidbody.linearVelocity = Vector3.zero;
        m_Rigidbody.angularVelocity = Vector3.zero;
    }

    /// <summary>
    /// ボールを離したときの処理
    /// </summary>
    private void OnRelease(SelectExitEventArgs args)
    {
        if (!m_IsGrabbed)
        {
            return;
        }

        // 離した瞬間の位置を記録
        RecordPosition();

        // 投擲速度を計算
        Vector3 throwVelocity = CalculateThrowVelocity();

        // 投擲速度を調整
        throwVelocity *= m_ThrowSpeedMultiplier;

        // 最大速度を制限
        throwVelocity = Vector3.ClampMagnitude(
            throwVelocity,
            m_MaxThrowSpeed
        );

        // 最低速度未満なら投げない
        if (throwVelocity.magnitude < m_MinThrowSpeed)
        {
            throwVelocity = Vector3.zero;
        }

        // ボールに速度を設定
        m_Rigidbody.linearVelocity = throwVelocity;

        // 掴み状態を解除
        m_IsGrabbed = false;
        m_InteractorTransform = null;
        m_PositionSamples.Clear();
    }

    /// <summary>
    /// ボールが何かに衝突したときの処理
    /// </summary>
    private void OnCollisionEnter(Collision collision)
    {
        // 掴んでいる間、または通知済みなら処理しない
        if (m_IsGrabbed || m_HasNotified)
        {
            return;
        }

        // 衝突相手から迷惑客を取得
        TroublesomeCustomerAI customer =
            collision.collider.GetComponentInParent<TroublesomeCustomerAI>();

        // 迷惑客以外なら何もしない
        if (customer == null)
        {
            return;
        }

        // 迷惑客の通知UIを取得
        CustomerNotificationUI notificationUI =
            customer.GetComponentInChildren<CustomerNotificationUI>();

        // 通知UIが見つからなければ何もしない
        if (notificationUI == null)
        {
            Debug.LogWarning(
                "迷惑客にCustomerNotificationUIが見つかりません。",
                customer
            );

            return;
        }

        // 通知済みにする
        m_HasNotified = true;

        // 迷惑客の頭上に通知を表示
        notificationUI.ShowNotification("Hit!!");

        customer.Leave();
    }

    /// <summary>
    /// コントローラーの位置を記録する
    /// </summary>
    private void RecordPosition()
    {
        if (m_InteractorTransform == null)
        {
            return;
        }

        PositionSample sample = new PositionSample(
            m_InteractorTransform.position,
            Time.time
        );

        m_PositionSamples.Add(sample);
    }

    /// <summary>
    /// 設定時間より古い位置情報を削除する
    /// </summary>
    private void RemoveOldSamples()
    {
        float limitTime = Time.time - m_SampleDuration;

        while (m_PositionSamples.Count > 2 &&
               m_PositionSamples[1].Time < limitTime)
        {
            m_PositionSamples.RemoveAt(0);
        }
    }

    /// <summary>
    /// 記録した位置情報から投擲速度を計算する
    /// </summary>
    private Vector3 CalculateThrowVelocity()
    {
        if (m_PositionSamples.Count < 2)
        {
            return Vector3.zero;
        }

        PositionSample first = m_PositionSamples[0];

        PositionSample last =
            m_PositionSamples[m_PositionSamples.Count - 1];

        float deltaTime = last.Time - first.Time;

        if (deltaTime <= 0.0f)
        {
            return Vector3.zero;
        }

        return (last.Position - first.Position) / deltaTime;
    }
}
