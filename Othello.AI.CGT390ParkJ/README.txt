###Intro

This project is to show the use of negamax algorithm with alpha beta pruning within the game of othello.
Since I did not know much about othello, I had to learn how to win the game and how to implement negamax and alpha beta pruning.
I looked up on how to win the game and found that there are many important strategies and I decided to focus on some of them.

###Included Strategies
1. Priortizing corners
2. Avoid taking x-squares and c-squares(connected to corners)
3. Control Mobility(limit opponent's possible movements)
4. Number of colored side at the end

###Included Algorithms & codes
1. Negamax with alpha beta pruning (looked for psuedocode to understand how to implement it into c# in the project)
2. Heuristic function that evaluates the board state and gives an ideal move
3. Base code provided for the game othello (went through othello. engine and othello.contract :gamelogic, board, random1)

###How it works
1. Request from Engine: Othello.Engine will call IOthelloAI 
2. The OthelloAI will call GetMoveAsync(asks AI to place its stone) and will call OthelloNegaMax with alpha beta pruning(cut off clear branches) for every single move
3. OthelloNegaMax will think 5 possible moves(SetPredictionDepth) and use the FindBest function to evaluate the board state
4. OthelloNegaMax will use TestBoard to test the future movements(simulation) and use Find best to evaluate the best move by calculating 3 options 
5. Evaluation includes 3 points: positioning, mobility, stone count
6. Considering all 3 points, FindBest calculates a final heuristic score and returns it to the OthelloNegaMax function.
7. OthelloNegaMax uses these scores, negating them at each level (since the opponent's best move is the AI's worst). Alpha-Beta pruning ensures only the most promising paths are fully explored.
8. Once all initial moves are evaluated, GetMoveAsync identifies the move that yielded the highest overall score.
9. The AI returns the coordinates of this highest-scoring move to the Engine, which then executes the move on the actual game board.

