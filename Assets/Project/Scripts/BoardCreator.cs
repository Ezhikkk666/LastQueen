using UnityEngine;

public class BoardCreator : MonoBehaviour
{
    public GameObject whiteSquare;
    public GameObject blackSquare;

    void Start()
    {
        CreateBoard();
    }

    void CreateBoard()
    {
        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                GameObject square;

                if ((x + y) % 2 == 0)
                {
                    square = whiteSquare;
                }
                else
                {
                    square = blackSquare;
                }

                Instantiate(square, new Vector3(x, y, 0), Quaternion.identity, transform);
            }
        }
    }
}