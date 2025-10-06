namespace Connect.Game
{
    using System.Collections;
    using UnityEngine;

    /// <summary>
    /// Xử lý việc di chuyển có hoạt ảnh (animation) của các phần tử trong lưới game.
    /// Giúp các ô rơi xuống để lấp đầy khoảng trống sau khi có phần tử bị xóa.
    /// </summary>
    public class GameGridMovement
    {
        private GameGrid grid;

        public GameGridMovement(GameGrid grid)
        {
            this.grid = grid;
        }

        /// <summary>
        /// Thực hiện di chuyển tất cả các phần tử xuống dưới nếu bên dưới chúng trống
        /// và chờ cho đến khi toàn bộ chuyển động hoàn tất.
        /// </summary>
        public IEnumerator WaitForMovement()
        {
            MoveElements();

            // Chờ đến khi tất cả phần tử dừng di chuyển
            while (IsMovementDone() == false)
            {
                yield return new WaitForSeconds(0.05f);
            }

            yield break;
        }

        /// <summary>
        /// Kiểm tra xem tất cả các phần tử đã di chuyển xong hay chưa.
        /// </summary>
        private bool IsMovementDone()
        {
            foreach (GameGridElement element in this.grid.Elements)
            {
                if (element.IsSpawned && element.IsMoving)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Di chuyển các phần tử xuống dưới để lấp đầy khoảng trống trong lưới.
        /// Duyệt từ dưới lên trên từng hàng để đảm bảo rơi đúng thứ tự.
        /// </summary>
        private void MoveElements()
        {
            for (int y = 0; y < this.grid.RowCount; y++)
            {
                for (int x = 0; x < this.grid.ColumnCount; x++)
                {
                    ProcessCell(x, y);
                }
            }
        }

        /// <summary>
        /// Kiểm tra một ô trong lưới tại vị trí (column, row).
        /// Nếu ô trống (chưa spawn phần tử), tìm phần tử gần nhất phía trên
        /// để di chuyển xuống lấp chỗ trống.
        /// </summary>
        private void ProcessCell(int column, int row)
        {
            GameGridElement element = this.grid.GetElement(column, row);

            // Nếu ô trống → cần kéo phần tử bên trên xuống
            if (element.IsSpawned == false)
            {
                for (int i = row + 1; i < this.grid.RowCount; i++)
                {
                    GameGridElement next = this.grid.GetElement(column, i);

                    if (next != null && next.IsSpawned && !next.IsMoving)
                    {
                        MoveElement(new Vector2Int(column, i), new Vector2Int(column, row));
                        return;
                    }
                }
            }
        }

        /// <summary>
        /// Di chuyển một phần tử từ vị trí cũ xuống vị trí mới trong lưới.
        /// Bao gồm việc cập nhật vị trí trong danh sách và hoạt ảnh rơi.
        /// </summary>
        private void MoveElement(Vector2Int oldPos, Vector2Int newPos)
        {
            // Lấy hai phần tử tại vị trí cũ và mới
            GameGridElement element1 = this.grid.GetElement(oldPos.x, oldPos.y);
            GameGridElement element2 = this.grid.GetElement(newPos.x, newPos.y);

            // Hoán đổi chúng trong danh sách quản lý của grid
            this.grid.Elements[this.grid.GridPositionToIndex(oldPos)] = element2;
            this.grid.Elements[this.grid.GridPositionToIndex(newPos)] = element1;

            // Cập nhật vị trí ngoài thế giới (World Position)
            element2.transform.position = this.grid.GridToWorldPosition(oldPos);
            element1.Move(this.grid.GridToWorldPosition(newPos), 0.4f);
        }
    }
}
