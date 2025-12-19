using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Push : MonoBehaviour
{
    public string colorID;
    private GameObject[] ObjToPush;
    private Vector3 targetPosition;
    private bool isMoving = false;

    public float moveSpeed = 5f;
    public Vector2 boxSize = new Vector2(0.9f, 0.9f);
    public bool IsMoving() => isMoving;

    void Start()
    {
        ObjToPush = GameObject.FindGameObjectsWithTag("ObjToPush");
        targetPosition = transform.position;
    }

    void Update()
    {
        if (isMoving)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
            if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
            {
                transform.position = targetPosition;
                isMoving = false;
            }
        }
    }

    public bool Move(Vector2 direction)
    {
        if (ObjToBlocked(transform.position, direction)) return false;

        targetPosition = transform.position + (Vector3)direction;
        isMoving = true;
        return true;
    }

    public bool ObjToBlocked(Vector3 position, Vector2 direction)
    {
        Vector2 newPos = new Vector2(position.x, position.y) + direction;
        Collider2D hitCollider = Physics2D.OverlapBox(newPos, boxSize, 0f);
        if (hitCollider != null && (hitCollider.CompareTag("Obstacles") || hitCollider.CompareTag("ObjToPush")))
            return true;
        return false;
    }

    public void SmoothBack(Vector3 worldPos)
    {
        targetPosition = worldPos;
        isMoving = true;
    }

}