namespace MAZEGAME
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Maze mazegame = new Maze(20,40);
            Console.WriteLine("Press Enter to play");
            Console.ReadKey();
            while (true)
            {
                mazegame.shape();
                for (int y = 0; y < mazegame._Height; y++)
                {
                    for (int x = 0; x < mazegame._Width; x++)
                    {
                        Console.Write(mazegame.GetObjectAt(y, x).Icone);
                    }
                    Console.WriteLine();
                }
                mazegame.MovePlayer();
               
            }


        }
        //public void PrintMaze(int _Height,int _Width, ImazeObject[,] _Maze)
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
    }
}
