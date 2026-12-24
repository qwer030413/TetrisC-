using Raylib_cs;

class Game
{
    private Board board;
    private PieceQueue pieceQueue;
    // private Shapes shapes;
    Tetromino currentPiece;
    Tetromino? holdPiece = null;
    InputHandler input;
    int X;
    int Y;
    public Game()
    {
        pieceQueue = new PieceQueue();
        // shapes = new Shapes();
        board = new Board(pieceQueue);
        currentPiece = new Tetromino(pieceQueue.getNext(),0,3,0);
        input = new InputHandler();
        X = 0;
        Y = 0;
        // shapes.DrawShape(Shapes.Data[currentPiece.Type],0,0,30,Shapes.Colors[currentPiece.Type]);
    }

    public void Run()
    {
        while (!Raylib.WindowShouldClose())
        {
            // if(!CanPlace(currentPiece.Row + 1, currentPiece.Column, currentPiece.currentShape()))
            // {
            //     nextPiece();
            // }
            if(input.ReadKey() == "D")
            {
                // Console.WriteLine("down");
                if(CanPlace(currentPiece.Row + 1, currentPiece.Column, currentPiece.currentShape()))
                {
                    currentPiece.Row += 1;
                }
            }
            if(input.ReadKey() == "S")
            {
                nextPiece();
            }
            // we can only press c once per completion
            else if(input.ReadKey() == "C")
            {
                if(holdPiece == null)
                {
                    holdPiece = currentPiece;   
                    nextPiece();
                }
                else
                {
                    Tetromino temp = holdPiece;
                    holdPiece = currentPiece;
                    currentPiece = temp;
                }
            }
            else if (input.ReadKey() == "U")
            {
                currentPiece.Rotation += 1;
            }
            else if(input.ReadKey() == "L" && currentPiece.Column > 0)
            {
                currentPiece.Column -= 1;
            }
            else if(input.ReadKey() == "R" && currentPiece.Column < 10 - currentPiece.currentShape().GetLength(1))
            {
                currentPiece.Column += 1;
            }

            if(currentPiece.Column > 10 - currentPiece.currentShape().GetLength(1))
            {
                currentPiece.Column = 10 - currentPiece.currentShape().GetLength(1);
            }


            board.Draw(currentPiece, holdPiece);
        }
        Raylib.CloseWindow();
    }

    public void nextPiece()
    {
        currentPiece = new Tetromino(pieceQueue.getNext(),0,3,0);
    }

     private bool CanPlace(int r, int c, int[,] shape)
    {
        bool res = true;
        // int r = currentPiece.Row;
        // int c = currentPiece.Column;
        // int[,] shape = currentPiece.currentShape();
        for(int i = 0; i < shape.GetLength(0); i++)
        {
            for(int j = 0; j < shape.GetLength(1); j++)
            {
                if(c + j < 10 && r + i < 20)
                {
                    if(shape[i,j] == 1 && board.boardGrid[c + j, r + i] == 1)
                    {
                        res = false;
                    }
                }
                else
                {
                    res = false;
                }
            }
        }
        
        return res;
    }

}