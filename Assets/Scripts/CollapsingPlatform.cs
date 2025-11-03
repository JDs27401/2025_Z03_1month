using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollapsingPlatform : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    [SerializeField] private float collapseDelay = 1.0f;
    [SerializeField] private float destroyDelay = 2.0f;

    private bool falling = false;

    [SerializeField] private Rigidbody2D rb;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (falling)
        {
            return;
        }

        if (collision.gameObject.CompareTag("Player"))
        {
            StartCoroutine(StartFall());
        }
    }
    private IEnumerator StartFall()
    {
        falling = true;

        float elapsed = 0f;

        yield return new WaitForSeconds(collapseDelay);

        rb.isKinematic = false;

        rb.bodyType = RigidbodyType2D.Dynamic;
        Destroy(gameObject, destroyDelay);
    }
}
