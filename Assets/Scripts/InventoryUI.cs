using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{

	private Inventory _inventory;

	[SerializeField]
	private ItemImage _itemImagePrefab;

	private Dictionary<ItemData, ItemImage> itemToImageDict = new();

	public void AddItem(ItemData itemData)
	{
		ItemImage itemImage = Instantiate(_itemImagePrefab, transform);
		itemToImageDict.TryAdd(itemData, itemImage);
		itemImage.LoadData(itemData, _inventory.InventoryDict[itemData]);
	}


	public void RemoveItem(ItemData itemData)
	{
		if (!itemToImageDict.ContainsKey(itemData))
		{
			Debug.LogError($"Tried removing item {itemData.GetItemName()} but it wasn't in the inventory");
			return;
		}
		ItemImage imageToRemove = itemToImageDict[itemData];
		itemToImageDict.Remove(itemData);
		Debug.Log($"Fully destroying {imageToRemove.gameObject.name}");
		Destroy(imageToRemove.gameObject);
	}

	public void UpdateQuantity(ItemData itemData)
	{
		int newQuantity = _inventory.InventoryDict[itemData];

		Debug.Log($"Updating quanitity: {newQuantity}");
		itemToImageDict[itemData].UpdateQuantity(itemData, newQuantity);
	}

	internal void SetInventory(Inventory inventory)
	{
		_inventory = inventory;
	}
}

