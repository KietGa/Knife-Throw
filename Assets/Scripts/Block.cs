using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Block : MonoBehaviour
{
    [SerializeField] private float speed = 1f;
    private bool isTrigger;
    private bool isMove;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        gameObject.name = GetInstanceID().ToString();
    }

    private void Update()
    {
        if (isTrigger) return;
        if (!isMove) return;

        rb.velocity = Vector3.up * speed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.GetComponent<Block>())
        {
            OnCircle(null);
            GetComponent<Collider2D>().enabled = false;
            GetComponent<Rigidbody2D>().gravityScale = 1f;
            collision.collider.GetComponent<Collider2D>().enabled = false;
            collision.collider.GetComponent<Rigidbody2D>().gravityScale = 1f;
            collision.collider.transform.SetParent(null);
            GameManager.GMInstance.LoseGame();
        }
    }

    public void OnCircle(Transform parent)
    {
        rb.velocity = Vector3.zero;
        isTrigger = true;
        transform.SetParent(parent);
    }

    public void Trigger()
    {
        if (!isMove)
        {
            GameManager.GMInstance.ReduceNumber();
            isMove = true;
        }
    }
}
