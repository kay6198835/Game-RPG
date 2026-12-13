using System.Collections.Generic;
using UIFlow;
using UnityEngine;

public class ShopController : InteractiveObjectsRoom, IShopSource
{
    [SerializeField] DepotItem depotItem;
    [SerializeField] public List<ItemShopSO> itemShopList = new List<ItemShopSO>();

    [SerializeField, Range(1, 5)] int maxItemInShop = 3;
    [SerializeField] bool isSold;
    [SerializeField] bool isBuild;
    public IReadOnlyList<ItemShopSO> ItemShopList => itemShopList;
    private IWallet wallet;
    private int currentRerollCost = 5;
    public int CoinCurrent => wallet.GetCurrentCoin();

    public int RerollCost => currentRerollCost;

    protected override void Awake()
    {
        base.Awake();
        SetShop();
    }

    void OnEnable()
    {
        EventManager.Resgister(EventID.ON_OPEN_DOOR, RefreshShop);
    }

    void OnDisable()
    {
        EventManager.UnResgister(EventID.ON_OPEN_DOOR, RefreshShop);
    }

    public void RefreshShop(object obj)
    {
        isSold = false;
        isBuild = false;
    }


    public override bool Interact(Interact interactor)
    {
        if (base.Interact(interactor))                    // base gán character = người chơi
        {
            character.Core.TryGetCapability(out wallet);  // tìm IWallet trong Core của người chơi
            UIEvents.RequestShop(this);
            return true;
        }
        return false;
    }

    public bool TryRefreshShop()
    {
        return RerollCost <= CoinCurrent;
    }

    public void Reroll()
    {
        if (!TryRefreshShop()) return;
        RenewCostRoll();
        itemShopList.Clear();
        LoadShopItems();
    }

    public void RenewCostRoll()
    {
        if (currentRerollCost == 0)
        {
            currentRerollCost = (int)0.3f * currentRerollCost;
        }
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
            position = transform.position + Vector3.down * 3 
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

    public void SetShop()
    {
        if (isBuild == false)
        {
            LoadShopItems();
            isBuild = true;
        }
        else if (isSold)
        {
            itemShopList.Clear();
        }
    }

    public void BuyItem(int itemIndex)
    {
        if (wallet == null) return;
        if (!wallet.TryPayCoin(itemShopList[itemIndex].Value)) return;
        GetItemFromShop(itemIndex);
        isSold = true;
    }
}

public class SpawnItemShopRequest
{
    public ItemShopSO item;
    public Vector3 position;
}