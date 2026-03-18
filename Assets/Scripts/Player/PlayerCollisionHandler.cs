using System.Collections;
using TMPro;
using UnityEngine;

public class PlayerCollisionHandler : MonoBehaviour
{
    [Header("References")]
    [SerializeField] GameObject shield;
    [SerializeField] TMP_Text invulnText;
    [SerializeField] Animator animator;

    [Header("SFX")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip slip;
    [SerializeField] AudioClip impact;

    [Header("Scene settings")]
    [SerializeField] float collisionCooldown = 1f;
    [SerializeField] float adjustChangeMoveSpeed = -2f;
    [SerializeField] float invulnerabilityDuration = 5f;

    const string hitString = "Hit";
    const string fenceTag = "Fence";
    float cooldownTimer = 0f;
    float invulnTimer;
    bool isInvulnerable = false;

    LevelGenerator levelGenerator;

    void Start()
    {
        invulnTimer = invulnerabilityDuration;
        levelGenerator = FindFirstObjectByType<LevelGenerator>();
    }

    void Update()
    {
        cooldownTimer += Time.deltaTime;
        if (isInvulnerable)
        {
            invulnText.text = "Invulnerable! " + (invulnTimer -= Time.deltaTime).ToString("F1");
        }
    }

    public void SetVulnerability()
    {
        StopAllCoroutines();
        StartCoroutine(SetVulnerableRoutine());
    }

    IEnumerator SetVulnerableRoutine()
    {
        float invulnDeactTime = .25f;
        invulnTimer = invulnerabilityDuration;
        invulnText.gameObject.SetActive(true);
        isInvulnerable = true;
        shield.SetActive(true);
        yield return new WaitForSeconds(invulnerabilityDuration - invulnDeactTime * 4);
        shield.SetActive(false);
        yield return new WaitForSeconds(invulnDeactTime);
        shield.SetActive(true);
        yield return new WaitForSeconds(invulnDeactTime);
        shield.SetActive(false);
        yield return new WaitForSeconds(invulnDeactTime);
        shield.SetActive(true);
        yield return new WaitForSeconds(invulnDeactTime);
        isInvulnerable = false;
        shield.SetActive(false);
        invulnText.gameObject.SetActive(false);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (cooldownTimer < collisionCooldown || isInvulnerable) return;

        if (collision.gameObject.CompareTag(fenceTag))
        {
            audioSource.PlayOneShot(slip);
        }
        else
        {
            audioSource.PlayOneShot(impact);
        }
        levelGenerator.ChangeChunkMoveSpeed(adjustChangeMoveSpeed);
        animator.SetTrigger(hitString);
        cooldownTimer = 0f;
    }
} 