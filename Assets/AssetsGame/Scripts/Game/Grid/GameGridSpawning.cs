namespace Connect.Game
{
    using ObjectPooling;
    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>
    /// Xử lý logic xuất hiện (Respawn) và biến mất (Despawn) 
    /// cho các phần tử trong lưới trò chơi (GameGrid).
    /// Bao gồm hiệu ứng rơi xuống khi spawn và co lại khi despawn.
    /// </summary>
    public class GameGridSpawning
    {
        private GameGrid grid;

        public GameGridSpawning(GameGrid grid)
        {
            this.grid = grid;
        }
        /// <summary>
        /// Sinh lại (Respawn) tất cả các phần tử chưa được kích hoạt.
        /// - Phần tử mới sẽ rơi từ trên cao xuống vị trí thực.
        /// - Loại phần tử và prefab được chọn ngẫu nhiên.
        /// - Có độ trễ nhỏ để tạo hiệu ứng rơi tự nhiên.
        /// </summary>
        public IEnumerator RespawnElements()
        {
            GameSFX.Instance.Play(GameSFX.Instance.SpawnClip);

            float dropHeight = 2.5f;
            float delayStep = 0.05f;

            foreach (GameGridElement element in this.grid.Elements)
            {
                if (element.IsSpawned == false)
                {
                    var _typeElement = RandomEnum.GetRandomEnum<TypeElement>();
                    var _typeBasePool = RandomEnum.GetRandomEnumExcept<ePrefabPool>(ePrefabPool.None);
                    Vector3 targetPos = element.transform.position;

                    Vector3 startPos = targetPos + Vector3.up * dropHeight;
                    element.transform.position = startPos;

                    float delay = Random.Range(0f, 0.2f);
                    element.Spawn(_typeElement, _typeBasePool, 0, targetPos, 0.4f, delay);
                }
            }

            yield return new WaitForSeconds(0.6f);
        }

        /// <summary>
        /// Xóa (Despawn) danh sách các phần tử được chọn.
        /// - Phát hiệu ứng co lại khi biến mất.
        /// - Giảm số lượt di chuyển còn lại của người chơi.
        /// </summary>
        public IEnumerator Despawn(List<GameGridElement> elements)
        {
            GameSFX.Instance.Play(GameSFX.Instance.DespawnClip);

            foreach (GameGridElement gridElement in elements)
            {
                gridElement.Despawn();
            }

            yield return new WaitForSeconds(0.4f);

            GameManager.Instance.MovesAvailable--;

            EventDispatcher.Instance.PostEvent(EventID.OnElementsDespawned, elements.Count);
        }
    }

    /// <summary>
    /// Tiện ích hỗ trợ chọn ngẫu nhiên giá trị Enum.
    /// </summary>
    public static class RandomEnum
    {
        /// <summary>
        /// Trả về giá trị ngẫu nhiên trong Enum.
        /// </summary>
        public static T GetRandomEnum<T>(int minRange = 0)
        {
            var values = System.Enum.GetValues(typeof(T));
            return (T)values.GetValue(UnityEngine.Random.Range(0, minRange == 0 ? values.Length : minRange));
        }

        /// <summary>
        /// Trả về giá trị ngẫu nhiên trong Enum, trừ những giá trị bị loại bỏ.
        /// </summary>
        public static T GetRandomEnumExcept<T>(params T[] exclude)
        {
            var values = new List<T>((T[])System.Enum.GetValues(typeof(T)));
            foreach (var ex in exclude)
                values.Remove(ex);
            return values[UnityEngine.Random.Range(0, values.Count)];
        }
    }
}
