using System.Collections.Generic;
using Game.Core;
using Game.House;
using UnityEngine;
using UnityEngine.AI;

namespace Game.Haunt
{
    [RequireComponent(typeof(HouseNetwork))]
    public sealed class HouseNavMesh : MonoBehaviour
    {
        public const float AgentRadius = 0.45f;
        public const float AgentHeight = 1.9f;
        public const float VoxelSize = 0.05f;

        public static int SourceMask => ~(1 << LayerMask.NameToLayer(PropLayers.Props));

        readonly List<NavMeshBuildSource> sources = new();
        readonly List<NavMeshBuildMarkup> markups = new();
        HouseNetwork house;
        NavMeshData data;
        NavMeshDataInstance instance;
        bool dirty;

        public bool IsBuilt => data != null;

        void Awake()
        {
            house = GetComponent<HouseNetwork>();
        }

        void OnEnable()
        {
            house.LayoutChanged += OnLayoutChanged;
        }

        void OnDisable()
        {
            house.LayoutChanged -= OnLayoutChanged;
        }

        void OnDestroy()
        {
            if (instance.valid)
            {
                instance.Remove();
            }
        }

        public void RebuildServer()
        {
            dirty = false;
            Physics.SyncTransforms();
            NavMeshBuilder.CollectSources(transform, SourceMask, NavMeshCollectGeometry.PhysicsColliders, 0, markups, sources);
            var settings = BuildSettings();
            var bounds = HouseBounds();
            if (data == null)
            {
                data = NavMeshBuilder.BuildNavMeshData(settings, sources, bounds, Vector3.zero, Quaternion.identity);
                instance = NavMesh.AddNavMeshData(data);
            }
            else
            {
                NavMeshBuilder.UpdateNavMeshData(data, settings, sources, bounds);
            }
        }

        void LateUpdate()
        {
            if (dirty)
            {
                RebuildServer();
            }
        }

        void OnLayoutChanged()
        {
            dirty |= IsBuilt;
        }

        public static NavMeshBuildSettings BuildSettings()
        {
            var settings = NavMesh.GetSettingsByID(0);
            settings.agentRadius = AgentRadius;
            settings.agentHeight = AgentHeight;
            settings.agentClimb = 0.4f;
            settings.agentSlope = 45f;
            settings.overrideVoxelSize = true;
            settings.voxelSize = VoxelSize;
            return settings;
        }

        static Bounds HouseBounds()
        {
            var half = (HouseGrid.MaxCoord + 0.5f) * HouseGrid.CellSize;
            var bottom = -1f;
            var top = HouseGrid.FloorCount * HouseGrid.FloorHeight - 0.5f;
            return new Bounds(new Vector3(0f, (top + bottom) / 2f, 0f), new Vector3(half * 2f, top - bottom, half * 2f));
        }
    }
}
