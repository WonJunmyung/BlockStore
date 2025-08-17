using Silly;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[SerializeField]
public class MapLocation       
{
    public int x;
    public int z;

    //public void SetMapLocation(int _x, int _z)
    //{
    //    x = _x; z = _z;
    //}

}

public class Maze : MonoBehaviour
{
    public List<MapLocation> directions = new List<MapLocation>();
    public int width = 30; 
    public int depth = 30; 
    public int[,] map;
    public int scale = 6;

    int generateX = 1;
    int generateZ = 1;

    private static System.Random rng = new System.Random();


    // Start is called before the first frame update
    void Start()
    {
        
        SetMapLocation();
        InitialiseMap();
        //Generate(5,5);
        GenerateList(5, 5);
        GameManager.Instance.SetMap(map);
        //DrawMap();
    }

    /// <summary>
    /// 4방위 등록
    /// </summary>
    void SetMapLocation()
    {
        // 오른쪽 방위
        MapLocation location0 = new MapLocation();
        location0.x = 1;
        location0.z = 0;
        // 클래스 내 함수로 값 등록
        // location0.SetMapLocation(1, 0);
        directions.Add(location0);

        // 오른쪽 위 방위
        MapLocation location00 = new MapLocation();
        location00.x = 1;
        location00.z = 1;
        // 클래스 내 함수로 값 등록
        // location0.SetMapLocation(1, 0);
        directions.Add(location00);

        // 위 방위
        MapLocation location1 = new MapLocation();
        location1.x = 0;
        location1.z = 1;
        // 클래스 내 함수로 값 등록
        // location1.SetMapLocation(0, 1);
        directions.Add(location1);

        // 왼쪽 위 방위
        MapLocation location01 = new MapLocation();
        location01.x = -1;
        location01.z = 1;
        // 클래스 내 함수로 값 등록
        // location0.SetMapLocation(1, 0);
        directions.Add(location01);

        // 왼쪽 방위
        MapLocation location2 = new MapLocation();
        location2.x = -1;
        location2.z = 0;
        // 클래스 내 함수로 값 등록
        // location2.SetMapLocation(-1, 0);
        directions.Add(location2);

        // 왼쪽 아래 방위
        MapLocation location02 = new MapLocation();
        location02.x = -1;
        location02.z = -1;
        // 클래스 내 함수로 값 등록
        // location0.SetMapLocation(1, 0);
        directions.Add(location02);

        // 아래 방위
        MapLocation location3 = new MapLocation();
        location3.x = 0;
        location3.z = -1;
        // 클래스 내 함수로 값 등록
        // location3.SetMapLocation(0, -1);
        directions.Add(location3);

        // 오른쪽 아래 방위
        MapLocation location03 = new MapLocation();
        location03.x = 1;
        location03.z = -1;
        // 클래스 내 함수로 값 등록
        // location0.SetMapLocation(1, 0);
        directions.Add(location03);
    }

    void InitialiseMap()
    {
        map = new int[width,depth];
        for (int z = 0; z < depth; z++)
        {
            for (int x = 0; x < width; x++)
            {
                map[x, z] = 1;  // 1은 벽, 0은 통로
            }
        }
    }

    /// <summary>
    /// 스택을 활용한 미로 구현
    /// </summary>
    /// <param name="x"></param>
    /// <param name="z"></param>
    void Generate(int x, int z)
    {
        Stack<Vector2Int> stack = new Stack<Vector2Int>();
        int startX = x;
        int startZ = z;
        map[startX, startZ] = 0;
        stack.Push(new Vector2Int(startX, startZ));

        while (stack.Count > 0)
        {
            Vector2Int current = stack.Peek();
            Shuffle(directions);
            bool moved = false;
            foreach (MapLocation dir in directions)
            {
                int changeX = current.x + dir.x;
                int changeZ = current.y + dir.z;

                if (!(CountSquareNeighbours(changeX, changeZ) >= 2 || map[changeX, changeZ] == 0))
                {
                    map[changeX, changeZ] = 0;
                    stack.Push(new Vector2Int(changeX, changeZ));
                    moved = true;
                    break;
                }
            }
            if (!moved)
            {
                stack.Pop();
            }
        }
    }

    /// <summary>
    /// 리스트를 활용한 미로 구현
    /// </summary>
    /// <param name="x"></param>
    /// <param name="z"></param>
    void GenerateList(int x, int z)
    {
        List<MapLocation> mapDatas = new List<MapLocation>();
        map[x, z] = 0;
        MapLocation mapData = new MapLocation();
        mapData.x = x;
        mapData.z = z;
        mapDatas.Add(mapData);

        while (mapDatas.Count > 0)
        {
            MapLocation current = mapDatas[0];
            Shuffle(directions);
            // 이동이 가능한 곳인지 확인
            bool moved = false;

            foreach (MapLocation dir in directions)
            {
                int changeX = current.x + dir.x;
                int changeZ = current.z + dir.z;

                if (!(CountSquareNeighbours(changeX, changeZ) >= 2 || map[changeX, changeZ] == 0))
                {
                    map[changeX, changeZ] = 0;
                    MapLocation tempData = new MapLocation();
                    tempData.x = changeX;
                    tempData.z = changeZ;
                    mapDatas.Insert(0,tempData);
                    moved = true;
                    break;
                }
            }
            if (!moved)
            {
                mapDatas.RemoveAt(0);
            }
        }
    }




    public void Shuffle(List<MapLocation> mapLocations)
    {
        int n = mapLocations.Count;
        // 리스트의 크기만큼 반복
        while (n > 1)
        {
            n--;
            // 0 보다 크거나 같고 int32.MaxValue 보다 작은 32비트 부호 있는 정수 입니다.
            int k = rng.Next(n + 1);
            MapLocation value = mapLocations[k];
            mapLocations[k] = mapLocations[n];
            mapLocations[n] = value;
        }
    }

    void DrawMap()
    {
        for (int z = 0; z < depth; z++)
            for (int x = 0; x < width; x++)
            {
                if (map[x, z] == 1)
                {
                    Vector3 pos = new Vector3(x * scale, 0, z * scale);
                    GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    wall.transform.name = x + " , " + z;
                    wall.transform.localScale = new Vector3(scale, scale, scale);
                    wall.transform.position = pos;
                }
            }
    }

    /// <summary>
    /// 4방위 복도를 검색한다.
    /// </summary>
    /// <param name="x"></param>
    /// <param name="z"></param>
    /// <returns></returns>
    public int CountSquareNeighbours(int x, int z)
    {
        int count = 0;
        if (x <= 0 || x >= width - 1 || z <= 0 || z >= depth - 1) return 5;
        if (map[x - 1, z] == 0) count++;
        if (map[x + 1, z] == 0) count++;
        if (map[x, z + 1] == 0) count++;
        if (map[x, z - 1] == 0) count++;
        return count;
    }

    /// <summary>
    /// 대각선 복도를 검색한다.
    /// </summary>
    /// <param name="x"></param>
    /// <param name="z"></param>
    /// <returns></returns>
    public int CountDiagonalNeighbours(int x, int z)
    {
        int count = 0;
        if (x <= 0 || x >= width - 1 || z <= 0 || z >= depth - 1) return 5;
        if (map[x - 1, z - 1] == 0) count++;
        if (map[x + 1, z + 1] == 0) count++;
        if (map[x - 1, z + 1] == 0) count++;
        if (map[x + 1, z - 1] == 0) count++;
        return count;
    }

    /// <summary>
    /// 갈수 있는 전체 길을 검색한다.
    /// </summary>
    /// <param name="x"></param>
    /// <param name="z"></param>
    /// <returns></returns>
    public int CountAllNeighbours(int x, int z)
    {
        return CountSquareNeighbours(x,z) + CountDiagonalNeighbours(x,z);
    }
}
