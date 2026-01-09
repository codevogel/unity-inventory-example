using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
	public void Interact()
	{
		Inventory inventory = GameObject.FindWithTag("Player").GetComponent<Inventory>();
		if (inventory.FindItemOfType(ItemType.Key))
		{
			inventory.RemoveItemWithType(ItemType.Key);
			Destroy(gameObject);
		}
	}
}
