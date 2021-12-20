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
		_canvas.sortingOrder = 2;
		OnBeginDragHandler?.Invoke(eventData);
		Debug.LogError("BEGIN");
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (!CanDrag)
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
				dropArea.Drop(this, dropArea.GetComponent<EquipmentSlot>());
				OnEndDragHandler?.Invoke(eventData, true);
				transform.SetParent(dropArea.transform);
				return;
			}
		}

		_rectTransform.anchoredPosition = startPosition;
		OnEndDragHandler?.Invoke(eventData, false);
	}
	

	public void OnInitializePotentialDrag(PointerEventData eventData)
	{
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
