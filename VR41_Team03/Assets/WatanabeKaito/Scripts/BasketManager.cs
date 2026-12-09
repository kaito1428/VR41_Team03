using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class BasketManager : MonoBehaviour
{
    [Header("会計金額UI")]
    [SerializeField] private TransactionTotalUI m_transactionTotalUI;

    [Header("合計金額UI")]
    [SerializeField] private TotalAmountUI m_totalAmountUI;

    [SerializeField] private QueueManager m_QueueManager;

    private List <GameObject> basketItems = new List<GameObject>(); // バスケット内のアイテムを格納するリスト

    private CustomerAI m_CurrentCustomer;

    // カゴの中に現在存在する商品
    private List<GameObject> m_ItemsInsideBasket =
        new List<GameObject>();

    private void Update()
    {
        CustomerAI customer =
         m_QueueManager != null
         ? m_QueueManager.FrontCustomer
         : null;

        if (customer != m_CurrentCustomer)
        {
            m_CurrentCustomer = customer;
        }

        UpdateBasketItems();

        AutoCompleteCheckout();
    }

    private void UpdateBasketItems()
    {
        basketItems.Clear();

        for (int i = m_ItemsInsideBasket.Count - 1; i >= 0; i--)
        {
            GameObject itemObject = m_ItemsInsideBasket[i];

            if (itemObject == null)
            {
                m_ItemsInsideBasket.RemoveAt(i);
                continue;
            }

            Item item = itemObject.GetComponent<Item>();

            if (item != null && item.IsScanned())
            {
                basketItems.Add(itemObject);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("ITEM"))
            return;

        Item item = other.GetComponent<Item>();

        if (item == null)
            return;

        item.SetBasketIn(true);

        GameObject itemObject = item.gameObject;

        if (!m_ItemsInsideBasket.Contains(itemObject))
        {
            m_ItemsInsideBasket.Add(itemObject);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("ITEM"))
            return;

        Item item = other.GetComponent<Item>();

        if (item == null)
            return;

        item.SetBasketIn(false);

        GameObject itemObject = item.gameObject;

        m_ItemsInsideBasket.Remove(itemObject);
        basketItems.Remove(itemObject);
    }
    // バスケットに入っているアイテムのリストを取得するメソッド
    public List<GameObject> GetBasketItems()
    {
        return basketItems;
    }

    // バスケット内のアイテムを全て削除するメソッド
    public void ClearBasket()
    {
        //foreach (GameObject item in basketItems)
        //{
        //    Destroy(item); // アイテムを削除
        //}
        basketItems.Clear(); // リストをクリア

        m_totalAmountUI.UpdateTotalAmount(m_transactionTotalUI.GetTransactionTotal()); // 会計金額を合計金額に加算

        m_transactionTotalUI.ResetTransactionTotal(); // 会計金額UIをリセット

        //m_CurrentCustomer.CompleteCheckout(); // 会計完了
    }

    private void AutoCompleteCheckout()
    {
        if (m_CurrentCustomer == null)
            return;

        int expectedCount = m_CurrentCustomer.ExpectedProductCount;

        if (expectedCount <= 0)
            return;

        int collectedCount = 0;

        // カゴに入っている商品を確認
        foreach (GameObject product in basketItems)
        {
            // 現在の客が生成した商品だけを数える
            if (m_CurrentCustomer.IsSpawnedProduct(product))
            {
                collectedCount++;
            }
        }

        // 注文された商品がすべて入っていなければ終了
        if (collectedCount < expectedCount)
            return;

        ClearBasket();

        // 会計完了通知
        m_CurrentCustomer.OnAllProductsCollected();
    }
}
