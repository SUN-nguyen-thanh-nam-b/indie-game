using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Haunt;
using Game.Player;
using Unity.Netcode;
using UnityEngine;

namespace Game.UI
{
    public sealed partial class TraitorSightView : MonoBehaviour
    {
        const float MarkerRadius = 0.6f;
        const float MarkerHeight = 2.4f;
        const float FarFraction = 0.9f;

        [SerializeField] Material sightMaterial;

        readonly List<GameObject> cradleMarkers = new();
        readonly Dictionary<GameObject, (Vector3 position, Vector3 scale)> anchors = new();
        NannysLullabyScenario lullaby;
        bool cradlesDirty = true;

        void OnDestroy()
        {
            if (lullaby != null)
            {
                lullaby.CradlesChanged -= MarkCradlesDirty;
            }

            Clear(cradleMarkers);
            ClearPeople();
        }

        void Update()
        {
            var haunt = HauntNetwork.Instance;
            var life = LocalLife();
            if (haunt == null || life == null)
            {
                Clear(cradleMarkers);
                ClearPeople();
                return;
            }

            Watch(haunt.GetComponent<NannysLullabyScenario>());
            var isTraitor = haunt.HasTraitor && haunt.TraitorClientId == NetworkManager.Singleton.LocalClientId;
            var live = haunt.Phase == HauntPhase.Haunt && life.IsAlive;
            ShowCradles(TraitorSight.ShowsCradles(isTraitor, live, haunt.ScenarioId));
            ShowPeople(haunt, isTraitor, live, life);
        }

        void LateUpdate()
        {
            var eyes = LocalEyes();
            if (eyes == null)
            {
                return;
            }

            foreach (var (marker, anchor) in anchors)
            {
                var (position, scale) = SightProjection.Clamp(eyes.transform.position, anchor.position, eyes.farClipPlane * FarFraction);
                marker.transform.position = position;
                marker.transform.localScale = anchor.scale * scale;
            }
        }

        void Watch(NannysLullabyScenario scenario)
        {
            if (scenario == lullaby)
            {
                return;
            }

            if (lullaby != null)
            {
                lullaby.CradlesChanged -= MarkCradlesDirty;
            }

            lullaby = scenario;
            if (lullaby != null)
            {
                lullaby.CradlesChanged += MarkCradlesDirty;
            }

            cradlesDirty = true;
        }

        void ShowCradles(bool visible)
        {
            if (!visible || lullaby == null)
            {
                Clear(cradleMarkers);
                cradlesDirty = true;
                return;
            }

            if (!cradlesDirty)
            {
                return;
            }

            cradlesDirty = false;
            Clear(cradleMarkers);
            foreach (var cradle in lullaby.Cradles)
            {
                cradleMarkers.Add(Marker(HouseGrid.ToWorld(cradle.Cell), MarkerRadius, MarkerHeight));
            }
        }

        GameObject Marker(Vector3 floor, float radius, float height, PrimitiveType shape = PrimitiveType.Cylinder)
        {
            var marker = GameObject.CreatePrimitive(shape);
            marker.name = "TraitorSightMarker";
            Destroy(marker.GetComponent<Collider>());
            marker.transform.position = floor + Vector3.up * (height / 2f);
            marker.transform.localScale = new Vector3(radius * 2f, height / 2f, radius * 2f);
            anchors[marker] = (marker.transform.position, marker.transform.localScale);
            var renderer = marker.GetComponent<Renderer>();
            renderer.sharedMaterial = sightMaterial;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return marker;
        }

        void MarkCradlesDirty() => cradlesDirty = true;

        void Clear(List<GameObject> markers)
        {
            foreach (var marker in markers.Where(marker => marker != null))
            {
                anchors.Remove(marker);
                Destroy(marker);
            }

            markers.Clear();
        }

        static Camera LocalEyes()
        {
            var player = NetworkManager.Singleton != null ? NetworkManager.Singleton.LocalClient?.PlayerObject : null;
            return player != null ? player.GetComponentInChildren<Camera>() : null;
        }

        static PlayerLife LocalLife()
        {
            var player = NetworkManager.Singleton != null ? NetworkManager.Singleton.LocalClient?.PlayerObject : null;
            return player != null ? player.GetComponent<PlayerLife>() : null;
        }
    }
}
