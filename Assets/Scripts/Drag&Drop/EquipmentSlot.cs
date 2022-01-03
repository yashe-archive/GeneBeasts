using System;
using UnityEngine;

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
		//dropArea.OnDropClickHandler += OnItemDroppedClicked;
		
		if (slotType == TeamBuilderManager.SlotType.TokenSlot)
		{
			Initialize(transform.GetChild(0).GetComponent<DraggableComponent>());
		}
	}

	private void Initialize(DraggableComponent currentItemParameter)
	{
		if (currentItemParameter == null)
		{
			Debug.LogError("Tried to initialize the slot with an null item!");
			return;
		}

		currentItemParameter.currentSlot = this;
		OnItemDropped(currentItemParameter,this);
	}
	

	private void OnItemDropped(DraggableComponent draggable, EquipmentSlot slot)
	{
		draggable.transform.position = transform.position;
		currentItem = draggable;
		draggable.currentSlot = slot;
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
		currentItem = null;
	}
	  
}

