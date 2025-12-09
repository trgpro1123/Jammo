using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoccerBall : MonoBehaviour
{

    [Header("Kick Settings")]
    [SerializeField] private float kickForce = 10f;
    [SerializeField] private Rigidbody rb;
    

    public void Kick()
    {
        SoccerGoal clossetSoccerGoal = GameManager.Instance.GetClosestSoccerGoal(this.gameObject);
        if (clossetSoccerGoal != null)
        {
            rb.isKinematic = false;
            MoveToTarGet(clossetSoccerGoal.GetRandomPointInBox());
            gameObject.layer = LayerMask.NameToLayer("Ball");
        }
    }
    public void MoveToTarGet(Vector3 targetPosition)
    {
        Vector3 direction = (targetPosition - transform.position).normalized;
        rb.AddForce(direction * kickForce, ForceMode.Impulse);
    }
}
