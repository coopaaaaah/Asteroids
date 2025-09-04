using TMPro;
using UnityEngine;

public class LogicManager : MonoBehaviour
{
    public Rigidbody2D bullet;
    
    private int _score = 0;
    [SerializeField] private int clipSize = 6;
    private int _bulletsFired = 0;
    
    public void FireBullet(Vector2 position)
    {
        if (_bulletsFired < clipSize)
        {
            Instantiate(bullet, position, Quaternion.identity);
            SetBulletsFired(1);
        }
    }

    public void SetBulletsFired(int amount)
    {
        _bulletsFired += amount;
    }
    

    public void SetScore(int score)
    {
        _score += score;
    }

}
