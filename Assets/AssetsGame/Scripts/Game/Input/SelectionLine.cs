namespace Connect.Game
{
    using DG.Tweening;
    using System.Collections.Generic;
    using UnityEngine;
    [RequireComponent(typeof(LineRenderer))]
    public class SelectionLine : MonoBehaviour
    {
        private LineRenderer lineRenderer = null;
        private GameGridElement _gridElement;
        private Tween currentTween;


        /// <summary>
        /// Gets or sets the color of the line
        /// </summary>
        public GameGridElement gameGridElement
        {
            get { return this._gridElement; }
            set
            {
                this._gridElement = value;
            }
        }

        private void Awake()
        {
            this.lineRenderer = GetComponent<LineRenderer>();
        }

        /// <summary>
        /// Updates the line for the given list of selected elements
        /// </summary>
        /// <param name="selectedElements"></param>
        public void SetPositions(List<GameGridElement> selectedElements)
        {
            if (selectedElements == null || selectedElements.Count == 0)
            {
                Clear();
                return;
            }

            int count = selectedElements.Count;

            if (count == 1)
            {
                lineRenderer.positionCount = 1;
                lineRenderer.SetPosition(0, selectedElements[0].transform.position);
                return;
            }

            if (lineRenderer.positionCount < count)
            {
                currentTween?.Kill();
                lineRenderer.positionCount = count;

                for (int i = 0; i < count - 1; i++)
                    lineRenderer.SetPosition(i, selectedElements[i].transform.position);

                Vector3 start = selectedElements[count - 2].transform.position;
                Vector3 end = selectedElements[count - 1].transform.position;
                lineRenderer.SetPosition(count - 1, start); 

                currentTween = DOTween.To(() => start,
                    x => lineRenderer.SetPosition(count - 1, x),
                    end,
                    0.15f)
                    .SetEase(Ease.OutQuad)
                    .SetUpdate(true);
            }
            else if (lineRenderer.positionCount > count)
            {
                currentTween?.Kill();
                lineRenderer.positionCount = count;

                for (int i = 0; i < count; i++)
                    lineRenderer.SetPosition(i, selectedElements[i].transform.position);
            }
            else
            {
                for (int i = 0; i < count; i++)
                    lineRenderer.SetPosition(i, selectedElements[i].transform.position);
            }
            _gridElement = selectedElements[selectedElements.Count - 1];
        }
        /// <summary>
        /// Clears the line
        /// </summary>
        public void Clear()
        {
            currentTween?.Kill();
            currentTween = null;
            lineRenderer.positionCount = 0;
            _gridElement = null;
        }
    }
}