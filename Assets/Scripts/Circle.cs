using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Circle : MonoBehaviour
{
    private SpriteRenderer sr;
    [SerializeField] private Sprite[] spriteList;
    [SerializeField] private float speed = 10f;
    [SerializeField] private int health = 3;
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private float switchSideTime;
    [SerializeField] private float switchRate;
    [SerializeField] private int direction;
    private float timeCounter;

    private void Update()
    {
        timeCounter += Time.deltaTime;
        transform.Rotate(Vector3.forward * speed * direction * Time.deltaTime);

        if (timeCounter > switchSideTime)
        {
            timeCounter = 0;
            if (Random.value < switchRate)
            {
                direction = -direction;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Block>())
        {
            health--;

            if (health <= 0) 
            {
                collision.GetComponent<Block>().OnCircle(null);
                collision.GetComponent<Rigidbody2D>().gravityScale = 2f;

                foreach (Transform block in transform) 
                {
                    block.GetComponent<Rigidbody2D>().gravityScale = 2f;
                }

                GameManager.GMInstance.isDelay = true;
                transform.DetachChildren();
                StopAllCoroutines();
                GameManager.GMInstance.NextLevel();
                Destroy(gameObject);
            }
            else
            {
                if (health <= maxHealth * 1 / 4)
                {
                    sr.sprite = spriteList[3];
                }
                else if (health <= maxHealth / 2)
                {
                    sr.sprite = spriteList[2];
                }
                else if (health <= maxHealth * 3 / 4)
                {
                    sr.sprite = spriteList[1];
                }
                else
                {
                    sr.sprite = spriteList[0];
                }

                collision.GetComponent<Block>().OnCircle(transform);
            }
        }
    }

    public void Init(float speed, int health, float size, float switchSideTime, float switchRate)
    {
        sr = GetComponent<SpriteRenderer>();
        this.speed = speed;
        this.maxHealth = health;
        this.health = maxHealth;
        transform.localScale = Vector3.one * size;
        direction = Random.value > 0.5 ? 1 : -1;
        this.switchSideTime = switchSideTime;
        this.switchRate = switchRate;
    }
}
