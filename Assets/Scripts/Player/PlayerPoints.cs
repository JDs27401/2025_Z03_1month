using System;
using System.Collections;
using System.Collections.Generic;
using Player;
using UnityEngine;

public class PlayerPoints : MonoBehaviour
{
    [SerializeField] private PlayerConfig _playerConfig;
    // [SerializeField] private int _points;

    

    // public void Awake()
    // {
    //     _playerConfig.points = 0;
    //     _playerConfig.collectedCoins = 0;
    // }

    public void OnApplicationQuit()
    {
        _playerConfig.points = 0;
        _playerConfig.possessesKey = false;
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

    public void addKey()
    {
        _playerConfig.possessesKey = true;
    }
}
