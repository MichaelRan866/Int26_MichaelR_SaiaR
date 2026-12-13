using UnityEngine;

public class Book : Interactable
{
    public int x;
    public int y;

    int numRows = 4;
    int numCols = 5;
    public bool lastMovedLeft; 

    public MoveBooks moveBooks;
    
    public void tryMoveBook() //invoke this method onClick
    {
        moveBooks.catchArrError();
        catchPosError();
        //attempt moveLastDir
        if (lastMovedLeft) //if it last moved left, try to make it move left more
        {
            if (y - 1 >= 0 && moveBooks.spaces[x, y - 1] == 0) // if move is in bounds and spot is empty
            {
                moveBook(true);
                Debug.Log("Moving left");
                lastMovedLeft = true;
                return;
            }
            //if you can't move any more left, attempt moveRight
            Debug.Log("I could not move left, so I am going to attempt to move right");
            if(y + 1 < 5 && moveBooks.spaces[x, y + 1] == 0) //if move is in bounds and if spot is empty
            {
                moveBook(false);
                Debug.Log("Moving right");
                lastMovedLeft = false;
                return;
            }
            //if you cant move either way do nothing
            Debug.Log("Cannot move");
        }
        else //if last move was right
        {
            //attempt move right
            Debug.Log("my last move was right, so i am going to try to continue in that direction");
            if (y + 1 < 5 && moveBooks.spaces[x, y + 1] == 0) //if move is in bounds and spot is empty move book
            {
                moveBook(false);
                Debug.Log("Moving right");
                lastMovedLeft = false;
                return;
            }
            //if move right fails attempt move left
            Debug.Log("I could not move right, so I am going to attempt to move left");
            if (y - 1 >= 0 && moveBooks.spaces[x, y - 1] == 0) // if move is in bounds and spot is empty move book
            {
                moveBook(true);
                Debug.Log("Moving left");
                lastMovedLeft = true;
                return;
            }
            //if you cant move either way do nothing
            Debug.Log("Cannot move");
        }
    }
    
    public void moveBook(bool moveLeft)
    {
        float xPos = gameObject.transform.position.x;
        float yPos = gameObject.transform.position.y;
        float zPos = gameObject.transform.position.z;
        
        if (moveLeft)
        {
            moveBooks.spaces[x, y] = 0; //clear prev space
            y--; //move left
            moveBooks.spaces[x, y] = 1; //save current space
            gameObject.transform.position = new Vector3(xPos, yPos, zPos + .5f);//move in space
            
        }
        else
        {
            moveBooks.spaces[x, y] = 0; //clear prev space
            y++; //move right
            moveBooks.spaces[x, y] = 1; // save current space
            gameObject.transform.position = new Vector3(xPos, yPos, zPos - .5f);//move in space
        }
        
        moveBooks.catchArrError();
        catchPosError();
        moveBooks.checkIsCorrect();
    }
    
    public void catchPosError()
    {
        if (x < 0 || x > numRows || y < 0 || y > numCols) 
            Debug.Log("error!! not storing book pos correctly!! x: " + x + ", y: " + y);
    }
}
