using UnityEngine;

[CreateAssetMenu(fileName = "BotConfig", menuName = "Tanks/Bot Config")]
public class BotConfig : ScriptableObject
{
    [Header("Pathfinding")]
    public float moveSpeed = 5f;
    public float gridStep = 0.5f;
    public float nodeReachDistance = 0.15f;
    public float repathInterval = 0.35f;
    public int maxSearchIterations = 4000;
    public float attackDistance = 10f;
    public float bulletSpeed = 8f;

    [Header("Collision")]
    public Vector2 walkCheckSize = new Vector2(1.15f, 1.15f);

    [Header("Target")]
    public float chaseDistance = 50f;

    [Header("Shooting")]
    public float shootCooldown = 0.7f;
    public float shootDistance = 12f;
    public float alignTolerance = 0.28f;
}