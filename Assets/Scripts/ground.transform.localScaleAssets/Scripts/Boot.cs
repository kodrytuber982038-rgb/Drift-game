// language: C#, file: Boot.cs, target: Unity 2021 LTS, Android
// Сцена целиком из кода: земля, машина, камера, свет. Редактор не нужен.
using UnityEngine;

public static class Boot
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.transform.localScale = new Vector3(100, 1, 100);

        var car = new GameObject("DriftCar");
        car.AddComponent<Rigidbody>();
        car.AddComponent<DriftCar>();
        car.transform.position = new Vector3(0, 0.5f, 0);

        var camGo = new GameObject("MainCamera");
        camGo.AddComponent<Camera>();
        camGo.tag = "MainCamera";
        camGo.AddComponent<FollowCamera>().target = car.transform;

        var lightGo = new GameObject("Sun");
        var l = lightGo.AddComponent<Light>();
        l.type = LightType.Directional;
        lightGo.transform.rotation = Quaternion.Euler(50, -30, 0);
    }
}
