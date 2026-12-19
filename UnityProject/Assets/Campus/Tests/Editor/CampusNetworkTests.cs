using System.Linq;
using Campus.Navigation;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

public sealed class CampusNetworkTests
{
    NavMeshDataInstance handle;
    CampusData data;
    [SetUp] public void Load(){handle=NavMesh.AddNavMeshData(AssetDatabase.LoadAssetAtPath<NavMeshData>("Assets/Navigation/CampusFirstFloorWalkable.asset"));data=CampusData.Provisional();}
    [TearDown] public void Unload(){handle.Remove();}

    [TestCase("A-F0-R1")][TestCase("B-F0-R1")]
    public void MultiplePhysicalRoutesExist(string id)
    {
        var room=data.rooms.Single(r=>r.id==id);var network=new CampusRouteNetwork();
        var paths=network.FindRoutes(data.checkpoints[room.building=="A"?0:1].position,room.position,null);
        Assert.GreaterOrEqual(paths.Count,2);
        foreach(var path in paths)for(int i=1;i<path.Length;i++)
        {
            Assert.IsTrue(CampusRouting.TryRoute(path[i-1],path[i],out var segment,out var error),error);
            Assert.LessOrEqual(CampusRouting.Length(segment.corners),Vector3.Distance(path[i-1],path[i])+.15f,"Route segment cuts across an obstacle");
        }
    }
    [Test] public void BlockedShortestRouteUsesSafeAlternative()
    {
        var start=data.checkpoints[0].position;var end=data.rooms.Single(r=>r.id=="A-F0-R1").position;
        Assert.IsTrue(CampusRouting.TryRoute(start,end,out var direct,out _));
        var point=CampusRouting.Ahead(direct.corners,12);
        var hazards=new[]{new Bounds(point+Vector3.up*.8f,new Vector3(1.86f,2,1.86f))};
        Assert.IsFalse(CampusRouteNetwork.Clear(direct.corners,hazards));
        var routes=new CampusRouteNetwork().FindRoutes(start,end,hazards);
        Assert.Greater(routes.Count,0);foreach(var route in routes)Assert.IsTrue(CampusRouteNetwork.Clear(route,hazards));
    }
    [Test] public void FullyBlockedDestinationNeverReturnsUnsafeFallback()
    {
        var end=data.rooms[0].position;var hazards=new[]{new Bounds(end,new Vector3(5,3,5))};
        Assert.AreEqual(0,new CampusRouteNetwork().FindRoutes(data.checkpoints[0].position,end,hazards).Count);
    }
    [Test] public void EveryBuildingBClassroomConnectsFromItsFloorCheckpoint()
    {
        foreach(var room in data.rooms.Where(r=>r.building=="B"&&r.id.Contains("-R")))
        {
            var checkpoint=data.checkpoints.Single(c=>c.id=="b-f"+room.floor);
            Assert.IsTrue(CampusRouting.TryRoute(checkpoint.position,room.position,out _,out var error),room.id+": "+error);
        }
    }
    [Test] public void BuildingBOfficeTouchesClassroomAndPreservesCorridorWall()
    {
        var scene=UnityEditor.SceneManagement.EditorSceneManager.OpenScene(Campus.Editor.CampusBuild.ScenePath,UnityEditor.SceneManagement.OpenSceneMode.Additive);
        try
        {
            var root=scene.GetRootGameObjects().Single(g=>g.name=="Campus_Main_Gates_Model");var meshes=root.GetComponentsInChildren<MeshFilter>(true);
            for(int f=1;f<=4;f++)
            {
                var wall=meshes.Single(m=>m.name=="OFFICE_Duplicate_F"+f+"_EntryPier0").GetComponent<Renderer>().bounds;
                Assert.AreEqual(-7,wall.max.z,.015);
                string name=f==1?"Ground_CorridorWall_Duplicate_segment_end":"CorridorGap_Duplicate_F"+f+"_wall_end";
                var corridor=meshes.Single(m=>m.name==name).GetComponent<Renderer>().bounds;
                Assert.AreEqual(9.15f,corridor.center.x,.01);Assert.AreEqual(-6.25f,corridor.center.z,.01);
            }
            Assert.NotNull(root.transform.Find("Building B modeled stairs"));
        }
        finally{UnityEditor.SceneManagement.EditorSceneManager.CloseScene(scene,true);}
    }
    [Test] public void BuildingBUpperFloorsUseModeledStairTreads()
    {
        foreach(int floor in new[]{1,2,3})
        {
            var room=data.rooms.Single(r=>r.id=="B-F"+floor+"-R1");
            Assert.IsTrue(CampusRouting.TryRoute(data.checkpoints[1].position,room.position,out var path,out var error),error);
            Assert.IsTrue(path.corners.Any(p=>p.x>10&&p.y>1&&p.y<3.2f));
        }
    }
    [Test] public void ReceptionAndAllThreeClassroomPartsAreConnected()
    {
        var gate=data.checkpoints[1].position;
        foreach(var end in new[]{new Vector3(11.8f,.01f,-3.15f),new Vector3(11.8f,.01f,-5.45f),new Vector3(14.25f,.01f,-4.5f),new Vector3(16.8f,.07f,-6.45f)})
            Assert.IsTrue(CampusRouting.TryRoute(gate,end,out _,out var error),end+": "+error);
        Assert.IsTrue(NavMesh.Raycast(new Vector3(11.8f,.01f,-3.15f),new Vector3(11.8f,.01f,-5.45f),out _,NavMesh.AllAreas),"Partition must separate door rooms");
    }
    [Test] public void BuildingBRequestedRoomNamesAreSearchable()
    {
        Assert.AreEqual(2,data.Search("Canteen",0,"B").Length);
        Assert.AreEqual("B-F0-R4",data.Search("Sports Room",0,"B").Single().id);
        Assert.AreEqual("B-F0-R3",data.Search("Seminar Room",0,"B").Single().id);
        Assert.AreEqual(0,data.Search("IoT Lab",0,"B").Length);
    }
}
