using System;
using System.Collections.Generic;
using System.Text;

namespace MAZEGAME
{
    internal class Maze
    {
        public int _Height { get; }
        public int _Width { get; }

        private ImazeObject[,] _Maze;
        public ImazeObject GetObjectAt(int y, int x)
        {
            return _Maze[y, x];
        }

        private Player _player;

        static Maze()
        {
            Console.WriteLine("You are Lucky , you are the vistation first to our game");
        }

        public Maze(int _Height, int _Width)
        {
            this._Height = _Height;
            this._Width = _Width;
            _Maze = new ImazeObject[_Height, _Width];
            _player = new Player()
            {
                x = 1,
                y = 1
            };
        }

        //Screen
        //public void PrintMaze()
        //{
        //    for (int y = 0; y < _Height; y++)
        //    {
        //        for (int x = 0; x < _Width; x++)
        //        {
        //            Console.Write(_Maze[y, x].Icone);
        //        }
        //        Console.WriteLine();
        //    }
        //}
        public void shape()
        {
            Console.Clear();
            for (int y = 0; y < _Height; y++)
            {
                for (int x = 0; x < _Width; x++)
                {  if (y == 1 && x == 0||y==_Height-2 && x == _Width - 1)
                    {
                        _Maze[y, x] = new EmptySpace();
                    }
                    else if (y == 0 || y == _Height - 1 || x == 0 || x == _Width - 1)
                    {
                        _Maze[y, x] = new Walls();
                    }
                    else if (y%3==0&& x%3==0)
                    {
                        _Maze[y, x] = new Walls();
                    }
                    else if (y == _player.y && x ==_player.x)
                    {
                        _Maze[y, x] = _player;
                    }
                   
                    else
                    {
                        _Maze[y, x] = new EmptySpace();
                    }
                }
            }
            //PrintMaze();


        }
        public void MovePlayer()
        {
            ConsoleKeyInfo UserInput = Console.ReadKey();
            ConsoleKey key = UserInput.Key;
            switch (key)
            {
                case ConsoleKey.UpArrow:
                    UpdatePlayer(0, -1);
                    break;
                case ConsoleKey.DownArrow:
                    UpdatePlayer(0, 1);
                    break;
                case ConsoleKey.RightArrow:
                    UpdatePlayer(1,0 );
                    break;
                case ConsoleKey.LeftArrow:
                    UpdatePlayer(-1, 0);
                    break;
                  
            }

        }
        private void UpdatePlayer(int dx,int dy)
        {
            int newx = _player.x + dx;
            int newy = _player.y + dy;

            if (newx<_Width&&newx>=0&& newy >= 0 && newy < _Height && _Maze[newy, newx].Isolid==false)
            {
                _player.x = newx;
                _player.y = newy;
               // shape();
            }

        }

    }


}










//private void _DrawWalls(int height, int width)
//{
//    for (int x = 0; x < width; x++)
//    {
//        for (int y = 0; y < height; y++)
//        {
//            ImazeObject walls = new Walls();
//            _Maze[y, x] = walls;

//        }

//    }

//}
//private void _DrawEmptySpace(int height, int width)
//{
//    for (int x = 1; x < height - 1; x++)
//    {
//        for (int y = 1; y < width - 1; y++)
//        {
//            //  _Maze[x, y] = new EmptySpace(); as the same 
//            ImazeObject emptyspace = new EmptySpace();
//            _Maze[x, y] = emptyspace;

//        }

//    }

//}
