using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class EquipmentSlot : MonoBehaviour
{
	
	public DropArea dropArea;

	public DraggableComponent currentItem;
	

	public TeamBuilderManager.SlotType slotType;
	
	public event Action<DraggableComponent> OnItemRemoved;

	protected virtual void Awake()
	{
		dropArea = GetComponent<DropArea>() ?? gameObject.AddComponent<DropArea>();
		dropArea.OnDropHandler += OnItemDropped;
		dropArea.OnDropClickHandler += OnItemDroppedClicked;
		
		if (slotType == TeamBuilderManager.SlotType.TokenSlot)
		{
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
		if (draggable.currentSlot != null)
		{
			draggable.currentSlot.currentItem = null;
		}
		draggable.transform.position = transform.position;
		currentItem = draggable;
		draggable.currentSlot = slot;
		draggable.OnBeginDragHandler += CurrentItemOnBeginDrag;
	}

	private void OnItemDroppedClicked(DraggableComponent draggable, EquipmentSlot slot)
	{
		draggable.transform.position = transform.position;
		currentItem = draggable;
		draggable.currentSlot.currentItem = null;
		draggable.currentSlot = slot;
		draggable.OnBeginDragHandler += CurrentItemOnBeginDrag;
		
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


			if (!dropped)
			{
				return;
			}
			OnItemRemoved?.Invoke(currentItem);

			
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
		
		currentItem = null;
	}

	
	public void Reset()
	{
		if (currentItem == null) 
			return;
		currentItem.OnBeginDragHandler -= CurrentItemOnBeginDrag;
		currentItem = null;
	}
	  
}

