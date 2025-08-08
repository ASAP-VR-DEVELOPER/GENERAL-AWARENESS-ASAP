using UnityEngine;
using System.Collections;
using UnityEngine.AI;
using TMPro;

public class IntroGuide : MonoBehaviour
{
    public TextMeshProUGUI dialogueText;
    public string[] introDialogues;
    public AudioClip[] dialogueAudioClips;
    public float dialogueDelay = 1f;

    public Transform playerTransform;
    public Transform destinationPoint;
    public NavMeshAgent agent;
    public Animator animator;
    public AudioSource audioSource;

    private int currentDialogueIndex = 0;
    private bool hasStopped = false;
    private Quaternion finalRotation;

    void Start()
    {
        agent.updateRotation = true;
        StartCoroutine(PlayIntroSequence());
    }

    IEnumerator PlayIntroSequence()
    {
        // Start Talking
        animator.SetBool("IsTalking", true);

        while (currentDialogueIndex < introDialogues.Length)
        {
            dialogueText.text = introDialogues[currentDialogueIndex];

            if (currentDialogueIndex < dialogueAudioClips.Length && dialogueAudioClips[currentDialogueIndex] != null)
            {
                audioSource.clip = dialogueAudioClips[currentDialogueIndex];
                audioSource.Play();
                yield return new WaitForSeconds(audioSource.clip.length + dialogueDelay);
            }
            else
            {
                yield return new WaitForSeconds(dialogueDelay);
            }

            currentDialogueIndex++;
        }

        // Done Talking
        dialogueText.text = "";
        animator.SetBool("IsTalking", false);

        // Wait until Idle is active before walking
        yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"));

        // Start walking
        agent.SetDestination(destinationPoint.position);
        hasStopped = false;
        agent.updateRotation = true;
    }

    void Update()
    {
       

        // Animate walking via Speed parameter
        animator.SetFloat("Speed", agent.velocity.magnitude);

        // When agent reaches destination
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            if (!agent.hasPath || agent.velocity.sqrMagnitude < 0.01f)
            {
                if (!hasStopped)
                {
                    hasStopped = true;
                    agent.updateRotation = false;
                    animator.applyRootMotion = false;

                    // Face the player
                    Vector3 direction = (playerTransform.position - transform.position).normalized;
                    direction.y = 0f;
                    finalRotation = Quaternion.LookRotation(direction);
                    transform.rotation = finalRotation;

                    // Return to idle cleanly
                    animator.CrossFade("Idle", 0f);
                }
                else
                {
                    // Lock facing
                    transform.rotation = finalRotation;
                }
            }
        }
    }
}
