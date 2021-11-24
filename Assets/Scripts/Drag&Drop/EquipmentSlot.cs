using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class EquipmentSlot : MonoBehaviour
{
	[HideInInspector]
	public DropArea dropArea;

	private DraggableComponent _currentItem;

	private DisableDropCondition _disableDropCondition;
	
	public event Action<DraggableComponent> OnItemRemoved;

	protected virtual void Awake()
	{
		dropArea = GetComponent<DropArea>() ?? gameObject.AddComponent<DropArea>();
		dropArea.OnDropHandler += OnItemDropped;
		_disableDropCondition = new DisableDropCondition();
	}

	public void Initialize(DraggableComponent currentItem)
	{
		if (currentItem == null)
		{
			Debug.LogError("Tried to initialize the slot with an null item!");
			return;
		}

		OnItemDropped(currentItem);
	}

	private void OnItemDropped(DraggableComponent draggable)
	{
		draggable.transform.position = transform.position;
		_currentItem = draggable;
		dropArea.DropConditions.Add(_disableDropCondition);
		draggable.OnBeginDragHandler += CurrentItemOnBeginDrag;
	}

	//Current item is being dragged so we listen for the EndDrag event
	private void CurrentItemOnBeginDrag(PointerEventData eventData)
	{
		_currentItem.OnEndDragHandler += CurrentItemEndDragHandler;
	}

	private void CurrentItemEndDragHandler(PointerEventData eventData, bool dropped)
	{
		_currentItem.OnEndDragHandler -= CurrentItemEndDragHandler;

		if (!dropped)
		{
			return;
		}
		OnItemRemoved?.Invoke(_currentItem);
		dropArea.DropConditions.Remove(_disableDropCondition); //We dropped the component in another slot so we can remove the DisableDropCondition
		_currentItem.OnBeginDragHandler -= CurrentItemOnBeginDrag; //We make sure to remove this listener as the item is no longer in this slot
		_currentItem = null; //We no longer have an item in this slot, so we remove the reference
	}

	public void Reset()
	{
		dropArea.DropConditions.Remove(_disableDropCondition);
		if (_currentItem == null) return;
		_currentItem.OnBeginDragHandler -= CurrentItemOnBeginDrag;
		_currentItem = null;
	}
}
