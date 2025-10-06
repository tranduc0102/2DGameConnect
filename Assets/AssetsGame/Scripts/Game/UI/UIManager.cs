using Connect.Core;
using DG.Tweening;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Connect.Game
{
    public class UIManager : SingletonBehaviour<UIManager>
    {
        [SerializeField] private Text _textMove;
        [SerializeField] private Text _textScore;
        [SerializeField] private Image _progess;

        [Header("Thiết lập thanh tiến trình")]
        [SerializeField] private float minFill = 0.1f;
        [SerializeField] private float maxFill = 0.65f;
        [SerializeField] private int maxScore = 500;

        public List<Animator> _animatorStars;

        private int Score;

        private void Start()
        {
            this.RegisterListener(EventID.OnElementsDespawned, OnElementsDespawned);
            Score = 0;
            _textScore.text = "0";
            _progess.fillAmount = minFill;
            _textMove.text = GameManager.instance.MovesAvailable.ToString();
        }

        private void OnDisable()
        {
            this.RemoveListener(EventID.OnElementsDespawned);
        }

        /// <summary>
        /// Cập nhật điểm và thanh tiến trình khi người chơi hoàn tất một lượt.
        /// </summary>
        private void OnElementsDespawned(object count)
        {
            int oldScore = Score;
            Score = oldScore + (int)count * ((int)count - 1);

            _textScore.text = Score.ToString();
            _textMove.text = GameManager.instance.MovesAvailable.ToString();

            _progess.DOKill();

            float progressRatio = Mathf.Clamp01((float)Score / maxScore);
            float targetFill = Mathf.Lerp(minFill, maxFill, progressRatio);
            if(targetFill >= 0.2)
            {
                _animatorStars[0].enabled = true;
            }
            if(targetFill >= 0.33)
            {
                _animatorStars[1].enabled = true;
            }
            if(targetFill >= 0.5)
            {
                _animatorStars[2].enabled = true;
            }
            _progess.DOFillAmount(targetFill, 0.5f)
                .SetEase(Ease.OutQuad);
            CheckAndUnlockStars(targetFill);
        }
        private void CheckAndUnlockStars(float targetFill)
        {
            if (!_animatorStars[0].enabled && targetFill >= 0.2f)
            {
                _animatorStars[0].enabled = true;
            }

            if (!_animatorStars[1].enabled && targetFill >= 0.33f)
            {
                _animatorStars[1].enabled = true;
            }

            if (!_animatorStars[2].enabled && targetFill >= 0.5f)
            {
                _animatorStars[2].enabled = true;
            }
        }

    }
}
