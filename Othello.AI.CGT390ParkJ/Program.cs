using Othello.Contract;
using Othello.Engine;

namespace Othello.AI.CGT390ParkJ;

public class ParkjAI : IOthelloAI
{
    public string Name => "ParkJ AI";

    //found that c# doesn't have built-in NegInfinity /PosInfinity  for int, it needed to be defined manually. I set NegInfinity  to int.MinValue + 1 to avoid potential overflow issues when negating it in
    private const int MinusInfinity = int.MinValue + 1;
    private const int PsoitiveInfinity = int.MaxValue;
    private const int SetPredictionDepth = 5; //how many moves ahead the ai will look into

    // The GetMoveAsync method is the main entry point for the AI to determine its move. It uses the NegaMax algorithm with alpha-beta pruning to evaluate potential moves and select the best one based on a heuristic evaluation of the board state.
    public async Task<Move?> GetMoveAsync(BoardState board, DiscColor color, CancellationToken ct)
    {
        Move? actualMove = await Task.Run(() =>
        {
            var validMoves = GetValidMoves(board, color); 
            if (validMoves.Count == 0) return null; //if no valid moves, return null --> pass turn

            Move? bestMove = null; // enable bestMove as null to handle cases where no valid moves are found, though we check for that above.
            int bestScore = MinusInfinity; //value := −∞ ,
            int alpha = MinusInfinity; //preset alpha - my best
            int beta = PsoitiveInfinity;//preset beta - opponent worst
            foreach (var move in validMoves)// test each valid move to find the best using negamax + alpha beta pruning
            {
                //the score is negated because we are switching perspectives to the opponent's move. The alpha and beta values are also negated and swapped to maintain the correct bounds for pruning in the NegaMax algorithm.
                int score = -OthelloNegaMax(TestBoard(board, move, color), SetPredictionDepth, -beta, -alpha, Opponent(color)); //test the move on a seperate board to predict possible outcomes 

                if (score > bestScore) //update bestscore and bestmove for each move
                {
                    bestScore = score;
                    bestMove = move;
                }
                alpha = Math.Max(alpha, score); //update alpha for pruning
            }

            return bestMove;
        });

        return actualMove;
    }
    
    
    private int OthelloNegaMax(BoardState board, int depth, int alpha, int beta, DiscColor color) //Negamax with AB pruning with negamax(rootNode, depth, −∞, +∞, 1) structure
    {
        int bestScore = MinusInfinity; //start best score to negative infinity for the current player
        var validMove = GetValidMoves(board, color); //get possible moves for the current player


        if (depth == 0 || (validMove.Count == 0 && GetValidMoves(board, Opponent(color)).Count == 0)) //when depth reaches 0 or BOTH ais have no valid moves
        {
            return FindBest(board, color); //evaluate the board state from the perspective of the current player and return the score.
        } 


        if (validMove.Count == 0) //if the current has no moves to make
        {
            return -OthelloNegaMax(board, depth - 1, -beta, -alpha, Opponent(color)); //turn is passed to the opponent
        }

        foreach (var move in validMove)  //keep calling negamax for each valid move to test the boardstate after placing the new piece (child in childNode)
        {
            int score = -OthelloNegaMax(TestBoard(board, move, color), depth - 1, -beta, -alpha, Opponent(color)); //same as one in GetMoveAsyne taht it is testing the move on a seperate board

            if (score > bestScore) //set best score for the my ai so that the ai will choose the best move for itself
            {
                bestScore = score; 
            }

            alpha = Math.Max(alpha, score); //update alpha for pruning

            if (alpha >= beta) //stop searching this branch since the opponent will have a better option so no need to further explore this branch
            {
                break; //prunning beta cutoff
            }
        }

        return bestScore;
    }
    private int FindBest(BoardState board, DiscColor color) //look at the current board state to determine the situation of the game and return a score to help the ai to choose what move will be the best move to win
    {
        int[,] weights = {
        { 100, -10,  10,   5,   5,  10, -10, 100 },
        { -10, -50,  -2,  -2,  -2,  -2, -50, -10 },
        {  10,  -2,   5,   1,   1,   5,  -2,  10 },
        {   5,  -2,   1,   0,   0,   1,  -2,   5 }, // 4 centers are taken in the beginning, no need weight
        {   5,  -2,   1,   0,   0,   1,  -2,   5 },
        {  10,  -2,   5,   1,   1,   5,  -2,  10 },
        { -10, -50,  -2,  -2,  -2,  -2, -50, -10 },
        { 100, -10,  10,   5,   5,  10, -10, 100 }
        };

        int idealSpot = 0;
        int MyAI = 0; 
        int EnemyAI = 0;

        for (int r = 0; r < 8; r++)  //scanning the board 
            for (int c = 0; c < 8; c++)
            {
                if (board.Grid[r, c] == color)
                {
                    MyAI++;
                    idealSpot += weights[r, c];  //calculate the weight of the position: my ai
                }
                else if (board.Grid[r, c] == Opponent(color))
                {
                    EnemyAI++;
                    idealSpot -= weights[r, c]; //calculate the weight of the position: opponent ai
                }
            }
        int stoneDiff = MyAI - EnemyAI; //the difference in the number of pieces on the board between the AI and the opponent.

        var myMoves = GetValidMoves(board, color); //number of valid moves for the ai to show the possible outcomes and chances for the my ai to win
        var enemyMoves = GetValidMoves(board, Opponent(color)); //number of valid moves for the opponent to test its chances of winning and outcomes 
        int mobility = myMoves.Count - enemyMoves.Count; 

        return idealSpot + stoneDiff + mobility*5; // tried 2,5,10 and 5 seems ideal
    }


    private BoardState TestBoard(BoardState board, Move move, DiscColor color) // copy of og board to test out different moves before using it for real
    {
        var testBoard = board.Clone(); // copied the board to test different moves without touching actual board
        GameLogic.ApplyMove(testBoard, move, color); // uses engine's applymove for flipping
        return testBoard;
    }


    private List<Move> GetValidMoves(BoardState board, DiscColor color) 
    {
        var moves = new List<Move>();
        for (int r = 0; r < 8; r++)
        {
            for (int c = 0; c < 8; c++)
            {
                if (IsValidMove(board, new Move(r, c), color))
                {
                    moves.Add(new Move(r, c));
                }
            }
        }
        return moves;
    }


    private bool IsValidMove(BoardState board, Move move, DiscColor color) 
    {
        if (board.Grid[move.Row, move.Column] != DiscColor.None) return false;

        int[] dr = { -1, -1, -1, 0, 0, 1, 1, 1 };
        int[] dc = { -1, 0, 1, -1, 1, -1, 0, 1 };
        DiscColor opp = Opponent(color);

        for (int i = 0; i < 8; i++)
        {
            int r = move.Row + dr[i];
            int c = move.Column + dc[i]; 
            int count = 0;

            while (r >= 0 && r < 8 && c >= 0 && c < 8 && board.Grid[r, c] == opp)
            { 
                r += dr[i]; 
                c += dc[i]; 
                count++; 
            }

            if (r >= 0 && r < 8 && c >= 0 && c < 8 && board.Grid[r, c] == color && count > 0)
            {
                return true;
            } 
        }
        return false;
    }

    private DiscColor Opponent(DiscColor color) =>
        color == DiscColor.Black ? DiscColor.White : DiscColor.Black;
}