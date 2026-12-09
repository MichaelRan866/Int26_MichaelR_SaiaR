using UnityEngine;

public class BookM : Interactable
{
    public int x;
    public int y;

    public int dir;

    public MoveBooks moveBooks;
    public void catchPosError()
    {
        if (x < 0 || x > 3 || y < 0 || y > 5) 
            Debug.Log("error!! not storing book pos correctly!! x: " + x + ", y: " + y);
    }
    
    public void tryMoveBook() //invoke this method onClick
    {
        if (y + dir >= 0 && y + dir < 5 && moveBooks.spaces[x, y + dir] == 0) // if move is in bounds and spot is empty
            moveBook(dir);
        else dir *= -1;
        
    }
    
    public void moveBook(int dir)
    {
        float xPos = gameObject.transform.position.x;
        float yPos = gameObject.transform.position.y;
        float zPos = gameObject.transform.position.z;
        
        moveBooks.spaces[x, y] = 0; //clear prev space
        y += dir; //move
        moveBooks.spaces[x, y] = 1; //save current space
        gameObject.transform.position = new Vector3(xPos, yPos, zPos + (-dir * .5f));//move in space
        
        moveBooks.catchArrError();
        catchPosError();
        moveBooks.checkIsCorrect();
    }
    
}
