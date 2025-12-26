using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIItem : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public ItemData data;

    [HideInInspector] public Slot currentSlot;
    [HideInInspector] public PlayerInventory playerInventory;
    [HideInInspector] public InventoryController inventoryController;

    private Transform originalParent;
    private Slot originalSlot;
    private CanvasGroup canvasGroup;
    private RectTransform rect;
    private Canvas canvas;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();

        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();
        
        canvas = GetComponentInParent<Canvas>();
        if (canvas == null) 
            Debug.LogError("[UIItem] Tidak menemukan Canvas induk!");
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (data == null)
        {
            Debug.LogWarning("[UIItem] Tidak ada ItemData! Drag dibatalkan.");
            return;
        }

        originalParent = transform.parent;
        originalSlot = currentSlot;

        if (originalSlot == null)
        {
            Debug.LogWarning("[UIItem] originalSlot NULL saat begin drag!");
        }

        transform.SetParent(canvas.transform, true);
        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.6f;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (data == null) return;
        rect.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1f;

        // cari target slot dengan aman
        GameObject targetObject = null;
        Slot targetSlot = null;
        
        // cek apakah raycast result valid sebelum akses gameObject
        if (eventData.pointerCurrentRaycast.gameObject != null)
        {
            targetObject = eventData.pointerCurrentRaycast.gameObject;
            targetSlot = targetObject.GetComponentInParent<Slot>();
        }

        if (targetSlot == null)
        {
            ResetToOrigin();
            return;
        }

        if (originalSlot == null)
        {
            Debug.LogWarning("[UIItem] originalSlot NULL! Reset posisi.");
            ResetToOrigin();
            return;
        }

        // pastikan inventoryController dan playerInventory ada sebelum swap/move
        if (inventoryController == null || playerInventory == null)
        {
            Debug.LogWarning("[UIItem] inventoryController atau playerInventory NULL! Reset posisi.");
            ResetToOrigin();
            return;
        }

        // swap jika ada item di target
        if (targetSlot.currentItem != null)
        {
            GameObject otherIcon = targetSlot.currentItem;
            UIItem otherUI = otherIcon.GetComponent<UIItem>();

            // swap UI references saja (tidak perlu akses inventory list)
            otherIcon.transform.SetParent(originalSlot.transform);
            originalSlot.currentItem = otherIcon;
            otherUI.currentSlot = originalSlot;

            // pindahkan item ini ke target
            transform.SetParent(targetSlot.transform, false);
            targetSlot.currentItem = gameObject;
            currentSlot = targetSlot;

            RectTransform or = otherIcon.GetComponent<RectTransform>();
            if (or != null) or.anchoredPosition = Vector2.zero;

            rect.anchoredPosition = Vector2.zero;
        }
        else
        {
            // slot kosong, cukup pindahkan UI
            originalSlot.currentItem = null;

            transform.SetParent(targetSlot.transform, false);
            rect.anchoredPosition = Vector2.zero;

            targetSlot.currentItem = gameObject;
            currentSlot = targetSlot;
        }

        // pindahkan icon ini ke target
        transform.SetParent(targetSlot.transform, false);
        rect.anchoredPosition = Vector2.zero;
        
        targetSlot.currentItem = gameObject;
        currentSlot = targetSlot;
    }

    private void ResetToOrigin()
    {
        // pastikan originalParent dan originalSlot valid
        if (originalParent == null || originalSlot == null)
        {
            Debug.LogWarning("[UIItem] originalParent atau originalSlot NULL saat reset!");
            if (originalSlot != null)
            {
                originalParent = originalSlot.transform;
            }
            else
            {
                // fallback terakhir: pasang ke canvas jika semua null
                transform.SetParent(canvas.transform, false);
                Debug.LogError("[UIItem] FALLBACK: Item di-parent ke canvas!");
                return;
            }
        }

        transform.SetParent(originalParent, false);
        rect.anchoredPosition = Vector2.zero;

        // restore originalSlot reference jika bisa
        if (originalSlot != null)
            originalSlot.currentItem = gameObject;

        currentSlot = originalSlot;
    }
}
