using UnityEngine;

public class BallColllition : MonoBehaviour
{
  void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("block"))
        {
            Destroy(collision.gameObject);
        }
    }
}
