using UnityEngine;
using UnityEngine.InputSystem;

public class PickupSystem : MonoBehaviour
{
    [SerializeField] private float _maxPickupDistance;

    private Transform _cameraTransform;

    private Item _currentItem;

    private bool _tipShowed = false;

    private void Start()
    {
        _cameraTransform = Camera.main.transform;    

        InputHandler.Actions.Player.Interact.performed += PickupItem;
    }

    private void Update()
    {
        if(CheckItem() == true && _tipShowed == false)
        {
            EventBus.Publish(new ShowTipForPickupEvent(_currentItem.transform.position));
            _tipShowed = true;
        }
        else if(CheckItem() == false && _tipShowed == true)
        {
            EventBus.Publish(new CloseTipForPickupEvent());
            _tipShowed = false;
        }
    }

    private bool CheckItem()
    {
        if(Physics.Raycast(_cameraTransform.position, _cameraTransform.forward, out RaycastHit hit, _maxPickupDistance))
        {
            if (hit.collider.TryGetComponent<Item>(out Item item))
            {
                _currentItem = item;
                return true;
            }
        }
        return false;
    }

    private void PickupItem(InputAction.CallbackContext ctx)
    {
        if(_tipShowed == true)
            Destroy(_currentItem.gameObject);
    }

    private void OnDisable()
    {
        InputHandler.Actions.Player.Interact.performed -= PickupItem;
    }
}
