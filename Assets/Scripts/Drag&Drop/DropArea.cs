using System;
using System.Collections.Generic;
using UnityEngine;

public class DropArea : MonoBehaviour
{
	public readonly List<DropCondition> DropConditions = new List<DropCondition>();
	public event Action<DraggableComponent, EquipmentSlot> OnDropHandler;
	public event Action<DraggableComponent, EquipmentSlot> OnDropClickHandler;

	public bool Accepts(DraggableComponent draggable)
	{
		return DropConditions.TrueForAll(cond => cond.Check(draggable));
	}

	public void Drop(DraggableComponent draggable, EquipmentSlot slot)
	{
		OnDropHandler?.Invoke(draggable, slot);
	}
	public void DropClicked(DraggableComponent draggable, EquipmentSlot slot)
	{
		OnDropClickHandler?.Invoke(draggable, slot);
	}
}
