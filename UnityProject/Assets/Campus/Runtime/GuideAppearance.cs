using System.Collections.Generic;
using UnityEngine;

// A clothed, rounded character built around the existing animated joint transforms.
public sealed class GuideAppearance : MonoBehaviour
{
    private bool built;
    private readonly List<Object> ownedAssets = new List<Object>();
    private readonly List<Transform> knees = new List<Transform>();
    private readonly List<Transform> elbows = new List<Transform>();
    private readonly List<Transform> legRoots = new List<Transform>();
    private readonly List<Transform> armRoots = new List<Transform>();

    public void Build()
    {
        if (built) return;
        built = true;
        BuildFigure();
    }
Transform chest,face,neck;
    Vector3 look;
    float yaw,pitch,lean,vy,vp,vl;
    public void LookAhead(Vector3 direction){look=direction;}
    readonly List<Transform> feet=new List<Transform>();
    Vector3 last; float gait,pace;
    Transform Joint(Transform root,string name,float x,float y,float z){
        var t=new GameObject(name).transform;t.SetParent(root,false);t.localPosition=new Vector3(x,y,z);return t;
    }
    void Form(Transform t,Material m,string name,params float[] rings){
        int n=rings.Length/3;var y=new float[n];var x=new float[n];var z=new float[n];
        for(int i=0;i<n;i++){y[i]=rings[i*3];x[i]=rings[i*3+1];z[i]=rings[i*3+2];}
        Shape(name,t,Vector3.zero,y,x,z,m);
    }
    void BuildFigure(){
        var cotton=Material("Petrol twill",new Color(.075f,.305f,.32f));
        var denim=Material("Indigo",new Color(.15f,.185f,.23f));
        var canvas=Material("Ochre canvas",new Color(.64f,.335f,.125f));
        var leather=Material("Chestnut leather",new Color(.235f,.125f,.075f));
        var black=Material("Ebony",new Color(.085f,.059f,.046f));
        var skin=Material("Skin",new Color(.64f,.395f,.265f));
        var lip=Material("Lip",new Color(.45f,.225f,.165f));
        var cream=Material("Ivory",new Color(.89f,.86f,.785f));
        chest=transform.Find("ANIM_Companion_body");chest.localPosition=Vector3.up*1.15f;
        Form(chest,cotton,"Overshirt",-.285f,.168f,.122f,-.26f,.176f,.124f,-.19f,.154f,.113f,-.14f,.16f,.12f,-.09f,.154f,.115f,.06f,.182f,.125f,.16f,.201f,.128f,.235f,.215f,.103f,.264f,.166f,.085f,.293f,.066f,.068f);
        Ellipsoid("Seat",chest,new Vector3(0,-.289f,0),new Vector3(.321f,.205f,.23f),denim);
        neck=Joint(transform,"Cervical pivot",0,1.427f,.011f);
        Form(neck,skin,"Neck",-.021f,.065f,.063f,.047f,.053f,.054f,.107f,.055f,.057f,.131f,.063f,.065f);
        Form(chest,cotton,"Collar",.267f,.088f,.086f,.315f,.078f,.077f);
        for(int i=0;i<5;i++)Ellipsoid("Snap",chest,new Vector3(0,.178f-i*.088f,.123f),Vector3.one*.012f,cream);
        var pack=Joint(chest,"Daypack",0,-.018f,-.175f);
        Form(pack,canvas,"Waxed canvas",-.218f,.118f,.071f,-.19f,.159f,.092f,.128f,.151f,.088f,.18f,.127f,.076f,.203f,.075f,.053f);
        Form(pack,leather,"Base",-.225f,.119f,.073f,-.19f,.162f,.095f,-.151f,.16f,.094f);
        var pocket=Joint(pack,"Pocket",0,-.07f,-.081f);
        Form(pocket,canvas,"Outer pocket",-.079f,.095f,.034f,-.064f,.123f,.044f,.055f,.125f,.045f,.08f,.095f,.037f);
        Ellipsoid("Zip",pocket,new Vector3(0,.051f,-.044f),new Vector3(.207f,.008f,.009f),leather);
        Ellipsoid("Badge",pack,new Vector3(0,.11f,-.091f),new Vector3(.058f,.04f,.009f),leather);
        face=transform.Find("ANIM_Companion_head");face.SetParent(neck,false);face.localPosition=new Vector3(0,.174f,.018f);
        Form(face,skin,"Jaw and brow",-.123f,.034f,.062f,-.105f,.058f,.077f,-.066f,.076f,.086f,-.018f,.084f,.094f,.041f,.083f,.099f,.092f,.07f,.083f,.119f,.035f,.055f);
        Ellipsoid("Crown",face,new Vector3(0,.075f,-.014f),new Vector3(.186f,.133f,.207f),black);
        Ellipsoid("Nape",face,new Vector3(0,.015f,-.062f),new Vector3(.157f,.17f,.099f),black);
        for(int k=0;k<13;k++){
            var strand=Joint(face,"Wave",(k-6)*.011f,.105f-.0009f*(k-6)*(k-6),.027f);
            strand.localRotation=Quaternion.Euler(-12,k*2-20,24);
            Ellipsoid("Hair",strand,Vector3.zero,new Vector3(.041f,.074f+.008f*Mathf.Sin(k),.158f),black);
        }
        Ellipsoid("Nose",face,new Vector3(0,-.021f,.095f),new Vector3(.026f,.05f,.037f),skin);
        Ellipsoid("Lips",face,new Vector3(0,-.064f,.087f),new Vector3(.051f,.009f,.008f),lip);
        foreach(int s in new[]{-1,1}){
            string side=s<0?"L":"R";
            Ellipsoid("Ear",face,new Vector3(s*.084f,-.018f,0),new Vector3(.029f,.057f,.039f),skin);
            Ellipsoid("Eye",face,new Vector3(s*.033f,.006f,.088f),new Vector3(.028f,.011f,.009f),cream);
            Ellipsoid("Iris",face,new Vector3(s*.033f,.006f,.092f),Vector3.one*.0105f,black);
            Ellipsoid("Brow",face,new Vector3(s*.033f,.023f,.091f),new Vector3(.044f,.009f,.008f),black);
            Ellipsoid("Shoulder strap",chest,new Vector3(s*.133f,.149f,0),new Vector3(.046f,.272f,.228f),leather);
            Ellipsoid("Webbing",pack,new Vector3(s*.09f,.064f,-.073f),new Vector3(.022f,.266f,.022f),leather);
            var arm=transform.Find("ANIM_Companion_arm_"+side);
            arm.localPosition=new Vector3(s*.205f,1.335f,0);armRoots.Add(arm);
            Form(arm,cotton,"Sleeve",-.325f,.054f,.057f,-.275f,.059f,.06f,-.175f,.064f,.068f,-.077f,.073f,.077f,.029f,.07f,.07f,.065f,.046f,.046f,.078f,.016f,.019f);
            var elbow=Joint(arm,"Elbow",0,-.302f,0);elbows.Add(elbow);
            Form(elbow,skin,"Forearm",-.262f,.031f,.032f,-.2f,.033f,.037f,-.087f,.046f,.05f,-.018f,.048f,.051f,.035f,.04f,.041f);
            Form(elbow,cotton,"Rolled cuff",-.093f,.057f,.061f,-.071f,.062f,.063f,-.052f,.056f,.056f,-.032f,.063f,.062f,.032f,.057f,.057f);
            Ellipsoid("Palm",elbow,new Vector3(0,-.284f,.006f),new Vector3(.05f,.10f,.078f),skin);
            for(int j=0;j<4;j++)Ellipsoid("Finger",elbow,new Vector3(-s*.006f,-.343f,.032f-j*.017f),new Vector3(.025f,.072f-.005f*j,.018f),skin);
            Ellipsoid("Thumb",elbow,new Vector3(-s*.016f,-.288f,.043f),new Vector3(.023f,.065f,.024f),skin);
            if(s<0)Form(elbow,black,"Watch",-.245f,.036f,.041f,-.224f,.037f,.041f);
            var leg=transform.Find("ANIM_Companion_leg_"+side);legRoots.Add(leg);
            leg.localPosition=new Vector3(s*.082f,.862f,0);
            Form(leg,denim,"Thigh",-.405f,.064f,.065f,-.34f,.065f,.073f,-.23f,.073f,.081f,-.116f,.082f,.095f,.041f,.085f,.103f);
            var knee=Joint(leg,"Knee",0,-.383f,0);knees.Add(knee);
            Form(knee,denim,"Calf",-.397f,.053f,.057f,-.355f,.058f,.064f,-.318f,.052f,.06f,-.155f,.069f,.077f,-.06f,.06f,.069f,.034f,.065f,.067f);
            var foot=Joint(knee,"Ankle",0,-.389f,0);feet.Add(foot);
            Ellipsoid("Sneaker",foot,new Vector3(0,-.023f,.053f),new Vector3(.123f,.119f,.266f),cream);
            Ellipsoid("Heel",foot,new Vector3(0,.005f,-.011f),new Vector3(.122f,.113f,.144f),leather);
            Ellipsoid("Rubber",foot,new Vector3(0,-.067f,.054f),new Vector3(.126f,.044f,.274f),cream);
        }
        last=transform.position;
    }
    private void LateUpdate(){
        if(!built)return;
        float d=Vector3.Distance(transform.position,last);last=transform.position;
        if(d>.45f)d=0;
        pace=Mathf.MoveTowards(pace,Mathf.Clamp01(d/Mathf.Max(.001f,Time.deltaTime)),Time.deltaTime*6);
        gait+=d*5.35f;
        float swing=Mathf.Sin(gait)*pace;
        float bob=.019f*pace*Mathf.Cos(gait*2)+.002f*Mathf.Sin(Time.time*2);
        chest.localPosition=Vector3.up*(1.15f+bob);
        chest.localRotation=Quaternion.Euler(3*pace,-6*swing,1.7f*swing);
        // Split turns between the lower neck and skull. Keep the eyes steady during foot strike.
        Vector3 local=transform.InverseTransformDirection(look);
        float horizon=new Vector2(local.x,local.z).magnitude;
        float aim=horizon>.12f ? Mathf.Atan2(local.x,local.z)*Mathf.Rad2Deg : 0;
        float slope=horizon>.12f ? -Mathf.Atan2(local.y,horizon)*Mathf.Rad2Deg : 0;
        float dt=Mathf.Min(.055f,Time.deltaTime);
        float glance=pace*(2.6f*Mathf.Sin(gait*.19f)+1.3f*Mathf.Sin(gait*.37f));
        yaw=Mathf.SmoothDamp(yaw,Mathf.Clamp(aim*.70f,-32,32)+glance,ref vy,.19f,106,dt);
        pitch=Mathf.SmoothDamp(pitch,1.5f+Mathf.Clamp(slope*.53f,-7,11)+.61f*pace*Mathf.Cos(gait*2-.65f),ref vp,.135f,52,dt);
        lean=Mathf.SmoothDamp(lean,-yaw*.073f-.8f*swing,ref vl,.21f,24,dt);
        neck.localPosition=new Vector3(.003f*swing,1.427f+bob*.53f,.012f+.009f*pace);
        neck.localRotation=Quaternion.Euler(pitch*.48f,yaw*.48f,lean*.6f);
        face.localRotation=Quaternion.Euler(pitch*.52f,yaw*.52f,lean*.4f);
        look=Vector3.zero;
        for(int i=0;i<2;i++){
            float cycle=gait+i*Mathf.PI;
            float lift=Mathf.Max(0,Mathf.Cos(cycle))*pace;
            float thigh=-Mathf.Sin(cycle)*20*pace-14*lift;
            float bend=3+37*lift*lift;
            legRoots[i].localRotation=Quaternion.Euler(thigh,0,0);
            knees[i].localRotation=Quaternion.Euler(bend,0,0);
            feet[i].localRotation=Quaternion.Euler(-bend-thigh+10*lift,0,0);
            float f=.383f*Mathf.Cos(thigh*Mathf.Deg2Rad)+.389f*Mathf.Cos((thigh+bend)*Mathf.Deg2Rad);
            legRoots[i].localPosition=new Vector3(i==0?-.082f:.082f,f+.09f+.07f*lift,0);
            armRoots[i].localRotation=Quaternion.Euler(Mathf.Sin(cycle)*19*pace+5,0,i==0?-5:5);
            elbows[i].localRotation=Quaternion.Euler(-14-12*pace-6*Mathf.Sin(cycle)*pace,0,0);
        }
    }

    private Material Material(string name, Color color)
    {
        var material=new Material(Shader.Find("Universal Render Pipeline/Lit"));
        material.name=name;material.SetColor("_BaseColor",color);material.SetFloat("_Smoothness",0.18f);
        ownedAssets.Add(material);return material;
    }

    private void Ellipsoid(string name, Transform parent, Vector3 position, Vector3 scale, Material material)
    {
        var obj=GameObject.CreatePrimitive(PrimitiveType.Sphere);
        obj.name=name;obj.transform.SetParent(parent,false);obj.transform.localPosition=position;obj.transform.localScale=scale;
        obj.GetComponent<Renderer>().sharedMaterial=material;
        Destroy(obj.GetComponent<Collider>());
    }

    private void Shape(string name, Transform parent, Vector3 position, float[] heights, float[] widths, float[] depths, Material material)
    {
        const int sides=24;
        var vertices=new List<Vector3>();
        var triangles=new List<int>();
        for(int ring=0;ring<heights.Length;ring++)
            for(int j=0;j<sides;j++)
            {
                float a=j*Mathf.PI*2f/sides;
                vertices.Add(new Vector3(Mathf.Cos(a)*widths[ring],heights[ring],Mathf.Sin(a)*depths[ring]));
            }
        for(int r=0;r<heights.Length-1;r++)
            for(int j=0;j<sides;j++)
            {
                int a=r*sides+j,b=r*sides+(j+1)%sides,c=a+sides,d=b+sides;
                triangles.AddRange(new[]{a,c,b,b,c,d});
            }
        for(int end=0;end<2;end++)
        {
            int ring=end==0?0:heights.Length-1,center=vertices.Count;
            vertices.Add(new Vector3(0,heights[ring],0));
            for(int j=0;j<sides;j++)
            {
                int a=ring*sides+j,b=ring*sides+(j+1)%sides;
                triangles.AddRange(end==0?new[]{center,a,b}:new[]{center,b,a});
            }
        }
        var mesh=new Mesh {name=name};
        mesh.SetVertices(vertices);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();mesh.RecalculateBounds();ownedAssets.Add(mesh);
        var obj=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));
        obj.transform.SetParent(parent,false);obj.transform.localPosition=position;
        obj.GetComponent<MeshFilter>().sharedMesh=mesh;obj.GetComponent<MeshRenderer>().sharedMaterial=material;
    }

    private void OnDestroy()
    {
        foreach(var asset in ownedAssets) if(asset!=null) Destroy(asset);
    }
}
