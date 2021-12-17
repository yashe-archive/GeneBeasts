using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class OnDropChangeStats : MonoBehaviour
{
    public List<EquipmentSlot> equipmentSlot;
    public List<EquipmentSlot> originalSlots;
    
    
    private void OnEnable()
    {
        foreach (var variable in equipmentSlot.Where(variable => variable != null))
        {
            if (variable.dropArea != null)
            {
                variable.dropArea.OnDropHandler += OnItemDropped;
                variable.dropArea.OnDropClickHandler += OnItemDropped;
            }

            variable.OnItemRemoved += OnItemRemoved;
        }

        EventManager.AddTokenToAttributes += FitIntoAttributeSlots;

        EventManager.FillIntoAttributeSlots += FillIntoAttributeSlots;

        EventManager.ResetTokensAndAttributeSlots += ResetTokensAndAttributeSlots;
    }
    

    private void OnDisable()
    {
        foreach (var variable in equipmentSlot.Where(variable => variable != null))
        {
            if (variable.dropArea != null)
            {
                variable.dropArea.OnDropHandler -= OnItemDropped;
            }
            variable.OnItemRemoved -= OnItemRemoved;
        }
        EventManager.AddTokenToAttributes -= FitIntoAttributeSlots;
        
        EventManager.FillIntoAttributeSlots -= FillIntoAttributeSlots;
        
        EventManager.ResetTokensAndAttributeSlots -= ResetTokensAndAttributeSlots;
    }

    private void FillIntoAttributeSlots(Dictionary<DraggableComponent, EquipmentSlot> objs)
    {
        foreach (var obj in objs)
        {
            if (obj.Key.currentSlot.slotType == TeamBuilderManager.SlotType.TokenSlot)
            {
                foreach (var variable in equipmentSlot)
                { 
                    if (variable.dropArea.Accepts(obj.Key)  && obj.Value == variable)
                    {
                        obj.Key.currentSlot.CurrentItemClickRemove(false);
                        variable.dropArea.DropClicked(obj.Key, variable);
                        break;
                    }
                }
            }
            else
            {
                foreach (var variable in originalSlots)
                {
                    if (variable.dropArea.Accepts(obj.Key) && obj.Value == variable)
                    {
                        obj.Key.currentSlot.CurrentItemClickRemove(false);
                        variable.dropArea.DropClicked(obj.Key, variable);
                        break;
                    }
                }
            }
        }
    }

    private void ResetTokensAndAttributeSlots()
    {
        foreach (var variable in equipmentSlot)
        {
            variable.Reset();
        }

        foreach (var variable in originalSlots)
        {
            variable.Reset();
        }
    }
    

    private static void OnItemRemoved(DraggableComponent obj)
    {
        Debug.LogError("REMOVE");
        EventManager.RemovedToken?.Invoke(obj);
    }

    private static void OnItemDropped(DraggableComponent obj, EquipmentSlot slot)
    {
        Debug.LogError("DROPPED");
        EventManager.AddedToken?.Invoke(obj,slot);
    }
    
    private void FitIntoAttributeSlots(DraggableComponent obj)
    {
        if (obj.currentSlot.slotType == TeamBuilderManager.SlotType.TokenSlot)
        {
            foreach (var variable in equipmentSlot)
            {
                if (variable.dropArea.Accepts(obj))
                {
                    obj.currentSlot.CurrentItemClickRemove(true);
                    variable.dropArea.DropClicked(obj,variable);
                    break;
                }
            }
        }
        else
        {
            foreach (var variable in originalSlots)
            {
                if (variable.dropArea.Accepts(obj))
                {
                    obj.currentSlot.CurrentItemClickRemove(true);
                    variable.dropArea.DropClicked(obj, variable);
                    break;
                }
            }
        }
    }
}
