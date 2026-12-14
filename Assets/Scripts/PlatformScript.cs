using System.Collections;
using UnityEngine;

public class PlatformScript : MonoBehaviour
{

    [SerializeField] private float seconds;
    [SerializeField] private float speed;
    [SerializeField] private float direction;
    [SerializeField] private Vector3 movementVector;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //StartCoroutine(nameof(turn));
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += movementVector * speed * Time.deltaTime;
    }

    /*IEnumerator turn()
    {
        //Cambiará el sentido del movimiento
        yield return WaitForSeconds(seconds);
        direction *= -1;
        StartCoroutine(nameof(turn));
    }
    */
}
