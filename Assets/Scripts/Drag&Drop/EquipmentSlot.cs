using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class EquipmentSlot : MonoBehaviour
{
	
	public DropArea dropArea;

	public DraggableComponent currentItem;

	private DisableDropCondition _disableDropCondition;

	public TeamBuilderManager.SlotType slotType;
	
	public event Action<DraggableComponent> OnItemRemoved;

	protected virtual void Awake()
	{
		dropArea = GetComponent<DropArea>() ?? gameObject.AddComponent<DropArea>();
		dropArea.OnDropHandler += OnItemDropped;
		dropArea.OnDropClickHandler += OnItemDroppedClicked;
		_disableDropCondition = new DisableDropCondition();
		if (slotType == TeamBuilderManager.SlotType.TokenSlot)
		{
			dropArea.DropConditions.Add(_disableDropCondition);
			Initialize(transform.GetChild(0).GetComponent<DraggableComponent>());
		}
	}
	public void Initialize(DraggableComponent currentItemParameter)
	{
		if (currentItemParameter == null)
		{
			Debug.LogError("Tried to initialize the slot with an null item!");
			return;
		}
		OnItemDropped(currentItemParameter,this);
	}
	

	private void OnItemDropped(DraggableComponent draggable, EquipmentSlot slot)
	{
		draggable.transform.position = transform.position;
		currentItem = draggable;
		if (draggable != null && draggable.currentSlot != null)
		{
			draggable.currentSlot.currentItem = null;
			draggable.currentSlot.dropArea.DropConditions.Remove(_disableDropCondition);
		}
		OnItemRemoved?.Invoke(currentItem);
		draggable.currentSlot = slot;
		dropArea.DropConditions.Add(_disableDropCondition);
		draggable.OnBeginDragHandler += CurrentItemOnBeginDrag;
		
	}

	private void OnItemDroppedClicked(DraggableComponent draggable, EquipmentSlot slot)
	{
		draggable.transform.position = transform.position;
		currentItem = draggable;
		draggable.currentSlot.currentItem = null;
		draggable.currentSlot = slot;
		dropArea.DropConditions.Add(_disableDropCondition);
	}

	//Current item is being dragged so we listen for the EndDrag event
	private void CurrentItemOnBeginDrag(PointerEventData eventData)
	{
		if (currentItem != null)
		{
			currentItem.OnEndDragHandler += CurrentItemEndDragHandler;
		}
	}

	private void CurrentItemEndDragHandler(PointerEventData eventData, bool dropped)
	{
		if (currentItem != null)
		{
			currentItem.OnEndDragHandler -= CurrentItemEndDragHandler;
		}

		if (!dropped)
		{
			return;
		}
		
		dropArea.DropConditions.Remove(_disableDropCondition); //We dropped the component in another slot so we can remove the DisableDropCondition
		if (currentItem != null)
		{
			currentItem.OnBeginDragHandler -=
				CurrentItemOnBeginDrag; //We make sure to remove this listener as the item is no longer in this slot
			currentItem = null;
		}
	}
	public void CurrentItemClickRemove(bool hardRemove)
	{
		if (hardRemove)
		{
			OnItemRemoved?.Invoke(currentItem);
		}

		dropArea.DropConditions.Remove(_disableDropCondition); //We dropped the component in another slot so we can remove the DisableDropCondition
		currentItem = null;
	}

	
	public void Reset()
	{
		dropArea.DropConditions.Remove(_disableDropCondition);
		if (currentItem == null) 
			return;
		currentItem.OnBeginDragHandler -= CurrentItemOnBeginDrag;
		currentItem = null;
	}
	  
}

