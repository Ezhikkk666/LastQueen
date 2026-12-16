using UnityEngine;

public class CheckerManager : MonoBehaviour
{
    GameObject selectedChecker;
    bool whiteTurn = true;

    void Update()
    {
        if (!Input.GetMouseButtonDown(0))
            return;

        Vector3 mouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        int x = Mathf.RoundToInt(mouse.x);
        int y = Mathf.RoundToInt(mouse.y);

        if (x < 0 || x > 7 || y < 0 || y > 7)
            return;

        Collider2D hit = Physics2D.OverlapPoint(new Vector2(x, y));

        if (hit != null)
        {
            GameObject clicked = hit.gameObject;

            if ((clicked.CompareTag("WhiteChecker") && whiteTurn) ||
                (clicked.CompareTag("BlackChecker") && !whiteTurn))
            {
                selectedChecker = clicked;
            }

            return;
        }

        if (selectedChecker == null)
            return;

        // Проверяем, свободна ли клетка
        if (Physics2D.OverlapPoint(new Vector2(x, y)) != null)
            return;

        int oldX = Mathf.RoundToInt(selectedChecker.transform.position.x);
        int oldY = Mathf.RoundToInt(selectedChecker.transform.position.y);

        int dx = x - oldX;
        int dy = y - oldY;

        int direction = whiteTurn ? -1 : 1;

        if (whiteTurn && oldY == 0)
            direction = 1;

        if (!whiteTurn && oldY == 7)
            direction = -1;

        // Обычный ход
        if (Mathf.Abs(dx) == 1 && dy == direction)
        {
            MoveChecker(x, y);
            return;
        }

        // Взятие
        if (Mathf.Abs(dx) == 2 && Mathf.Abs(dy) == 2)
        {
            int middleX = oldX + dx / 2;
            int middleY = oldY + dy / 2;

            Collider2D enemy = Physics2D.OverlapPoint(
                new Vector2(middleX, middleY)
            );

            if (enemy != null)
            {
                bool enemyIsWhite = enemy.CompareTag("WhiteChecker");

                if (enemyIsWhite != whiteTurn)
                {
                    Destroy(enemy.gameObject);
                    MoveChecker(x, y);
                }
            }
        }
    }

    void MoveChecker(int x, int y)
    {
        selectedChecker.transform.position = new Vector3(x, y, -0.1f);

        selectedChecker = null;
        whiteTurn = !whiteTurn;
    }
}