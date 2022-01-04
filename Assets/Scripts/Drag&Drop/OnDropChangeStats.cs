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
        // foreach (var obj in objs)
        // {
        //     if (obj.Key.currentSlot.slotType == TeamBuilderManager.SlotType.TokenSlot)
        //     {
        //         
        //     }
        //     else
        //     {
        //         foreach (var variable in originalSlots)
        //         {
        //             if (obj.Value == variable && variable.currentItem == null)
        //             {
        //                 obj.Key.currentSlot.CurrentItemClickRemove(false);
        //                 variable.dropArea.Drop(obj.Key, variable);
        //                 obj.Key.transform.SetParent(variable.transform);
        //                 obj.Key.GetComponent<ClipRectToTarget>().CurrentlyInTokens();
        //                 break;
        //             }
        //         }
        //     }
        // }
        foreach (var obj in objs)
        {
            foreach (var variable in equipmentSlot)
            {
                if (obj.Value == variable && variable.currentItem == null)
                {
                    obj.Key.currentSlot.CurrentItemClickRemove(false);
                    variable.dropArea.Drop(obj.Key, variable);
                    obj.Key.transform.SetParent(variable.transform);
                    obj.Key.gameObject.SetActive(true);
                    obj.Key.GetComponent<ClipRectToTarget>().CurrentlyInAttributes();
                    break;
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
        EventManager.RemovedToken?.Invoke(obj);
    }

    private static void OnItemDropped(DraggableComponent obj, EquipmentSlot slot)
    {
        EventManager.AddedToken?.Invoke(obj,slot);
    }
    
    private void FitIntoAttributeSlots(DraggableComponent obj)
    {
        if (obj.currentSlot.slotType == TeamBuilderManager.SlotType.TokenSlot)
        {
            foreach (var variable in equipmentSlot)
            {
                if (variable.currentItem == null)
                {
                    obj.currentSlot.CurrentItemClickRemove(true);
                    variable.dropArea.Drop(obj,variable);
                    obj.transform.SetParent(variable.transform);
                    obj.GetComponent<ClipRectToTarget>().CurrentlyInAttributes();
                    break;
                }
            }
        }
        else
        {
            foreach (var variable in originalSlots)
            {
                if (variable.currentItem == null)
                {
                    obj.currentSlot.CurrentItemClickRemove(true);
                    variable.dropArea.Drop(obj, variable);
                    obj.transform.SetParent(variable.transform);
                    obj.GetComponent<ClipRectToTarget>().CurrentlyInTokens();
                    break;
                }
            }
        }
    }
}
