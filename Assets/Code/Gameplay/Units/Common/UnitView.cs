using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Code.Gameplay.Units.Common
{
    public sealed class UnitView : MonoBehaviour
    {
        public event Action OnPunched;
        
        [SerializeField] private Image _frame;
        [SerializeField] private Image _glow;
        [SerializeField] private Image _icon;
        [SerializeField] private TMP_Text _statsLabel;
        [SerializeField] private RectTransform _center;

        [Header("Attack")]
        [SerializeField] private float _hitRadiusMul = 1.8f;
        [SerializeField] private float _forwardDuration = 0.20f;
        [SerializeField] private float _backDuration = 0.50f;
        [SerializeField] private AnimationCurve _attackMoveCurve;
        [SerializeField] private AnimationCurve _attackScaleCurve;

        [Header("Selection")]
        [SerializeField] private Color _frameNormal = Color.white;
        [SerializeField] private Color _frameSelected = new(1f, 0.86f, 0.36f, 1f);
        [SerializeField] private Color _glowSelected = new(1f, 0.86f, 0.36f, 0.9f);
        [SerializeField] private float _selectDuration = 0.2f;
        [SerializeField] private Ease _selectEase = Ease.OutQuad;
        [SerializeField] private float _iconBounceScale = 1.02f;
        [SerializeField] private float _iconBounceTime = 0.8f;

        [Header("Hit Reaction")]
        [SerializeField] private Color _frameHitColor = new(1f, 0.2f, 0.2f, 1f);
        [SerializeField] private float _hitFlashDuration = 0.25f;
        [SerializeField] private float _shakeStrength = 10f;
        [SerializeField] private int _shakeVibrato = 10;
        
        private int _attack;
        
        private Tween _attackTween;
        private Tween _frameTween, _glowTween, _iconScaleTween, _iconPulse, _hitTween;

        private void OnDisable() => KillTweens();

        public void SetIcon(Sprite icon) => _icon.sprite = icon;
        
        public void SetStats(int hp, int attack)
        {
            _attack = attack;
            _statsLabel.text = $"{hp}/{attack}";
        }
        public void SetHealth(int currentHp)
        {
            _statsLabel.text = $"{currentHp}/{_attack}";
        }

        public void SetSelectedInstant(bool selected)
        {
            _frame.color = selected ? _frameSelected : _frameNormal;
            _glow.color = selected ? _glowSelected : new Color(_glowSelected.r, _glowSelected.g, _glowSelected.b, 0f);
            _icon.rectTransform.localScale = Vector3.one;

            KillSelectionTweens();
            if (selected)
            {
                StartIconPulse();
            }
        }

        public void SetSelected(bool selected)
        {
            KillSelectionTweens();
            _frameTween = _frame.DOColor(selected ? _frameSelected : _frameNormal, _selectDuration)
                .SetEase(_selectEase).SetLink(gameObject);

            var glowOff = new Color(_glowSelected.r, _glowSelected.g, _glowSelected.b, 0f);
            _glowTween = _glow.DOColor(selected ? _glowSelected : glowOff, _selectDuration)
                .SetEase(_selectEase).SetLink(gameObject);

            if (selected)
                StartIconPulse();
            else
            {
                _iconPulse?.Kill();
                _iconScaleTween = _icon.rectTransform.DOScale(1f, _selectDuration)
                    .SetEase(Ease.OutQuad).SetLink(gameObject);
            }
        }

        public async UniTask AnimateAttackAsync(UnitView target, CancellationToken token = default)
        {
            if (_attackTween != null && _attackTween.IsActive())
            {
                await _attackTween.ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);
                return;
            }

            var src = _center.position;
            var dst = GetHitPointOnFrame(target);

            _attackTween = DOTween.Sequence()
                .Append(_center.DOMove(dst, _forwardDuration).SetEase(_attackMoveCurve))
                .Join(_center.DOScale(1.25f, _forwardDuration).SetEase(_attackScaleCurve))
                .AppendCallback(() => OnPunched?.Invoke())
                .Append(_center.DOMove(src, _backDuration).SetEase(_attackMoveCurve))
                .Join(_center.DOScale(1f, _backDuration).SetEase(_attackScaleCurve))
                .SetAutoKill(true)
                .SetLink(gameObject)
                .OnKill(() => _attackTween = null)
                .OnComplete(() => _attackTween = null);

            await _attackTween.ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);
        }
        
        public async UniTask PlayHitReactionAsync(CancellationToken token = default)
        {
            _hitTween?.Kill();
            var shake = _center.DOShakePosition(_hitFlashDuration, _shakeStrength, _shakeVibrato)
                .SetEase(Ease.OutQuad).SetLink(gameObject);
            
            _hitTween = _frame.DOColor(_frameHitColor, _hitFlashDuration * 0.5f)
                .SetLoops(2, LoopType.Yoyo)
                .SetEase(Ease.OutQuad)
                .SetLink(gameObject);
            
            _icon.rectTransform
                .DOScale(1.1f, _hitFlashDuration * 0.5f)
                .SetLoops(2, LoopType.Yoyo)
                .SetEase(Ease.OutQuad)
                .SetLink(gameObject);

            await UniTask.Delay(TimeSpan.FromSeconds(_hitFlashDuration), cancellationToken: token);
        }

        public void KillTweens()
        {
            _attackTween?.Kill();
            _attackTween = null;
            _hitTween?.Kill();
            _hitTween = null;
            KillSelectionTweens();
        }

        private void KillSelectionTweens()
        {
            _frameTween?.Kill();
            _glowTween?.Kill();
            _iconScaleTween?.Kill();
            _iconPulse?.Kill();
            _frameTween = _glowTween = _iconScaleTween = _iconPulse = null;
        }

        private void StartIconPulse()
        {
            var rt = _icon.rectTransform;
            _iconPulse = rt.DOScale(_iconBounceScale, _iconBounceTime)
                .SetEase(Ease.OutQuad)
                .SetLoops(-1, LoopType.Yoyo)
                .SetLink(gameObject);
        }

        private Vector3 GetHitPointOnFrame(UnitView target)
        {
            var src = _center.position;
            var dst = target._center.position;
            var dir = (dst - src);
            if (dir.sqrMagnitude < 0.0001f)
                return dst;

            dir.Normalize();
            var rt = (target._frame != null ? target._frame.rectTransform : target._center);
            var worldSize = Vector2.Scale(rt.rect.size, rt.lossyScale);
            var radius = Mathf.Max(worldSize.x, worldSize.y) * 0.5f * _hitRadiusMul;
            return dst - dir * radius;
        }
    }
}
