using System.Collections;
using System.Collections.Generic;
using Player;
using UnityEngine;

public class Chest : MonoBehaviour
{
    private Animator _animator;
    [SerializeField] private PlayerConfig _playerConfig;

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
        }
    }
}
