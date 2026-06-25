using System;
using UnityEngine;

public class Damage : MonoBehaviour
{
    
    public static event Action onPlayerKill;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("kill player");
            onPlayerKill?.Invoke();
        }
    }
}
