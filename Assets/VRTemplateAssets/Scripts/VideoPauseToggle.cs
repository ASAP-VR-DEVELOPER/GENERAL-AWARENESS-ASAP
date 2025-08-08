using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class VideoPauseToggle : MonoBehaviour
{
    public VideoPlayer videoPlayer;  // Assign your VideoPlayer in the Inspector
    public Button pausePlayButton;   // Assign the UI Button here

    private bool isPaused = false;

    void Start()
    {
        if (videoPlayer == null || pausePlayButton == null)
        {
            Debug.LogError("VideoPlayer or Button not assigned!");
            return;
        }

        // Make sure the video doesn’t auto-play unless you want it to
        videoPlayer.playOnAwake = false;

        pausePlayButton.onClick.AddListener(TogglePausePlay);
    }

    void TogglePausePlay()
    {
        if (videoPlayer.isPlaying)
        {
            videoPlayer.Pause();
            isPaused = true;
        }
        else if (isPaused)
        {
            videoPlayer.Play();
            isPaused = false;
        }
    }
}

