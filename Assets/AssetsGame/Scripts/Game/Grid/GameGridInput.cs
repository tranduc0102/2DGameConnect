namespace Connect.Game
{
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;
    using UnityEngine;

    /// <summary>
    /// Xử lý toàn bộ thao tác nhập của người chơi (chạm, kéo, thả)
    /// trên lưới trò chơi (GameGrid). 
    /// Bao gồm chọn, bỏ chọn, và kiểm tra hợp lệ các phần tử được nối.
    /// </summary>
    public class GameGridInput
    {
        private GameGrid grid;
        private SelectionLine selectionLine;

        /// <summary>
        /// Danh sách các phần tử hiện đang được chọn.
        /// </summary>
        public List<GameGridElement> SelectedElements { get; private set; }

        public GameGridInput(GameGrid grid, SelectionLine selectionLine)
        {
            this.grid = grid;
            this.selectionLine = selectionLine;
            this.SelectedElements = new List<GameGridElement>();
        }

        /// <summary>
        /// Xóa toàn bộ lựa chọn hiện tại và reset đường nối.
        /// </summary>
        private void Clear()
        {
            this.selectionLine.Clear();
            this.SelectedElements.Clear();
        }

        /// <summary>
        /// Theo dõi và xử lý đầu vào của người chơi trong khi kéo chọn.
        /// Coroutine này chờ cho đến khi người chơi hoàn tất lựa chọn.
        /// </summary>
        public IEnumerator WaitForSelection()
        {
            Clear();

            while (true)
            {
                yield return null;

                // Kiểm tra nếu người chơi đang nhấn chuột/trên màn hình.
                if (Input.GetMouseButton(0))
                {
                    // Kiểm tra có chạm vào phần tử hợp lệ không.
                    if (InputRaycast(out GameGridElement element))
                    {
                        ProcessGridElement(element);
                    }
                }
                // Khi người chơi thả tay và có ít nhất một phần tử được chọn.
                else if (this.SelectedElements.Count > 0)
                {
                    if (IsValidInput())
                    {
                        // Khi hoàn thành, xóa đường nối và kết thúc coroutine.
                        this.selectionLine.Clear();
                        yield break;
                    }
                    else
                    {
                        // Nếu không hợp lệ thì reset lại.
                        Clear();
                    }
                }
            }
        }

        /// <summary>
        /// Kiểm tra xem người chơi có chạm vào phần tử trong lưới hay không.
        /// </summary>
        private bool InputRaycast(out GameGridElement element)
        {
            element = null;
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hitInfo = Physics2D.Raycast(mousePos, Vector2.zero);

            if (hitInfo)
            {
                element = hitInfo.transform.GetComponent<GameGridElement>();
                if (element != null)
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Xử lý logic khi người chơi chạm hoặc kéo qua một phần tử.
        /// Gồm: chọn, bỏ chọn, và nối phần tử cùng loại gần nhau.
        /// </summary>
        private void ProcessGridElement(GameGridElement element)
        {
            // Nếu chưa có phần tử nào được chọn → chọn phần tử đầu tiên.
            if (this.SelectedElements.Count == 0)
            {
                AddElementToSelection(element);
            }
            else
            {
                // Nếu phần tử đã được chọn trước đó → có thể là bước lùi.
                if (this.SelectedElements.Contains(element))
                {
                    // Nếu người chơi kéo ngược lại phần tử trước đó → bỏ chọn phần tử cuối.
                    if (IsSecondLast(element))
                    {
                        DeselectLast();
                    }
                }
                // Nếu phần tử hợp lệ và nằm trong phạm vi cho phép → thêm vào chuỗi nối.
                else if (IsSelectable(element))
                {
                    AddElementToSelection(element);
                }
            }
        }

        /// <summary>
        /// Kiểm tra xem phần tử có phải là phần tử kế trước trong danh sách (để cho phép back lại) không.
        /// </summary>
        private bool IsSecondLast(GameGridElement element)
        {
            return this.SelectedElements.Count >= 2 &&
                   element.Equals(this.SelectedElements[this.SelectedElements.Count - 2]) == true;
        }

        /// <summary>
        /// Kiểm tra xem phần tử có thể được chọn không 
        /// (phải cùng loại và nằm gần phần tử cuối cùng).
        /// </summary>
        private bool IsSelectable(GameGridElement element)
        {
            return HasValidElement(element) && IsInDistance(element);
        }

        /// <summary>
        /// Kiểm tra xem phần tử có cùng loại với phần tử đầu tiên trong chuỗi không.
        /// </summary>
        private bool HasValidElement(GameGridElement element)
        {
            if (selectionLine.gameGridElement == null) return true;
            return selectionLine.gameGridElement.IsExactlySame(element);
        }

        /// <summary>
        /// Kiểm tra xem phần tử có nằm trong phạm vi cho phép để nối hay không.
        /// </summary>
        private bool IsInDistance(GameGridElement element)
        {
            Vector2 lastElementPos = this.SelectedElements.Last().transform.position;
            return Vector2.Distance(element.transform.position, lastElementPos) < 1.5f * this.grid.CellSize;
        }

        /// <summary>
        /// Thêm phần tử mới vào danh sách lựa chọn và cập nhật đường nối.
        /// </summary>
        private void AddElementToSelection(GameGridElement element)
        {
            if (this.SelectedElements.Count > 0)
            {
                float pitch = 1.0f + this.SelectedElements.Count * 0.1f;
                GameSFX.Instance.Play(GameSFX.Instance.SelectionClip, pitch);
                element.IsSelected();
            }

            this.SelectedElements.Add(element);
            this.selectionLine.SetPositions(this.SelectedElements);
            this.selectionLine.gameGridElement = element;
        }

        /// <summary>
        /// Bỏ chọn phần tử cuối cùng trong danh sách.
        /// </summary>
        private void DeselectLast()
        {
            this.SelectedElements.Remove(this.SelectedElements.Last());
            this.selectionLine.SetPositions(this.SelectedElements);
        }

        /// <summary>
        /// Kiểm tra xem lựa chọn hiện tại có hợp lệ không 
        /// (phải có ít nhất 2 phần tử được chọn).
        /// </summary>
        private bool IsValidInput()
        {
            return this.SelectedElements.Count > 1;
        }
    }
}
