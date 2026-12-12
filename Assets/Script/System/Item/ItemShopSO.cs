using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Item SO/Item Shop")]
public class ItemShopSO : ItemSO
{
    [field: SerializeField] public float Value { get; private set; }
}