using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Campus.Editor
{
    // Editor-generated meshes are saved as assets; no runtime generator or extra package.
    public static class CampusLandscape
    {
        const string Folder = "Assets/Campus/Landscape";
        static System.Random random;
        static float R(float a, float b) => a + (float)random.NextDouble() * (b-a);

        [MenuItem("Campus/Add exterior lawns and peepal")]
        public static void ApplyAndSave()
        {
            Apply();
            var app = UnityEngine.Object.FindAnyObjectByType<Campus.Navigation.CampusApp>();
            CampusOfficeRoute.Apply(app.building, app.navigation);
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(app.gameObject.scene);
            EditorSceneManager.SaveScene(app.gameObject.scene);
            CampusBuild.ValidateRoutes();
            Debug.Log("LANDSCAPE_SAVED: two exterior lawns; one peepal outside A; navigation rebuilt.");
        }

        public static void Apply()
        {
            if (Application.isPlaying) throw new InvalidOperationException("Apply landscaping in Edit mode.");
            Directory.CreateDirectory(Folder);
            var old = GameObject.Find("Campus Exterior Landscape");
            if(old != null) UnityEngine.Object.DestroyImmediate(old);
            random = new System.Random(20261112);
            var root = new GameObject("Campus Exterior Landscape").transform;
            Undo.RegisterCreatedObjectUndo(root.gameObject, "Add exterior lawns and peepal");
            var turf = Mat("Grass photo turf", Color.white);
            var photo = AssetDatabase.LoadAssetAtPath<Texture2D>(Folder + "/grass-reference.jpg");
            turf.SetTexture("_BaseMap", photo);
            turf.SetFloat("_Smoothness", 0);
            EditorUtility.SetDirty(turf);
            var blades = Mat("Grass blades", new Color(.25f,.48f,.055f));
            var bark = Mat("Peepal bark", new Color(.30f,.25f,.18f));
            var leaves = Mat("Peepal foliage", new Color(.32f,.48f,.10f));
            blades.SetInt("_Cull",0); leaves.SetInt("_Cull",0);
            EditorUtility.SetDirty(blades); EditorUtility.SetDirty(leaves);
            Lawn(root,"Building A outer lawn",-41.49f,-17f,-23.93f,46.85f,turf,blades);
            Lawn(root,"Building B outer lawn",24f,48.89f,-23.93f,46.85f,turf,blades);
            Lawn(root,"A classroom side grass",-17f,-8.29f,-7f,2.955f,turf,blades);
            Lawn(root,"B classroom side grass",15.69f,24f,-7f,2.955f,turf,blades);
            Lawn(root,"A washroom side grass",-17f,-15.29f,2.955f,12.545f,turf,blades);
            Lawn(root,"B washroom side grass",22.69f,24f,2.955f,12.545f,turf,blades);
            Lawn(root,"A rear classroom side grass",-17f,-8.29f,12.545f,32.55f,turf,blades);
            Lawn(root,"B rear classroom side grass",15.69f,24f,12.545f,32.55f,turf,blades);
            Lawn(root,"A grass behind building",-17f,-1.65f,32.55f,41.85f,turf,blades);
            Lawn(root,"B grass behind building",9.05f,24f,32.55f,41.85f,turf,blades);
            Lawn(root,"A office outer side grass",-17f,-10.02f,-15.64f,-7f,turf,blades);
            Lawn(root,"B office outer side grass",17.42f,24f,-15.64f,-7f,turf,blades);
            Lawn(root,"A office inner side grass",-1.71f,2.2f,-12.28f,-8.02f,turf,blades);
            Lawn(root,"B office inner side grass",5.2f,9.11f,-12.28f,-8.02f,turf,blades);
            Lawn(root,"A office rear grass",-10.02f,-3.3f,-7.89f,-7f,turf,blades);
            Lawn(root,"B office rear grass",10.7f,17.42f,-7.89f,-7f,turf,blades);
            Tree(root,new Vector3(-26f,.03f,12f),bark,leaves);
            PalmsOnStairBlocks(root);
            CourtyardSemicircles();
            CourtyardPaths(root);
            WallClimbers(root);
            Lawn(root,"Expanded rear boundary grass",-17f,24f,41.85f,46.85f,turf,blades);
            ExpandedBoundary(root);
            UnifyGrass(root);
            SemicircleFlowerTrees(root);
            SportsCourts(root);
            AssetDatabase.SaveAssets();
            Debug.Log("LANDSCAPE_READY: lawns meet boundary walls; peepal remains at (-26,0.03,12); 10 stair-block palms. Decorative meshes do not add walkable routes.");
        }

        static void ExpandedBoundary(Transform root)
        {
            var originals=GameObject.Find("Campus_Main_Gates_Model").GetComponentsInChildren<MeshRenderer>(true).Where(r=>r.name.StartsWith("Boundary_")).ToArray();
            var material=originals.First().sharedMaterial;
            foreach(var wall in originals)wall.gameObject.SetActive(false);
            Vector3[] centers={new Vector3(-41.58f,1,11.46f),new Vector3(48.98f,1,11.46f),new Vector3(3.7f,1,46.94f),new Vector3(-27.335f,1,-24.02f),new Vector3(5f,1,-24.02f),new Vector3(36.035f,1,-24.02f)};
            Vector3[] sizes={new Vector3(.18f,2,71.14f),new Vector3(.18f,2,71.14f),new Vector3(90.74f,2,.18f),new Vector3(28.67f,2,.18f),new Vector3(30f,2,.18f),new Vector3(26.07f,2,.18f)};
            for(int i=0;i<centers.Length;i++)
            {
                var wall=GameObject.CreatePrimitive(PrimitiveType.Cube);wall.name="Expanded campus boundary "+i;wall.transform.SetParent(root,false);wall.transform.position=centers[i];wall.transform.localScale=sizes[i];wall.GetComponent<Renderer>().sharedMaterial=material;
            }
        }
        static void SportsCourts(Transform root)
        {
            var white=Mat("Sports court white markings",Color.white);
            var metal=Mat("Sports equipment dark steel",new Color(.18f,.21f,.23f));
            var netMat=Mat("Sports net cord",new Color(.78f,.79f,.75f));
            var orange=Mat("Basketball hoop orange",new Color(.95f,.29f,.04f));
            for(int court=0;court<3;court++)
            {
                string name=new[]{"Basketball court","Volleyball court","Badminton court"}[court];
                float length=new[]{22f,18f,13.4f}[court],width=new[]{12f,9f,6.1f}[court];
                var parent=new GameObject("Building B outer "+name).transform;parent.SetParent(root,false);
                                parent.position=new Vector3(new[]{30.7f,31.7f,22f}[court],0,new[]{-4.5f,31.3f,23.85f}[court]);
                parent.rotation=Quaternion.Euler(0,90,0);
                var ground=new Geometry();var lines=new Geometry();var posts=new Geometry();var net=new Geometry();
                float lx=length/2,wz=width/2;
                ground.Quad(new Vector3(-lx-.45f,.025f,-wz-.45f),new Vector3(-lx-.45f,.025f,wz+.45f),new Vector3(lx+.45f,.025f,wz+.45f),new Vector3(lx+.45f,.025f,-wz-.45f),Vector2.zero,Vector2.one);
                var surface=Mat(name+" surface",court==0?new Color(.48f,.20f,.11f):court==1?new Color(.16f,.34f,.48f):new Color(.08f,.35f,.28f));
                Render(parent,name+" surface",ground,surface);
                Action<float,float,float,float> line=(x1,z1,x2,z2)=>CourtLine(lines,x1,z1,x2,z2);
                line(-lx,-wz,lx,-wz);line(lx,-wz,lx,wz);line(lx,wz,-lx,wz);line(-lx,wz,-lx,-wz);line(0,-wz,0,wz);
                if(court==0)
                {
                    for(int i=0;i<64;i++){float a=i*Mathf.PI*2/64,b=(i+1)*Mathf.PI*2/64;line(Mathf.Cos(a)*1.5f,Mathf.Sin(a)*1.5f,Mathf.Cos(b)*1.5f,Mathf.Sin(b)*1.5f);}
                    foreach(int side in new[]{-1,1})
                    {
                        float end=side*lx,free=side*(lx-4f);line(end,-2f,free,-2f);line(free,-2f,free,2f);line(free,2f,end,2f);
                        for(int i=0;i<48;i++){float a=-Mathf.PI/2+i*Mathf.PI/48,b=-Mathf.PI/2+(i+1)*Mathf.PI/48;line(side*(lx-1f-5f*Mathf.Cos(a)),5f*Mathf.Sin(a),side*(lx-1f-5f*Mathf.Cos(b)),5f*Mathf.Sin(b));}
                        float pole=side*(lx+.25f),hoop=side*(lx-.85f);
                        Tube(posts,new Vector3(pole,.03f,0),new Vector3(pole,3.8f,0),.065f,.065f,10);
                        Tube(posts,new Vector3(pole,3.5f,0),new Vector3(side*(lx-.5f),3.5f,0),.055f,.055f,8);
                        var board=GameObject.CreatePrimitive(PrimitiveType.Cube);board.name="Basketball backboard";board.transform.SetParent(parent,false);board.transform.localPosition=new Vector3(side*(lx-.5f),3.5f,0);board.transform.localScale=new Vector3(.07f,1f,1.6f);board.GetComponent<Renderer>().sharedMaterial=white;
                        var rim=new Geometry();
                        for(int i=0;i<32;i++)
                        {
                            float a=i*Mathf.PI*2/32,b=(i+1)*Mathf.PI*2/32;
                            Vector3 p1=new Vector3(hoop+Mathf.Cos(a)*.23f,3.05f,Mathf.Sin(a)*.23f),p2=new Vector3(hoop+Mathf.Cos(b)*.23f,3.05f,Mathf.Sin(b)*.23f);
                            Tube(rim,p1,p2,.018f,.018f,5);
                            if(i%4==0)Tube(net,p1,new Vector3(hoop+Mathf.Cos(a)*.15f,2.65f,Mathf.Sin(a)*.15f),.008f,.008f,4);
                        }
                        Render(parent,"Basketball rim "+side,rim,orange);
                    }
                }
                else
                {
                    float height=court==1?2.43f:1.55f;
                    if(court==1){line(-3,-wz,-3,wz);line(3,-wz,3,wz);}
                    else {line(-1.98f,-wz,-1.98f,wz);line(1.98f,-wz,1.98f,wz);line(-lx,0,-1.98f,0);line(1.98f,0,lx,0);line(-lx,-wz+.46f,lx,-wz+.46f);line(-lx,wz-.46f,lx,wz-.46f);line(-lx+.76f,-wz,-lx+.76f,wz);line(lx-.76f,-wz,lx-.76f,wz);}
                    foreach(int side in new[]{-1,1})Tube(posts,new Vector3(0,.03f,side*(wz+.2f)),new Vector3(0,height+.08f,side*(wz+.2f)),.045f,.045f,8);
                    for(float z=-wz;z<=wz+.01f;z+=.2f)Tube(net,new Vector3(0,height-.8f,z),new Vector3(0,height,z),.006f,.006f,4);
                    for(float y=height-.8f;y<=height+.01f;y+=.16f)Tube(net,new Vector3(0,y,-wz),new Vector3(0,y,wz),.007f,.007f,4);
                    Tube(net,new Vector3(0,height,-wz-.2f),new Vector3(0,height,wz+.2f),.025f,.025f,6);
                }
                Render(parent,name+" markings",lines,white);Render(parent,name+" posts",posts,metal);Render(parent,name+" net",net,netMat);
            }
        }

        static void CourtLine(Geometry geometry,float x1,float z1,float x2,float z2)
        {
            var a=new Vector3(x1,.035f,z1);var b=new Vector3(x2,.035f,z2);
            var offset=Vector3.Cross((b-a).normalized,Vector3.up)*.035f;
            geometry.Quad(a+offset,b+offset,b-offset,a-offset,Vector2.zero,Vector2.one);
        }
        static void SemicircleFlowerTrees(Transform root)
        {
            // Compact ornamental version of the supplied broad-leaf, white-flowering tree.
            var wood=new Geometry();var leaves=new Geometry();var flowers=new Geometry();var centres=new Geometry();
            Tube(wood,Vector3.zero,new Vector3(.025f,.95f,0),.045f,.025f,9);
            for(int branch=0;branch<9;branch++)
            {
                float angle=branch*2.39996f;
                var end=new Vector3(Mathf.Cos(angle)*.22f,1.05f+(branch%3)*.15f,Mathf.Sin(angle)*.22f);
                Tube(wood,new Vector3(.025f,.64f,0),end,.018f,.008f,6);
                for(int layer=0;layer<3;layer++)for(int k=0;k<9;k++)
                {
                    float theta=k*Mathf.PI*2/9+layer*.4f;
                    var origin=end+Vector3.up*(layer*.08f-.06f);
                    var direction=new Vector3(Mathf.Cos(theta),.35f+layer*.2f,Mathf.Sin(theta)).normalized;
                    var width=Vector3.Cross(direction,Vector3.up).normalized*.055f;
                    var mid=origin+direction*.13f;var tip=origin+direction*.27f;
                    leaves.Triangle(origin,mid-width,tip,Color.white);
                    leaves.Triangle(origin,tip,mid+width,Color.white);
                }
                for(int f=0;f<3;f++)
                {
                    var c=end+new Vector3(R(-.10f,.10f),.26f+R(0,.06f),R(-.10f,.10f));
                    for(int petal=0;petal<5;petal++)
                    {
                        float a=petal*Mathf.PI*2/5;
                        var dir=new Vector3(Mathf.Cos(a),.15f,Mathf.Sin(a));
                        var w=new Vector3(-Mathf.Sin(a),0,Mathf.Cos(a))*.019f;
                        flowers.Quad(c,c+dir*.045f-w,c+dir*.075f,c+dir*.045f+w,Vector2.zero,Vector2.one);
                    }
                    centres.Triangle(c+new Vector3(-.014f,.003f,-.01f),c+new Vector3(0,.003f,.017f),c+new Vector3(.014f,.003f,-.01f),Color.white);
                }
            }
            var bark=Mat("Flower tree tan bark",new Color(.43f,.35f,.22f));
            var green=Mat("Flower tree glossy broad leaves",new Color(.16f,.32f,.055f));green.SetInt("_Cull",0);green.SetFloat("_Smoothness",.28f);
            var white=Mat("Flower tree ivory petals",new Color(.98f,.97f,.87f));white.SetInt("_Cull",0);
            var yellow=Mat("Flower tree golden centres",new Color(.95f,.75f,.22f));yellow.SetInt("_Cull",0);
            var wm=wood.Finish("Flower tree shared trunk");var lm=leaves.Finish("Flower tree shared broad leaves");var fm=flowers.Finish("Flower tree shared white flowers");var cm=centres.Finish("Flower tree shared flower centres");
            foreach(int side in new[]{1,-1})for(int i=0;i<5;i++)
            {
                float a=(-72+i*36)*Mathf.Deg2Rad;
                var tree=new GameObject((side==1?"A":"B")+" semicircle outer flowering tree "+(i+1)).transform;
                tree.SetParent(root,false);tree.position=new Vector3((side==1?1.7f:5.7f)-side*3f*Mathf.Cos(a),.008f,-2f+3f*Mathf.Sin(a));
                tree.rotation=Quaternion.Euler(0,i*71,0);
                SharedPart(tree,"Flowering tree trunk",wm,bark);SharedPart(tree,"Broad green leaves",lm,green);SharedPart(tree,"White flower clusters",fm,white);SharedPart(tree,"Golden flower centres",cm,yellow);
            }
        }
        static void UnifyGrass(Transform root)
        {
            var surface=new Geometry();
            var sources=root.GetComponentsInChildren<MeshFilter>().Where(m=>m.name.EndsWith(" turf")||m.name=="Grass around courtyard beds").ToArray();
            foreach(var source in sources)
            {
                var mesh=source.sharedMesh;var vertices=mesh.vertices;var indices=mesh.triangles;
                for(int i=0;i<vertices.Length;i++){vertices[i]=source.transform.TransformPoint(vertices[i]);vertices[i].y=.008f;}
                for(int i=0;i<indices.Length;i+=3)surface.Triangle(vertices[indices[i]],vertices[indices[i+1]],vertices[indices[i+2]],Color.white);
                UnityEngine.Object.DestroyImmediate(source.gameObject);
            }
            foreach(var blades in root.GetComponentsInChildren<MeshFilter>().Where(m=>m.name.EndsWith(" short grass")).ToArray())UnityEngine.Object.DestroyImmediate(blades.gameObject);
            var material=Mat("Unified continuous grass",new Color(.30f,.49f,.105f));
            material.SetFloat("_Smoothness",0);
            Render(root,"Continuous campus lawn",surface,material);
        }
        static void WallClimbers(Transform root)
        {
            var stems=new Geometry();var foliage=new Geometry();
            var stemMat=Mat("Climber woody stems",new Color(.25f,.29f,.09f));
            var leafMat=Mat("Climber green leaves",new Color(.14f,.37f,.06f));
            leafMat.SetInt("_Cull",0);
            foreach(int side in new[]{1,-1}) foreach(float z in new[]{-1.1f,7.75f,23.5f})
            {
                float x=side==1?-1.68f:9.08f;
                Vector3 previous=new Vector3(x,0,z);
                for(int i=1;i<=90;i++)
                {
                    float y=i*.14f;
                    Vector3 next=new Vector3(x,y,z+Mathf.Sin(y*2.3f)*.15f);
                    Tube(stems,previous,next,.018f,.014f,5);
                    for(int j=-1;j<=1;j+=2)
                    {
                        Vector3 tip=next+new Vector3(side*.04f,.08f,j*R(.18f,.37f));
                        Tube(stems,next,tip,.007f,.003f,4);
                        Vector3 u=Vector3.forward*.105f,v=new Vector3(side*.025f,.19f,j*.06f);
                        foliage.Triangle(tip-v*.3f,tip-u,tip+v,Color.white);
                        foliage.Triangle(tip-v*.3f,tip+v,tip+u,Color.white);
                    }
                    previous=next;
                }
            }
            Render(root,"Climbers winding up building walls",stems,stemMat);
            Render(root,"Climber wall foliage",foliage,leafMat);
        }
        static void CourtyardPaths(Transform root)
        {
            var brown=Mat("Building exterior warm brown",new Color(.43f,.27f,.16f));
            foreach(var wall in GameObject.Find("Campus_Main_Gates_Model").GetComponentsInChildren<MeshRenderer>())
            {
                string n=wall.name.ToLowerInvariant();
                if((n.Contains("wall")||n.StartsWith("roof_boundary"))&&!n.StartsWith("boundary")&&!n.StartsWith("trace")&&!n.Contains("label")&&wall.bounds.size.y>.8f)
                    wall.sharedMaterials=wall.sharedMaterials.Select(m=>brown).ToArray();
            }            var grey=Mat("Courtyard grey concrete",new Color(.38f,.40f,.42f));
            GameObject.Find("GROUND_Office_To_Office_Entry_Link").GetComponent<Renderer>().sharedMaterial=grey;
            var grass=Mat("Courtyard grass",new Color(.32f,.51f,.10f));
            var cement=Mat("Central cement walkway",new Color(.61f,.62f,.60f));
            var joints=Mat("Cement expansion joints",new Color(.35f,.36f,.35f));
            var ground=new Geometry();
            ground.Quad(new Vector3(-1.65f,.008f,-7f),new Vector3(-1.65f,.008f,3f),new Vector3(9.05f,.008f,3f),new Vector3(9.05f,.008f,-7f),Vector2.zero,Vector2.one);
            ground.Quad(new Vector3(-1.65f,.008f,12.5f),new Vector3(-1.65f,.008f,41.85f),new Vector3(9.05f,.008f,41.85f),new Vector3(9.05f,.008f,12.5f),Vector2.zero,Vector2.one);
            // Side strips connect the rectangle backs to the facade; the open front stays clear.
            ground.Quad(new Vector3(-1.75f,.008f,3f),new Vector3(-1.75f,.008f,12.5f),new Vector3(-.79f,.008f,12.5f),new Vector3(-.79f,.008f,3f),Vector2.zero,Vector2.one);
            ground.Quad(new Vector3(8.19f,.008f,3f),new Vector3(8.19f,.008f,12.5f),new Vector3(9.15f,.008f,12.5f),new Vector3(9.15f,.008f,3f),Vector2.zero,Vector2.one);
            Render(root,"Grass around courtyard beds",ground,grass);
            var strip=new Geometry();
            // Align with the 3 m wide outdoor staircase, continuing through the beds to the building midpoint.
            strip.Quad(new Vector3(2.2f,.013f,-12.28f),new Vector3(2.2f,.013f,12.5f),new Vector3(5.2f,.013f,12.5f),new Vector3(5.2f,.013f,-12.28f),Vector2.zero,Vector2.one);
            Render(root,"Cement path from outdoor stairs to building centre",strip,cement);
            var seams=new Geometry();
            for(float z=-10.28f;z<12.5f;z+=2f)
                seams.Quad(new Vector3(2.2f,.015f,z),new Vector3(2.2f,.015f,z+.015f),new Vector3(5.2f,.015f,z+.015f),new Vector3(5.2f,.015f,z),Vector2.zero,Vector2.one);
            Render(root,"Cement walkway slab joints",seams,joints);
            Debug.Log("COURTYARD_PATHS_OK: grey courtyard; 3 m cement strip aligned with outdoor stairs, through semicircles to z=8.4.");
        }

        static void CourtyardSemicircles()
        {
            var building=GameObject.Find("Campus_Main_Gates_Model").transform;
            string[] patterns={"TRACE_left_large_u_tree_wall_","TRACE_middle_tree_u_wall_","TRACE_bottom_left_tree_u_wall_","TRACE_bottom_mid_tree_u_wall_","TRACE_small_tree_square_"};
            int removed=0;
            foreach(var t in building.GetComponentsInChildren<Transform>(true))
                if(patterns.Any(p=>t.name.StartsWith(p))){t.gameObject.SetActive(false);removed++;}
            var old=building.Find("Courtyard semicircular beds");
            if(old!=null)UnityEngine.Object.DestroyImmediate(old.gameObject);
            var root=new GameObject("Courtyard semicircular beds").transform;root.SetParent(building,false);
            // The flat edges retain the staircase alignment at x=2.2 and 5.2.
            // Diameter spans the room midpoints: Class 1 z=-4.5 to Class 2 z=0.5.
            // A 180-degree rotation turns the curves toward the buildings, with 1.36 m facade clearance.
            var concrete=Mat("Semicircle pale concrete edging",new Color(.76f,.77f,.72f));
            var soil=Mat("Semicircle garden bed",new Color(.22f,.32f,.10f));
            const float radius=2.5f,thickness=.50f,height=.45f;
            foreach(int side in new[]{1,-1})
            {
                string name=side==1?"A classroom semicircle":"B classroom semicircle";
                var bed=new GameObject(name).transform;bed.SetParent(root,false);
                bed.position=new Vector3(side==1?1.7f:5.7f,0,-2f);
                bed.rotation=Quaternion.Euler(0,180,0);
                var wall=new Geometry();var fill=new Geometry();
                const int segments=64;
                for(int i=0;i<segments;i++)
                {
                    float a=-Mathf.PI/2+i*Mathf.PI/segments,b=-Mathf.PI/2+(i+1)*Mathf.PI/segments;
                    Vector3 oa=new Vector3(side*radius*Mathf.Cos(a),0,radius*Mathf.Sin(a));
                    Vector3 ob=new Vector3(side*radius*Mathf.Cos(b),0,radius*Mathf.Sin(b));
                    Vector3 ia=oa*((radius-thickness)/radius),ib=ob*((radius-thickness)/radius);
                    Vector3 up=Vector3.up*height;
                    wall.Quad(oa,ob,ob+up,oa+up,Vector2.zero,Vector2.one);
                    wall.Quad(ib,ia,ia+up,ib+up,Vector2.zero,Vector2.one);
                    wall.Quad(oa+up,ob+up,ib+up,ia+up,Vector2.zero,Vector2.one);
                    // Smooth cross-sections rise from the open diameter to the seating arc.
                    for(int j=0;j<20;j++)
                    {
                        float u=j/20f,v=(j+1)/20f;
                        float z0=(radius-thickness)*Mathf.Sin(a),z1=(radius-thickness)*Mathf.Sin(b);
                        float x0=(radius-thickness)*Mathf.Cos(a),x1=(radius-thickness)*Mathf.Cos(b);
                        float h0=.43f*u*u*(3-2*u),h1=.43f*v*v*(3-2*v);
                        fill.Quad(new Vector3(side*x0*u,h0,z0),new Vector3(side*x1*u,h0,z1),new Vector3(side*x1*v,h1,z1),new Vector3(side*x0*v,h1,z0),Vector2.zero,Vector2.one);
                    }
                }
                soil.SetInt("_Cull",0);EditorUtility.SetDirty(soil);                var border=Render(bed,name+" curved rim",wall,concrete);
                // Two-sided material supports the mirrored bed's winding while retaining solid collision.
                concrete.SetInt("_Cull",0);EditorUtility.SetDirty(concrete);
                border.AddComponent<MeshCollider>().sharedMesh=border.GetComponent<MeshFilter>().sharedMesh;
                Render(bed,name+" planted surface",fill,soil);
            }
            foreach(int side in new[]{1,-1})
            {
                float outer=side==1?-.8f:8.2f,inner=side==1?1.7f:5.7f;
                var frame=new GameObject(side==1?"A open rectangular border":"B open rectangular border").transform;
                frame.SetParent(root,false);
                Vector3[] positions={new Vector3(outer+side*.25f,.225f,7.75f),new Vector3((outer+inner)/2,.225f,3.25f),new Vector3((outer+inner)/2,.225f,12.25f)};
                Vector3[] sizes={new Vector3(.5f,.45f,9.5f),new Vector3(2.5f,.45f,.5f),new Vector3(2.5f,.45f,.5f)};
                for(int i=0;i<3;i++){var part=GameObject.CreatePrimitive(PrimitiveType.Cube);part.name="Open rectangular seating edge "+i;part.transform.SetParent(frame,false);part.transform.position=positions[i];part.transform.localScale=sizes[i];part.GetComponent<Renderer>().sharedMaterial=concrete;}
            }
            var planterMat=Mat("Courtyard square tree planter",new Color(.43f,.27f,.16f));
            var palmWood=AssetDatabase.LoadAssetAtPath<Mesh>(Folder+"/Palm shared ringed trunk.asset");
            var palmStems=AssetDatabase.LoadAssetAtPath<Mesh>(Folder+"/Palm shared crownshaft and frond stems.asset");
            var palmLeaves=AssetDatabase.LoadAssetAtPath<Mesh>(Folder+"/Palm shared feather fronds.asset");
            foreach(int side in new[]{1,-1})foreach(bool rectangle in new[]{false,true})
            {
                float x=side==1?(rectangle?.45f:.64f):(rectangle?6.95f:6.76f),z=rectangle?7.75f:-2f;
                string label=(side==1?"A":"B")+(rectangle?" rectangle":" semicircle");
                if(rectangle)
                {
                var block=GameObject.CreatePrimitive(PrimitiveType.Cube);block.name=label+" square tree planter";block.transform.SetParent(root,false);block.transform.position=new Vector3(x,.35f,z);block.transform.localScale=new Vector3(.85f,.70f,.85f);block.GetComponent<Renderer>().sharedMaterial=planterMat;
                var tree=new GameObject(label+" centre palm").transform;tree.SetParent(GameObject.Find("Campus Exterior Landscape").transform,false);tree.position=new Vector3(x,.70f,z);tree.localScale=Vector3.one*.85f;
                SharedPart(tree,"Centre palm trunk",palmWood,AssetDatabase.LoadAssetAtPath<Material>(Folder+"/Palm ringed tan trunk.mat"));
                SharedPart(tree,"Centre palm stems",palmStems,AssetDatabase.LoadAssetAtPath<Material>(Folder+"/Palm green crownshaft.mat"));
                SharedPart(tree,"Centre palm leaves",palmLeaves,AssetDatabase.LoadAssetAtPath<Material>(Folder+"/Palm narrow leaflets.mat"));
                }
                if(rectangle && side==1) { var connector=GameObject.CreatePrimitive(PrimitiveType.Cube);connector.name=label+" cuboid to building";connector.transform.SetParent(root,false);connector.transform.position=new Vector3(side==1?-1.25f:8.65f,.225f,z);connector.transform.localScale=new Vector3(1.0f,.45f,9.5f);connector.GetComponent<Renderer>().sharedMaterial=planterMat; }
            }
            Debug.Log("COURTYARD_SEMICIRCLES_OK: replaced "+removed+" old pattern objects; 2 mirrored beds rotated 180 degrees; diameter 5 m from z=-4.5 to z=0.5; central passage 3 m; facade clearance about 1.36 m.");
        }

        static void PalmsOnStairBlocks(Transform root)
        {
            var blocks=UnityEngine.Object.FindObjectsByType<MeshRenderer>()
                .Where(r=>r.name.StartsWith("TRACE_small_sketch_rect_")).OrderBy(r=>r.name).ToArray();
            if(blocks.Length!=10)throw new InvalidOperationException("Expected 10 square blocks beside the central stairs, found "+blocks.Length);
            var bark=Mat("Palm ringed tan trunk",new Color(.43f,.35f,.22f));
            var crown=Mat("Palm green crownshaft",new Color(.31f,.45f,.11f));
            var leaf=Mat("Palm narrow leaflets",new Color(.12f,.34f,.055f));leaf.SetInt("_Cull",0);EditorUtility.SetDirty(leaf);
            var soil=Mat("Palm planter soil",new Color(.16f,.12f,.07f));
            var wood=new Geometry();var green=new Geometry();var fronds=new Geometry();
            const float trunkHeight=3.3f;
            Tube(wood,Vector3.zero,new Vector3(.06f,trunkHeight,0),.105f,.065f,14);
            for(int ring=0;ring<33;ring++)
            {
                float y=ring*.1f,ra=Mathf.Lerp(.105f,.065f,y/trunkHeight);
                Tube(wood,new Vector3(.06f*y/trunkHeight,y,0),new Vector3(.06f*(y+.012f)/trunkHeight,y+.012f,0),ra*1.025f,ra*1.025f,14);
            }
            Tube(green,new Vector3(0,3.15f,0),new Vector3(.06f,3.95f,0),.08f,.045f,12);
            for(int f=0;f<12;f++)
            {
                float angle=f*Mathf.PI*2/9;
                var dir=new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle));
                var across=Vector3.Cross(Vector3.up,dir);
                bool upright=f>=9;float length=upright?.7f:1.45f;
                Vector3 last=new Vector3(.06f,3.83f+(f%3)*.09f,0);
                for(int s=1;s<=28;s++)
                {
                    float t=s/28f;
                    Vector3 p=new Vector3(.06f,3.83f+(f%3)*.09f,0)+dir*(length*t)+Vector3.up*(upright?1.1f*t:.55f*Mathf.Sin(t*Mathf.PI)-.65f*t*t);
                    Tube(green,last,p,Mathf.Lerp(.018f,.003f,t),Mathf.Lerp(.018f,.003f,t),5);
                    float span=(upright?.25f:.48f)*Mathf.Pow(Mathf.Max(0,Mathf.Sin(t*Mathf.PI)),.65f);
                    foreach(int side in new[]{-1,1})
                    {
                        Vector3 tip=p+across*span*side-dir*.14f-Vector3.up*(upright?.03f:.10f);
                        var mid=Vector3.Lerp(p,tip,.40f)+dir*.09f+Vector3.up*.025f;
                        fronds.Triangle(p,mid,tip,Color.white);
                        fronds.Triangle(p,tip,Vector3.Lerp(p,tip,.40f)-dir*.06f,Color.white);
                    }
                    last=p;
                }
            }
            Mesh woodMesh=wood.Finish("Palm shared ringed trunk"),greenMesh=green.Finish("Palm shared crownshaft and frond stems"),leafMesh=fronds.Finish("Palm shared feather fronds");
            foreach(var block in blocks)
            {
                var bounds=block.bounds;
                var palm=new GameObject("Palm on "+block.name).transform;palm.SetParent(root,false);
                palm.position=new Vector3(bounds.center.x,bounds.max.y+.012f,bounds.center.z);
                palm.rotation=Quaternion.Euler(0,R(0,360),0);
                SharedPart(palm,"Ringed palm trunk",woodMesh,bark);
                SharedPart(palm,"Green palm crownshaft",greenMesh,crown);
                SharedPart(palm,"Arching feather palm fronds",leafMesh,leaf);
                var top=new Geometry();float x=bounds.size.x*.39f,z=bounds.size.z*.39f;
                top.Quad(new Vector3(-x,0,-z),new Vector3(-x,0,z),new Vector3(x,0,z),new Vector3(x,0,-z),Vector2.zero,Vector2.one);
                Render(palm,"Soil cap "+block.name,top,soil);
            }
            Debug.Log("PALM_PLACEMENT_OK: "+blocks.Length+" palms centered on existing square stair blocks; trunks above block tops.");
        }

        static void SharedPart(Transform parent,string name,Mesh mesh,Material material)
        {
            var go=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));go.transform.SetParent(parent,false);
            go.GetComponent<MeshFilter>().sharedMesh=mesh;go.GetComponent<MeshRenderer>().sharedMaterial=material;
        }

        static Material Mat(string name, Color color)
        {
            string path=Folder+"/"+name+".mat";
            var m=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(m==null){m=new Material(Shader.Find("Universal Render Pipeline/Lit"));AssetDatabase.CreateAsset(m,path);}
            m.SetColor("_BaseColor",color); m.SetFloat("_Smoothness",.08f);
            EditorUtility.SetDirty(m); return m;
        }

        sealed class Geometry
        {
            public readonly List<Vector3> vertices=new List<Vector3>();
            public readonly List<int> triangles=new List<int>();
            public readonly List<Vector2> uv=new List<Vector2>();
            public readonly List<Color> colors=new List<Color>();
            public void Triangle(Vector3 a,Vector3 b,Vector3 c, Color color)
            {
                int n=vertices.Count;vertices.AddRange(new[]{a,b,c});
                triangles.AddRange(new[]{n,n+1,n+2});uv.AddRange(new[]{Vector2.zero,Vector2.right,Vector2.up});
                colors.AddRange(new[]{color,color,color});
            }
            public void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector2 lo,Vector2 hi)
            {
                int n=vertices.Count; vertices.AddRange(new[]{a,b,c,d});
                triangles.AddRange(new[]{n,n+1,n+2,n,n+2,n+3});
                uv.AddRange(new[]{lo,new Vector2(lo.x,hi.y),hi,new Vector2(hi.x,lo.y)});
                colors.AddRange(new[]{Color.white,Color.white,Color.white,Color.white});
            }
            public Mesh Finish(string name)
            {
                string path=Folder+"/"+name+".asset";
                var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
                bool create=mesh==null;
                if(create)mesh=new Mesh{name=name};else mesh.Clear();
                mesh.indexFormat=IndexFormat.UInt32;
                mesh.SetVertices(vertices);mesh.SetTriangles(triangles,0);mesh.SetUVs(0,uv);mesh.SetColors(colors);
                mesh.RecalculateNormals();mesh.RecalculateBounds();
                if(create)AssetDatabase.CreateAsset(mesh,path);else EditorUtility.SetDirty(mesh);
                return mesh;
            }
        }

        static GameObject Render(Transform parent,string name,Geometry geo,Material material)
        {
            var go=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));go.transform.SetParent(parent,false);
            go.GetComponent<MeshFilter>().sharedMesh=geo.Finish(name);
            go.GetComponent<MeshRenderer>().sharedMaterial=material;
            // Decorative exterior only: no colliders or NavigationStatic flag.
            return go;
        }

        static void Lawn(Transform root,string name,float x0,float x1,float z0,float z1,Material turf,Material blades)
        {
            var lawn=new GameObject(name).transform;lawn.SetParent(root,false);
            var surface=new Geometry();
            const float tile=100f;
            for(float x=x0;x<x1;x+=tile)for(float z=z0;z<z1;z+=tile)
            {
                // Only sample grass in the lower foreground of the supplied photograph; never its sky/trees.
                surface.Quad(new Vector3(x,.018f,z),new Vector3(x,.018f,Mathf.Min(z+tile,z1)),
                    new Vector3(Mathf.Min(x+tile,x1),.018f,Mathf.Min(z+tile,z1)),new Vector3(Mathf.Min(x+tile,x1),.018f,z),
                    new Vector2(.12f,.04f),new Vector2(.88f,.32f));
            }
            Render(lawn,name+" turf",surface,turf);
            var tufts=new Geometry();
            int count=(int)((x1-x0)*(z1-z0)*11);
            for(int i=0;i<count;i++)
            {
                var p=new Vector3(R(x0,x1),.023f,R(z0,z1));float h=R(.055f,.17f),angle=R(0,6.283f);
                var side=new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle))*R(.012f,.025f);
                tufts.Triangle(p-side,p+Vector3.up*h+side*.6f,p+side,Color.white);
            }
            Render(lawn,name+" short grass",tufts,blades);
        }

        static void Tube(Geometry g,Vector3 a,Vector3 b,float ra,float rb,int sides=9)
        {
            var axis=(b-a).normalized;var u=Vector3.Cross(axis,Vector3.forward).normalized;
            if(u.sqrMagnitude<.1f)u=Vector3.right;
            var v=Vector3.Cross(axis,u).normalized;
            for(int i=0;i<sides;i++)
            {
                float t=i*Mathf.PI*2/sides,tt=(i+1)*Mathf.PI*2/sides;
                Vector3 d=u*Mathf.Cos(t)+v*Mathf.Sin(t), e=u*Mathf.Cos(tt)+v*Mathf.Sin(tt);
                g.Quad(a+d*ra,a+e*ra,b+e*rb,b+d*rb,Vector2.zero,Vector2.one);
            }
        }

        static void Tree(Transform root,Vector3 position,Material bark,Material leafMaterial)
        {
            var tree=new GameObject("Building A - Peepal tree").transform;tree.SetParent(root,false);tree.position=position;
            var wood=new Geometry();var foliage=new Geometry();
            // A buttressed multi-stem trunk and wide, irregular branching crown like the supplied reference.
            Tube(wood,Vector3.zero,new Vector3(.1f,4.7f,.1f),.9f,.48f,16);
            for(int i=0;i<11;i++)
            {
                float angle=i*6.283f/11;var d=new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle));
                Tube(wood,d*R(1.1f,1.8f),d*.25f+Vector3.up*R(1.8f,2.9f),.22f,.10f);
            }
            for(int arm=0;arm<13;arm++)
            {
                float angle=arm*6.283f/13+R(-.12f,.12f);
                var dir=new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle));
                var start=new Vector3(0,R(3.3f,5.6f),0);
                var elbow=dir*R(2.1f,3.4f)+Vector3.up*R(6.0f,7.8f);
                var tip=dir*R(4.8f,6.6f)+Vector3.up*R(7.5f,10.1f);
                Tube(wood,start,elbow,.30f,.15f);Tube(wood,elbow,tip,.15f,.045f);
                for(int fork=0;fork<3;fork++)
                {
                    var end=tip+new Vector3(R(-1.4f,1.4f),R(.1f,1.3f),R(-1.4f,1.4f));
                    Tube(wood,Vector3.Lerp(elbow,tip,.6f),end,.07f,.015f,6);
                    Crown(foliage,end,new Vector3(R(1.7f,2.6f),R(1.3f,2.0f),R(1.7f,2.6f)),340);
                }
                if(arm%2==0)
                {
                    var hanging=Vector3.Lerp(elbow,tip,.65f);
                    for(int j=0;j<4;j++)
                    {
                        var p=hanging+new Vector3(R(-.6f,.6f),0,R(-.6f,.6f));
                        Tube(wood,p,p-Vector3.up*R(2f,4.8f),.025f,.008f,5);
                    }
                }
            }
            Crown(foliage,new Vector3(0,10,0),new Vector3(3.8f,2.3f,3.8f),1600);
            Render(tree,"Peepal trunk branches and aerial roots",wood,bark);
            Render(tree,"Peepal broad heart-shaped leaves",foliage,leafMaterial);
        }

        static void Crown(Geometry g,Vector3 center,Vector3 radius,int count)
        {
            for(int i=0;i<count;i++)
            {
                var unit=new Vector3(R(-1,1),R(-1,1),R(-1,1));if(unit.sqrMagnitude>1){i--;continue;}
                Vector3 p=center+Vector3.Scale(unit,radius);
                var q=Quaternion.Euler(R(-65,65),R(0,360),R(-50,50));
                Vector3 u=q*Vector3.right*R(.15f,.28f),v=q*Vector3.forward*R(.24f,.40f);
                // Broad base, pointed tip and slightly folded centre give a peepal-like leaf silhouette.
                g.Triangle(p,p-u-v*.12f,p+v,Color.white);
                g.Triangle(p,p+v,p+u-v*.12f,Color.white);
                g.Triangle(p,p+u-v*.12f,p-v*.65f,Color.white);
                g.Triangle(p,p-v*.65f,p-u-v*.12f,Color.white);
            }
        }
    }
}
















