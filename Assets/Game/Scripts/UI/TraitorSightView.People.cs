using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Haunt;
using Game.Player;
using Unity.Netcode;
using UnityEngine;

namespace Game.UI
{
    public sealed partial class TraitorSightView
    {
        const float HeroHeight = 1.8f;
        const float HeroRadius = 0.35f;
        const float BeamLength = 8f;
        const int ConeSides = 16;

        readonly Dictionary<PlayerLife, GameObject> heroMarkers = new();
        readonly Dictionary<PlayerLife, GameObject> beamMarkers = new();
        Mesh cone;

        void ShowPeople(HauntNetwork haunt, bool isTraitor, bool live, PlayerLife self)
        {
            var count = haunt.GetComponent<CountInTheDarkScenario>();
            var now = NetworkManager.Singleton.ServerTime.Time;
            var revealUntil = count != null ? count.RevealUntil.Value : 0d;
            var heroes = TraitorSight.ShowsHeroes(isTraitor, live, haunt.ScenarioId, now, revealUntil);
            var beams = TraitorSight.ShowsBeams(isTraitor, live, haunt.ScenarioId);
            var others = beams
                ? FindObjectsByType<PlayerLife>().Where(other => other != self && other.IsAlive).ToList()
                : new List<PlayerLife>();

            Sync(heroMarkers, heroes ? others : new List<PlayerLife>(), HeroMarker, PlaceHero);
            Sync(beamMarkers, others.Where(IsLit).ToList(), BeamMarker, PlaceBeam);
        }

        void Sync(Dictionary<PlayerLife, GameObject> markers, List<PlayerLife> wanted, System.Func<GameObject> create, System.Action<PlayerLife, GameObject> place)
        {
            foreach (var gone in markers.Keys.Where(life => life == null || !wanted.Contains(life)).ToList())
            {
                Drop(markers[gone]);
                markers.Remove(gone);
            }

            foreach (var life in wanted)
            {
                if (!markers.TryGetValue(life, out var marker))
                {
                    marker = create();
                    markers[life] = marker;
                }

                place(life, marker);
            }
        }

        void PlaceHero(PlayerLife life, GameObject marker)
        {
            anchors[marker] = (life.transform.position + Vector3.up * (HeroHeight / 2f), anchors[marker].scale);
        }

        void PlaceBeam(PlayerLife life, GameObject marker)
        {
            var view = life.GetComponentInChildren<Camera>(true).transform;
            marker.transform.rotation = view.rotation;
            anchors[marker] = (view.position, anchors[marker].scale);
        }

        GameObject HeroMarker() => Marker(Vector3.zero, HeroRadius, HeroHeight, PrimitiveType.Capsule);

        GameObject BeamMarker()
        {
            var marker = new GameObject("TraitorSightBeam", typeof(MeshFilter), typeof(MeshRenderer));
            marker.GetComponent<MeshFilter>().sharedMesh = cone != null ? cone : cone = BuildCone();
            var renderer = marker.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = sightMaterial;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            var radius = Mathf.Tan(FlashlightRules.OuterAngle * 0.5f * Mathf.Deg2Rad) * BeamLength;
            anchors[marker] = (Vector3.zero, new Vector3(radius, radius, BeamLength));
            return marker;
        }

        static bool IsLit(PlayerLife life)
        {
            var flashlight = life.GetComponent<PlayerFlashlight>();
            return flashlight != null && flashlight.IsOn.Value;
        }

        void ClearPeople()
        {
            foreach (var marker in heroMarkers.Values.Concat(beamMarkers.Values))
            {
                Drop(marker);
            }

            heroMarkers.Clear();
            beamMarkers.Clear();
        }

        void Drop(GameObject marker)
        {
            if (marker != null)
            {
                anchors.Remove(marker);
                Destroy(marker);
            }
        }

        static Mesh BuildCone()
        {
            var vertices = new List<Vector3> { Vector3.zero };
            for (var i = 0; i < ConeSides; i++)
            {
                var angle = i * Mathf.PI * 2f / ConeSides;
                vertices.Add(new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 1f));
            }

            var triangles = new List<int>();
            for (var i = 0; i < ConeSides; i++)
            {
                var a = 1 + i;
                var b = 1 + (i + 1) % ConeSides;
                triangles.AddRange(new[] { 0, a, b, 0, b, a });
            }

            var mesh = new Mesh { name = "TraitorSightCone" };
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
