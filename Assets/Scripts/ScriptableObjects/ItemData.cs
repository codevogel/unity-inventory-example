using System;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "Item", menuName = "ScriptableObjects/Item", order = 1)]
public class ItemData : ScriptableObject
{
	[SerializeField]
	private ItemType _item;

	[SerializeField]
	private Sprite _sprite;

	[SerializeField]
	private Pickup _pickupPrefab;

	public string GetItemName()
	{
		return _item.ToString();
	}

	public ItemType GetItemType() => _item;

	public Sprite GetSprite()
	{
		return _sprite;
	}

	public Pickup GetPickupPrefab() => _pickupPrefab;
}
