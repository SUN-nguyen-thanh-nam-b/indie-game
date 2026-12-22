using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Game.Core;
using Game.House;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Game.Tests.EditMode
{
    public sealed class AtmosphereTests
    {
        const string VolumePath = "Assets/Game/Art/HouseVolume.asset";
        const string ScenePath = "Assets/Game/Scenes/GreyboxHouse.unity";
        const string SealTexturePath = "Assets/Game/Art/Textures/seal/seal_circle.png";

        [Test]
        public void House_volume_darkens_the_edges_and_drains_colour()
        {
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(VolumePath);

            Assert.That(profile, Is.Not.Null);
            Assert.That(profile.TryGet(out Vignette vignette) && vignette.intensity.overrideState, Is.True);
            Assert.That(vignette.intensity.value, Is.EqualTo(0.35f).Within(1e-4f));
            Assert.That(profile.TryGet(out FilmGrain grain) && grain.intensity.overrideState, Is.True);
            Assert.That(grain.intensity.value, Is.EqualTo(0.25f).Within(1e-4f));
            Assert.That(profile.TryGet(out ColorAdjustments colour) && colour.saturation.overrideState, Is.True);
            Assert.That(colour.saturation.value, Is.EqualTo(-20f).Within(1e-4f));
        }

        [Test]
        public void House_scene_is_darker_with_close_fog()
        {
            var scene = File.ReadAllText(ScenePath);

            Assert.That(Setting(scene, "m_Fog"), Is.EqualTo("1"));
            Assert.That(Setting(scene, "m_FogMode"), Is.EqualTo("1"), "linear");
            Assert.That(float.Parse(Setting(scene, "m_LinearFogStart")), Is.EqualTo(3f).Within(1e-4f));
            Assert.That(float.Parse(Setting(scene, "m_LinearFogEnd")), Is.EqualTo(18f).Within(1e-4f));
            Assert.That(Setting(scene, "m_AmbientSkyColor"), Is.EqualTo("{r: 0.02, g: 0.022, b: 0.03, a: 1}"));
        }

        [Test]
        public void Player_camera_stops_where_the_fog_is_solid()
        {
            var scene = File.ReadAllText(ScenePath);
            var fogEnd = float.Parse(Setting(scene, "m_LinearFogEnd"));
            var player = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Prefabs/Player.prefab");
            var camera = player.GetComponentInChildren<Camera>(true);

            Assert.That(camera.farClipPlane, Is.InRange(fogEnd, fogEnd + 3f));
            Assert.That(camera.clearFlags, Is.EqualTo(CameraClearFlags.SolidColor));
            Assert.That("{r: " + Round(camera.backgroundColor.r) + ", g: " + Round(camera.backgroundColor.g) + ", b: " + Round(camera.backgroundColor.b) + ", a: 1}",
                Is.EqualTo(Setting(scene, "m_FogColor")), "the cleared sky matches the fog");
        }

        static string Round(float value) => System.Math.Round(value, 3).ToString(System.Globalization.CultureInfo.InvariantCulture);

        [Test]
        public void Player_camera_renders_post_processing()
        {
            var player = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Prefabs/Player.prefab");
            var camera = player.GetComponentInChildren<Camera>(true);

            Assert.That(camera.GetComponent<UniversalAdditionalCameraData>()?.renderPostProcessing, Is.True);
        }

        [Test]
        public void Seal_texture_is_a_ring_on_a_transparent_background()
        {
            Assert.That(File.Exists(SealTexturePath), Is.True, SealTexturePath);
            var texture = new Texture2D(2, 2);
            texture.LoadImage(File.ReadAllBytes(SealTexturePath));
            var pixels = texture.GetPixels32();
            var opaque = pixels.Count(p => p.a > 128) / (float)pixels.Length;

            Assert.That(texture.width, Is.EqualTo(1024));
            Assert.That(texture.height, Is.EqualTo(1024));
            Assert.That(texture.GetPixel(4, 4).a, Is.EqualTo(0f));
            Assert.That(texture.GetPixel(512, 512).a, Is.EqualTo(0f), "the centre is left open");
            Assert.That(opaque, Is.InRange(0.04f, 0.4f));
            Object.DestroyImmediate(texture);
        }

        [Test]
        public void Seal_disc_shows_the_circle_and_glows_red()
        {
            var seal = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Prefabs/Seal.prefab");
            var material = seal.transform.Find("Disc").GetComponent<Renderer>().sharedMaterial;
            var emission = material.GetColor("_EmissionColor");

            Assert.That(material.GetTexture("_BaseMap"), Is.EqualTo(AssetDatabase.LoadAssetAtPath<Texture2D>(SealTexturePath)));
            AssertKeepsGlowing(material);
            Assert.That(emission.r, Is.GreaterThan(3f * emission.g).And.GreaterThan(3f * emission.b));
        }

        [Test]
        public void Monster_eyes_keep_glowing()
        {
            AssertKeepsGlowing(AssetDatabase.LoadAssetAtPath<Material>("Assets/Game/Materials/MonsterEyes.mat"));
        }

        static void AssertKeepsGlowing(Material material)
        {
            Assert.That(material.globalIlluminationFlags & MaterialGlobalIlluminationFlags.RealtimeDirectEmission,
                Is.Not.EqualTo(MaterialGlobalIlluminationFlags.None), $"{material.name}: URP drops _EMISSION without this flag");
            Assert.That(material.IsKeywordEnabled("_EMISSION"), Is.True, material.name);
        }

        [Test]
        public void Each_room_has_one_warm_shadowed_light_hanging_in_its_lamp()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<RoomCatalog>("Assets/Game/House/RoomCatalog.asset");
            foreach (var room in catalog.AllRooms)
            {
                var lights = room.Prefab.GetComponentsInChildren<Light>(true);
                var main = lights.Single(l => l.shadows != LightShadows.None);
                Assert.That(lights.Count(l => l.shadows != LightShadows.None), Is.EqualTo(1), room.Id);
                Assert.That(main.useColorTemperature, Is.True, room.Id);
                Assert.That(main.colorTemperature, Is.EqualTo(2700f), room.Id);

                var lamp = room.Prefab.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => IsLamp(t) && Above(t, main));
                if (lamp == null)
                {
                    Assert.That(room.Id, Is.EqualTo("stairs_lower"), "only the ramp room has no hanging lamp");
                    continue;
                }

                var offset = main.transform.position - lamp.position;
                Assert.That(new Vector2(offset.x, offset.z).magnitude, Is.LessThan(0.01f), room.Id);
                Assert.That(-offset.y, Is.InRange(0.6f, 0.9f), $"{room.Id}: below the shade, not inside it");
                Assert.That(lamp.GetComponentsInChildren<Renderer>().All(r => r.shadowCastingMode == ShadowCastingMode.Off), Is.True, room.Id);
            }
        }

        [TestCase("parlor")]
        [TestCase("hall")]
        [TestCase("dining_room")]
        [TestCase("library")]
        [TestCase("gallery")]
        [TestCase("bedroom")]
        public void Grand_rooms_hang_their_main_light_in_a_chandelier(string roomId)
        {
            var catalog = AssetDatabase.LoadAssetAtPath<RoomCatalog>("Assets/Game/House/RoomCatalog.asset");
            var parlor = catalog.AllRooms.Single(r => r.Id == roomId).Prefab;
            var main = parlor.GetComponentsInChildren<Light>(true).Single(l => l.shadows != LightShadows.None);
            var chandelier = parlor.transform.Cast<Transform>().Where(t => t.name == "chandelier_02").ToList();

            Assert.That(chandelier, Has.Count.EqualTo(1));
            Assert.That(Above(chandelier[0], main), Is.True);
            Assert.That(chandelier[0].position.y, Is.EqualTo(HouseGrid.RoomHeight).Within(0.01f), "hangs from the ceiling");
            var model = chandelier[0].GetChild(0);
            Assert.That(model.localPosition.y, Is.EqualTo(-PropSizes.Of("chandelier_02").y).Within(0.01f), "the model hangs under the mount");
        }

        static bool IsLamp(Transform t) => t.name.StartsWith("pendant_lantern") || t.name == "chandelier_02";

        static bool Above(Transform lamp, Light light)
        {
            var offset = light.transform.position - lamp.position;
            return new Vector2(offset.x, offset.z).magnitude < 0.01f;
        }

        static string Setting(string scene, string key)
        {
            var match = Regex.Match(scene, $@"^\s+{key}: (.+)$", RegexOptions.Multiline);
            Assert.That(match.Success, Is.True, key);
            return match.Groups[1].Value.Trim();
        }
    }
}
