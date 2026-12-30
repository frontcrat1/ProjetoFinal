using UnityEngine;

public class Goal : MonoBehaviour
{
    public FoosballGame game;
    public bool countsForMe;

    void OnTriggerEnter(Collider other)
    {
        if (other.attachedRigidbody == game.ball) game.Goal(countsForMe);
    }
}