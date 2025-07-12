using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public GameObject bulletPrefab;
    public Transform firePoint;
    public AudioClip shoot;

    void Update()
    {
        float move = Input.GetAxis("Horizontal") * speed * Time.deltaTime;

        
        transform.position += new Vector3(move, 0f, 0f);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
            AudioSource.PlayClipAtPoint(shoot, transform.position);
        }
    }
}
