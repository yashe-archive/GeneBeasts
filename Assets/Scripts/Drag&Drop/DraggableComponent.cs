using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;

public class DraggableComponent : MonoBehaviour, IInitializePotentialDragHandler, 
	IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler

{
	
	public TeamBuilderManager.Tokens tokenType;
	
	public Vector3 startPosition;
	

	private RectTransform _rectTransform;
	private Canvas _canvas;

	public EquipmentSlot currentSlot;
	
	
	private void Awake()
	{
		Cursor.lockState = CursorLockMode.Confined;
		_rectTransform = GetComponent<RectTransform>();
		_canvas = GetComponentInParent<Canvas>();
	}

	private bool isMoving = false;
	
	public void OnBeginDrag(PointerEventData eventData)
	{

		if (eventData.button == PointerEventData.InputButton.Left)
		{
			_canvas.sortingOrder = 2;
			isMoving = true;
		}
		
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (IsMouseOverGameWindow)
		{
			if (eventData.button == PointerEventData.InputButton.Left)
			{
				isMoving = true;
				_canvas.sortingOrder = 2;
				_rectTransform.anchoredPosition += eventData.delta / _canvas.scaleFactor;
			}
			
		}
		else
		{
			OnEndDrag(eventData);
		}
	}

	bool IsMouseOverGameWindow
	{
		get
		{
			return !(   -0.5f > Input.mousePosition.x 
			         || -0.5f > Input.mousePosition.y 
			         || Screen.width+0.5f < Input.mousePosition.x
			         || Screen.height+0.5f < Input.mousePosition.y);
		}
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left)
		{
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


			if (dropArea != null)
			{
				if (dropArea.GetComponent<EquipmentSlot>().currentItem == null)
				{
					currentSlot.CurrentItemClickRemove(true);
					dropArea.Drop(this, dropArea.GetComponent<EquipmentSlot>());
					transform.SetParent(dropArea.transform);
					_canvas.sortingOrder = 1;
					isMoving = false;
					return;
				}
			}

			_rectTransform.anchoredPosition = startPosition;
			_canvas.sortingOrder = 1;
			isMoving = false;
		}
		
	}

// 	private void Update()
// 	{
// #if UNITY_EDITOR
// 		if (Input.mousePosition.x == 0 || Input.mousePosition.y == 0 ||
// 		    Input.mousePosition.x >= Handles.GetMainGameViewSize().x - 1 ||
// 		    Input.mousePosition.y >= Handles.GetMainGameViewSize().y - 1)
// 		{
// 			Debug.LogError("EERRRR");
// 			_rectTransform.anchoredPosition = startPosition;
// 			_canvas.sortingOrder = 1;
// 		}
// #else
//     if (Input.mousePosition.x == 0 || Input.mousePosition.y == 0 || Input.mousePosition.x >= Screen.width - 1 || 
// Input.mousePosition.y >= Screen.height - 1) return;
// 		
// #endif
// 	}


	public void OnInitializePotentialDrag(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left)
		{
			startPosition = _rectTransform.anchoredPosition;
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left)
		{
			var clickCount = eventData.clickCount;

			if (clickCount == 2 && !isMoving)
			{
				//OnEndDrag(eventData);
				EventManager.AddTokenToAttributes(this);
			}
		}
	}
	
}
