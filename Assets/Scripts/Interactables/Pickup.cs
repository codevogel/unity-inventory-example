using System;
using UnityEngine;

public class Pickup : MonoBehaviour, IInteractable
{

	[SerializeField]
	private ItemData _itemToBePickedUp;

	[SerializeField]
	private bool _destroyOnPickup = true;

	[SerializeField]
	private int _amountToPickup = 1;

	public void Interact()
	{
		Inventory inventory = GameObject.FindWithTag("Player").GetComponent<Inventory>();
		inventory.AddItem(_itemToBePickedUp, _amountToPickup);

		if (_destroyOnPickup)
			Destroy(gameObject);
	}
}
