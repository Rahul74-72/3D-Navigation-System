using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Campus.Editor
{
    public static class CampusBuildingB
    {
        public static void Apply(Transform building)
        {
            var existing=building.Find("Building B modeled stairs");
            if(existing!=null&&existing.Find("Building B stair flights")==null){Object.DestroyImmediate(existing.gameObject);existing=null;}
            if(existing==null)
            {
                var source=building.GetComponentsInChildren<Transform>(true).Single(t=>t.name=="VIDEO_STAIR_Integrated_3p3m");
                var wrapper=new GameObject("Building B modeled stairs").transform;wrapper.SetParent(building,true);
                wrapper.position=new Vector3(7.4f,0,0);wrapper.localScale=new Vector3(-1,1,1);
                var stairs=Object.Instantiate(source.gameObject,wrapper);
                stairs.name="Building B stair flights";
                stairs.transform.localPosition=source.position;stairs.transform.localRotation=source.rotation;stairs.transform.localScale=source.lossyScale;
                foreach(var child in stairs.GetComponentsInChildren<Transform>())if(child!=stairs.transform)child.name="B_"+child.name;
            }
            var all=building.GetComponentsInChildren<MeshFilter>(true);
            var material=all.Single(f=>f.name=="OFFICE_Duplicate_F1_EntryPier0").GetComponent<Renderer>().sharedMaterial;
            var parent=building.Find("Building B office extensions");
            if(parent==null){parent=new GameObject("Building B office extensions").transform;parent.SetParent(building,true);}
            for(int floor=1;floor<=4;floor++)
            {
                float y=(floor-1)*3.3f;
                string prefix="OFFICE_Duplicate_F"+floor;
                var front=all.Single(f=>f.name==prefix+"_EntryPier0");
                // Absolute bounds make repeated scene preparation idempotent.
                float dz=-7.05f-front.GetComponent<Renderer>().bounds.center.z;
                front.transform.position+=Vector3.forward*dz;
                Cube(parent,"B-F"+floor+" office right extension",new Vector3(17.375f,y+1.65f,-7.5f),new Vector3(.1f,3.3f,1),material);
                Cube(parent,"B-F"+floor+" office entry return",new Vector3(10.5f,y+1.65f,-7.5f),new Vector3(.1f,3.3f,1),material);
                var floorMaterial=all.Single(f=>f.name=="FloorBase_Duplicate_Office_F"+floor).GetComponent<Renderer>().sharedMaterial;
                Cube(parent,"B-F"+floor+" office floor extension",new Vector3(13.94f,y+.02f,-7.5f),new Vector3(6.88f,.08f,1),floorMaterial);
                // A real landing joins the copied flights to the corridor and outer gallery.
                Cube(parent,"B-F"+floor+" stair entry landing",new Vector3(13.4f,y+.02f,4.65f),new Vector3(5.5f,.08f,3.3f),floorMaterial);
                for(int room=1;room<=6;room++)
                {
                    var f=all.Single(m=>m.name=="FloorBase_Duplicate_Classroom_"+room+"_F"+floor);
                    var bounds=f.GetComponent<Renderer>().bounds;
                    float oldWidth=bounds.size.x;
                    if(bounds.min.x>10.66f)
                    {
                        float extra=bounds.min.x-10.65f;
                        var scale=f.transform.localScale;scale.x*=((oldWidth+extra)/oldWidth);f.transform.localScale=scale;
                        f.transform.position-=Vector3.right*(extra*.5f);
                    }
                }
            }
            Physics.SyncTransforms();
        }

        static void Cube(Transform parent,string name,Vector3 position,Vector3 size,Material material)
        {
            var t=parent.Find(name);var go=t==null?GameObject.CreatePrimitive(PrimitiveType.Cube):t.gameObject;
            go.name=name;go.transform.SetParent(parent,true);go.transform.position=position;go.transform.localScale=size;
            go.GetComponent<Renderer>().sharedMaterial=material;
        }
    }
}
