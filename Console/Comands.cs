using Assets.GameLogic.Objects;
using Assets.Infrastructure.Core;
using Assets.Infrastructure.ServiceLocator;
using Assets.Infrastructure.ObjectManager;
using Assets.Tools.Console.Logic;
using UnityEngine;

namespace Assets.Tools.Console
{
    public class Comands
    {
        [Callable("test")]
        public void TestMethod()
        {
            Debug.Log("TestMethod вызван");
        }
        [Callable("test0")]
        public void TestMethod0(string message)
        {
            Debug.Log($"TestMethod вызван: {message}");
        }


        GameManager a1 = ServiceContainer.Get<GameManager>();

        [Callable("StartGame")]
        public void StartGame() => a1.StartGame();

        [Callable("PausedGame")]
        public void GameOver() => a1.PausedGame();

        [Callable("WinGame")]
        public void WinGame() => a1.WinGame();

        [Callable("GoToMenu")]
        public void GoToMenu() => a1.GoToMenu();



        DynamicManager a2 = ServiceContainer.Get<DynamicManager>();

        [Callable("Push")]
        public void PushObj(GameObject gameObject, Vector3 endV3)
            => a2.PushInDirectionLogic(gameObject, endV3);

        [Callable("Push")]
        public void PushObj(GameObject gameObject, Vector3 endV3, Vector3 startV3) =>
        a2.PushInDirectionLogic(gameObject, endV3, startV3);

        [Callable("Teleport")]
        public void Teleport(GameObject gameObject, Vector3 newPosition) =>
            a2.TeleportLogic(gameObject, newPosition);

        [Callable("Delete")]
        public void DeleteObject(GameObject gameObject) =>
            a2.DeleteObjectLogic(gameObject);
        /*
        [Callable("Spawn")]
        public void Spawn(GameObject gameObject, Vector3 worldPosition) =>
            a2.SpawnObject(gameObject, worldPosition);

        [Callable("Spawn")]
        public void Spawn(GameObject gameObject) =>
            a2.SpawnObject(gameObject);
        */




        [Callable("SetTarget")] // SetTarget(object Table)
        public void SetTarget(GameObject newTarget) =>
            ServiceContainer.Get<CameraManager>().SetTarget(newTarget);

        [Callable("Tree")]
        public void TreeDependency() => 
            ServiceContainer.Get<UILogic>().
            ConsoleWrite(ServiceContainer.GetDependencyGraph());


        [Callable("RestartRound")]
        public void RestartRound() =>
            ServiceContainer.Get<ObjectInitializer>().RestartRound();

    }
}
// StartGame()
// Push(object Ball0, vector3 {1,1,0}, vector3 {3.115921e-05,1,7.064259e-09})
// Teleport(object Ball0, vector3 {0,2,0})
// Delete(object Ball0)ё
// Spawn(object Ball0)