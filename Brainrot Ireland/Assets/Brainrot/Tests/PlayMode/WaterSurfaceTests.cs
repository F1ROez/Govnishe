using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Brainrot.Tests
{
    public sealed class WaterSurfaceTests
    {
        Scene scene,previous;
        [UnitySetUp]public IEnumerator Setup(){
            Assert.IsNull(GameManager.Instance,"Run world tests without an active game.");
            previous=SceneManager.GetActiveScene();scene=SceneManager.CreateScene("Water surface "+System.Guid.NewGuid());
            SceneManager.SetActiveScene(scene);WorldBuilder.Build();yield return null;
        }
        [UnityTearDown]public IEnumerator Cleanup(){
            if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);
            if(scene.IsValid()&&scene.isLoaded)yield return SceneManager.UnloadSceneAsync(scene);
        }
        [Test]public void TropicalWaterKeepsAuthoredPaletteInOneVisualOnlyPass(){
            var ocean=GameObject.Find("Endless ocean");Assert.IsNotNull(ocean);
            Assert.IsNull(ocean.GetComponent<Collider>(),"A visual ocean must not block gameplay or dashes.");
            var material=ocean.GetComponent<Renderer>().sharedMaterial;Assert.IsNotNull(material);
            Assert.AreEqual("Brainrot/TropicalWater",material.shader.name);Assert.AreEqual(1,material.passCount);
            var tuning=GameBalance.Current.Ocean;
            Assert.AreEqual(tuning.DeepColor,material.GetColor("_BaseColor"));Assert.AreEqual(tuning.ShallowColor,material.GetColor("_ShallowColor"));
            Assert.AreEqual(tuning.WaveSpeed,material.GetFloat("_WaveSpeed"),.001f);
            Assert.AreEqual(tuning.WaveScale,material.GetFloat("_WaveScale"),.001f);
            Assert.AreEqual(tuning.WaveStrength,material.GetFloat("_WaveStrength"),.001f);
            Assert.IsTrue(material.HasProperty("_FoamColor"));Assert.IsTrue(material.HasProperty("_CausticStrength"));
            Assert.IsTrue(material.HasProperty("_Shoreline"));Assert.Greater(material.GetVector("_Shoreline").w,1);
            Assert.AreEqual(tuning.SwellHeight,material.GetFloat("_SwellHeight"),.001f);
            Assert.AreEqual(tuning.SwellLength,material.GetFloat("_SwellLength"),.001f);
            Assert.AreEqual(tuning.ReflectionStrength,material.GetFloat("_ReflectionStrength"),.001f);
            Assert.AreEqual(tuning.FoamStrength,material.GetFloat("_FoamStrength"),.001f);
            Assert.AreEqual(UnityEngine.Rendering.ShadowCastingMode.Off,ocean.GetComponent<Renderer>().shadowCastingMode);
            Assert.IsFalse(ocean.GetComponent<MeshFilter>().sharedMesh.isReadable,"Immutable GPU waves must release their CPU mesh copy.");
        }
        [Test]public void OceanGridHasNoCracksAndKeepsEveryTriangleUpwardWithinItsBudget(){
            var mesh=OceanSurface.BuildMesh();
            try{
                Assert.Less(mesh.vertexCount,25000);Assert.Greater(mesh.vertexCount,1000);
                var vertices=mesh.vertices;var triangles=mesh.triangles;
                var edges=new System.Collections.Generic.Dictionary<(int,int),int>();
                for(int i=0;i<triangles.Length;i+=3){
                    int a=triangles[i],b=triangles[i+1],c=triangles[i+2];
                    Assert.Greater(Vector3.Cross(vertices[b]-vertices[a],vertices[c]-vertices[a]).y,0,"Ocean must render from above without backface holes.");
                    int[] face={a,b,c};
                    for(int j=0;j<3;j++){
                        int first=Mathf.Min(face[j],face[(j+1)%3]),last=Mathf.Max(face[j],face[(j+1)%3]);
                        var edge=(first,last);edges.TryGetValue(edge,out int count);edges[edge]=count+1;
                    }
                }
                int boundary=0;foreach(var edge in edges.Values){Assert.That(edge,Is.InRange(1,2));if(edge==1)boundary++;}
                Assert.AreEqual(512,boundary,"Only the inner hidden circle and outer horizon may have open edges; all ring seams must be joined.");
                Assert.GreaterOrEqual(mesh.bounds.extents.y,5);Assert.GreaterOrEqual(mesh.bounds.extents.x,2400);
            }finally{Object.DestroyImmediate(mesh);}
        }
        [UnityTest]public IEnumerator PalmAnimationDoesNotDirtyTransformsWhilePaused(){
            var crown=new GameObject("Stationary paused crown");var sway=crown.AddComponent<WorldPalmSway>();sway.Phase=1.7f;
            yield return null;float previousScale=Time.timeScale;var rotation=crown.transform.localRotation;
            try{
                Time.timeScale=0;yield return null;crown.transform.hasChanged=false;yield return null;
                Assert.AreEqual(rotation,crown.transform.localRotation);Assert.IsFalse(crown.transform.hasChanged);
            }finally{Time.timeScale=previousScale;Object.DestroyImmediate(crown);}
        }
    }
}
