using System;
using System.Collections;
using System.Collections.Generic;
using Player;
using UnityEngine;

public class PlayerPoints : MonoBehaviour
{
    [SerializeField] private PlayerConfig _playerConfig;
    [SerializeField] private CoinConfig _coinConfig;
    // [SerializeField] private int _points;
    
    // private void Awake()
    // {
    //     _points = _playerConfig.points;
    // }

    public void Awake()
    {
        _playerConfig.points = 0;
        _playerConfig.collectedCoins = 0;
    }

    public void addPoints(int points)
    {
        _playerConfig.points += points;
    }

    public void addCollectedCoin()
    {
        _playerConfig.collectedCoins++;
    }
}
