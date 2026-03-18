using UnityEngine;

public class Coin : Pickup
{
    [SerializeField] int scoreAmount = 100;
    [SerializeField] AudioSource pickupSFX;
    [SerializeField] GameObject model;

    ScoreManager scoreManager;

    public void Init(ScoreManager scoreManager)
    {
        this.scoreManager = scoreManager;
    }

    protected override void OnPickup()
    {
        model.SetActive(false);
        GetComponent<Collider>().enabled = false;
        scoreManager.IncreaseScore(scoreAmount);
        pickupSFX.PlayOneShot(pickupSFX.clip);
    }
}