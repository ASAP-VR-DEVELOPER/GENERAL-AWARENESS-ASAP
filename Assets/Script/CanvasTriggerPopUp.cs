using UnityEngine;
using TMPro;
using System.Collections;

public class PopupTrigger : MonoBehaviour
{
    public GameObject canvasGameObject;
    public AudioSource audioSource;
    public AudioClip popupAudioClip;
    public TMP_Text subtitleText;

    [TextArea(3, 5)]
    public string subtitleMessage = "This is an overview of SEFPRO industry tongs. DCL tongs are strong and used for heavy-duty lifting. Japan tongs are light and easy to handle. Jaw tongs have a firm grip, ideal for blocks of various shapes. Each is designed for safe and efficient refractory handling.";

    private Coroutine subtitleCoroutine;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (canvasGameObject != null)
                canvasGameObject.SetActive(true);

            if (audioSource != null && popupAudioClip != null)
            {
                audioSource.clip = popupAudioClip;
                audioSource.Play();
            }

            if (subtitleText != null)
            {
                if (subtitleCoroutine != null)
                    StopCoroutine(subtitleCoroutine); // stop if already running

                subtitleCoroutine = StartCoroutine(ShowSubtitle(subtitleMessage, popupAudioClip.length));
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (canvasGameObject != null)
                canvasGameObject.SetActive(false);

            if (audioSource != null && audioSource.isPlaying)
                audioSource.Stop();

            if (subtitleCoroutine != null)
            {
                StopCoroutine(subtitleCoroutine);
                subtitleCoroutine = null;
            }

            if (subtitleText != null)
            {
                subtitleText.enabled = false;
                subtitleText.text = "";
            }
        }
    }

    private IEnumerator ShowSubtitle(string message, float duration)
    {
        subtitleText.text = message;
        subtitleText.enabled = true;
        yield return new WaitForSeconds(duration);
        subtitleText.enabled = false;
        subtitleText.text = "";
    }
}
