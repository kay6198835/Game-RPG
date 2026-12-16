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
    private IVitalComponent<CoreBase> vital;
    private int currentRerollCost = 5;
    public int CoinCurrent => wallet.GetCurrentCoin();

    public int RerollCost => currentRerollCost;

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
        currentRerollCost = 0;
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

    public void BuyItem(int itemIndex)
    {
        if (wallet == null) return;
        if (!wallet.TryPayCoin(itemShopList[itemIndex].Value)) return;
        GetItemFromShop(itemIndex);
        isSold = true;
    }

    protected override void OnInteract()
    {
        character.Core.TryGetCapability(out wallet);
        character.Core.TryGetCapability(out vital);
        UIEvents.RequestShop(this);
        vital.ResetVital();
    }

    protected override void SetInteractData()
    {
        interactData = new InteractData
        {
            textMessage = "Press " + interactData.keyCode + " to buy item",
            keyCode = KeyCode.E
        };
    }

}

public class SpawnItemShopRequest
{
    public ItemShopSO item;
    public Vector3 position;
    public Vector3 scale;
    public Vector3 offsetVector;
}