using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public GameObject turtlePrefab;

    void Start()
    {
        StartCoroutine(SetupGame());
    }

    IEnumerator SetupGame()
    {
        yield return new WaitForSeconds(1f); // dungeon spawn bekle

        SpawnTurtleInRandomRoom();
    }

    void SpawnTurtleInRandomRoom()
    {
        GameObject[] all = FindObjectsOfType<GameObject>();

        List<GameObject> rooms = new List<GameObject>();

        foreach (var obj in all)
        {
            if (obj.name.StartsWith("Room_"))
            {
                rooms.Add(obj);
            }
        }

        if (rooms.Count == 0)
        {
            Debug.LogError("Room bulunamadý");
            return;
        }

        GameObject randomRoom = rooms[Random.Range(0, rooms.Count)];

        Vector3 spawnPos = randomRoom.transform.position + Vector3.up * 0.5f;

        Instantiate(turtlePrefab, spawnPos, Quaternion.identity);

        Debug.Log("Kaplumbaða spawn oldu: " + randomRoom.name);
    }
}