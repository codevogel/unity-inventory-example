using UnityEngine;

public class Trashbin : MonoBehaviour, IInteractable
{

	[SerializeField]
	private ItemType _itemTypeToRemove;

	public void Interact()
	{
		Debug.Log("Hello");
		Inventory inventory = GameObject.FindWithTag("Player").GetComponent<Inventory>();
		inventory.RemoveItemWithType(_itemTypeToRemove);
	}
}
