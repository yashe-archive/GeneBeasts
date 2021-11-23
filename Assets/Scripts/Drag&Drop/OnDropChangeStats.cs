using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class OnDropChangeStats : MonoBehaviour
{
    public EquipmentSlot equipmentSlot;

    private void Start()
    {
        equipmentSlot.DropArea.OnDropHandler += OnItemDropped;
        equipmentSlot.OnItemRemoved += OnItemRemoved;
    }

    private static void OnItemRemoved(DraggableComponent obj)
    {
        Debug.Log("Item Stats Removed " + obj.name);
    }

    private static void OnItemDropped(DraggableComponent obj)
    {
            Debug.Log("Item Stats Added " + obj.name);
    }
}
