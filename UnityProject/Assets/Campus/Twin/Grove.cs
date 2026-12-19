using UnityEngine;
using System.Collections.Generic;
public static class Grove {
 class Batch {
    public List<Vector3> v=new List<Vector3>();
    public List<Color> c=new List<Color>();
    public List<int> ix=new List<int>();
    public void Tri(Vector3 a,Vector3 b,Vector3 d,Color col){
        int n=v.Count;v.Add(a);v.Add(b);v.Add(d);
        c.Add(col*.69f);c.Add(col);c.Add(col*1.16f);ix.Add(n);ix.Add(n+1);ix.Add(n+2);
    }
    public void Limb(Vector3 a,Vector3 b,float r,float r2){
        var axis=(b-a).normalized;var u=Vector3.Cross(axis,Vector3.right).normalized;var w=Vector3.Cross(axis,u);
        for(int i=0;i<9;i++){
            float t=i*6.283185f/9,k=(i+1)*6.283185f/9;
            var p=u*Mathf.Cos(t)+w*Mathf.Sin(t);var q=u*Mathf.Cos(k)+w*Mathf.Sin(k);
            var col=new Color(.14f,.085f,.042f)*Random.Range(.65f,1.17f);
            Tri(a+r*p,a+r*q,b+r2*p,col);Tri(a+r*q,b+r2*q,b+r2*p,col);
        }
    }
    public void Tree(float x,float z,float h){
        Vector3 a=new Vector3(x,-.15f,z),fork=a+new Vector3(.15f,h*.4f,0);
        Limb(a,fork,h*.029f,h*.018f);
        Color leaf=Color.Lerp(new Color(.046f,.106f,.018f),new Color(.16f,.245f,.037f),Random.value);
        for(int j=0;j<14;j++){
            float t=j*2.4f,r=h*Random.Range(.14f,.34f);
            var d=new Vector3(Mathf.Cos(t),0,Mathf.Sin(t));
            var tip=fork+d*r+Vector3.up*h*(.18f+.028f*j);
            var mid=Vector3.Lerp(fork,tip,.48f)+d*.25f;
            Limb(fork,mid,h*.012f,.034f);Limb(mid,tip,.034f,.013f);
            int count=Application.isMobilePlatform?60:255;
            for(int k=0;k<count;k++){
                var off=Random.insideUnitSphere;off.y*=.72f;
                var p=tip+off*h*.213f;var q=Random.onUnitSphere*Random.Range(.12f,.27f);
                var s=Vector3.Cross(q,Random.onUnitSphere).normalized*Random.Range(.085f,.18f);
                var l=leaf*Random.Range(.48f,1.38f)*(1+off.y*.48f);
                Tri(p-q,p+s,p+q,l);Tri(p-q,p+q,p-s,l);
            }
        }
    }
    public void Commit(string name,Material m){
        var mesh=new Mesh{name=name,indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
        mesh.SetVertices(v);mesh.SetColors(c);mesh.SetTriangles(ix,0);mesh.RecalculateNormals();mesh.RecalculateBounds();mesh.UploadMeshData(true);
        var g=new GameObject(name);g.AddComponent<MeshFilter>().sharedMesh=mesh;g.AddComponent<MeshRenderer>().sharedMaterial=m;
    }
 }
 public static void Plant(){
    var shader=Shader.Find("Campus/Twin Finish");if(!shader)return;
    var m=new Material(shader);m.SetFloat("_Finish",9);
    var state=Random.state;Random.InitState(1399);
    for(int i=0;i<4;i++){
        var b=new Batch();
        for(int j=0;j<10;j++){
            float k=j*7.4f+Random.Range(-1.5f,1.5f);
            if(i<2)b.Tree(i==0?-30:36,k-22,Random.Range(6f,12f));
            else b.Tree(k-30,i==2?48:-38,Random.Range(7.5f,13f));
        }
        b.Commit("Perimeter trees "+i,m);
    }
    var land=new Batch();
    float Height(float x,float z){
        float radius=Mathf.Max(Mathf.Abs(x-4),Mathf.Abs(z-4));
        float weight=Mathf.SmoothStep(0,1,Mathf.InverseLerp(44,99,radius));
        return -.32f+weight*(4+24*Mathf.PerlinNoise((x+248)*.018f,(z+152)*.018f)+4*Mathf.PerlinNoise(x*.069f,z*.081f));
    }
    for(int x=-170;x<172;x+=3)for(int z=-170;z<172;z+=3){
        var a=new Vector3(x,Height(x,z),z);var b=new Vector3(x,Height(x,z+3),z+3);
        var c=new Vector3(x+3,Height(x+3,z+3),z+3);var d=new Vector3(x+3,Height(x+3,z),z);
        Color tone=Color.Lerp(new Color(.114f,.154f,.048f),new Color(.067f,.12f,.095f),Mathf.PerlinNoise(.058f*x,.065f*z));
        land.Tri(a,b,c,tone);land.Tri(c,d,a,tone);
    }
    land.Commit("Illustrative foothills",m);
    if(!Application.isMobilePlatform)for(int i=0;i<4;i++){
        var row=new Batch();
        for(int j=0;j<13;j++){
            float t=j*6.5f+Random.Range(-2f,2f);
            row.Tree(i<2?(i==0?-37:43):t-36,i>=2?(i==2?53:-44):t-33,Random.Range(9f,16f));
        }
        row.Commit("Outer grove "+i,m);
    }
    var beds=new Batch();
    foreach(int sign in new[]{-1,1})for(int j=0;j<3000;j++){
        float z=Random.Range(-6f,38f);if(z>2.9f&&z<12.8f)continue;
        var p=new Vector3(3.7f+sign*Random.Range(1.62f,3.5f),.012f,z);
        var e=Vector3.right*Random.Range(.003f,.012f);
        beds.Tri(p-e,p+e,p+new Vector3(Random.Range(-.05f,.05f),Random.Range(.045f,.13f),.02f),new Color(.13f,.27f,.032f)*Random.Range(.4f,1.35f));
    }
    beds.Commit("Courtyard grasses",m);Random.state=state;
 }
}
