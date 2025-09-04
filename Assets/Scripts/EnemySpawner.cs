using System;
using System.Numerics;
using UnityEngine;
using Quaternion = UnityEngine.Quaternion;
using Random = UnityEngine.Random;
using Vector2 = UnityEngine.Vector2;

public class EnemySpawner : MonoBehaviour
{

    public Rigidbody2D player;
    public EdgeCollider2D enemyEdge;
    public Rigidbody2D enemy;
    [SerializeField] private float _spawnTime = 1f;
    [SerializeField] private float _enemySpeed = .01f;
    
    private float _spawnCountdown;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {    
        SpawnEnemy(GetRandomPoint());
    }

    // Update is called once per frame
    void Update()
    {
        _spawnCountdown -= Time.deltaTime;

        if (_spawnCountdown <= 0f)
        {
            SpawnEnemy(GetRandomPoint());
            _spawnCountdown = _spawnTime;
        }
    }

    Vector2 GetRandomPoint()
    {
        Vector2[] colliderPoints = enemyEdge.points;
        float totalLength = 0f;
        for (int i = 0; i < colliderPoints.Length - 1; i++)
        {
            totalLength += Vector2.Distance(colliderPoints[i], colliderPoints[i + 1]);
        }
        float randomLength = Random.Range(0f, totalLength);
        float currentLength = 0f;
        Vector2 randomPoint = Vector2.zero;
        for (int i = 0; i < colliderPoints.Length - 1; i++)
        {
            float segmentLength = Vector2.Distance(colliderPoints[i], colliderPoints[i + 1]);
            if (currentLength + segmentLength >= randomLength)
            {
                // Point lies on this segment
                float t = (randomLength - currentLength) / segmentLength; // Interpolation factor
                randomPoint = Vector2.Lerp(colliderPoints[i], colliderPoints[i + 1], t);
                break;
            }
            currentLength += segmentLength;
        }

        return randomPoint;
    }
    
    void SpawnEnemy(Vector2 randomPoint)
    {
        Rigidbody2D spawnedEnemy = Instantiate(enemy, randomPoint, Quaternion.identity);
        Vector2 directionToPlayer = (player.position - spawnedEnemy.position).normalized;
        float angle = Mathf.Atan2(directionToPlayer.y, directionToPlayer.x) * Mathf.Rad2Deg;
        spawnedEnemy.transform.rotation = Quaternion.Euler(0, 0, angle);
        spawnedEnemy.linearVelocity = -Vector2.MoveTowards(spawnedEnemy.position, player.position.normalized, _enemySpeed * Time.deltaTime);
    }
}
