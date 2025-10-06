using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace ObjectPooling
{
    public class BasePooling : MonoBehaviour
    {
        [NonSerialized] public ePrefabPool poolName = ePrefabPool.None;
        private bool _isInPool;

        public bool IsInPool
        {
            get =>_isInPool;
            set => _isInPool = value;
        }

        [HideInInspector] public string poolNameString;
        [HideInInspector] public int index;
        [HideInInspector] public Transform poolParent;
        private Tween _tweenDisable;
        /// <summary>
        /// Khởi tạo đối tượng với các tham số truyền vào.
        /// </summary>
        /// <param name="args">Danh sách tham số dùng để khởi tạo (có thể là bất kỳ kiểu dữ liệu nào).</param>
        public virtual void Init(params object[] args)
        {
        }

        public void SetParent(Transform transform)
        {
            poolParent = transform;
        }

        public void ResetToParent()
        {
            transform.SetParent(poolParent);
        }

        public virtual void Disable()
        {
            if (this)
            {
                gameObject.SetActive(false);
            }
        }

        public virtual void Disable(float time)
        {
            _tweenDisable = DOVirtual.DelayedCall(time, Disable);
        }

        private IEnumerator WaitForDisable(float time)
        {
            yield return new WaitForSeconds(time);
            Disable();
        }

        protected void OnEnable()
        {
            if (PoolingManager.Instance && this)
            {
                if(IsInPool) PoolingManager.Instance.OutThePooler(this);
            }
        }

        protected virtual void OnDisable()
        {
            if (_tweenDisable != null)
            {
                _tweenDisable.Kill();
                _tweenDisable = null;
            }

            if (PoolingManager.Instance && this)
            {
                PoolingManager.Instance.PushToPooler(this);
            }
        }

        public void CheckEnum()
        {
            if (poolName.ToString() != poolNameString)
            {
                poolName = (ePrefabPool)Enum.Parse(typeof(ePrefabPool), poolNameString);
            }
        }
    }

    public enum ePrefabPool
    {
        None = -1,
        Bear = 0,
        Bee = 1,
        Cat = 2,
        Cow = 3,
        Deer = 4,
        Alligator = 5,
    }
}
