using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FishPorter : MonoBehaviour
{
    public string sceneToLoad;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player has walked into the object!");
            SceneManager.LoadScene(sceneToLoad);
        }
        else
        {
            Debug.Log("Another object collided: " + other.name);
        }
    }
}
