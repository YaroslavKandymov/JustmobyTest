using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Project.UI.Views
{
    public class GameScreenView : UIScreenView
    {
        public Transform Parent => _parent;
        public RectTransform DropZone => _dropZone;
        public Image Hole => _hole;
        public TextMeshProUGUI Text => _text;

        [SerializeField] private Transform _parent;
        [SerializeField] private RectTransform _dropZone;
        [SerializeField] private Image _hole;
        [SerializeField] private TextMeshProUGUI _text;
    }
}