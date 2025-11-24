///////CHANGE HISTORY////////////////////////////////////
/// Name      Date        Description
/// afarah24  2/14/25     Established basic Tic-Tac-Toe structure.
/// Zeso      2/15/25     Integrated functionality in grid buttons.
/// afarah24  2/16/25     Developed user input and management.
/// Zeso      2/17/25     Programmed responses, checked win conditions.
/// afarah24  2/18/25     Added computer moves and randomness.
/// Zeso      2/19/25     Expanded interface, added display fields.
/// afarah24  2/20/25     Built score tracking for players.
/// Zeso      2/21/25     Updated UI to show scores.
/// afarah24  2/22/25     Finalized logic, scoring, and resetting.
/// Zeso      2/22/25     Optimized reset feature, and improved tracking.


using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Cs1tic
{
    public partial class Form1 : Form
    {
        private Label statusLabel;
        private List<Button> gameButtons;
        private string currentPlayer;
        private bool gameOver;
        private string playerX;
        private string playerO;

        public Form1()
        {
            InitializeComponent();
            // Initialize the game buttons list and assign the click event to each button.
            gameButtons = new List<Button> { BTN1, BTN2, BTN3, BTN4, BTN5, BTN6, BTN7, BTN8, BTN9 };
            foreach (Button btn in gameButtons)
            {
                btn.Click += btn_Click;
            }
        }

        // Starts a new game, initializes the board, and randomly selects the starting player.
        private void startBtn_Click(object sender, EventArgs e)
        {
            statusLabel.Text = "Start Game!";
            ResetBoard();

            // Determine randomly who starts the game (0 for Player, 1 for Computer)
            Random random = new Random();
            int choice = random.Next(2);

            if (choice == 0)
            {
                playerX = "Player 1 (X)";
                playerO = "Computer (O)";
                currentPlayer = playerX;
                statusLabel.Text = $"{currentPlayer} starts!";
            }
            else
            {
                playerX = "Computer (X)";
                playerO = "Player 1 (O)";
                currentPlayer = playerX;
                statusLabel.Text = $"{currentPlayer} starts!";
                MakeComputerMove();
            }

            gameOver = false;
            foreach (Button btn in gameButtons)
            {
                btn.Enabled = true;
            }
            startBtn.Enabled = false; // Disable the start button to prevent restarting the game mid-way.
        }

        // Handles player moves, checks for a winner, and switches turns.
        private void btn_Click(object sender, EventArgs e)
        {
            Button clickedButton = sender as Button;

            if (clickedButton != null && !gameOver && string.IsNullOrEmpty(clickedButton.Text))
            {
                clickedButton.Text = currentPlayer;
                CheckForWinner();

                if (!gameOver)
                {
                    // Switch the current player and update the status label.
                    currentPlayer = currentPlayer == playerX ? playerO : playerX;
                    statusLabel.Text = $"{currentPlayer}'s Turn";
                    if (currentPlayer.Contains("Computer"))
                    {
                        MakeComputerMove();
                    }
                }
            }
        }

        // Computes a move for the computer with a simulated delay.
        private void MakeComputerMove()
        {
            Timer timer = new Timer();
            timer.Interval = 500; // Simulate a brief thinking period for the computer
            timer.Tick += (sender, e) =>
            {
                timer.Stop();
                Random rand = new Random();
                int index;
                do
                {
                    index = rand.Next(gameButtons.Count);
                } while (!string.IsNullOrEmpty(gameButtons[index].Text));

                gameButtons[index].Text = currentPlayer;
                CheckForWinner();

                if (!gameOver)
                {
                    currentPlayer = currentPlayer == playerX ? playerO : playerX;
                    statusLabel.Text = "Player's Turn";
                }
            };
            timer.Start();
        }

        // Checks all possible combinations for a win or tie and updates the game status.
        private void CheckForWinner()
        {
            int[,] winningCombinations = {
                { 0, 1, 2 }, { 3, 4, 5 }, { 6, 7, 8 },
                { 0, 3, 6 }, { 1, 4, 7 }, { 2, 5, 8 },
                { 0, 4, 8 }, { 2, 4, 6 }
            };

            for (int i = 0; i < 8; i++)
            {
                int a = winningCombinations[i, 0], b = winningCombinations[i, 1], c = winningCombinations[i, 2];
                if (!string.IsNullOrEmpty(gameButtons[a].Text) && gameButtons[a].Text == gameButtons[b].Text && gameButtons[b].Text == gameButtons[c].Text)
                {
                    gameOver = true;
                    statusLabel.Text = $"{gameButtons[a].Text} Wins!";
                    DisableButtons();
                    return;
                }
            }

            if (gameButtons.All(btn => !string.IsNullOrEmpty(btn.Text)))
            {
                gameOver = true;
                statusLabel.Text = "It's a Tie!";
                DisableButtons();
            }
        }

        // Disables all game buttons to prevent further interaction and enables the start button for a new game.
        private void DisableButtons()
        {
            foreach (Button btn in gameButtons)
            {
                btn.Enabled = false;
            }
            startBtn.Enabled = true;
        }

        // Resets the game board for a new game.
        private void ResetBoard()
        {
            foreach (Button btn in gameButtons)
            {
                btn.Text = "";
                btn.Enabled = true;
            }
        }

        // Ends the current game and updates the game status.
        private void endBtn_Click(object sender, EventArgs e)
        {
            gameOver = true;
            statusLabel.Text = "Game Over!";
            DisableButtons();
            startBtn.Enabled = true;
        }
    }
}
