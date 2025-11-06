using System.Collections;
using System.Collections.Generic;
using Player;
using UnityEngine;

public class Chest : MonoBehaviour
{
    private Animator _animator;
    [SerializeField] private PlayerConfig _playerConfig;

    [SerializeField] private GameObject diamondPrefab;
    [SerializeField] private GameObject healthPotionPrefab;

    [SerializeField] private Transform lootSpawnPoint;
    private float dropForce = 3f;
    private float dropDelay = 0.5f;

    private bool hasDroppedLoot = false;

    void Start()
    {
        _animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && _playerConfig.possessesKey)
        {
            _animator.SetBool("shouldBeOpened", true);
            if (!hasDroppedLoot)
            {
                hasDroppedLoot = true;
                StartCoroutine(DropLoot());
            }
        }
    }

    private IEnumerator DropLoot()
    {
        yield return new WaitForSeconds(dropDelay);
        
        if(diamondPrefab != null)
            Spawn(diamondPrefab, new Vector2(-1f, 1f));
        
        if(healthPotionPrefab != null)
            Spawn(healthPotionPrefab, new Vector2(1f, 1f));
    }

    private void Spawn(GameObject lootPrefab, Vector2 direction)
    {
        GameObject loot = Instantiate(lootPrefab, lootSpawnPoint.position, Quaternion.identity);
        Rigidbody2D lootRb = loot.GetComponent<Rigidbody2D>();

        if (lootRb != null)
            lootRb.AddForce(direction.normalized * dropForce, ForceMode2D.Impulse);
    }
}
