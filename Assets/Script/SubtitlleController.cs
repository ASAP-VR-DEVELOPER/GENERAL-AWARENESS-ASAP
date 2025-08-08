using UnityEngine;
using TMPro;
using System.Collections;

public class SubtitleTypewriter : MonoBehaviour
{
    public GameObject canvasGameObject;
    public TMP_Text subtitleText;
    public AudioSource audioSource;
    public AudioClip audioClip;
    public string subtitleMessage = "This is an overview of SEFPRO industry tongs...";
    public float typeSpeed = 0.05f;

    private bool hasPlayed = false;

    void Start()
    {
        if (canvasGameObject != null)
            canvasGameObject.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !hasPlayed)
        {
            hasPlayed = true;
            if (canvasGameObject != null)
                canvasGameObject.SetActive(true);

            if (audioSource != null && audioClip != null)
                audioSource.PlayOneShot(audioClip);

            StartCoroutine(ShowSubtitle(subtitleMessage, audioClip.length));
        }
    }

    private IEnumerator ShowSubtitle(string message, float duration)
    {
        subtitleText.text = "";
        subtitleText.enabled = true;

        foreach (char c in message)
        {
            subtitleText.text += c;
            yield return new WaitForSeconds(typeSpeed);
        }

        yield return new WaitForSeconds(duration);

        subtitleText.text = "";
        subtitleText.enabled = false;

        if (canvasGameObject != null)
            canvasGameObject.SetActive(false);
    }
}
