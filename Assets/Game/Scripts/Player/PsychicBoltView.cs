using System.Collections.Generic;
using Game.Core;
using Unity.Netcode;
using UnityEngine;

namespace Game.Player
{
    public sealed class PsychicBoltView : MonoBehaviour
    {
        const float CoreSize = 0.14f;
        const float TrailSeconds = 0.35f;

        static readonly Color Glow = new(0.62f, 0.3f, 1f);

        [SerializeField] Material boltMaterial;

        sealed class Flight
        {
            public GameObject Body;
            public Transform Target;
            public Vector3 Direction;
            public bool Homing;
            public float Travelled;
        }

        readonly List<Flight> flights = new();

        public void Launch(NetworkObject target, Vector3 origin, Vector3 direction, bool homing)
        {
            flights.Add(new Flight
            {
                Body = CreateBody(origin),
                Target = target != null ? target.transform : null,
                Direction = direction.normalized,
                Homing = homing,
            });
        }

        void Update()
        {
            for (var i = flights.Count - 1; i >= 0; i--)
            {
                if (!Step(flights[i], Time.deltaTime))
                {
                    End(flights[i]);
                    flights.RemoveAt(i);
                }
            }
        }

        bool Step(Flight flight, float deltaTime)
        {
            var body = flight.Body.transform;
            if (flight.Homing)
            {
                var alive = flight.Target != null && Living.Is(flight.Target);
                var position = body.position;
                var chest = alive ? flight.Target.position + Vector3.up * PsychicCaster.ChestHeight : position;
                var state = PsychicFlight.Advance(ref position, chest, alive, deltaTime);
                body.position = position;
                return state == FlightState.Flying;
            }

            var step = PsychicRules.BoltSpeed * deltaTime;
            if (flight.Travelled + step > PsychicRules.Range
                || Physics.Raycast(body.position, flight.Direction, out var hit, step, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                && !hit.transform.IsChildOf(transform) && (flight.Target == null || !hit.transform.IsChildOf(flight.Target)))
            {
                return false;
            }

            body.position += flight.Direction * step;
            flight.Travelled += step;
            return true;
        }

        GameObject CreateBody(Vector3 origin)
        {
            var body = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            body.name = "PsychicBolt";
            Destroy(body.GetComponent<Collider>());
            body.transform.SetPositionAndRotation(origin, Quaternion.identity);
            body.transform.localScale = Vector3.one * CoreSize;
            var renderer = body.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = boltMaterial;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            var trail = body.AddComponent<TrailRenderer>();
            trail.sharedMaterial = boltMaterial;
            trail.time = TrailSeconds;
            trail.startWidth = CoreSize;
            trail.endWidth = 0f;
            trail.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            var light = body.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = Glow;
            light.range = 3f;
            light.intensity = 2f;
            light.shadows = LightShadows.None;
            return body;
        }

        static void End(Flight flight)
        {
            if (flight.Body == null)
            {
                return;
            }

            flight.Body.GetComponent<MeshRenderer>().enabled = false;
            flight.Body.GetComponent<Light>().enabled = false;
            Destroy(flight.Body, TrailSeconds);
        }

        void OnDestroy()
        {
            foreach (var flight in flights)
            {
                if (flight.Body != null)
                {
                    Destroy(flight.Body);
                }
            }

            flights.Clear();
        }
    }
}
