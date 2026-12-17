using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BreakoutManager : MonoBehaviour
{
    //I use a static variable to make this accessible from anywhere
    //You can access this variable from anywhere by typing 'BreakoutManager.Me'
    //No need to capture the BreakoutManager in a variable name first, like you usually need
    public static BreakoutManager Me;
    //As a manager, I keep a link to all the major game elements
    public PaddleController Paddle;
    public BallController Ball;
    
    //The brick prefab
    public BrickController BrickPrefab;
    
    //I keep a list of all bricks that exist
    public List<BrickController> AllBricks;
    
    void Start()
    {
        //I need to register myself as 'the' BreakoutManager
        BreakoutManager.Me = this;

        //This is the code for spawning bricks. It's not very good.
        //How could we make this spawn lots of bricks more efficiently?

        //Instantiate(BrickPrefab, new Vector3(0, 1, 0), Quaternion.identity);
        //Instantiate(BrickPrefab, new Vector3(0, 1.5f, 0), Quaternion.identity);

        //Spawn 10 random bricks
        /*
        int num = 0;
        while (num != 10)
        {
            Instantiate(BrickPrefab, new Vector2(Random.Range(-6.75f, 6.75f), Random.Range(-3f, 4.5f)), Quaternion.identity);
            num++;
        }
        */

        //Spawn 4 bricks at the same y level in a row
        /*
        float randomY = (Random.Range(-3f, 4.5f));
        int num = 0;
        while (num != 4)
        {
            Instantiate(BrickPrefab, new Vector2(Random.Range(-6.75f, 6.75f), randomY), Quaternion.identity);
            num++;
        }
        */

        //Spawn 8 evenly spaced bricks in a row
        /*
        float randomY = (Random.Range(-3f, 4.5f));
        int num = 0;
        float setX = -6.75f;
        while (num != 8)
        {
            Instantiate(BrickPrefab, new Vector2(setX, randomY), Quaternion.identity);
            num++;
            setX = setX + 1.92f;
        }
        */

        //Spawn an 8 by 6 grid of bricks
        //Starting x -6.75f
        //Starting y 4.5f
        int row = 0;
        float setX = -6.75f;
        float setY = 4.5f;

        for (int column = 0; column != 6; column++)
        {
            while (row != 8)
            {
                Instantiate(BrickPrefab, new Vector2(setX, setY), Quaternion.identity);
                setX = setX + 1.92f;
                row++;
            }
            row = 0;
            setX = -6.75f;
            setY = setY - 0.5f;
        }

        

    }

    void Update()
    {
        //Check to see if all the bricks have been broken
        if (AllBricks.Count == 0)
        {
            //If so, win
            SceneManager.LoadScene("You Win");
        }
    }


    
}
