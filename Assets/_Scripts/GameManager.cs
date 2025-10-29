using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public Button[] cells;
    public TMP_Text resultText;
    public TMP_Text scoreText;
    public Button playAgainButton;

    private string[] board;
    private bool playerTurn = true;
    private bool gameOver = false;

    private int wins, losses, ties;

    public SoundManager sm;

    void Start()
    {
        //Load scores
        wins = PlayerPrefs.GetInt("Wins", 0);
        losses = PlayerPrefs.GetInt("Losses", 0);
        ties = PlayerPrefs.GetInt("Ties", 0);
        UpdateScoreUI();

        //Initialize
        board = new string[9];
        playAgainButton.onClick.AddListener(RestartGame);

        for (int i = 0; i < cells.Length; i++)
        {
            int index = i;
            cells[i].onClick.AddListener(() => OnCellClicked(index));
        }

        RestartGame();
    }

    void OnCellClicked(int index)
    {
        if (!playerTurn || gameOver || board[index] != "") return;

        sm.CreateSound(sm.playerSelect);

        board[index] = "X";
        cells[index].GetComponentInChildren<TMP_Text>().text = "X";

        if (CheckWinner(board, "X"))
        {
            wins++;
            PlayerPrefs.SetInt("Wins", wins);
            PlayerPrefs.Save();

            EndGame("You Win!");
        }
        else if (IsBoardFull(board))
        {
            sm.CreateSound(sm.tie);

            ties++;
            PlayerPrefs.SetInt("Ties", ties);
            PlayerPrefs.Save();

            EndGame("Tie!");
        }
        else
        {
            if (!gameOver)
            {
                playerTurn = false;
                Invoke(nameof(AIMove), 0.5f);
            }
        }
    }

    void AIMove()
    {
        if (gameOver) return;

        int bestMove = GetBestMove(board);
        board[bestMove] = "O";
        cells[bestMove].GetComponentInChildren<TMP_Text>().text = "O";

        sm.CreateSound(sm.aiSelect);

        if (CheckWinner(board, "O"))
        {
            sm.CreateSound(sm.lose);

            losses++;
            PlayerPrefs.SetInt("Losses", losses);
            PlayerPrefs.Save();

            EndGame("You Lose!");
        }
        else if (IsBoardFull(board))
        {
            sm.CreateSound(sm.tie);

            ties++;
            PlayerPrefs.SetInt("Ties", ties);
            PlayerPrefs.Save();

            EndGame("Tie!");
        }
        else
        {
            playerTurn = true;
        }
    }

    void EndGame(string message)
    {
        gameOver = true;
        CancelInvoke(nameof(AIMove));
        resultText.text = message;
        UpdateScoreUI();
        playAgainButton.gameObject.SetActive(true);
        PlayerPrefs.Save();
    }

    void UpdateScoreUI()
    {
        scoreText.text = $"Wins: {wins} | Losses: {losses} | Ties: {ties}";
    }

    void RestartGame()
    {
        sm.CreateSound(sm.menuButton);

        for (int i = 0; i < board.Length; i++)
        {
            board[i] = "";
            cells[i].GetComponentInChildren<TMP_Text>().text = "";
        }
        playAgainButton.gameObject.SetActive(false);
        resultText.text = "";
        playerTurn = true;
        gameOver = false;
    }

    bool IsBoardFull(string[] b)
    {
        foreach (var c in b)
            if (c == "") return false;
        return true;
    }

    bool CheckWinner(string[] b, string player)
    {
        int[,] wins = new int[,]
        {
            {0,1,2}, {3,4,5}, {6,7,8}, //Rows
            {0,3,6}, {1,4,7}, {2,5,8}, //Cols
            {0,4,8}, {2,4,6}           //Diagonals
        };

        for (int i = 0; i < wins.GetLength(0); i++)
        {
            if (b[wins[i, 0]] == player && b[wins[i, 1]] == player && b[wins[i, 2]] == player)
                return true;
        }
        return false;
    }

    ///<summary>
    ///Determines the best possible move for the AI ("O") by simulating
    ///every available move and evaluating its outcome using the minimax algorithm.
    /// 
    ///It returns the index (0–8) of the cell where the AI should play.
    /// 
    ///Logic overview:
    /// 1. Loop through all 9 cells.
    /// 2. For each empty cell, temporarily place an "O".
    /// 3. Run the minimax algorithm to evaluate how good that move is.
    /// 4. Undo the move (restore the empty state).
    /// 5. Keep track of the move with the highest score that’s the AI’s choice.
    ///</summary>
    int GetBestMove(string[] newBoard)
    {
        //Start by assuming the AI has the lowest possible score.
        //We'll update this as we find better moves.
        int bestScore = int.MinValue;

        //Variable to remember which move (cell index) gives that best score.
        int move = -1;

        //Loop through all 9 cells on the board.
        for (int i = 0; i < 9; i++)
        {
            //Check if the cell is currently empty (available for play).
            if (newBoard[i] == "")
            {
                //Simulate the AI making a move in this cell.
                newBoard[i] = "O";

                //Evaluate how good this move is by calling the minimax algorithm.
                //We pass 'false' because the next simulated turn will be the player's.
                int score = Minimax(newBoard, false);

                //Undo the move (backtrack) to restore the original board state.
                //This is crucial, because we need to test other moves afterward.
                newBoard[i] = "";

                //If this move’s score is *better* than the best found so far,
                //record it as the new best move.
                if (score > bestScore)
                {
                    bestScore = score; //Update best possible score.
                    move = i;          //Remember which cell produced it.
                }
            }
        }

        //After testing all empty cells, return the index of the move
        //that produced the highest minimax score — i.e., the optimal move.
        return move;
    }

    ///<summary>
    ///Recursively evaluates all possible future game states to determine
    ///the best move for the AI ("O") using the minimax algorithm.
    /// 
    ///The function returns:
    /// +1 if the AI ("O") can force a win
    /// -1 if the player ("X") can force a win
    ///  0 if the result will inevitably be a tie
    /// 
    ///"isMaximizing" controls whose turn it is in the recursive simulation:
    ///  -true  AI's turn (trying to maximize its score)
    ///  -false Player's turn (trying to minimize the AI's score)
    ///</summary>
    int Minimax(string[] newBoard, bool isMaximizing)
    {
        //Base cases
        //If AI ("O") has already won in this simulated board state,
        //return +1, meaning this is a favorable outcome for the AI.
        if (CheckWinner(newBoard, "O")) return 1;

        //If the player ("X") has already won,
        //return -1, meaning this is a bad outcome for the AI.
        if (CheckWinner(newBoard, "X")) return -1;

        //If there are no empty spaces left and no winner,
        //it's a draw return 0 as a neutral result.
        if (IsBoardFull(newBoard)) return 0;


        //Recursive case
        //The algorithm explores all possible moves from this state.
        //Depending on whose turn it is, we either try to maximize
        //(AI's perspective) or minimize (player's perspective) the score.
        if (isMaximizing)
        {
            //AI's turn — wants to get the HIGHEST possible score.
            int bestScore = int.MinValue; //Start with lowest possible score.

            //Loop through all 9 positions on the board.
            for (int i = 0; i < 9; i++)
            {
                //Check if the cell is empty (valid move).
                if (newBoard[i] == "")
                {
                    //Simulate placing "O" (AI move) in this cell.
                    newBoard[i] = "O";

                    //Recursively call Minimax assuming the next turn is the player’s.
                    int score = Minimax(newBoard, false);

                    //Undo the move (backtrack) to restore board state
                    //before trying the next possible move.
                    newBoard[i] = "";

                    //Keep track of the *best* score the AI can achieve
                    //by choosing the maximum score found so far.
                    bestScore = Mathf.Max(score, bestScore);
                }
            }

            //Return the maximum score found — the best the AI can do.
            return bestScore;
        }
        else
        {
            //Player's turn the player tries to MINIMIZE the AI's chances.
            int bestScore = int.MaxValue; //Start with highest possible score.

            for (int i = 0; i < 9; i++)
            {
                //Check if the cell is empty (valid move).
                if (newBoard[i] == "")
                {
                    //Simulate placing "X" (Player move) in this cell.
                    newBoard[i] = "X";

                    //Recursively call Minimax assuming the next turn is the AI’s.
                    int score = Minimax(newBoard, true);

                    //Undo the move (backtrack).
                    newBoard[i] = "";

                    //Keep track of the worst score for the AI that the player can force
                    //by choosing the minimum score found so far.
                    bestScore = Mathf.Min(score, bestScore);
                }
            }

            //Return the minimum score found the best the player can do.
            return bestScore;
        }
    }

}
