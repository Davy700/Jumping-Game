using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LogicScript : MonoBehaviour
{
  public int playerScore;
  public Text scoreText;
  public GameObject gameOverScreen;
  public bool isAlive = true;

  [ContextMenu("AddScore")]
  public void addScore(int scoreToAdd)
  {
    playerScore += scoreToAdd;
    scoreText.text = playerScore.ToString();
  }

  public void restartGame()
  {
    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    isAlive = true;
  } 
  public void gameOver()
  {
    gameOverScreen.SetActive(true);
    isAlive = false;
    
  }

}
