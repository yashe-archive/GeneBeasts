using System;
using System.Collections.Generic;
using UnityEngine;

public class OnDropChangeStats : MonoBehaviour
{
    public List<EquipmentSlot> equipmentSlot;
    
    private void OnEnable()
    {
        foreach (var variable in equipmentSlot)
        {
            variable.dropArea.OnDropHandler += OnItemDropped;
            variable.OnItemRemoved += OnItemRemoved;
        }

        EventManager.ResetTokenHandlers += Reset;
    }
    private void OnDisable()
    {
        foreach (var variable in equipmentSlot)
        {
            variable.dropArea.OnDropHandler -= OnItemDropped;
            variable.OnItemRemoved -= OnItemRemoved;
        }
        EventManager.ResetTokenHandlers -= Reset;
    }

    private void Reset()
    {
        foreach (var variable in equipmentSlot)
        {
            variable.Reset();
        }
    }

    private static void OnItemRemoved(DraggableComponent obj)
    {
        EventManager.RemovedToken?.Invoke(obj);
    }

    private static void OnItemDropped(DraggableComponent obj)
    {
        EventManager.AddedToken?.Invoke(obj);
    }
}
