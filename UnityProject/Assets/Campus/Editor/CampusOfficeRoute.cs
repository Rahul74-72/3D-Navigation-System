using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

namespace Campus.Editor
{
    public static class CampusOfficeRoute
    {
        public static void Apply(Transform building, NavMeshData navigation)
        {
            foreach(string side in new[]{"Original","Duplicate"})
            {
                var hinge=building.GetComponentsInChildren<Transform>(true).Single(t=>t.name=="OFFICE_"+side+"_F1_CorridorDoor_Hinge");
                hinge.localRotation=Quaternion.identity;
                var door=hinge.GetComponentsInChildren<MeshFilter>(true).Single(m=>m.name.EndsWith("_CorridorDoor"));
                if(door.GetComponent<MeshCollider>()==null)door.gameObject.AddComponent<MeshCollider>().sharedMesh=door.sharedMesh;
            }
            Physics.SyncTransforms();
            var sources=new List<NavMeshBuildSource>();
            var reversed=new List<Mesh>();
            // The imported collision set omits corridor slabs and stair treads. Bake actual meshes.
            foreach(var filter in building.GetComponentsInChildren<MeshFilter>())
            {
                string name=filter.name.ToUpperInvariant();
                if(filter.GetComponent<TMPro.TMP_Text>()!=null || filter.sharedMesh==null || name.StartsWith("NAV") || name.StartsWith("ANIM") || name.Contains("LABEL") || name.Contains("QR_") || name.Contains("_SIGN"))continue;
                var mesh=filter.sharedMesh;
                if(filter.transform.localToWorldMatrix.determinant<0)
                {
                    mesh=UnityEngine.Object.Instantiate(mesh);
                    for(int sub=0;sub<mesh.subMeshCount;sub++)
                    {var indices=mesh.GetTriangles(sub);for(int i=0;i<indices.Length;i+=3){int temp=indices[i];indices[i]=indices[i+2];indices[i+2]=temp;}mesh.SetTriangles(indices,sub);}
                    reversed.Add(mesh);
                }
                sources.Add(new NavMeshBuildSource{shape=NavMeshBuildSourceShape.Mesh,sourceObject=mesh,transform=filter.transform.localToWorldMatrix,area=0});
            }
            Debug.Log("OFFICE_BAKE_SOURCES "+sources.Count);
            var settings=NavMesh.GetSettingsByIndex(0);
            settings.agentRadius=.18f;settings.agentHeight=1.65f;settings.agentSlope=45;settings.agentClimb=.2f;
            settings.minRegionArea=.1f;settings.overrideVoxelSize=true;settings.voxelSize=.04f;
            try
            {
                if(!NavMeshBuilder.UpdateNavMeshData(navigation,settings,sources,new Bounds(new Vector3(3.7f,6,9),new Vector3(90,30,80))))
                    throw new System.InvalidOperationException("Office route NavMesh rebuild failed.");
            }
            finally{foreach(var mesh in reversed)UnityEngine.Object.DestroyImmediate(mesh);}
            EditorUtility.SetDirty(navigation);
        }

    }
}


