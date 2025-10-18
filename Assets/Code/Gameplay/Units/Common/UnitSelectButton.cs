using Code.Infrastructure.Services;
using UnityEngine.UI;
using UnityEngine;
using Zenject;

namespace Code.Gameplay.Units.Common
{
    [RequireComponent(typeof(Button))]
    public sealed class UnitSelectButton : MonoBehaviour
    {
        private Button _button;
        private IInputService _input;
        private UnitFacade _owner;

        [Inject]
        private void Construct(IInputService input, UnitFacade owner)
        {
            _input = input;
            _owner = owner;
        }

        private void Awake()
        {
            _button = GetComponent<Button>();
            _button.onClick.AddListener(OnClicked);
        }

        private void OnDestroy()
        {
            _button.onClick.RemoveListener(OnClicked);
        }

        private void OnClicked()
        {
            _input.ReportUnitClick(_owner.UnitUid);
        }
    }
}