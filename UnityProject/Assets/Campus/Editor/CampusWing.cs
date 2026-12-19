using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using Campus.Navigation;
using TMPro;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

namespace Campus.Editor {
public static class CampusWing {
    const string RootName="IoT wing and stair guards";
    
    static Transform parent;
    static Material steel,wall,slab,door,glass,trim;
    static Material Finish(Material sample,string name,Color tint){
#if UNITY_EDITOR
        string path="Assets/Campus/Materials/Wing_"+name+".mat";
        var saved=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(saved!=null)return saved;
#endif
        var mat=new Material(sample){name="Wing "+name,color=tint};
        if(mat.HasProperty("_BaseMap"))mat.SetTexture("_BaseMap",null);
#if UNITY_EDITOR
        AssetDatabase.CreateAsset(mat,path);
#endif
        return mat;
    }
    static Transform Group(Transform p,string name){
        var g=new GameObject(name).transform;g.SetParent(p,true);return g;
    }
    static Transform Box(string name,float x,float y,float z,float w,float h,float d,Material mat){
        var o=GameObject.CreatePrimitive(PrimitiveType.Cube);o.name=name;
        var t=o.transform;t.SetParent(parent,true);t.position=new Vector3(x,y,z);
        t.localScale=new Vector3(w,h,d);o.GetComponent<MeshRenderer>().sharedMaterial=mat;return t;
    }
    static HashSet<Vector3Int> posts;
    static void Rail(Vector3 a,Vector3 b){
        var delta=b-a;var mid=(a+b)*.5f;
        int count=Mathf.CeilToInt(delta.magnitude/1.35f);
        for(int j=0;j<=count;j++){
            Vector3 p=Vector3.Lerp(a,b,(float)j/count);
            if(posts.Add(Vector3Int.RoundToInt(p*1000)))Box("Post",p.x,p.y+.515f,p.z,.05f,1.03f,.05f,steel);
        }
        foreach(float h in new[]{.16f,.44f,.72f,1.03f}){
            float size=h>1?.065f:.026f;
            var t=Box("Guard",mid.x,mid.y+h,mid.z,size,size,delta.magnitude,steel);
            t.rotation=Quaternion.LookRotation(delta);
        }
    }
    static void LandingRails(Transform root){
        for(int floor=1;floor<=3;floor++)foreach(bool b in new[]{false,true}){
            parent=Group(root,(b?"B":"A")+" stair guard "+floor);
            float y=3.3f*floor+.055f;
            void Run(float x,float z,float u,float v)=>Rail(new Vector3(x,y,z),new Vector3(u,y,v));
            if(!b){
                Run(-8.29f,3.71f,-8.29f,11.79f);
                Run(-8.29f,11.79f,-3.21f,11.79f);
                Run(-3.21f,11.79f,-3.21f,4.76f);
                Run(-3.21f,4.76f,-4.29f,4.76f);
                Run(-4.29f,4.76f,-4.29f,6.02f);
                Run(-8.29f,3.71f,-7.41f,3.71f);
                Run(-7.41f,3.71f,-7.41f,6.02f);
            }else{
                Run(10.61f,6.26f,10.61f,11.79f);
                Run(10.61f,11.79f,15.69f,11.79f);
                Run(15.69f,11.79f,15.69f,6.26f);
                Run(10.61f,6.26f,11.64f,6.26f);
                Run(14.86f,6.26f,15.69f,6.26f);
            }
        }
    }
    // Local u starts at the courtyard edge and increases towards the outer gallery.
    const float Span=8.5f;
    static float X(bool b,float u)=>b?9.15f+u:-1.75f-u;
    static int Number(bool b,int f,int i)=>22+(b?2*f+i:f==4?9+i:f==0?i:2*f+i);
    static string Key(bool b,int f,int i)=>(b?"B":"A")+"-F"+f+"-WING-"+Number(b,f,i);
    static string RoomTitle(bool b,int number)=>!b&&number==22?"Medical Room":"Classroom "+number;
    static void Stair(bool b,int floor){
        float y=.055f+3.3f*floor;
        Vector3 At(float u,float dy,float z)=>new Vector3(X(b,u),y+dy,z);
        for(int k=0;k<2;k++){
            float u=6.625f+1.25f*k;
            for(int j=0;j<11;j++){
                float top=y+.15f*(1+11*k+j);
                Box("Tread "+(11*k+j+1),X(b,u),top-.095f,34.5f+(k==0?j+.5f:10.5f-j)*.32f,1.25f,.19f,.32f,slab);
            }
            foreach(float side in new[]{-.52f,.52f})
                Rail(At(u+side,.15f+1.65f*k,k==0?34.66f:37.86f),
                     At(u+side,1.65f+1.65f*k,k==0?37.86f:34.66f));
        }
        Box("Half landing",X(b,7.25f),y+1.55f,38.835f,2.5f,.2f,1.63f,slab);
        Rail(At(6.043f,1.65f,37.86f),At(6.043f,1.65f,39.51f));
        Rail(At(8.34f,1.65f,37.86f),At(8.34f,1.65f,39.51f));
        Rail(At(6.043f,1.65f,39.51f),At(8.34f,1.65f,39.51f));
    }
    static void Wing(Transform root,bool b,TextMeshPro label){
        var wing=Group(root,(b?"B":"A")+" rear wing");
        float bay=b?3:2;
        for(int f=0;f<=4;f++){
            float y=.055f+3.3f*f;
            int first=!b&&f>0&&f<4?1:0;
            float start=first*bay;
            parent=Group(wing,f==4?"Roof":"Level "+f);
            Box("Gallery",X(b,4.25f),y-.1f,33.5f,Span,.2f,2,slab);
            Box(f==4?"Roof slab":"Classroom slab",X(b,(6+start)/2),y-.1f,37.075f,6-start,.2f,5.15f,slab);
            if(f==0)Box("Rear stair base",X(b,7.25f),y-.1f,37.075f,2.5f,.2f,5.15f,slab);
            if(b||f==0)Rail(new Vector3(X(b,.045f),y,32.55f),new Vector3(X(b,.045f),y,34.46f));
            // The walls follow the stair perimeter. Each landing opens onto the gallery.
            float highWall=f==4?(b?2.85f:3.10f):3.3f;
            if(!b&&f>0)
                Box("A front corridor wall",X(false,.05f),y+highWall/2,33.5f,.10f,highWall,2,wall);
            Box(b?"B stair-side corridor end":"A tree-side corridor end",X(b,8.46f),y+highWall/2,33.5f,.08f,highWall,2f,wall);
            Box("Stair outside wall",X(b,8.46f),y+highWall/2,37.075f,.08f,highWall,5.15f,wall);
            Box("Stair rear wall",X(b,7.19f),y+highWall/2,39.61f,2.38f,highWall,.08f,wall);
            Box("Stair entrance lintel",X(b,7.19f),y+(highWall+2.45f)/2,34.55f,2.38f,highWall-2.45f,.10f,trim);
            if(f==4){
                if(b)Box("Stair head roof",X(b,7.25f),y+2.95f,37.075f,2.5f,.2f,5.15f,slab);
                Box("Roof exit left wall",X(b,6.64f),y+1.225f,34.55f,1.28f,2.45f,.10f,wall);
                Box("Roof exit right jamb",X(b,8.35f),y+1.225f,34.55f,.14f,2.45f,.10f,trim);
                void Guard(float a,float z,float c,float v)=>Rail(new Vector3(X(b,a),y,z),new Vector3(X(b,c),y,v));
                if(b)Guard(.045f,32.55f,8.455f,32.55f);
                else{
                    // Opening centred on the gallery opposite the stair, with leaves swung onto the roof.
                    Box("A roof gate west wall",-8.485f,y+1.55f,32.58f,3.37f,3.10f,.16f,wall);
                    Box("A roof gate east wall",-3.525f,y+1.55f,32.58f,3.35f,3.10f,.16f,wall);
                    Box("A roof gate lintel",-6,y+2.725f,32.58f,1.6f,.75f,.16f,trim);
                    foreach(int sign in new[]{-1,1}){
                        Box("A roof gate jamb",-6+sign*.76f,y+1.175f,32.58f,.08f,2.35f,.18f,steel);
                        Box("A roof gate open",-6+sign*.75f,y+1.13f,32.13f,.055f,2.22f,.72f,door);
                    }
                }
                if(b){
                    Box("Roof stair inner wall",X(b,5.95f),y+1.425f,37.075f,.1f,2.85f,5.15f,wall);
                    Guard(.045f,34.46f,.045f,39.6f);
                    Guard(.045f,39.6f,5.9f,39.6f);
                    continue;
                }
                Box("A roof over rooms 31 to 33, corridor and stair",X(false,4.25f),y+3.2f,36.075f,Span,.2f,7.15f,slab);
            }else{
                foreach(float u in new[]{6.055f,8.325f})
                    Box("Stair entrance jamb",X(b,u),y+1.225f,34.55f,.11f,2.45f,.10f,trim);
                parent=Group(wing,"Stair "+f+" to "+(f+1));
                Stair(b,f);
            }
            if(!b&&f>0&&f<4){
                parent=Group(wing,"A corridor bay F"+f);
                // The bay is open between the ground classroom and the rooftop slab.
                // Only F1 has a door. Keep it closed and non-traversable over the void.
                float centre=X(false,1.05f);
                if(f==1){
                    foreach(float side in new[]{-1f,1f}){
                        Box("Bay wall pier",centre+side*.725f,y+1.45f,34.56f,.45f,3.3f,.12f,trim);
                        Box("Bay door jamb",centre+side*.473f,y+1.10f,34.56f,.054f,2.20f,.155f,steel);
                    }
                    Box("Bay wall below door",centre,y-.10f,34.56f,1,.20f,.12f,trim);
                    Box("Bay lintel",centre,y+2.65f,34.56f,1,.90f,.12f,trim);
                    Box("Bay door header",centre,y+2.17f,34.56f,.892f,.06f,.155f,steel);
                    Box("A first-floor bay door closed",centre,y+1.07f,34.56f,.892f,2.14f,.065f,door);
                    Box("Bay lock plate",centre+.326f,y+1.04f,34.518f,.075f,.20f,.024f,steel);
                    Box("Bay lever",centre+.27f,y+1.08f,34.476f,.17f,.034f,.06f,steel);
                }else Box("A solid bay front",centre,y+1.45f,34.56f,1.90f,3.3f,.12f,trim);
                Box("A bay exterior closure",X(false,1.05f),y+1.45f,39.59f,1.90f,3.3f,.12f,wall); 
                Box("A outside wall beside opening",X(false,.05f),y+1.45f,37.075f,.10f,3.3f,5.15f,wall);
            }
            int count=b?2:3;
            for(int i=first;i<count;i++){
                int num=Number(b,f,i);
                float u=(i+.5f)*bay,x=X(b,u);
                parent=Group(wing,"Level "+f+" "+RoomTitle(b,num));
                float left=i==first?start+.05f:i*bay;
                Box("Side wall",X(b,left),y+1.55f,37.075f,.10f,3.1f,5.15f,wall);
                if(i==count-1)Box("Stair wall",X(b,5.95f),y+1.55f,37.075f,.10f,3.1f,5.15f,wall);
                float low=i*bay+(i==first?.10f:.05f),high=(i+1)*bay-(i==count-1?.10f:.05f);
                Box("Back wall",X(b,(low+high)/2),y+1.55f,39.59f,high-low,3.1f,.12f,wall);
                Box("Door pier",X(b,(low+u-.5f)/2),y+1.55f,34.56f,u-.50f-low,3.1f,.12f,trim);
                Box("Door pier",X(b,(high+u+.5f)/2),y+1.55f,34.56f,high-u-.50f,3.1f,.12f,trim);
                Box("Lintel",x,y+2.65f,34.56f,1,.9f,.12f,trim);
                Box("Open door",x+.47f,y+1.09f,35.11f,.05f,2.18f,.98f,door);
                foreach(float sign in new[]{-1f,1f}){
                    float wx=x+sign*(bay/4+.22f),width=bay/2-.69f;
                    Box("Window surround",wx,y+1.45f,34.48f,width,1.3f,.035f,steel);
                    Box("Window",wx,y+1.45f,34.45f,width-.075f,1.20f,.03f,glass);
                }
                Box("Nameplate",x,y+2.6f,34.455f,1.46f,.39f,.08f,steel);
                var text=UnityEngine.Object.Instantiate(label,parent);
                text.name="RoomName_"+Key(b,f,i)+"_D1";
                text.text=RoomTitle(b,num);
                text.transform.SetPositionAndRotation(new Vector3(x,y+2.6f,34.40f),Quaternion.identity);
                text.transform.localScale=Vector3.one*2;text.ForceMeshUpdate();
            }
        }
    }
    static void FrontChanges(Transform root,Transform building){
        parent=Group(root,"Building B entrances");
        var items=building.GetComponentsInChildren<Transform>(true);
        foreach(var item in items){
            string n=item.name;
            if(n=="B rectangle cuboid to building"||n=="ROOM_Duplicate_F1_C5_D2_Door"||n=="ROOM_Duplicate_F1_C5_D2_Handle"||
               n=="ROOM_Duplicate_F1_C5_D2_Jamb1"||n=="ROOM_Duplicate_F1_C5_D2_Jamb2"||n=="ROOM_Duplicate_F1_C5_D2_FrameTop"||
               n=="ROOM_Duplicate_F1_C5_D2_Header"||n=="MEASURED_Classroom_5_gate_wall_two_doors_part_2_duplicate_opposite_side"||
               n=="MEASURED_Classroom_5_gate_wall_two_doors_part_3_duplicate_opposite_side"||n=="Reception main entrance lintel"||n=="Reception main door open"||n=="Reception main entrance end pier"||
               n=="Reception old entrance infill"||n=="MEASURED_interzone_bottom_class3_top_extended_5m_duplicate_opposite_side"||
               n=="Gallery access doorway lintel"||n=="Ground_CorridorWall_Duplicate_segment_4"||
               n.StartsWith("ROOM_Duplicate_F1_C5_D1_")||n.StartsWith("ROOM_Duplicate_F1_C6_D")||
               n=="RoomName_B-F0-R5_D1"||n.StartsWith("RoomName_B-F0-R6_"))item.gameObject.SetActive(false);
        }
        Box("Former reception entrance",16.8125f,1.65f,-7.025f,1.125f,3.3f,.15f,wall);
        Box("Former gallery opening",16.8f,1.65f,3,1.1f,3.3f,.10f,wall);
        foreach(var part in items.Where(t=>t.name=="OFFICE_Duplicate_F1_LeftWall_Pier1"||t.name=="OFFICE_Duplicate_F1_LeftWall_Sill"))
            part.gameObject.SetActive(true);
        Box("Reception open door at junction",10.41f,1.09f,-8.54f,.055f,2.16f,1.06f,door);
        Box("Reception threshold",9.9f,.018f,-7.95f,1.1f,.07f,.21f,slab);
        // The opening spans the outer gallery only. Keep the seminar room and washroom sealed.
        Box("Seminar side of gate",13.325f,1.65f,12.5f,5.35f,3.3f,.09f,wall);
        Box("Washroom side of gate",19.975f,1.65f,12.5f,5.35f,3.3f,.09f,wall);
        Box("Stair gate lintel",16.65f,2.8f,12.5f,1.3f,1,.09f,wall);
        foreach(float x in new[]{16.04f,17.26f}) Box("Stair gate jamb",x,1.15f,12.5f,.08f,2.3f,.16f,steel);
        Box("Stair gate header",16.65f,2.26f,12.5f,1.14f,.08f,.16f,steel);
        Box("Gallery gate open",16.12f,1.12f,13.13f,.055f,2.15f,1.12f,door);
        Box("Gallery front north",9.15f,1.65f,4.25f,.07f,3.3f,5.5f,trim);
        Box("Gallery front south",9.15f,1.65f,11.25f,.07f,3.3f,5.5f,trim);
        Box("Gallery lintel",9.15f,2.85f,7.75f,.07f,.9f,1.5f,trim);
        foreach(float z in new[]{7.75f}){
            foreach(float side in new[]{-.71f,.71f})
                Box("Entrance jamb",9.15f,1.2f,z+side,.15f,2.4f,.08f,steel);
            Box("Entrance header",9.15f,2.36f,z,.15f,.08f,1.34f,steel);
            Box("Threshold",9.15f,.013f,z,.28f,.07f,1.34f,slab);
        }
        Box("Court approach",8.70f,-.007f,4.89f,.90f,.10f,7.32f,slab);
        Box("Court path",6.725f,-.007f,2.1f,3.05f,.10f,1.40f,slab);
        foreach(string n in new[]{"OfficeNameplate_B-F0-OFFICE","RoomName_B-F0-OFFICE_D1"}){
            var t=items.First(q=>q.name==n);
            t.SetPositionAndRotation(new Vector3(9.9f,2.65f,n.StartsWith("Office")?-7.86f:-7.829f),Quaternion.Euler(0,180,0));
            if(n.StartsWith("Office"))t.localScale=new Vector3(1.38f,.46f,.05f);
            else {t.localScale=Vector3.one*2;t.GetComponent<TextMeshPro>().ForceMeshUpdate();}
        }
        Box("Canteen left pier",10.65f,1.65f,22.975f,.09f,3.3f,.95f,trim);
        Box("Canteen right pier",10.65f,1.65f,25.325f,.09f,3.3f,1.35f,trim);
        Box("Canteen header",10.65f,2.75f,24.05f,.09f,1.1f,1.20f,trim);
        Box("Canteen open door",11.24f,1.1f,24.60f,1.15f,2.15f,.05f,door);
        foreach(float z in new[]{26.35f,29.05f,31.35f})Box("Canteen infill",10.65f,1.10f,z,.09f,2.2f,.70f,trim);
        foreach(var t in items.Where(t=>t.name=="RoomName_B-F0-R5_D2")){
            var label=t.GetComponent<TextMeshPro>();label.text="Canteen";label.ForceMeshUpdate();
        }
        foreach(var o in building.gameObject.scene.GetRootGameObjects().Where(o=>o.name=="Campus Exterior Landscape"))
            foreach(var t in o.GetComponentsInChildren<Transform>(true)){
                if(t.name=="B rectangle cuboid to building")t.gameObject.SetActive(false);
                if(t.name=="Building B outer Badminton court")t.position=new Vector3(22f,0,23.85f);
                if(t.name=="Building B outer Volleyball court")t.position=new Vector3(31.7f,0,31.3f);
            }
    }

    const float OutdoorHeight=.50f;
    public static void SetGateHeights(CampusData data){
        foreach(var c in data.checkpoints)
            if(c.id=="gate-a"||c.id=="gate-b")c.position.y=OutdoorHeight+.018f;
    }
    static void Outdoor(Transform root,MeshRenderer[] all){
        parent=Group(root,"Office side gate and gallery junctions");
        // Clear only the ground-level return. The separate Reception door remains open.
        all.Single(r=>r.name=="B-F1 office entry return").gameObject.SetActive(false);
        Box("B office return lintel",10.5f,2.82f,-7.5f,.10f,.96f,1,wall);
        foreach(float z in new[]{-7.96f,-7.04f})
            Box("B office return jamb",10.5f,1.20f,z,.14f,2.28f,.08f,steel);
        Box("B office return header",10.5f,2.30f,-7.50f,.14f,.08f,.84f,steel);
        Box("B office return gate open",10.965f,1.15f,-7.89f,.83f,2.16f,.048f,door);
        Box("B office gate pull",11.30f,1.08f,-7.836f,.035f,.26f,.06f,steel);
        // Keep through-landings at door level. The outer window runs rise on short flights.
        foreach(bool b in new[]{false,true}){
            float x=b?16.65f:-9.25f;
            string strip="MEASURED_2m_gallery_strip_after_windows"+(b?"_duplicate_opposite_side":"");
            var original=all.Single(r=>r.name==strip);
            var finish=original.sharedMaterial;
            original.gameObject.SetActive(false);
            parent=Group(root,(b?"B":"A")+" outer gallery");
            void Section(string name,float from,float to,float top){
                Box(name,x,top/2,(from+to)/2,2,top,to-from,finish);
            }
            void Rise(float start,float direction){
                for(int k=0;k<3;k++){
                    float z=start+direction*.30f*k;
                    Section("Gallery tread "+(k+1),Mathf.Min(z,z+direction*.3f),Mathf.Max(z,z+direction*.3f),.05f+(k+1)*.1125f);
                }
            }
            Section("Office landing",-7,-6.8f,.05f);
            Rise(-6.8f,1);
            Section("Front gallery",-5.9f,3,OutdoorHeight);
            Section("Washroom and stair landing",3,12.5f,.05f);
            // The two solid cross walls are interrupted only by B's washroom-side gate.
            if(b){
                Section("Gate landing",12.5f,13.85f,.05f);
                Rise(13.85f,1);
            }
            Section("Rear gallery",b?14.75f:12.5f,31.6f,OutdoorHeight);
            Rise(32.5f,-1);
            for(int f=0;f<4;f++){
                float low=f==0?OutdoorHeight:3.3f*f+.05f;
                float high=3.3f*(f+1);
                Box("Lab divider "+f,x,(low+high)/2,22.50f,1.94f,high-low,.12f,wall);
                if(!b){
                    // At the IoT end the steps descend to corridor level.
                    float baseY=f==0?.055f:low;
                    Box("A IoT end divider "+f,x,(baseY+high)/2,32.50f,1.94f,high-baseY,.12f,wall);
                }
            }
        }
        parent=Group(root,"Main gate approaches");
        var platform=all.Single(r=>r.name=="Office_Top_Wall_Gap_Cuboid");
        var bounds=platform.bounds;
        platform.gameObject.SetActive(false);
        Box("Main gate platform",bounds.center.x,OutdoorHeight/2,bounds.center.z,bounds.size.x,OutdoorHeight,bounds.size.z,platform.sharedMaterial);
        foreach(var r in all.Where(t=>t.name.StartsWith("MAIN_GATE_"))){
            if(r.name.EndsWith("_Threshold"))
                r.transform.position+=Vector3.up*(OutdoorHeight-r.bounds.max.y);
            if(r.name.EndsWith("_LowerPanel"))
                r.transform.parent.position+=Vector3.up*(OutdoorHeight+.12f-r.bounds.min.y);
        }
        var stone=all.First(r=>r.name=="CentralStair_Step_01").sharedMaterial;
        foreach(var r in all.Where(t=>t.name.StartsWith("CentralStair_")))r.gameObject.SetActive(false);
        // Four equal drops between the platform and courtyard landing.
        float start=bounds.max.z;
        void Deck(string name,float a,float end,float height){
            Box(name,3.7f,(height-.04f)/2,(a+end)/2,3f,height+.04f,end-a,stone);
        }
        Deck("Upper landing",start,-15.35f,OutdoorHeight);
        for(int i=0;i<3;i++)
            Deck("Courtyard step "+(i+1),-15.35f+i*.4f,-15.35f+(i+1)*.4f,OutdoorHeight-(OutdoorHeight-.055f)*(i+1)/4);
        Deck("Lower landing",-14.15f,-12.28f,.055f);
    }


    public static void Apply(Transform building){
        foreach(var t in building.GetComponentsInChildren<Transform>(true)){
            if(t==null)continue;
            if(t.name==RootName||t.name=="Upper landing guardrails"){
                t.gameObject.SetActive(false);
                if(Application.isPlaying)UnityEngine.Object.Destroy(t.gameObject);else UnityEngine.Object.DestroyImmediate(t.gameObject);
            }
        }
        var all=building.GetComponentsInChildren<MeshRenderer>(true);
        var sample=all.First(r=>r.name.Contains("LandingInner_Baluster")).sharedMaterial;
        steel=Finish(sample,"Steel",new Color(.22f,.29f,.33f));
        slab=Finish(sample,"Concrete",new Color(.76f,.77f,.77f));
        wall=Finish(sample,"Plaster",new Color(.89f,.87f,.83f));
        door=Finish(sample,"Teal",new Color(.18f,.43f,.45f));
        glass=Finish(sample,"Window",new Color(.32f,.54f,.65f));
        trim=Finish(sample,"Brick",new Color(.46f,.285f,.21f));
        foreach(var r in all){
            string n=r.name;
            if(n=="ROOF_BOUNDARY_Original_S_00"||n.StartsWith("MEASURED_open_corridor_bottom_after_class6.001")||
              n.StartsWith("MEASURED_Classroom_2_bottom_wall_")||n.StartsWith("MEASURED_Classroom_3_top_wall_")||
              n.StartsWith("MEASURED_washroom_bottom_wall_extended")||n.StartsWith("MEASURED_washroom_top_wall_extended"))
                r.gameObject.SetActive(false);
        }
        posts=new HashSet<Vector3Int>();
        var root=Group(building,RootName);
        LandingRails(root);
        parent=Group(root,"Ground slabs");
        foreach(float x in new[]{-5.75f,13.15f})Box("Stair base",x,-.055f,7.75f,5,.2f,9.5f,slab);
        var label=building.GetComponentsInChildren<TextMeshPro>().First(t=>t.name=="RoomName_A-F0-R6_D1");
        Wing(root,false,label);
        Wing(root,true,label);
        FrontChanges(root,building);
        Outdoor(root,all);
        foreach(string side in new[]{"Original","Duplicate"})
            foreach(string part in new[]{"GalleryBoundary_Before","GalleryBoundary_After"}){
                var panel=building.Find("Washrooms_"+side+"_F0/"+part);
                if(!panel)continue;
                panel.gameObject.SetActive(false);
                if(Application.isPlaying)UnityEngine.Object.Destroy(panel.gameObject);
                else UnityEngine.Object.DestroyImmediate(panel.gameObject);
            }
        Physics.SyncTransforms();
    }
    public static Room[] Extend(Room[] rooms){
        var data=rooms.Where(r=>!r.id.Contains("-WING-")&&r.id!="B-F0-R6").ToList();
        data.Single(r=>r.id=="B-F0-OFFICE").position=new Vector3(9.9f,.055f,-8.88f);
        data.Single(r=>r.id=="B-F0-R5").position=new Vector3(11.8f,.055f,24.05f);
        foreach(bool b in new[]{false,true})for(int f=0;f<(b?4:5);f++)
            for(int i=(!b&&f>0&&f<4?1:0);i<(b?2:3);i++)
                data.Add(new Room{id=Key(b,f,i),building=b?"B":"A",floor=f,name=RoomTitle(b,Number(b,f,i)),
                    position=new Vector3(X(b,(i+.5f)*(b?3f:2f)),3.3f*f+.055f,35.85f)});
        return data.ToArray();
    }

#if UNITY_EDITOR
    [MenuItem("Campus/Update IoT wing and railings")]
    public static void Install(){
        var scene=UnityEngine.SceneManagement.SceneManager.GetSceneByPath(CampusBuild.ScenePath);
        if(scene.isLoaded && scene.isDirty)throw new InvalidOperationException("Save the campus scene before updating the wing.");
        bool opened=!scene.isLoaded;
        if(opened)scene=EditorSceneManager.OpenScene(CampusBuild.ScenePath,OpenSceneMode.Additive);
        var old=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        UnityEngine.SceneManagement.SceneManager.SetActiveScene(scene);
        try{
            var app=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<CampusApp>(true)).Single();
            Apply(app.building);
            CampusOfficeRoute.Apply(app.building,app.navigation);
            var path=AssetDatabase.GetAssetPath(app.catalogue);
            var data=JsonUtility.FromJson<CampusData>(app.catalogue.text);
            data.rooms=Extend(data.rooms);
            SetGateHeights(data);
            System.IO.File.WriteAllText(path,JsonUtility.ToJson(data,true));
            AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
            EditorSceneManager.MarkSceneDirty(scene);
            if(!EditorSceneManager.SaveScene(scene))throw new InvalidOperationException("Campus scene save failed");
            AssetDatabase.SaveAssets();
            CampusBuild.ValidateRoutes();
            Debug.Log("CAMPUS_WING_COMPLETE");
        }finally{
            UnityEngine.SceneManagement.SceneManager.SetActiveScene(old);
            if(opened)EditorSceneManager.CloseScene(scene,true);
        }
    }
    [InitializeOnLoadMethod]
    static void Register(){
        if(Application.isBatchMode)return;
        EditorApplication.delayCall+=()=>{
            if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling)return;
            if(!System.IO.File.Exists(CampusBuild.ScenePath))return;
            if(System.IO.File.ReadAllText(CampusBuild.ScenePath).Contains("m_Name: "+RootName))return;
            Install();
        };
    }
#endif
}
}

