using System;
using DG.Tweening;
using UnityEngine;
using VContainer;
public class ItemSpawner : MonoBehaviour
{
    [SerializeField] private ItemController droppedItemPrefab;
    private IObjectPoolService objectPoolService;
    [SerializeField] private DepotItem depotItem;
    [SerializeField] private float dropScale = 5f;
    [Inject]
    public void Construct(IObjectPoolService objectPoolService)
    {
        this.objectPoolService = objectPoolService;
    }
    public void OnEnable()
    {
        EventManager.Resgister(EventID.ON_ENEMY_DEATH, DropItem);
        EventManager.Resgister(EventID.ON_COLLECT_ITEM, CollectItem);
    }
    public void OnDisable()
    {
        EventManager.UnResgister(EventID.ON_ENEMY_DEATH, DropItem);
        EventManager.UnResgister(EventID.ON_COLLECT_ITEM, CollectItem);
    }

    bool CheckRate()
    {
        return true;
    }

    void DropItem(object obj = null)
    {
        if (!CheckRate()) return;
        if (obj == null || depotItem == null) return;
        // Roll trượt (dải "không rơi") thì không spawn gì cả — nếu không SetDataItem sẽ nhận null và NRE.
        if (!depotItem.TryRollItem(out ItemSO rolled)) return;
        var itemObject = objectPoolService.Spawn(droppedItemPrefab.gameObject, ((GameObject)obj).transform.position, Quaternion.identity);
        var itemController = itemObject.GetComponent<ItemController>();
        itemController.SetDataItem(rolled);
        itemObject.transform.localScale = Vector3.zero;
        itemObject.transform.DOScale(Vector3.one * dropScale, 0.25f).SetEase(Ease.OutBack);
    }


    void CollectItem(object obj = null)
    {
        objectPoolService.Despawn((GameObject)obj);
    }
}