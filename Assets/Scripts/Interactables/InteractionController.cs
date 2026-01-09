using System;
using UnityEngine;

public class InteractionController : MonoBehaviour
{
	public Camera camera;

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.E))
		{
			Interact();
		}
		if (Input.GetKeyDown(KeyCode.Q))
		{
			DropItem();
		}
	}

	private void DropItem()
	{
		ItemData itemToDrop = GetComponent<Inventory>().DropFirstItem();
		RaycastHit hit;
		if (Physics.Raycast(camera.transform.position, camera.transform.forward, out hit, 100))
		{
			Debug.Log(hit.point);
			Instantiate(itemToDrop.GetPickupPrefab(), hit.point, Quaternion.identity);
		}
	}

	private void Interact()
	{
		Debug.Log("Interact");

		RaycastHit hit;
		if (Physics.Raycast(camera.transform.position, camera.transform.forward, out hit, 100, LayerMask.GetMask("Interactable")))
		{
			Debug.Log(hit.point);

			IInteractable interactable = hit.collider.GetComponent<IInteractable>();
			interactable.Interact();
		}
	}
}
