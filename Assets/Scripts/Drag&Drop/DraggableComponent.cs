using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class DraggableComponent : MonoBehaviour, IInitializePotentialDragHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler

{
	public event Action<PointerEventData> OnBeginDragHandler;
	public event Action<PointerEventData, bool> OnEndDragHandler;
	private static bool FollowCursor => true;

	public TeamBuilderManager.Tokens tokenType;
	
	public Vector3 startPosition;
	private static bool CanDrag => true;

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
		if (!CanDrag)
		{
			return;
		}

		if (eventData.button != PointerEventData.InputButton.Left)
		{
			return;
		}
		_canvas.sortingOrder = 2;
		OnBeginDragHandler?.Invoke(eventData);
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (!CanDrag)
		{
			return;
		}
		if (eventData.button != PointerEventData.InputButton.Left)
		{
			return;
		}
		if (FollowCursor)
		{
			_rectTransform.anchoredPosition += eventData.delta / _canvas.scaleFactor;
		}
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		if (!CanDrag)
		{
			return;
		}
		if (eventData.button != PointerEventData.InputButton.Left)
		{
			_rectTransform.anchoredPosition = startPosition;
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
			if (dropArea.Accepts(this) && dropArea.GetComponent<EquipmentSlot>().currentItem == null)
			{
				
				OnEndDragHandler?.Invoke(eventData, true);
				dropArea.Drop(this, dropArea.GetComponent<EquipmentSlot>());
				transform.SetParent(dropArea.transform);
				return;
			}
		}

		_rectTransform.anchoredPosition = startPosition;
		OnEndDragHandler?.Invoke(eventData, false);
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
