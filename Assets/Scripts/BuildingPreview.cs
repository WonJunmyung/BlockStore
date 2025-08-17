using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Silly
{
    /// <summary>
    /// 건물의 색깔 관리를 위한 스크립트
    /// </summary>
    public class BuildingPreview : MonoBehaviour
    {
        private Renderer[] renderers;

        void Awake()
        {
            renderers = GetComponentsInChildren<Renderer>();
        }

        public void SetColor(Color color)
        {
            foreach (var r in renderers)
            {
                if (r.material.HasProperty("_Color"))
                    r.material.color = color;
            }
        }
    }
}
