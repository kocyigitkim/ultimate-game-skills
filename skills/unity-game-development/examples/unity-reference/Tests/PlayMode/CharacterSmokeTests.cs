using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace AGDL.Reference.Tests
{
    public class CharacterSmokeTests
    {
        [UnityTest]
        public IEnumerator MotorMovesAndStopsAtWall()
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            var player = new GameObject("AGDL test character");
            try {
                ground.transform.position = new Vector3(0,-0.5f,0);
                ground.transform.localScale = new Vector3(20,1,20);
                wall.transform.position = new Vector3(2,1,0);
                wall.transform.localScale = new Vector3(0.2f,2,5);
                player.transform.position = new Vector3(0,1.01f,0);
                var controller = player.AddComponent<CharacterController>();
                controller.height = 2; controller.radius = 0.4f;
                var motor = player.AddComponent<PlanarCharacter>();
                Physics.SyncTransforms();
                yield return null;
                for(int i=0;i<100;i++) { motor.Tick(Vector2.right,false,0.02f); yield return null; }
                Assert.Greater(player.transform.position.x, 0.8f);
                Assert.Less(player.transform.position.x, 1.75f);
            } finally { Object.Destroy(player); Object.Destroy(wall); Object.Destroy(ground); }
            yield return null;
        }
    }
}
