using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Silly
{
    public class BuildingPlacer : MonoBehaviour
    {
        /// <summary>
        /// 마우스를 따라다닐 건물 프리팹
        /// </summary>
        public GameObject buildingPrefab;
        /// <summary>
        /// 마우스를 따라 다닐 건물 오브젝트
        /// </summary>
        private GameObject previewObj;
        /// <summary>
        /// 생성될 건물의 데이터
        /// </summary>
        private Building buildingData;
        /// <summary>
        /// 마우스가 움직일때 생성 조건에 따라 변화되는 색깔 관리 스크립트
        /// </summary>
        private BuildingPreview previewScript;

        void Start()
        {
        }

        public void StartBuilding(int buildingSize)
        {
            previewObj = Instantiate(buildingPrefab);
            buildingData = previewObj.GetComponent<Building>();
            buildingData.SetBuildingSize(buildingSize);
            previewScript = previewObj.AddComponent<BuildingPreview>();
        }
        

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1)){
                GameManager.Instance.isBuilding = !GameManager.Instance.isBuilding;
                if(previewObj == null && GameManager.Instance.isBuilding)
                {
                    StartBuilding(1);
                }
                else if(previewObj != null && !GameManager.Instance.isBuilding)
                {
                    Destroy(previewObj);
                }
            }
            if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                GameManager.Instance.isBuilding = !GameManager.Instance.isBuilding;
                if (previewObj == null && GameManager.Instance.isBuilding)
                {
                    StartBuilding(2);
                }
                else if (previewObj != null && !GameManager.Instance.isBuilding)
                {
                    Destroy(previewObj);
                }
            }
            if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                GameManager.Instance.isBuilding = !GameManager.Instance.isBuilding;
                if (previewObj == null && GameManager.Instance.isBuilding)
                {
                    StartBuilding(3);
                }
                else if (previewObj != null && !GameManager.Instance.isBuilding)
                {
                    Destroy(previewObj);
                }
            }
            if (Input.GetKeyDown(KeyCode.Alpha4))
            {
                GameManager.Instance.isBuilding = !GameManager.Instance.isBuilding;
                if (previewObj == null && GameManager.Instance.isBuilding)
                {
                    StartBuilding(4);
                }
                else if (previewObj != null && !GameManager.Instance.isBuilding)
                {
                    Destroy(previewObj);
                }
            }

            if (Input.GetKeyDown(KeyCode.Minus))
            {
                GameManager.Instance.isBuilding = false;
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit, 100f, LayerMask.GetMask("CreateBuilding")))
                {
                    
                    Vector3 hitPoint = hit.transform.position;
                    Vector2Int delPos = new Vector2Int(Mathf.FloorToInt(hitPoint.x - buildingData.size.x / 2), 
                        Mathf.FloorToInt(hitPoint.z - buildingData.size.y / 2));
                       
                    GameManager.Instance.OccupyArea(delPos, buildingData.size, false);
                    Destroy(hit.transform.gameObject);
                }
                if (previewObj != null && !GameManager.Instance.isBuilding)
                {
                    Destroy(previewObj);
                }
            }

            if (GameManager.Instance.isBuilding)
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit, 100f, LayerMask.GetMask("Floor")))
                {

                    Vector3 hitPoint = hit.point;
                    Vector2Int gridPos = new Vector2Int(Mathf.FloorToInt(hitPoint.x), Mathf.FloorToInt(hitPoint.z));
                    Vector3 displayPos = new Vector3(gridPos.x + buildingData.size.x /2f, 1, gridPos.y + buildingData.size.y /2f);
                    previewObj.transform.position = displayPos;

                    bool canPlace = GameManager.Instance.IsAreaFree(gridPos, buildingData.size);
                    previewScript.SetColor(canPlace ? Color.green : Color.red);

                    if (Input.GetMouseButtonDown(0) && canPlace)
                    {
                        PlaceBuilding(gridPos);
                        
                    }
                }
            }
        }

        void PlaceBuilding(Vector2Int gridPos)
        {
            Vector3 spawnPos = new Vector3(gridPos.x + buildingData.size.x / 2f, 1, gridPos.y + buildingData.size.y /2f);
            GameObject createBuidling = Instantiate(buildingPrefab, spawnPos, Quaternion.identity);
            createBuidling.transform.name = "CreateBuilding";
            createBuidling.layer = LayerMask.NameToLayer("CreateBuilding");
            createBuidling.GetComponent<Building>().SetBuildingSize(buildingData.size.x);
            GameManager.Instance.OccupyArea(gridPos, buildingData.size);
        }

        
    }
}
