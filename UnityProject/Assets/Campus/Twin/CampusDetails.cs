using UnityEngine;
using System.Collections.Generic;

// Build before CampusApp records its floor-filter renderers.
public static class CampusDetails
{
    static Color Tint(int rgb) {
        Color c = new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
        return QualitySettings.activeColorSpace==ColorSpace.Linear ? c.linear : c;
    }
    sealed class Batch {
        readonly List<Vector3> points=new List<Vector3>();
        readonly List<Color> colors=new List<Color>();
        readonly List<int> indices=new List<int>();
        public void Box(float x,float y,float z,float w,float h,float d,int rgb) {
            var center=new Vector3(x,y,z);
            var a=Vector3.right*w*.5f;var b=Vector3.up*h*.5f;var c=Vector3.forward*d*.5f;
            Face(center+a,b,c,rgb);Face(center-a,c,b,rgb);
            Face(center+b,c,a,rgb);Face(center-b,a,c,rgb);
            Face(center+c,a,b,rgb);Face(center-c,b,a,rgb);
        }
        void Face(Vector3 p,Vector3 u,Vector3 v,int rgb) {
            int j=points.Count;
            points.Add(p-u-v);points.Add(p+u-v);points.Add(p+u+v);points.Add(p-u+v);
            var color=Tint(rgb);
            for(int k=0;k<4;k++)colors.Add(color);
            indices.Add(j);indices.Add(j+1);indices.Add(j+2);
            indices.Add(j);indices.Add(j+2);indices.Add(j+3);
        }
        public void Finish(Transform parent,string label,Material mat,int layer,Vector3 pos) {
            var mesh=new Mesh{name=label};
            mesh.SetVertices(points);mesh.SetColors(colors);mesh.SetTriangles(indices,0);
            mesh.RecalculateNormals();mesh.RecalculateBounds();
            var go=new GameObject(label);go.layer=layer;
            go.transform.position=pos;go.transform.SetParent(parent,true);
            go.AddComponent<MeshFilter>().sharedMesh=mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial=mat;
        }
    }
    public static void Build(bool interiors,bool road) {
        var shader=Shader.Find("Campus/Twin Finish");
        if(!shader || !shader.isSupported)return;
        var mat=new Material(shader){name="Campus detail colours"};
        mat.SetFloat("_Finish",8);
        var walls=Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include);
        foreach(var r in walls) {
            Transform room=r.transform.parent;
            if(!room)continue;
            if(road && r.name=="Main gate platform" && !room.Find("Entrance street preview"))
                Street(room,mat,r.gameObject.layer);
            if(!interiors || r.name!="Back wall" || !room.name.StartsWith("Level ") || room.Find("Room fittings"))continue;
            bool medical=room.name.EndsWith("Medical Room");
            if(!medical && !room.name.Contains("Classroom "))continue;
            var b=r.bounds;
            float half=b.size.x*.5f;
            if(half<.8f || half>1.55f)continue;
            var m=new Batch();
            const int frame=0x32454B,wood=0xC7925B,teal=0x286767,white=0xEDEBE0;
            // Local origin sits on the floor at the inside face of the rear wall.
            m.Box(0,1.58f,-.035f,half*1.66f,1.04f,.06f,frame);
            m.Box(0,1.58f,-.07f,half*1.66f-.06f,.97f,.02f,medical?white:0x204B43);
            m.Box(0,1.045f,-.095f,half*1.66f,.04f,.14f,wood);
            if(medical) {
                m.Box(0,1.58f,-.09f,.44f,.13f,.015f,teal);
                m.Box(0,1.58f,-.09f,.13f,.44f,.015f,teal);
                float x=.38f-half;
                m.Box(x,.5f,-1.48f,.66f,.14f,1.91f,frame);
                m.Box(x,.64f,-1.48f,.64f,.14f,1.9f,0x84B9B3);
                m.Box(x,.77f,-.8f,.54f,.12f,.34f,white);
                foreach(float dx in new[]{-.26f,.26f})foreach(float z in new[]{-.64f,-2.32f})
                    m.Box(x+dx,.22f,z,.045f,.44f,.045f,frame);
                m.Box(half-.24f,.44f,-.25f,.43f,.88f,.44f,white);
                m.Box(half-.24f,.90f,-.25f,.46f,.04f,.47f,teal);
            } else {
                int columns=half>1.1f?2:1;
                for(int j=0;j<columns;j++)for(int k=0;k<2;k++){
                    float x=(j==0?-1:1)*(half-.41f),z=-.95f-1.19f*k;
                    m.Box(x,.74f,z,.68f,.05f,.43f,wood);
                    m.Box(x,.445f,z-.46f,.40f,.05f,.37f,teal);
                    m.Box(x,.72f,z-.635f,.41f,.23f,.04f,teal);
                    foreach(float side in new[]{-1f,1f}){
                        foreach(float dz in new[]{-.16f,.16f})
                            m.Box(x+side*.29f,.36f,z+dz,.032f,.72f,.032f,frame);
                        m.Box(x+side*.16f,.35f,z-.62f,.028f,.70f,.028f,frame);
                        m.Box(x+side*.16f,.215f,z-.31f,.028f,.43f,.028f,frame);
                    }
                }
            }
            m.Finish(room,"Room fittings",mat,r.gameObject.layer,new Vector3(b.center.x,b.min.y,b.min.z));
        }
    }
    static void Street(Transform parent,Material mat,int layer) {
        var m=new Batch();
        const int paint=0xE8E5CC,curb=0xA7A299;
        m.Box(5,.425f,-29.24f,60,.12f,6,0x454A50);
        m.Box(5,.45f,-25.085f,60,.1f,2.31f,curb);
        m.Box(5,.45f,-33.24f,60,.1f,2,curb);
        for(int i=0;i<20;i++){
            float x=-23.5f+3*i;
            if(Mathf.Abs(x+11.5f)>2 && Mathf.Abs(x-21.5f)>2)
                m.Box(x,.488f,-29.24f,1.45f,.005f,.09f,paint);
        }
        foreach(float x in new[]{-11.5f,21.5f})
            for(int k=0;k<9;k++)m.Box(x,.489f,-26.68f-.64f*k,2.65f,.006f,.31f,paint);
        foreach(float z in new[]{-26.42f,-32.06f})m.Box(5,.489f,z,60,.005f,.08f,paint);
        m.Finish(parent,"Entrance street preview",mat,layer,Vector3.zero);
    }
}


