using System.Collections.Generic;
using UIFlow;
using UnityEngine;

public class ShopController : InteractiveObjectsRoom, IShopSource
{
    [SerializeField] DepotItem depotItem;
    [SerializeField] public List<ItemShopSO> itemShopList = new List<ItemShopSO>();

    [SerializeField, Range(1, 5)] int maxItemInShop = 3;
    [SerializeField, Min(0)] int baseRerollCost = 5;
    [SerializeField] bool isSold;
    [SerializeField] bool isBuild;
    public IReadOnlyList<ItemShopSO> ItemShopList => itemShopList;
    private IWallet wallet;
    IVitalComponent vital;
    private int currentRerollCost;
    public int CoinCurrent => wallet.GetCurrentCoin();

    public int RerollCost => currentRerollCost;
    public bool CanReroll => !isSold && wallet != null && RerollCost <= CoinCurrent;

    protected override void Awake()
    {
        base.Awake();
        SetShop();
    }
    protected override void Setup()
    {
        base.Setup();
        SetShop();
    }

    protected override void Cleanup()
    {
        base.Cleanup();
        RefreshShop();
    }

    public void SetShop()
    {
        if (isBuild == false)
        {
            LoadShopItems();
            currentRerollCost = baseRerollCost;
            isBuild = true;
        }
        else if (isSold)
        {
            itemShopList.Clear();
        }
    }

    public void RefreshShop()
    {
        itemShopList.Clear();
        isSold = false;
        isBuild = false;
    }

    public void Reroll()
    {
        if (!CanReroll || !wallet.TryPayCoin(currentRerollCost)) return;
        currentRerollCost = Mathf.RoundToInt(currentRerollCost * (1f + GameConstants.SettingStats.REROLL_COST_GROWTH_FACTOR));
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
            position = transform.position + Vector3.down * GameConstants.SettingStats.SHOP_ITEM_DROP_OFFSET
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

    public void BuyItem(int itemIndex)
    {
        if (wallet == null) return;
        if (!wallet.TryPayCoin(itemShopList[itemIndex].Value)) return;
        GetItemFromShop(itemIndex);
        isSold = true;
    }

    protected override void OnInteract()
    {
        character.Core.TryGetCapability(out vital);
        character.Core.TryGetCapability(out wallet);
        UIEvents.RequestShop(this);
        vital.ResetVital();
    }

    protected override void SetInteractData()
    {
        interactData.textMessage = "Press " + interactData.keyCode + " to buy item";
    }

}

public class SpawnItemShopRequest
{
    public ItemShopSO item;
    public Vector3 position;
    public Vector3 scale;
    public Vector3 offsetVector;
}