using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using static System.Formats.Asn1.AsnWriter;

namespace Mankalah
{

    public abstract class Player
    {
        private String name;
        private Position position;
        private int timePerMove;	// time allowed per move in msec

        /*
         * constructor. Parameters are position (TOP/BOTTOM) the player
         * is to play, the player's name, and maxTime--the time
         * your player is allowed to use per move, in milliseconds. 
         * (This is not enforced, but your player will be disqualified 
         * if it takes too long.) If you have any tasks to do before 
         * play begins, you can override this constructor.
         */
        public Player(Position pos, String n, int maxTime)
        {
            name = n;
            position = pos;
            timePerMove = maxTime;
            Console.Write("Player " + name + " playing on ");
            if (pos == Position.Top) Console.WriteLine("top.");
            if (pos == Position.Bottom) Console.WriteLine("bottom.");
            if (pos != Position.Top && position != Position.Bottom)
            {
                Console.Write("...an illegal side of the board.");
                Environment.Exit(1);
            }
        }
        public String getName() { return name; }

        public int getTimePerMove() { return timePerMove; }



        /*
         * Provide a photo of yourself (or your avatar) for the
         * tournament. You can return either
         * 1. the url of a photo "http://www.example.com/photo.jpg"
         * 2. the filename of a photo "photo.jpg"
         */
        public virtual String getImage() { return String.Empty; }

        /*
         * Override with your own choosemove function
         */
        public abstract int chooseMove(Board b);

        /*
         * Override with your own personalized gloat.
         */
        public virtual String gloat() { return "I win"; }
    }
}