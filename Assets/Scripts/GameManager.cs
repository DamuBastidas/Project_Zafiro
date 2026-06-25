using UnityEngine;
using System;

public class GameManager : MonoBehaviour
{

    
    [SerializeField] private Vector3 pos;
    [SerializeField] private Player _player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pos = _player.transform.position;
        Checkpoint.OnCheckpoint += newCheckpoint;
        Damage.onPlayerKill += respawn;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void newCheckpoint(Vector3 position)
    {
        pos = position;
    }

    private void respawn()
    {
        _player.transform.position = pos;
    }
}
