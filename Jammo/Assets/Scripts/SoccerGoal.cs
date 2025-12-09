using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoccerGoal : MonoBehaviour
{

    [Header("Goal Settings")]
    [SerializeField] private BoxCollider goalArea;
    [SerializeField] private ParticleSystem goalEffect;
    

    private bool isGoalScored = false;

    public Vector3 GetRandomPointInBox()
    {
        Vector3 localCenter = goalArea.center;
        Vector3 localSize = goalArea.size;

        Vector3 randomLocalPoint = new Vector3(
            Random.Range(-localSize.x / 2f, localSize.x / 2f),
            Random.Range(-localSize.y / 2f, localSize.y / 2f),
            Random.Range(-localSize.z / 2f, localSize.z / 2f)
        );

        return goalArea.transform.TransformPoint(localCenter + randomLocalPoint);
    }
    private void OnTriggerEnter(Collider other) {
        if (other.GetComponent<SoccerBall>() != null && !isGoalScored)
        {
            isGoalScored = true;
            goalEffect.Play();
            StartCoroutine(CameraManager.Instance.SwitchPlayerCamera());
            other.gameObject.layer = LayerMask.NameToLayer("Default");
        }
    }
}
