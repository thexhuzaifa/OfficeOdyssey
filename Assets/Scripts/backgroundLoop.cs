using UnityEngine;

public class backgroundLoop : MonoBehaviour
{
    public Transform player;

    private Transform[] backgrounds;

    void Start()
    {
        backgrounds = new Transform[transform.childCount];

        for (int i = 0; i < transform.childCount; i++)
        {
            backgrounds[i] = transform.GetChild(i);
        }
    }

    void Update()
    {
        Transform first = backgrounds[0];

        float firstWidth = GetWidth(first);

        // trigger when player passes right edge of first
        if (player.position.x > first.position.x + firstWidth)
        {
            MoveFirstToEnd();
        }
    }

    void MoveFirstToEnd()
    {
        Transform first = backgrounds[0];

        // shift array
        for (int i = 0; i < backgrounds.Length - 1; i++)
        {
            backgrounds[i] = backgrounds[i + 1];
        }

        Transform last = backgrounds[backgrounds.Length - 2];

        float lastWidth = GetWidth(last);
        float firstWidth = GetWidth(first);

        // ?? Correct placement (edge to edge)
        float newX = last.position.x + (lastWidth / 2f) + (firstWidth / 2f);

        first.position = new Vector3(newX, first.position.y, first.position.z);

        backgrounds[backgrounds.Length - 1] = first;
    }

    float GetWidth(Transform obj)
    {
        return obj.GetComponent<SpriteRenderer>().bounds.size.x;
    }
}