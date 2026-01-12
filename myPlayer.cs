using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mankalah { 
public class hae5Player : Player
{
    public int timeLimit;
    Position position;

    int player1FirstPosition = 0;


    public hae5Player(Position pos, int maxTime)
        : base(pos, "SHrekiE", maxTime)
    {
        timeLimit = maxTime;
        position = pos;
        // checks the position of player and assigns values for less overall code lines
        if (position == Position.Bottom)
        {
            player1FirstPosition = 0;

        }
        else
        {
            player1FirstPosition = 7;

        }
    }

    public override int chooseMove(Board b)
    {
        Stopwatch timer = new Stopwatch();
        timer.Start();
        int count = 3;
        Result finalMove = new Result(player1FirstPosition, -1);

        while (timer.ElapsedMilliseconds < getTimePerMove())
        {

            finalMove = miniMax(b, count, int.MinValue, int.MaxValue);

            // the depth increases through each iteration
            count++;
        }
        timer.Stop();
        return finalMove.move;

    }


    public Result miniMax(Board b, int d, int alpha, int beta)
    {
        int bestMove = player1FirstPosition;
        int bestValue = 0;

        if (b.gameOver() || d == 0)
        {
            if (b.whoseMove() == Position.Top)
                return new Result(0, topEvaluate(b));
            return new Result(0, botEvaluate(b));
        }
        if (b.whoseMove() == Position.Bottom)
        {
            bestValue = int.MaxValue;

            //Checks if Alpha is better and then replaces it if it is
            for (int move = 0; move <= 5 && alpha < beta; move++)
            {
                if (b.legalMove(move))
                {
                    Board newBoard = new Board(b);
                    newBoard.makeMove(move, false);
                    Result value = miniMax(newBoard, d - 1, alpha, beta);

                    if (value.score < bestValue) // stores the best value and best move
                    {
                        bestMove = move;
                        bestValue = value.score;
                    }
                    // beta assignent, assigns the beta value if its the best (worst) value.
                    if (bestValue < beta)
                    {
                        beta = bestValue;
                    }
                }
            }
            return new Result(bestMove, bestValue);
        }

        else // if it is in Top position
        {
            bestValue = int.MinValue;
            for (int move = 7; move <= 12 && alpha < beta; move++)
            {
                if (b.legalMove(move))
                {
                    Board newBoard = new Board(b);
                    newBoard.makeMove(move, false);
                    Result value = miniMax(newBoard, d - 1, alpha, beta);

                    if (value.score > bestValue) // stores the best value and best move
                    {
                        bestValue = value.score;
                        bestMove = move;
                    }
                    // assigns the value to alpha if it is better. This gives alpha the best value it can be. 
                    if (bestValue > alpha)
                    {
                        alpha = bestValue;
                    }
                }
            }
        }
        return new Result(bestMove, bestValue);
    }




    public virtual int botEvaluate(Board b)
    {
        int score = b.stonesAt(13) - b.stonesAt(6);
        int finalHole = 0;
        int matchingHole = 0;
        for (int i = 0; i < 6; i++)
        {
            // checks the total stones on opponents side
            score -= b.stonesAt(i);

            // if the amount of stones gets you to the last hole
            if (b.stonesAt(i) == (13 - i))
            {
                score--;
            }
            // sets the last hole at a certain location as the current location plus the amount of stones
            finalHole = (i + b.stonesAt(i)) % 12;

            matchingHole = 12 - i;

            // if there is a stone on the other side of the board, then it adds it to the capture value.
            if (b.stonesAt(finalHole) == 0 && b.stonesAt(matchingHole) > 0 && finalHole < 13)
            {
                score--;
            }

        }
        return score;
    }
    public virtual int topEvaluate(Board b)
    {
        int score = b.stonesAt(13) - b.stonesAt(6);
        int finalHole = 0;
        int matchingHole = 0;


        // look at go agains
        for (int i = 7; i < 13; i++)
        {
            // Checks total stones for your side
            score += b.stonesAt(i);

            // checks the amount of stones gets you to the last hole
            if (b.stonesAt(i) == (13 - i))
            {
                score++;
            }
            // sets the last hole at a certain location as the current location plus the amount of stones
            finalHole = (i + b.stonesAt(i)) % 12;
            matchingHole = 12 - i;

            // if there is a stone on the other side of the board, then it adds it to the capture value.
            if (b.stonesAt(finalHole) == 0 && b.stonesAt(matchingHole) > 0 && finalHole < 13)
            {
                score++;
            }
        }

        return score;
    }


    public override string gloat()
    {
        return "JUST CHILL";
    }


    public override String getImage() { return "Shrekie.png"; }
}



public class Result
{
    public int move;
    public int score;
    public Result(int setMove, int setScore)
    {
        move = setMove;
        score = setScore;
    }

    public Result(Result r)
    {
        move = r.move;
        score = r.score;
    }

}

}



