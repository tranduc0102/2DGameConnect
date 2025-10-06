using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Chạy animation theo danh sách sprite (frame-by-frame)
/// Có random tốc độ mỗi vòng lặp
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class SpriteFrameAnimation : MonoBehaviour
{
    [Header("Danh sách frame")]
    public List<Sprite> frames = new List<Sprite>();

    [Header("Cấu hình animation")]
    private float baseFrameRate = 10f; // tốc độ gốc (frame/giây)
    public Vector2 randomFrameRateRange = new Vector2(1f, 2f); // khoảng random cho frameRate mỗi vòng
    public bool loop = true;
    public bool playOnStart = true;

    private SpriteRenderer spriteRenderer;
    private int currentFrame = 0;
    private bool isPlaying = false;
    private Coroutine playRoutine;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        baseFrameRate = Random.Range(randomFrameRateRange.x, randomFrameRateRange.y);
        if (playOnStart)
            Play();
    }

    /// <summary>
    /// Bắt đầu phát animation
    /// </summary>
    public void Play()
    {
        if (frames.Count == 0) return;

        Stop();
        isPlaying = true;
        playRoutine = StartCoroutine(PlayAnimation());
    }

    /// <summary>
    /// Dừng animation
    /// </summary>
    public void Stop()
    {
        isPlaying = false;
        if (playRoutine != null)
            StopCoroutine(playRoutine);
    }

    private IEnumerator PlayAnimation()
    {
        float frameRate = baseFrameRate;
        float delay = 1f / frameRate;

        while (isPlaying)
        {
            spriteRenderer.sprite = frames[currentFrame];
            currentFrame++;

            if (currentFrame >= frames.Count)
            {
                if (loop)
                {
                    // 🔹 Khi hết 1 vòng — reset và random tốc độ mới
                    currentFrame = 0;
                    frameRate = Random.Range(randomFrameRateRange.x, randomFrameRateRange.y);
                    delay = 1f / frameRate;
                }
                else
                {
                    isPlaying = false;
                    yield break;
                }
            }

            yield return new WaitForSeconds(delay);
        }
    }
}
