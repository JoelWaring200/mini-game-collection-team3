using UnityEngine;

namespace MiniGameCollection.Games2026.Team03
{
    public class ZoneScoring : MiniGameBehaviour
    {
        [SerializeField] private GameObject player1WinScreen;
        [SerializeField] private GameObject player2WinScreen;

        private bool gameOver = false;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (gameOver)
                return;

            Object cube = other.GetComponent<Object>();

            if (cube == null)
                return;

            if (cube.PlayerID == PlayerID.Player1 &&
                cube.Player1Holding == false)
            {
                gameOver = true;

                player1WinScreen.SetActive(true);

                Debug.Log("PLAYER 1 WINS!");

                Time.timeScale = 0f;
            }

            if (cube.PlayerID == PlayerID.Player2 &&
                cube.Player2Holding == false)
            {
                gameOver = true;

                player2WinScreen.SetActive(true);

                Debug.Log("PLAYER 2 WINS!");

                Time.timeScale = 0f;
            }
        }
    }
}