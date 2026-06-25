using System;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private GameObject _flag;
    [SerializeField] private BoxCollider2D _bc;
    [SerializeField] private bool _raised = false;

    public static event Action<Vector3> OnCheckpoint;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Checkpoint.OnCheckpoint += activate;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("New checkpoint");
            Debug.Log(transform.position);
            OnCheckpoint?.Invoke(transform.position);

            _bc.enabled = false;
            if(!_raised)
            {
                _flag.transform.Translate(Vector2.left * 50f * Time.deltaTime);
            _raised = true;
            }
        }
    }

    private void activate(Vector3 position)
    {
        Debug.Log("activate");
        if (position != transform.position)
        {
            _bc.enabled = true;
            if(_raised){
                _flag.transform.Translate(Vector2.right * 50f * Time.deltaTime);
                _raised = false;
            }
        }
    }
}
