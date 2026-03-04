using System.Buffers;
using UnityEngine;

public class Session1 : MonoBehaviour
{
    public int playerLives = 3;
    public float movespeed = 5.5f;
    public bool isGameOver = false;
    public string playerName = "ThePerk";
    public char grade = 'A';
    public Vector3 spawnPoint = new Vector3(0.0f, 1.0f, 0.0f);

    private int score = 0; 
    private const float gravity = -9.81f;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Number of lives: " + playerLives);
        playerLives = playerLives + 2;
        playerLives += 2;
        playerLives++;
        Debug.Log("New Number of lives: " + playerLives);

        Debug.Log(playerName);
        playerName = playerName.ToUpper();
        Debug.Log(playerName);

        Vector3 postionA = new Vector3(2.0f, 0.0f, -3.0f);
        Vector3 postionB = new Vector3(-1.0f, -1.5f, 4.0f);

        Vector3 midpoint = (postionA + postionB) / 2.0f;
        Debug.Log("postionA: " + postionA + ", postionB: " + postionB);
        Debug.Log("midpoint: " + midpoint);
    }

    // Update is called once per frame
    void Update()
    {
     
    }
}
