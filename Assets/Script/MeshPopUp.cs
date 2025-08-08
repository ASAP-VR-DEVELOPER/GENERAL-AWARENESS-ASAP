using UnityEngine;
using UnityEngine.Video;

public class MeshAndVideoController : MonoBehaviour
{
    [Header("Assign the 3D Model")]
    public GameObject meshObject;

    [Header("Assign the Video Player")]
    public VideoPlayer videoPlayer;

    // Call this when mesh button is clicked
    public void ShowMesh()
    {
        if (meshObject != null)
        {
            meshObject.SetActive(true);
        }

        if (videoPlayer != null)
        {
            videoPlayer.Stop(); // stop video
        }
    }

    // Call this when video button is clicked
    public void PlayVideo()
    {
        if (videoPlayer != null)
        {
            videoPlayer.Play();
        }

        if (meshObject != null)
        {
            meshObject.SetActive(false); // hide mesh
        }
    }
}
