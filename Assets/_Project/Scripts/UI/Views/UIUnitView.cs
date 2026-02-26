using R3;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Project.UI.Views
{
    public class UIUnitView : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public Observable<UIUnitView> DragStarted => _dragStarted;
        public Observable<UIUnitView> DragEnded=> _dragEnded;
        public RectTransform RectTransform => _rectTransform;
        public Image Image => _image;

        [SerializeField] private Image _image;
        [SerializeField] private RectTransform _rectTransform;

        private readonly Subject<UIUnitView> _dragStarted = new();
        private readonly Subject<UIUnitView> _dragEnded = new();

        public void Initialize(Sprite sprite)
        {
            _image.sprite = sprite;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            _dragStarted?.OnNext(this);
        }

        public void OnDrag(PointerEventData eventData)
        {
            transform.position = eventData.position;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            _dragEnded?.OnNext(this);
        }
    }
}