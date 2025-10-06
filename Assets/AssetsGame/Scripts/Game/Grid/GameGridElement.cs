namespace Connect.Game
{
    using DG.Tweening;
    using ObjectPooling;
    using UnityEngine;

    public class GameGridElement : MonoBehaviour
    {
        private TypeElement _type;
        private ePrefabPool _ePrefabPool;
        private int indexPrefab;

        public bool IsMoving { get; private set; }
        public bool IsSpawned => this.gameObject.activeSelf;
        private BasePooling _pool;
      
        /// <summary>
        /// Rơi xuống vị trí đích, có thể thêm delay và hiệu ứng nảy.
        /// </summary>
        public void Spawn(TypeElement type,ePrefabPool typePrefab,int index, Vector3 targetPos, float fallTime = 0.4f, float delay = 0f)
        {
            this.gameObject.SetActive(true);
            this.IsMoving = true;
            _type = type;
            _ePrefabPool = typePrefab;
            indexPrefab = index;
            _pool = PoolingManager.Instance.GetObject(typePrefab, transform, index: index);
            _pool.transform.localPosition = Vector3.zero;
            transform.localScale = Vector2.one * 0.8f;

            Sequence seq = DOTween.Sequence();
            seq.AppendInterval(delay);
            seq.Append(transform.DOMove(targetPos, fallTime)
                .SetEase(Ease.InOutSine)
                .OnComplete(() => this.IsMoving = false));
            seq.Join(transform.DOScale(1f, 0.3f).SetEase(Ease.InOutSine));
        }
        private void SetUpElementType()
        {

        }
        public bool IsExactlySame(GameGridElement other)
        {
            if (other == null)
                return false;

            return this._type == other._type &&
                   this._ePrefabPool == other._ePrefabPool &&
                   this.indexPrefab == other.indexPrefab;
        }
        /// <summary>
        /// Di chuyển đến vị trí mới (ví dụ khi rơi sau khi có chỗ trống)
        /// </summary>
        public void Move(Vector3 targetPos, float time)
        {
            this.IsMoving = true;
            transform.DOMove(targetPos, time)
                .SetEase(Ease.InOutSine)
                .OnComplete(() => this.IsMoving = false);
        }
        public void IsSelected()
        {
            transform.DOKill();
            transform.localScale = Vector3.one;

            Sequence seq = DOTween.Sequence();
            seq.Append(transform.DOScale(1.2f, 0.1f).SetEase(Ease.OutBack));  
            seq.Append(transform.DOScale(1f, 0.1f).SetEase(Ease.InBack));     
        }

        /// <summary>
        /// Animation biến mất (khi bị xóa)
        /// </summary>
        public void Despawn()
        {
            this.IsMoving = true;
            transform.DOScale(0f, 0.25f)
                .SetEase(Ease.InBack)
                .OnComplete(() =>
                {
                    _pool.Disable();
                    _pool = null;
                    this.gameObject.SetActive(false);
                    this.IsMoving = false;
                });
        }
    }
    public enum TypeElement
    {
        Normal,
    }
}
