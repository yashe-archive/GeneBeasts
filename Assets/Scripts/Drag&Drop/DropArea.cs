using System;
using System.Collections.Generic;
using UnityEngine;

public class DropArea : MonoBehaviour
{
	public event Action<DraggableComponent, EquipmentSlot> OnDropHandler;
	
	public void Drop(DraggableComponent draggable, EquipmentSlot slot)
	{
		OnDropHandler?.Invoke(draggable, slot);
	}
}
