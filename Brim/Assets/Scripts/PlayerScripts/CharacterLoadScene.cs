using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class CharacterLoadScene : MonoBehaviour
{
    public bool collided = false;
    public LoadScenes loadScenes;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Transition") && !collided)
        {
            GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
            string collisionName = collision.name;
            Rigidbody2D playerRigid = GetComponent<Rigidbody2D>();
            collided = true;
            string unloadScene = "UnloadScene";
            loadScenes.StartCoroutine(unloadScene, collisionName);
        }
    }
    public IEnumerator UnCollide()
    {
        yield return null;
        collided = false;
    }
}
