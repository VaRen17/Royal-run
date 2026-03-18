using UnityEngine;

public class GoldenApple : Apple
{
    PlayerCollisionHandler playerCollisionHandler;

    public void Init(PlayerCollisionHandler playerCollisionHandler)
    {
        this.playerCollisionHandler = playerCollisionHandler;
    }

    protected override void OnPickup()
    {
        model.SetActive(false);
        GetComponent<Collider>().enabled = false;
        playerCollisionHandler.SetVulnerability();
    }
}
