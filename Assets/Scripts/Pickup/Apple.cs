using UnityEngine;

public class Apple : Pickup
{
    [SerializeField] float adjustChangeMoveSpeed = 3f;
    [SerializeField] AudioSource pickupSFX;
    [SerializeField] protected GameObject model;
 
    LevelGenerator levelGenerator;

    public void Init(LevelGenerator levelGenerator)
    {
        this.levelGenerator = levelGenerator;
    }

    protected override void OnPickup()
    {
        model.SetActive(false);
        GetComponent<Collider>().enabled = false;
        levelGenerator.ChangeChunkMoveSpeed(adjustChangeMoveSpeed);
        pickupSFX.Play();
    }
}