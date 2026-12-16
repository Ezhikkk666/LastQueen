using UnityEngine;

public class CheckerSpawner : MonoBehaviour
{
    public GameObject whiteChecker;
    public GameObject blackChecker;

    void Start()
    {
        CreateCheckers();
    }

    void CreateCheckers()
    {
        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                if ((x + y) % 2 == 1)
                {
                    if (y < 3)
                    {
                        Instantiate(blackChecker, new Vector3(x, y, -0.1f), Quaternion.identity);
                    }

                    if (y > 4)
                    {
                        Instantiate(whiteChecker, new Vector3(x, y, -0.1f), Quaternion.identity);
                    }
                }
            }
        }
    }
}