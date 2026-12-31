using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.InputSystem;

public class IntroVideoManager : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public RawImage videoImage;
    public GameObject introPanel;
    public AudioSource backgroundMusic;

    [Tooltip("Seconds to wait for the video to prepare before giving up")]
    public float prepareTimeout = 5f;

    private static bool hasPlayedThisSession = false;
    private bool finished = false;

    void Start()
    {
        if (hasPlayedThisSession)
        {
            EndIntro();
            return;
        }
        hasPlayedThisSession = true;

        introPanel.SetActive(true);
        videoImage.enabled = false;               // hide white box until video is ready

        videoPlayer.playOnAwake = false;
        videoPlayer.isLooping = false;

        videoPlayer.prepareCompleted += OnVideoPrepared;
        videoPlayer.loopPointReached += OnVideoFinished;
        videoPlayer.errorReceived += OnVideoError;

        videoPlayer.Prepare();
        StartCoroutine(PrepareTimeout());
    }

    void Update()
    {
        // tap or click to skip (works with touch and mouse)
        if (!finished && Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
            EndIntro();
    }

    IEnumerator PrepareTimeout()
    {
        float t = 0f;
        while (!videoPlayer.isPrepared && !finished && t < prepareTimeout)
        {
            t += Time.unscaledDeltaTime;
            yield return null;
        }

        if (!videoPlayer.isPrepared && !finished)
        {
            Debug.Log("Intro video not ready in time, skipping");
            EndIntro();
        }
    }

    void OnVideoPrepared(VideoPlayer vp)
    {
        if (finished) return;
        videoImage.texture = vp.texture;
        videoImage.enabled = true;
        vp.Play();
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        EndIntro();
    }

    void OnVideoError(VideoPlayer vp, string message)
    {
        Debug.Log("Intro video error: " + message);
        EndIntro();
    }

    void EndIntro()
    {
        if (finished) return;
        finished = true;

        StopAllCoroutines();
        if (videoPlayer != null) videoPlayer.Stop();
        introPanel.SetActive(false);

        if (backgroundMusic != null && !backgroundMusic.isPlaying)
            backgroundMusic.Play();
    }

    void OnDestroy()
    {
        if (videoPlayer != null)
        {
            videoPlayer.prepareCompleted -= OnVideoPrepared;
            videoPlayer.loopPointReached -= OnVideoFinished;
            videoPlayer.errorReceived -= OnVideoError;
        }
    }
}