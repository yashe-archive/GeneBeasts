using UnityEngine;
using UnityEngine.EventSystems;

public class ClipRectToTarget : MonoBehaviour,  IInitializePotentialDragHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private RectTransform initialTarget;
    [SerializeField] private RectTransform target;
    public RectTransform Target
    {
        get => target;
        private set
        {
            target = value;
            if (enabled)
            {
                SetTargetClippingRect();
                currentPos = lastPos = target.position;
            }
        }
    }

    private CanvasRenderer canvasRenderer;
    private Vector2 lastPos;
    private Vector2 currentPos;
    private bool moving;

    private void Awake()
    {
        canvasRenderer = GetComponent<CanvasRenderer>();
        if (target != null)
        {
            currentPos = lastPos = target.position;
        }

        initialTarget = target;
    }

    private void Update()
    {
        if (!moving)
        {
            if (target == null) return;
          
                target = initialTarget;
                currentPos = target.position;
                
                if (currentPos != lastPos)
                {
                    SetTargetClippingRect();
                }

                lastPos = currentPos;
            
        }
    }

    private void OnEnable()
    {
        if (target != null)
        {
            SetTargetClippingRect();
        }
    }

    private void OnDisable()
    {
        canvasRenderer.DisableRectClipping();
    }

    private void SetTargetClippingRect()
    {
        var rect = target.rect;
        Vector2 offset = target.localPosition;
        Transform parent = target.parent;
        while (parent.GetComponent<Canvas>() == null || !parent.GetComponent<Canvas>().isRootCanvas)
        {
            offset += (Vector2)parent.localPosition;
            parent = parent.parent;
        }
        rect.x += offset.x;
        rect.y += offset.y;
       canvasRenderer.EnableRectClipping(rect);
    }

    public void OnInitializePotentialDrag(PointerEventData eventData)
    {
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            canvasRenderer.DisableRectClipping();
            moving = true;
        }
    }

    public void CurrentlyInAttributes()
    {
        canvasRenderer.DisableRectClipping();
        moving = true;

    }
    public void CurrentlyInTokens()
    {
        moving = false;
        if (transform.parent.GetComponent<EquipmentSlot>().slotType == TeamBuilderManager.SlotType.TokenSlot)
        {
            target = initialTarget;
            lastPos = Vector2.zero;
        }
    }
    public void OnDrag(PointerEventData eventData)
    {
       
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            moving = false;
            if (transform.parent.GetComponent<EquipmentSlot>().slotType == TeamBuilderManager.SlotType.TokenSlot)
            {
                target = initialTarget;
                lastPos = Vector2.zero;
            }
        }

    }
}
