using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemImage : MonoBehaviour
{

	[SerializeField]
	private TextMeshProUGUI _textMesh;

	[SerializeField]
	private Image _image;

	public void LoadData(ItemData itemData, int quantity)
	{
		_textMesh.text = itemData.GetItemName() + $"({quantity})";
		_image.sprite = itemData.GetSprite();
	}

	public void UpdateQuantity(ItemData itemData, int quantity)
	{
		_textMesh.text = itemData.GetItemName() + $"({quantity})";
	}
}
