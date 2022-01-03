using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class DraggableComponent : MonoBehaviour, IInitializePotentialDragHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler

{
	
	public TeamBuilderManager.Tokens tokenType;
	
	public Vector3 startPosition;
	

	private RectTransform _rectTransform;
	private Canvas _canvas;

	public EquipmentSlot currentSlot;
	
	
	private void Awake()
	{
		_rectTransform = GetComponent<RectTransform>();
		_canvas = GetComponentInParent<Canvas>();
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		
		if (eventData.button != PointerEventData.InputButton.Left)
		{
			return;
		}
		_canvas.sortingOrder = 2;
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (eventData.button != PointerEventData.InputButton.Left)
		{
			return;
		}
		
		_rectTransform.anchoredPosition += eventData.delta / _canvas.scaleFactor;
		
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		if (eventData.button != PointerEventData.InputButton.Left)
		{
			return;
		}

		var results = new List<RaycastResult>();
		EventSystem.current.RaycastAll(eventData, results);

		DropArea dropArea = null;

		foreach (var result in results)
		{
			dropArea = result.gameObject.GetComponent<DropArea>();

			if (dropArea != null)
			{
				break;
			}
		}

		_canvas.sortingOrder = 1;
		if (dropArea != null)
		{
			if (dropArea.GetComponent<EquipmentSlot>().currentItem == null)
			{
				currentSlot.CurrentItemClickRemove(true);
				dropArea.Drop(this, dropArea.GetComponent<EquipmentSlot>());
				transform.SetParent(dropArea.transform);
				return;
			}
		}
		_rectTransform.anchoredPosition = startPosition;
	}
	

	public void OnInitializePotentialDrag(PointerEventData eventData)
	{
		if (eventData.button != PointerEventData.InputButton.Left)
		{
			return;
		}

		startPosition = _rectTransform.anchoredPosition;
		
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		var clickCount = eventData.clickCount;

		if (clickCount == 2)
		{
			EventManager.AddTokenToAttributes(this);
		}
	}
	
	
}
