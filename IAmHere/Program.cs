using IAmHere;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace Kata
{
    public class Kata
    {
        public enum DIRECTION
        {
            UP,
            RIGHT,
            DOWN,
            LEFT
        }

        public static DIRECTION direction = DIRECTION.LEFT;
        public static int x = 0;
        public static int y = 0;
        public static Point iAmHere(string path)
        {
            Point result = new Point(0,0);
            string s = path;
            int index = 0;
            Console.WriteLine($"path = {s} s.Length = {s.Length}");
            while (index < s.Length) 
            {
                string str = "";
                if (char.IsDigit(s[index]))
                {
                    do
                    {
                        str += s[index];
                        index++;
                    } while (index < s.Length && char.IsDigit(s[index]));
                    switch (direction)
                    {
                        case DIRECTION.UP:
                            y += int.Parse(str);
                            break;
                        case DIRECTION.RIGHT:
                            x += int.Parse(str);
                            break;
                        case DIRECTION.DOWN:
                            y -= int.Parse(str);
                            break;
                        case DIRECTION.LEFT:
                            x -= int.Parse(str);
                            break;
                    }
                    if (index >= s.Length)
                    {
                        break;
                    }

                }
                switch (s[index])
                {
                    case 'R':
                        direction = (DIRECTION)((int)(direction + 2) % 4);
                        break;
                    case 'r':
                        direction = (DIRECTION)((int)(direction + 1) % 4);
                        break;
                    case 'L':
                        direction = (DIRECTION)((int)(direction + 2) % 4);
                        break;
                    case 'l':
                        direction = (DIRECTION)((int)(direction + 3) % 4);
                        break;
                }
                index++;
            }

            result = new Point(x, y);
            Console.WriteLine($"result = {result}");
            return result;
        }

    }

    public partial class Program
    {

        static void Main(string[] args)
        {

            Kata.iAmHere("");
            Kata.iAmHere("RLrl");
            Kata.iAmHere("r5L2l4");
            Kata.iAmHere("r5L2l4");
            Kata.iAmHere("10r5r0");
            Kata.iAmHere("10r5r0");

        }
    }
}
