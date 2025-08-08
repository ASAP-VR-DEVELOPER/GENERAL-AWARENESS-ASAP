using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class VideoPopupController : MonoBehaviour
{
    [System.Serializable]
    public class PopupSet
    {
        public GameObject popupPanel;
        public GameObject meshObject;
        public GameObject canvasObject;
        public GameObject videoPlayerObject;
        public VideoPlayer videoPlayer;
        public Text playPauseButtonText;
        public Button playPauseButton;
    }

    public PopupSet dclSet;
    public PopupSet japanSet;
    public PopupSet jawSet; // New addition

    public Button dclButton;
    public Button japanButton;
    public Button jawButton; // New button for Jaw Tongs

    private PopupSet currentSet;

    void Start()
    {
        // Setup listeners
        dclButton.onClick.AddListener(() => ShowPopup(dclSet));
        japanButton.onClick.AddListener(() => ShowPopup(japanSet));
        jawButton.onClick.AddListener(() => ShowPopup(jawSet)); // New listener

        // Setup play/pause listeners
        dclSet.playPauseButton.onClick.AddListener(() => TogglePlayPause(dclSet));
        japanSet.playPauseButton.onClick.AddListener(() => TogglePlayPause(japanSet));
        jawSet.playPauseButton.onClick.AddListener(() => TogglePlayPause(jawSet)); // New listener

        // Hide all at start
        HideAll();
    }

    void ShowPopup(PopupSet newSet)
    {
        // Hide current if switching
        if (currentSet != null)
        {
            HidePopup(currentSet);
        }

        // Show new set
        newSet.popupPanel.SetActive(true);
        newSet.meshObject.SetActive(true);
        newSet.canvasObject.SetActive(true);
        newSet.videoPlayerObject.SetActive(true);

        newSet.videoPlayer.Stop();
        UpdateButtonText(newSet);

        currentSet = newSet;
    }

    void HidePopup(PopupSet set)
    {
        set.popupPanel.SetActive(false);
        set.meshObject.SetActive(false);
        set.canvasObject.SetActive(false);
        set.videoPlayerObject.SetActive(false);
        set.videoPlayer.Stop();
    }

    void HideAll()
    {
        HidePopup(dclSet);
        HidePopup(japanSet);
        HidePopup(jawSet); // Include jawSet
        currentSet = null;
    }

    void TogglePlayPause(PopupSet set)
    {
        if (set.videoPlayer.isPlaying)
        {
            set.videoPlayer.Pause();
        }
        else
        {
            set.videoPlayer.Play();
        }

        UpdateButtonText(set);
    }

    void UpdateButtonText(PopupSet set)
    {
        if (set.playPauseButtonText != null)
        {
            set.playPauseButtonText.text = set.videoPlayer.isPlaying ? "Pause" : "Play";
        }
    }
}

