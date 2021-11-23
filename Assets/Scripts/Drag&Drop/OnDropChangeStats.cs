using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OnDropChangeStats : MonoBehaviour
{
    public EquipmentSlot EquipmentSlot;

    private void Start()
    {
        EquipmentSlot.DropArea.OnDropHandler += OnItemDropped;
    }

    private void OnItemDropped(DraggableComponent obj)
    {
        Debug.Log("Item Stats Added " + obj.name);
    }
}
