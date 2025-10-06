namespace Connect.Game
{
    using ObjectPooling;
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>
    /// Lưới (Grid) chính chứa toàn bộ các phần tử (ô hoặc bóng) trong trò chơi.
    /// Quản lý việc khởi tạo, di chuyển, sinh lại (respawn) và xóa (despawn) các phần tử.
    /// </summary>
    public class GameGrid : MonoBehaviour
    {
        [SerializeField] private SelectionLine selectionLine = null;
        [SerializeField] private GameGridElement gridElementPrefab = null;

        [SerializeField] private int rowCount = 8;
        [SerializeField] private int columnCount = 8;
        [SerializeField] private float cellSize = 1.0f;

        [SerializeField] private List<Color> colors = new List<Color>();

        private GameGridInput gridInput;
        private GameGridMovement gridMovement;
        private GameGridSpawning gridSpawning;

        /// <summary>
        /// Danh sách tất cả phần tử hiện có trong lưới.
        /// </summary>
        public List<GameGridElement> Elements { get; } = new List<GameGridElement>();

        /// <summary>
        /// Danh sách các màu khả dụng cho phần tử.
        /// </summary>
        public List<Color> Colors => this.colors;

        /// <summary>
        /// Tọa độ trung tâm của ô đầu tiên ở góc dưới bên trái.
        /// </summary>
        public Vector2 StartCellPosition => this.GridCenter - this.CellSize * new Vector2(this.ColumnCount - 1, this.RowCount - 1) / 2.0f;

        /// <summary>
        /// Kích thước của mỗi ô trong lưới.
        /// </summary>
        public float CellSize => this.cellSize;

        /// <summary>
        /// Số hàng (chiều dọc) của lưới.
        /// </summary>
        public int RowCount => this.rowCount;

        /// <summary>
        /// Số cột (chiều ngang) của lưới.
        /// </summary>
        public int ColumnCount => this.columnCount;

        /// <summary>
        /// Tọa độ trung tâm (world position) của toàn bộ lưới.
        /// </summary>
        public Vector2 GridCenter => this.transform.position;

        /// <summary>
        /// Transform chứa toàn bộ các phần tử của lưới.
        /// </summary>
        public Transform GridContainer => this.transform;

        private void Awake()
        {
            this.gridInput = new GameGridInput(this, this.selectionLine);
            this.gridMovement = new GameGridMovement(this);
            this.gridSpawning = new GameGridSpawning(this);
        }

        /// <summary>
        /// Tạo và khởi tạo toàn bộ phần tử trong lưới khi bắt đầu game.
        /// Các phần tử sẽ rơi xuống từ trên cao có hiệu ứng delay.
        /// </summary>
        public void SetUpGrid()
        {
            float dropHeight = 10f;  // Độ cao rơi xuống ban đầu
            float delayStep = 0.05f; // Độ trễ giữa các hàng rơi

            for (int y = 0; y < this.ColumnCount; y++)
            {
                for (int x = 0; x < this.RowCount; x++)
                {
                    GameGridElement element = Instantiate(this.gridElementPrefab, this.GridContainer.transform);

                    Vector3 targetPos = this.GridToWorldPosition(x, y);
                    Vector3 startPos = targetPos + Vector3.up * dropHeight;
                    element.transform.position = startPos;
                    element.transform.localScale = Vector2.one * this.cellSize;

                    // Lấy ngẫu nhiên loại phần tử và loại prefab từ Pooling
                    var _typeElement = RandomEnum.GetRandomEnum<TypeElement>();
                    var _typeBasePool = RandomEnum.GetRandomEnumExcept<ePrefabPool>(ePrefabPool.None);

                    // Tạo độ trễ khi rơi
                    float delay = (this.ColumnCount - y) * delayStep;

                    // Gọi hiệu ứng spawn (rơi xuống)
                    element.Spawn(_typeElement, _typeBasePool, 0, targetPos, 0.5f, delay);

                    this.Elements.Add(element);
                }
            }
        }

        /// <summary>
        /// Chờ cho đến khi tất cả phần tử trong lưới dừng di chuyển (rơi xong).
        /// </summary>
        public Coroutine WaitForMovement()
        {
            return StartCoroutine(this.gridMovement.WaitForMovement());
        }

        /// <summary>
        /// Chờ cho đến khi người chơi hoàn tất lựa chọn phần tử trên lưới.
        /// </summary>
        public Coroutine WaitForSelection()
        {
            return StartCoroutine(this.gridInput.WaitForSelection());
        }

        /// <summary>
        /// Gọi quá trình sinh lại (respawn) cho các phần tử đã bị xóa hoặc trống trong lưới.
        /// </summary>
        public Coroutine RespawnElements()
        {
            return StartCoroutine(this.gridSpawning.RespawnElements());
        }

        /// <summary>
        /// Gọi quá trình xóa (despawn) các phần tử đang được chọn bởi người chơi.
        /// </summary>
        public Coroutine DespawnSelection()
        {
            return StartCoroutine(this.gridSpawning.Despawn(this.gridInput.SelectedElements));
        }
    }
}
