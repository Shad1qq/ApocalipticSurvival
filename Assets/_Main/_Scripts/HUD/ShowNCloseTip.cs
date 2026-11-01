using System;
using System.Threading;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.Linq;
using UnityEngine;

public class ShowNCloseTip : MonoBehaviour
{
    [SerializeField]private Vector3 _offset;

    private Vector3 _firstPosition;
    private CancellationTokenSource _movementCts;
    private Transform _mainCameraTransform;

    private Canvas _canvas;

    private void Start()
    {
        EventBus.Subscribe<ShowTipForPickupEvent>(ShowTips);
        EventBus.Subscribe<CloseTipForPickupEvent>(CloseTip);
        _canvas = GetComponent<Canvas>();

        _mainCameraTransform = Camera.main.transform;
    }

    private void CloseTip(CloseTipForPickupEvent @event)
    {
        ResetCts();
        
        CloseCanvas(_movementCts.Token).Forget();
    }

    private void ShowTips(ShowTipForPickupEvent @event)
    {
        _canvas.enabled = true;
        ResetCts();
        transform.position = @event.ObjectPosition;
        _firstPosition = transform.position;

        MovePositionSmooth(@event.ObjectPosition + _offset, _movementCts.Token).Forget();
    }

    private async UniTask MovePositionSmooth(Vector3 position, CancellationToken token)
    {

        var velocity = new Vector3();
        var linkedToken = CancellationTokenSource.CreateLinkedTokenSource(token, this.GetCancellationTokenOnDestroy()).Token;

        while(Vector3.Distance(transform.position, position) > 0.01f)
        {
            if (token.IsCancellationRequested) return;
            transform.position = Vector3.SmoothDamp(transform.position, position, ref velocity, .1f); 
            await UniTask.Yield(PlayerLoopTiming.Update, linkedToken);
        }
        transform.position = position;
        
    }

    private async UniTaskVoid CloseCanvas(CancellationToken token)
    {
        await MovePositionSmooth(_firstPosition, token);
            _canvas.enabled = false;
    }

    private void Update()
    {
        transform.LookAt(_mainCameraTransform);
    }

    private void OnDisable()
    {
        if (_movementCts != null)
        {
            _movementCts.Cancel();
            _movementCts.Dispose();
        }
        EventBus.Unsubscribe<ShowTipForPickupEvent>(ShowTips);
        EventBus.Unsubscribe<CloseTipForPickupEvent>(CloseTip);
    }

    private void ResetCts()
    {
        if (_movementCts != null)
        {
            _movementCts.Cancel();
            _movementCts.Dispose();
        }
        _movementCts = new CancellationTokenSource();
    }

}