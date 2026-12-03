using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    private Vector2 direction;

    public Rigidbody2D rb;
    public float speed = 5f;

    public GameObject earthWalls;
    public GameObject terraWalls;

    public bool earthSide = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Flip();
           rb = GetComponent<Rigidbody2D>();

    }

    // Update is called once per frame
    void Update()
    {
        Flip();

        if (Keyboard.current.fKey.wasPressedThisFrame)
        { Debug.Log("test");
            earthSide = !earthSide;
        }

        direction = Vector2.zero;

        if (Keyboard.current.wKey.isPressed)
        {
            direction.y += 1f;
        }

        if (Keyboard.current.sKey.isPressed)
        {
            direction.y -= 1f;
        }

        if (Keyboard.current.aKey.isPressed)
        {
            direction.x -= 1f;
        }

        if (Keyboard.current.dKey.isPressed)
        {
            direction.x += 1f;
        }

        direction = direction.normalized;
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = direction * speed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("bad") && gameObject.CompareTag("player"))
        {
                foreach(GameObject obj in GameObject.FindGameObjectsWithTag("player"))
            { Destroy(obj);}
            
        }
    }

    public void Flip()
    {
        if (earthSide == true)
        {
            earthWalls.SetActive(true);
            terraWalls.SetActive(false);
        }

        else if (earthSide == false)
        {
            terraWalls.SetActive(true);
            earthWalls.SetActive(false );
        }
    }

}
