namespace Connect.Game
{
    using Connect.Core;
    using System.Collections;
    using UnityEngine;

    /// <summary>
    /// Quản lý toàn bộ luồng hoạt động của trò chơi (Game Flow).
    /// Bao gồm khởi tạo, xử lý lượt chơi, tính điểm và kết thúc game.
    /// </summary>
    public class GameManager : SingletonBehaviour<GameManager>
    {
        /// <summary>
        /// Tham chiếu đến lưới chính của trò chơi.
        /// </summary>
        [SerializeField] private GameGrid grid = null;

        /// <summary>
        /// Số lượt chơi còn lại của người chơi.
        /// </summary>
        private int movesAvailable = 20;

        /// <summary>
        /// Thuộc tính lấy hoặc gán số lượt chơi còn lại.
        /// </summary>
        public int MovesAvailable
        {
            get => this.movesAvailable;
            set => this.movesAvailable = value;
        }
        /// <summary>
        /// Hàm Start khởi chạy vòng đời chính của game:
        /// - Khởi tạo game
        /// - Chạy vòng lặp game
        /// - Kết thúc game
        /// </summary>
        private IEnumerator Start()
        {
            InitializeGame();
            movesAvailable = LevelManager.Instance.Levels[0].MovesAvailable;

            // Chờ cho game chạy hoàn tất
            yield return StartCoroutine(RunGame());

            // Chờ và kết thúc trò chơi
            yield return StartCoroutine(EndGame());
        }

        /// <summary>
        /// Khởi tạo dữ liệu ban đầu cho game và lưới.
        /// </summary>
        public void InitializeGame()
        {
            this.grid.SetUpGrid();
        }

        /// <summary>
        /// Vòng lặp chính của trò chơi.
        /// Xử lý luân phiên các hành động:
        /// - Người chơi chọn phần tử
        /// - Xóa phần tử
        /// - Di chuyển phần tử
        /// - Sinh lại phần tử mới
        /// </summary>
        public IEnumerator RunGame()
        {
            while (this.MovesAvailable > 0)
            {
                // Chờ người chơi chọn phần tử
                yield return this.grid.WaitForSelection();

                // Xóa (despawn) các phần tử đã chọn
                yield return this.grid.DespawnSelection();

                // Chờ tất cả phần tử trong lưới di chuyển xong
                yield return this.grid.WaitForMovement();

                // Sinh lại (respawn) các phần tử mới
                yield return this.grid.RespawnElements();
            }
        }

        /// <summary>
        /// Gọi khi trò chơi kết thúc (hết lượt).
        /// Chuyển sang màn hình Game Over.
        /// </summary>
        public IEnumerator EndGame()
        {
            yield return new WaitForSeconds(0.5f);
            Debug.LogError("End Game");
            //Check Mission nếu thắng thì endGameWin và ngược lại
            // SceneLoadingManager.Instance.LoadScene(SceneNames.GameOver);
        }

     
    }
}
