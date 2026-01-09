using UnityEngine;

public struct ItemImageReference
{
	private ItemImage _imageObject;
	private int _quantity;

	public ItemImageReference(ItemImage imageObject, int quantity)
	{
		_imageObject = imageObject;
		_quantity = quantity;
	}

}
