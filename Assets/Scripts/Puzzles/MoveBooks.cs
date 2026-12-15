using System;
using UnityEngine;

public class MoveBooks : MonoBehaviour
{
    public Book[] books = new Book[8];
    
    int[,] correctOrder = { { 1, 0, 0, 1, 0 },{0, 1, 0, 0, 1} ,{ 1, 0, 1, 0, 0 } ,{0,0,1,1,0}}; //FINAL
    public int[,] spaces = { { 0, 0, 0, 1, 1 },{1, 1, 0, 0, 0} ,{ 0, 0, 0, 1, 1} ,{1,1,0,0,0}}; //starting positions

    void Start()
    {
        int bookInd = 0;
        for (int i = 0; i < spaces.GetLength(0); i++)
        {
            for (int j = 0; j < spaces.GetLength(1); j++)
            {
                if (spaces[i, j] == 1)
                {
                    books[bookInd].x = i;
                    books[bookInd].y = j;
                    bookInd++;
                    
                }
            }
        }
    }
    

    public void checkIsCorrect()
    {
        for (int i = 0; i < spaces.GetLength(0); i++)
        {
            for (int j = 0; j < spaces.GetLength(1); j++)
            {
                if (!(spaces[i, j] == correctOrder[i, j]))
                {
                    return;
                }
            }
        }
        Debug.Log("YAY!! you solved the puzzle");
    }
    
    public void catchArrError()
    {
        int fullCount = 0;
        for (int i = 0; i < spaces.GetLength(0); i++)
        {
            for (int j = 0; j < spaces.GetLength(1); j++)
            {
                if (spaces[i,j] == 1) fullCount++;
            }
        }

        if (fullCount != 8) Debug.Log("Error on spaces array!! not storing books correctly!! Count: " + fullCount);
    }
}
