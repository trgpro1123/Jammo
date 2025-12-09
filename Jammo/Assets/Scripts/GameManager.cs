using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : SingletonMonoBehaviour<GameManager>
{
    [Header("Game Objects")]
    [SerializeField] private List<SoccerBall> soccerBalls;
    [SerializeField] private List<SoccerGoal> soccerGoals;
    [SerializeField] private Player player;
    [SerializeField] private float resetTime = 2f;




    public List<SoccerBall> GetSoccerBalls()
    {
        return soccerBalls;
    }
    public List<SoccerGoal> GetSoccerGoals()
    {
        return soccerGoals;
    }

    public SoccerBall GetClosestSoccerBall(GameObject gameObject)
    {
        if (soccerBalls.Count == 0) return null;
        float closestDistance = float.MaxValue;
        SoccerBall closestBall = null;
        foreach (var ball in soccerBalls)
        {
            float distance = Vector3.Distance(gameObject.transform.position, ball.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestBall = ball;
            }
        }
        return closestBall;
    }
    public SoccerGoal GetClosestSoccerGoal(GameObject gameObject)
    {
        if (soccerGoals.Count == 0) return null;
        float closestDistance = float.MaxValue;
        SoccerGoal closestGoal = null;
        foreach (var goal in soccerGoals)
        {
            float distance = Vector3.Distance(gameObject.transform.position, goal.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestGoal = goal;
            }
        }
        return closestGoal;
    }
    public SoccerBall GetFurthestSoccerBall(GameObject gameObject)
    {
        if (soccerBalls.Count == 0) return null;
        float furthestDistance = float.MinValue;
        SoccerBall furthestBall = null;
        foreach (var ball in soccerBalls)
        {
            float distance = Vector3.Distance(gameObject.transform.position, ball.transform.position);
            if (distance > furthestDistance)
            {
                furthestDistance = distance;
                furthestBall = ball;
            }
        }
        return furthestBall;
    }

    public void KickBallFurthestFromPlayer()
    {
        SoccerBall furthestBall = GetFurthestSoccerBall(player.gameObject);
        if (furthestBall != null)
        {
            furthestBall.Kick();
            CameraManager.Instance.ActiveBallCamera(furthestBall.gameObject);
        }
    }

    public void ResetScene()
    {
        Debug.Log("Reset Scene "+ resetTime);
        UIManager.Instance.FateBG(resetTime, 1f, true,() =>
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        });
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    


}
