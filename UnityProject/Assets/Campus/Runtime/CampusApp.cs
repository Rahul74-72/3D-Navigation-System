using System;
using UnityEngine;
using UnityEngine.AI;

namespace Campus.Navigation
{
    public enum NavigationMode { Browse, Preview, Checkpoint, Live }

    public sealed class CampusApp : MonoBehaviour
    {
        public TextAsset catalogue;
        public NavMeshData navigation;
        public Transform building;
        public Camera mapCamera;
        public CampusTracking tracking;
        public Material routeMaterial, positionMaterial;
        public CampusData Data { get; private set; }
        public string Status { get; set; } = "Model coordinates are provisional.";
        public Room Destination { get; private set; }
        public NavigationMode Mode { get; private set; }
        public Vector3 UserPosition { get; private set; }
        public float Remaining { get; private set; }
        public int Floor { get; private set; }
        public bool ARView { get; private set; }
        public bool Arrived { get; private set; }
        public bool FollowPerson { get; private set; } = true;
        public Transform Person => guide;
        public bool HasRoute => activeCorners != null && activeCorners.Length > 1;
        public bool ShowRoutes { get; private set; }
        public int RouteCount => options.Count;
        public int SelectedRoute => selectedRoute;
        public int HazardCount => hazards.Count;
        private CampusRouteNetwork routeNetwork;
        private Vector3[] activeCorners;
        private System.Collections.Generic.List<Vector3[]> options = new System.Collections.Generic.List<Vector3[]>();
        private readonly System.Collections.Generic.List<Bounds> hazards = new System.Collections.Generic.List<Bounds>();
        private int selectedRoute, previewCorner;
        private NavMeshDataInstance meshInstance;
        private NavMeshPath route;
        private LineRenderer mapLine, arLine;
        private Transform marker, guide, arGuide;
        private NavMeshAgent agent;
        private Renderer[] modelRenderers;
        private float nextRouteUpdate, phase;
        private Vector3 previousGuide;
        private bool followFloor;
        private Transform[] limbs;
        private Transform[] arLimbs;
        private GuideAppearance walkingBody,arBody;
        private Vector3 lastAR;
        private bool hadAR;
        private float arPhase, arStride, stride;
        public string Guidance()
        {
            if(Mode!=NavigationMode.Preview && Mode!=NavigationMode.Live)return "";
            if(Arrived)return "You have arrived";
            if(!HasRoute)return "";
            return RouteCoach.Cue(UserPosition,activeCorners,Mode==NavigationMode.Preview?previewCorner:1)
                +"   /   "+Mathf.CeilToInt(Remaining)+" m left";
        }
        private static void Swing(Transform[] joints,float angle)
        {
            for(int i=0;i<joints.Length;i++)joints[i].localRotation=Quaternion.Euler((i==0||i==3?1:-1)*angle,0,0);
        }
        private readonly Transform[] arrows=new Transform[8];
        private Mesh arrowMesh;
        private CampusFollowCamera followCamera;

        private void Awake()
        {
            try { Data = catalogue == null ? null : JsonUtility.FromJson<CampusData>(catalogue.text); }
            catch(Exception e) { Status="Campus data could not be loaded: "+e.Message;enabled=false;return; }
            string error = Data==null?"Campus catalogue missing.":Data.Validate();
            if (error != null || navigation == null) { Status = error ?? "Navigation asset missing."; enabled = false; return; }
            meshInstance = NavMesh.AddNavMeshData(navigation);
            routeNetwork = new CampusRouteNetwork();
            UserPosition = Data.checkpoints[0].position;
            modelRenderers = building.GetComponentsInChildren<Renderer>(true);
            marker = GameObject.CreatePrimitive(PrimitiveType.Sphere).transform;
            marker.name = "User position"; marker.localScale = new Vector3(.36f,.18f,.36f);
            Destroy(marker.GetComponent<Collider>()); marker.GetComponent<Renderer>().sharedMaterial = positionMaterial;
            mapLine = MakeLine("Map route", 0); arLine = MakeLine("AR route", 30);
            arrowMesh=new Mesh{name="Navigation arrow"};
            arrowMesh.vertices=new[]{new Vector3(-.11f,0,-.24f),new Vector3(.11f,0,-.24f),new Vector3(.11f,0,.04f),new Vector3(.27f,0,.04f),new Vector3(0,0,.36f),new Vector3(-.27f,0,.04f),new Vector3(-.11f,0,.04f)};
            arrowMesh.triangles=new[]{0,2,1,0,6,2,5,4,3,0,1,2,0,2,6,5,3,4};arrowMesh.RecalculateNormals();arrowMesh.RecalculateBounds();
            for(int i=0;i<arrows.Length;i++){var go=new GameObject("AR arrow "+i,typeof(MeshFilter),typeof(MeshRenderer));go.layer=30;go.transform.SetParent(transform);go.GetComponent<MeshFilter>().sharedMesh=arrowMesh;go.GetComponent<MeshRenderer>().sharedMaterial=routeMaterial;arrows[i]=go.transform;go.SetActive(false);}
            guide = MakeGuide("Preview guide", 0); arGuide = MakeGuide("AR guide", 30);
            walkingBody=guide.GetComponent<GuideAppearance>();arBody=arGuide.GetComponent<GuideAppearance>();
            arLimbs=new[]{arGuide.Find("ANIM_Companion_arm_L"),arGuide.Find("ANIM_Companion_arm_R"),arGuide.Find("ANIM_Companion_leg_L"),arGuide.Find("ANIM_Companion_leg_R")};
            limbs = new[] {guide.Find("ANIM_Companion_arm_L"), guide.Find("ANIM_Companion_arm_R"), guide.Find("ANIM_Companion_leg_L"), guide.Find("ANIM_Companion_leg_R")};
            agent = guide.gameObject.AddComponent<NavMeshAgent>();
            agent.radius=.18f; agent.height=1.65f; agent.speed=1.15f; agent.acceleration=2; agent.angularSpeed=150;
            agent.stoppingDistance=.15f; agent.enabled=false; guide.position=UserPosition; arGuide.gameObject.SetActive(false);
            followCamera=mapCamera.gameObject.AddComponent<CampusFollowCamera>();followCamera.target=guide;followCamera.obstacles=building;
            mapCamera.orthographic=false;mapCamera.fieldOfView=60;
            Floor = -2; SetFloor(0); ResetView();
        }

        private LineRenderer MakeLine(string name, int layer)
        {
            var line = new GameObject(name).AddComponent<LineRenderer>(); line.transform.SetParent(transform); line.gameObject.layer=layer;
            line.sharedMaterial=routeMaterial; line.widthMultiplier=.07f; line.numCornerVertices=3; line.useWorldSpace=true; line.enabled=false; return line;
        }
        private Transform MakeGuide(string name, int layer)
        {
            var t=new GameObject(name).transform; t.SetParent(transform); t.localScale=Vector3.one*.975f;
            string[] names={"body","head","arm_L","arm_R","leg_L","leg_R"};
            Vector3[] p={new Vector3(0,1.12f,0),new Vector3(0,1.68f,0),new Vector3(-.25f,1.12f,0),new Vector3(.25f,1.12f,0),new Vector3(-.095f,.36f,0),new Vector3(.095f,.36f,0)};
            for(int i=0;i<names.Length;i++){var j=new GameObject("ANIM_Companion_"+names[i]).transform;j.SetParent(t,false);j.localPosition=p[i];}
            t.gameObject.AddComponent<GuideAppearance>().Build();
            foreach(var child in t.GetComponentsInChildren<Transform>()) child.gameObject.layer=layer;
            return t;
        }

        public void SelectRoom(Room room)
        {
            if(room==null)return;
            StopPreview(); selectedRoute=0; Destination=room; Arrived=false; ComputeRoute(); SetFloor(room.floor);
        }
        public void SelectStart(int index)
        {
            if(index<0||index>=Data.checkpoints.Length)return;
            StopNavigation(); UserPosition=Data.checkpoints[index].position;
            SetFloor(Data.checkpoints[index].floor); Status="Preview start: "+Data.checkpoints[index].label;
            if(Destination!=null)ComputeRoute();
        }
        private bool ComputeRoute()
        {
            ClearRoute();options.Clear();
            if(Destination==null)return false;
            if(!CampusRouting.TryRoute(UserPosition,Destination.position,out route,out var error)) { route=null; Status=error; return false; }
            options=routeNetwork.FindRoutes(UserPosition,Destination.position,hazards,Mode==NavigationMode.Live?1:3);
            if(options.Count==0){route=null;Status="No unblocked mapped route. Choose another destination or clear the reported blockage.";return false;}
            selectedRoute=Mathf.Clamp(selectedRoute,0,options.Count-1);activeCorners=options[selectedRoute];
            Remaining=CampusRouting.Length(activeCorners);
            mapLine.positionCount=activeCorners.Length;
            for(int i=0;i<activeCorners.Length;i++)mapLine.SetPosition(i,activeCorners[i]+Vector3.up*.09f);
            Status=Destination.Label+" - "+Mathf.CeilToInt(Remaining)+" m";
            return true;
        }
        private void ClearRoute(){route=null;activeCorners=null;Remaining=0;mapLine.positionCount=0;arLine.positionCount=0;arGuide.gameObject.SetActive(false);}

        public void Preview()
        {
            tracking.Stop(); StopPreview(); Mode=NavigationMode.Preview; Arrived=false;
            if(!ComputeRoute()){Mode=NavigationMode.Browse;return;}
            if(activeCorners.Length<2||Remaining<.2f){Arrived=true;Mode=NavigationMode.Browse;Status="Already at destination.";return;}
            guide.gameObject.SetActive(true); agent.enabled=true;
            previewCorner=1;
            if(!agent.Warp(activeCorners[0])||!agent.SetDestination(activeCorners[previewCorner])){Status="Preview could not start.";StopPreview();return;}
            agent.isStopped=false; previousGuide=guide.position; followFloor=true; Status="PREVIEW - "+Destination.Label;
            if(activeCorners.Length>1)guide.rotation=Quaternion.LookRotation(Vector3.ProjectOnPlane(activeCorners[1]-activeCorners[0],Vector3.up));
            SetFollowView(true);
        }
        private void StopPreview(){if(agent!=null)agent.enabled=false;if(limbs!=null)Swing(limbs,0);stride=0;if(Mode==NavigationMode.Preview)Mode=NavigationMode.Browse;followFloor=false;}
        public void StopNavigation(){StopPreview();tracking.Stop();Mode=NavigationMode.Browse;Arrived=false;ClearRoute();Status="Navigation stopped.";}
        public void StartScan(){StopPreview();ClearRoute();Mode=NavigationMode.Checkpoint;tracking.Alignment.Invalidate();tracking.Begin();}
        public void SetCheckpoint(Checkpoint checkpoint,bool live)
        {
            UserPosition=checkpoint.position;Mode=live?NavigationMode.Live:NavigationMode.Checkpoint;Arrived=false;
            SetFloor(checkpoint.floor);if(Destination!=null)ComputeRoute();
            Status=live?"Tracking - "+checkpoint.label:"Checkpoint location only - "+checkpoint.label;
        }
        public void TrackingLost(string message)
        { Mode=NavigationMode.Checkpoint;ClearRoute();Status=message; }
        public void SetTrackedPosition(Vector3 raw)
        {
            if(Mode!=NavigationMode.Live)return;
            int candidate=Mathf.Clamp(Mathf.RoundToInt(raw.y/3.3f),0,4);
            if(candidate!=tracking.Alignment.ConfirmedFloor && Mathf.Abs(raw.y-candidate*3.3f)<.35f)
            {tracking.Alignment.Invalidate();TrackingLost("Floor change detected. Confirm at this floor's QR checkpoint.");return;}
            if(!NavMesh.SamplePosition(raw,out var sample,.6f,NavMesh.AllAreas)||Mathf.Abs(sample.position.y-raw.y)>.4f)
            {tracking.Alignment.Invalidate();TrackingLost("Position no longer matches the map. Scan a checkpoint.");return;}
            UserPosition=sample.position;
            if(!Arrived&&Time.unscaledTime>=nextRouteUpdate&&Destination!=null){nextRouteUpdate=Time.unscaledTime+1;ComputeRoute();}
            if(HasRoute&&Remaining<.7f&&Destination.floor==tracking.Alignment.ConfirmedFloor){Arrived=true;Status="Arrived - "+Destination.Label;ClearRoute();}
        }

        public void SetARView(bool enabled)
        {
            ARView=enabled&&tracking.HasAR;mapCamera.enabled=!ARView;
            if(tracking.arCamera!=null)tracking.arCamera.enabled=ARView;
            if(tracking.background!=null)tracking.background.enabled=ARView;
        }
        public void SetFloor(int floor)
        {
            floor=FollowPerson?-1:Mathf.Clamp(floor,-1,4);if(Floor==floor||modelRenderers==null)return;Floor=floor;
            foreach(var rr in modelRenderers)
            {
                if(rr.name.StartsWith("Nav")||rr.name.StartsWith("NAV")||rr.name.Contains("QR_")||rr.name.Contains("_Sign_GLB")){rr.enabled=false;continue;}
                float min=rr.bounds.min.y,max=rr.bounds.max.y;
                rr.enabled=floor<0||(min<(floor*3.3f+2.2f)&&max>floor*3.3f-.15f);
                if(floor>=0 && (rr.name.StartsWith("ROOF_")||rr.name.Contains("Roof_")) && min>floor*3.3f+1)rr.enabled=false;
            }
        }
        public void ResetView()
        {
            mapCamera.orthographic=!FollowPerson;
            if(FollowPerson){followCamera.Snap();return;}
            mapCamera.orthographicSize=32;mapCamera.transform.position=new Vector3(3.7f,55,-24);mapCamera.transform.LookAt(new Vector3(3.7f,1,4));
        }
        public void SetFollowView(bool follow)
        {
            FollowPerson=follow;followCamera.enabled=follow;SetARView(false);SetFloor(follow?-1:Mathf.Clamp(Mathf.RoundToInt(UserPosition.y/3.3f),0,4));ResetView();
        }
        public void Zoom(float multiplier){if(FollowPerson){followCamera.distance=Mathf.Clamp(followCamera.distance*multiplier,1.3f,3.5f);return;}mapCamera.orthographicSize=Mathf.Clamp(mapCamera.orthographicSize*multiplier,4,70);}
        public void Pan(Vector2 amount){if(FollowPerson)return;var right=mapCamera.transform.right;var forward=Vector3.ProjectOnPlane(mapCamera.transform.up,Vector3.up).normalized;mapCamera.transform.position+=(right*amount.x+forward*amount.y)*mapCamera.orthographicSize*.15f;}

        private void Update()
        {
            if(marker==null)return;
            if(Mode!=NavigationMode.Preview)guide.position=UserPosition;
            guide.gameObject.SetActive(FollowPerson || Mode==NavigationMode.Preview);
            marker.position=UserPosition+Vector3.up*.18f;
            marker.gameObject.SetActive(Mode!=NavigationMode.Browse&&Mode!=NavigationMode.Preview);
            if(Mode==NavigationMode.Preview&&agent.enabled&&agent.isOnNavMesh)
            {
                UserPosition=guide.position;Remaining=Vector3.Distance(guide.position,activeCorners[previewCorner]);
                for(int i=previewCorner+1;i<activeCorners.Length;i++)Remaining+=Vector3.Distance(activeCorners[i-1],activeCorners[i]);
                if(!Arrived && !agent.pathPending && agent.remainingDistance<=.2f)
                {
                    if(Vector3.Distance(guide.position,activeCorners[previewCorner])>.45f){
                        StopPreview();Status="Preview stopped short of the waypoint. Try another route.";return;
                    }
                    if(previewCorner==activeCorners.Length-1){
                        Arrived=true;Remaining=0;agent.isStopped=true;Status="Preview arrived - "+Destination.Label;
                    }else if(!agent.SetDestination(activeCorners[++previewCorner])){
                        StopPreview();Status="Preview could not continue to the next waypoint.";return;
                    }
                }
                if(Arrived)Remaining=0;
                else walkingBody.LookAhead(RouteCoach.Ahead(guide.position,activeCorners,previewCorner,1.45f)-guide.position);
                phase+=Vector3.Distance(previousGuide,guide.position)*6.6f;previousGuide=guide.position;
                stride=Mathf.MoveTowards(stride,Arrived?0:Mathf.Clamp01(agent.velocity.magnitude),Time.deltaTime*5);
                Swing(limbs,Mathf.Sin(phase)*22*stride);
                if(followFloor)SetFloor(Mathf.Clamp(Mathf.FloorToInt((guide.position.y+.2f)/3.3f),0,4));
            }
            mapLine.enabled=ShowRoutes;
            bool arRoute=ShowRoutes&&ARView&&Mode==NavigationMode.Live&&tracking.Alignment.Calibrated&&HasRoute;
            arGuide.gameObject.SetActive(arRoute);arLine.enabled=arRoute;
            if(!arRoute)hadAR=false;
            for(int i=0;i<arrows.Length;i++)arrows[i].gameObject.SetActive(arRoute&&(i+1)*1.5f<Remaining);
            if(arRoute)
            {
                arLine.positionCount=activeCorners.Length;
                for(int i=0;i<activeCorners.Length;i++)arLine.SetPosition(i,tracking.Alignment.SessionPosition(activeCorners[i]+Vector3.up*.08f));
                var p=CampusRouting.Ahead(activeCorners,2);var q=CampusRouting.Ahead(activeCorners,2.5f);
                arGuide.position=tracking.Alignment.SessionPosition(p);
                arBody.LookAhead(Quaternion.Inverse(tracking.Alignment.Rotation)*(CampusRouting.Ahead(activeCorners,3.5f)-p));
                if(!hadAR){lastAR=UserPosition;arPhase=arStride=0;hadAR=true;}
                float step=Vector3.Distance(lastAR,UserPosition);
                if(step<1.5f)arPhase+=step*6.6f;
                lastAR=UserPosition;
                arStride=Mathf.MoveTowards(arStride,Mathf.Clamp01(step/Mathf.Max(.001f,Time.deltaTime)),Time.deltaTime*5);
                Swing(arLimbs,Mathf.Sin(arPhase)*20*arStride);
                var direction=Quaternion.Inverse(tracking.Alignment.Rotation)*(q-p);
                if(direction.sqrMagnitude>.001f)arGuide.rotation=Quaternion.LookRotation(Vector3.ProjectOnPlane(direction,Vector3.up));
                for(int i=0;i<arrows.Length;i++)
                {
                    var point=CampusRouting.Ahead(activeCorners,(i+1)*1.5f);var next=CampusRouting.Ahead(activeCorners,(i+1)*1.5f+.3f);
                    arrows[i].position=tracking.Alignment.SessionPosition(point+Vector3.up*.1f);
                    var tangent=Quaternion.Inverse(tracking.Alignment.Rotation)*(next-point);
                    if(tangent.sqrMagnitude>.001f)arrows[i].rotation=Quaternion.LookRotation(tangent,Vector3.up);
                }
            }
        }
        public void ToggleRoutes(){ShowRoutes=!ShowRoutes;mapLine.enabled=ShowRoutes;}
        public void NextRoute()
        {
            if(options.Count<2){Status="Only one distinct mapped route is available here.";return;}
            bool preview=Mode==NavigationMode.Preview;StopPreview();selectedRoute=(selectedRoute+1)%options.Count;
            if(preview)Preview();else ComputeRoute();
        }
        public void BlockAhead(string reason)
        {
            if(!HasRoute){Status="Select a reachable destination before marking a blockage.";return;}
            if(Arrived){Status="Already at destination.";return;}
            var p=RouteCoach.Ahead(UserPosition,activeCorners,Mode==NavigationMode.Preview?previewCorner:1,Mathf.Min(4,Remaining*.5f));
            SetBlockage(new Bounds(p+Vector3.up*.8f,new Vector3(1.5f,2,1.5f)),reason);
        }
        public void SetBlockage(Bounds bounds,string reason)
        {
            if(!CampusData.Finite(bounds.center)||!CampusData.Finite(bounds.size)||bounds.size.x<=0||bounds.size.y<=0||bounds.size.z<=0)return;
            bounds.Expand(new Vector3(.36f,0,.36f));hazards.Add(bounds);
            bool preview=Mode==NavigationMode.Preview;StopPreview();selectedRoute=0;
            if(preview)Preview();else ComputeRoute();
            Status=reason+" marked manually. "+(HasRoute?"Replanned around blockage.":"No mapped alternate route available.");
        }
        public void ClearBlockages(){bool preview=Mode==NavigationMode.Preview;StopPreview();hazards.Clear();selectedRoute=0;if(preview)Preview();else ComputeRoute();}
        private void OnDestroy(){if(meshInstance.valid)NavMesh.RemoveNavMeshData(meshInstance);if(marker!=null)Destroy(marker.gameObject);if(arrowMesh!=null)Destroy(arrowMesh);}
    }
}

