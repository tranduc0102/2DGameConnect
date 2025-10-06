namespace Connect.Game
{
    using UnityEngine;

    /// <summary>
    /// Lớp mở rộng (extension) của GameGrid, chứa các hàm tiện ích hỗ trợ truy xuất và chuyển đổi vị trí trong lưới.
    /// </summary>
    public static class GameGridExtensions
    {
        /// <summary>
        /// Lấy phần tử (GameGridElement) trong lưới tại vị trí cột và hàng được chỉ định.
        /// </summary>
        /// <param name="grid">Đối tượng lưới hiện tại.</param>
        /// <param name="column">Chỉ số cột (theo trục X).</param>
        /// <param name="row">Chỉ số hàng (theo trục Y).</param>
        /// <returns>Phần tử trong lưới tại vị trí đó.</returns>
        public static GameGridElement GetElement(this GameGrid grid, int column, int row)
        {
            return grid.Elements[row * grid.ColumnCount + column];
        }

        /// <summary>
        /// Lấy vị trí trong thế giới (world position) của một ô trong lưới dựa trên chỉ số cột và hàng.
        /// </summary>
        /// <param name="grid">Đối tượng lưới.</param>
        /// <param name="column">Chỉ số cột (theo trục X).</param>
        /// <param name="row">Chỉ số hàng (theo trục Y).</param>
        /// <returns>Tọa độ vị trí trong thế giới.</returns>
        public static Vector2 GridToWorldPosition(this GameGrid grid, int column, int row)
        {
            return grid.StartCellPosition + grid.CellSize * new Vector2(column, row);
        }

        /// <summary>
        /// Lấy vị trí trong thế giới (world position) của một ô trong lưới thông qua tọa độ dạng Vector2Int.
        /// </summary>
        /// <param name="grid">Đối tượng lưới.</param>
        /// <param name="gridPos">Tọa độ ô trong lưới (cột, hàng).</param>
        /// <returns>Tọa độ vị trí trong thế giới.</returns>
        public static Vector2 GridToWorldPosition(this GameGrid grid, Vector2Int gridPos)
        {
            return grid.GridToWorldPosition(gridPos.x, gridPos.y);
        }

        /// <summary>
        /// Chuyển vị trí trong lưới (dạng Vector2Int) sang chỉ số trong danh sách (List) Elements.
        /// </summary>
        /// <param name="grid">Đối tượng lưới.</param>
        /// <param name="gridPos">Tọa độ ô trong lưới (cột, hàng).</param>
        /// <returns>Chỉ số phần tử tương ứng trong danh sách Elements.</returns>
        public static int GridPositionToIndex(this GameGrid grid, Vector2Int gridPos)
        {
            return grid.ColumnCount * gridPos.y + gridPos.x;
        }
    }
}
