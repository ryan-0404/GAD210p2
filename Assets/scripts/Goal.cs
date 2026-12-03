using UnityEngine;

public class Goal : MonoBehaviour
{
    public int players = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (players == 2)
        {
            Debug.Log("YOU WIN");
            foreach (GameObject obj in GameObject.FindGameObjectsWithTag("bad"))
            {
                Destroy(obj);
            }


        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("player"))
        {
            players++;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("player"))
        {
            players--;
        }

    }
}
