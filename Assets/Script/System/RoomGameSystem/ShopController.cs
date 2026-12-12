using System.Collections.Generic;
using UIFlow;
using UnityEngine;

public class ShopController : InteractiveObjectsRoom, IShopSource
{
    [SerializeField] DepotItem depotItem;
    [SerializeField] public List<ItemShopSO> itemShopList = new List<ItemShopSO>();

    [SerializeField, Range(1, 5)] int maxItemInShop = 3;

    public IReadOnlyList<ItemShopSO> ItemShopList => itemShopList;


    public void OpenShop()
    {

        if (ItemShopList == null || ItemShopList.Count == 0)
        {
            LoadShopItems();
        }
    }

    public void RefreshShop()
    {
        itemShopList.Clear();
        LoadShopItems();
    }

    public void LoadShopItems()
    {
        for (int i = 0; i < maxItemInShop; i++)
        {
            itemShopList.Add(depotItem.GetRandomItem() as ItemShopSO);
        }
    }

    public void GetItemFromShop(int index)
    {
        if (index < 0 || index >= ItemShopList.Count)
        {
            Debug.LogWarning("GetItemFromShop: index out of range");
            return;
        }
        SpawnItemShopRequest request = new SpawnItemShopRequest
        {
            item = ItemShopList[index],
            position = transform.position
        };
        {
            if (request.item == null)
            {
                Debug.LogWarning("GetItemFromShop: item is null");
                return;
            }
            EventManager.Emit(EventID.ON_DROP_ITEM, request);
        }
        this.itemShopList.Clear();
    }

    public override bool Interact(Interact interactor)
    {
        if (base.Interact(interactor))
        {
            UIEvents.RequestShop(this);
            return true;
        }
        return false;
    }

    public void SetupShop()
    {
        OpenShop();
    }

    public void BuyItem(ItemShopSO item)
    {
        throw new System.NotImplementedException();
    }

}

public class SpawnItemShopRequest
{
    public ItemShopSO item;
    public Vector3 position;
}