using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Inventory : MonoBehaviour
{
	[SerializeField]
	private InventoryUI _inventoryUI;

	private Dictionary<ItemData, int> _inventoryDict = new();

	public Dictionary<ItemData, int> InventoryDict => _inventoryDict;

	private void Awake()
	{
		_inventoryUI.SetInventory(this);
	}

	public void AddItem(ItemData itemData, int quantityToAdd = 1)
	{
		if (_inventoryDict.ContainsKey(itemData))
		{
			_inventoryDict[itemData] += quantityToAdd;
			OnUpdateItem(itemData);
			return;
		}
		_inventoryDict.Add(itemData, quantityToAdd);
		OnAddItem(itemData);
	}


	public void RemoveItem(ItemData itemData, int quantityToRemove = 1)
	{
		if (!_inventoryDict.ContainsKey(itemData))
		{
			Debug.LogError($"Tried removing item {itemData.GetItemName()} but it wasn't in the inventory");
			return;
		}

		int oldQuantity = _inventoryDict[itemData];

		// If removing more than existing quantity
		if (oldQuantity - quantityToRemove < 0)
		{
			// Remove the item
			Debug.LogWarning($"Tried removing item {itemData.GetItemName()} {quantityToRemove} times but it had only {oldQuantity} in the inventory");
			_inventoryDict.Remove(itemData);
			OnRemoveItem(itemData);
			return;
		}
		// If removing exactly existing quantity
		else if (oldQuantity - quantityToRemove == 0)
		{
			_inventoryDict.Remove(itemData);
			OnRemoveItem(itemData);
			return;
		}
		// If removing less than existing quantity
		_inventoryDict[itemData] -= quantityToRemove;
		OnUpdateItem(itemData);
	}

	public void OnAddItem(ItemData itemData)
	{
		_inventoryUI.AddItem(itemData);
	}

	public void OnRemoveItem(ItemData itemData)
	{
		_inventoryUI.RemoveItem(itemData);
	}

	public void OnUpdateItem(ItemData itemData)
	{
		_inventoryUI.UpdateQuantity(itemData);
	}

	internal void RemoveItemWithType(ItemType itemTypeToRemove)
	{
		ItemData itemToRemove = FindItemOfType(itemTypeToRemove);

		if (itemToRemove == null)
			return;

		RemoveItem(itemToRemove);
	}

	public ItemData FindItemOfType(ItemType itemTypeToFind)
	{
		Dictionary<ItemData, int>.KeyCollection itemsInInventory = _inventoryDict.Keys;

		foreach (ItemData itemData in itemsInInventory)
		{
			if (itemData.GetItemType() == itemTypeToFind)
				return itemData;
		}
		return null;
	}

	internal ItemData DropFirstItem()
	{
		Dictionary<ItemData, int>.KeyCollection itemsInInventory = _inventoryDict.Keys;
		ItemData firstItem = itemsInInventory.FirstOrDefault();
		RemoveItem(firstItem);
		return firstItem;
	}
}
