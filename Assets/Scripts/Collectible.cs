using System;
using UnityEngine;

public class Collectible : MonoBehaviour
{
    [SerializeField] private Player player;
    [SerializeField] private CollectibleSO scriptableObject;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void Interact()
    {
        player.score += scriptableObject.getScoreValue();
    }
}
