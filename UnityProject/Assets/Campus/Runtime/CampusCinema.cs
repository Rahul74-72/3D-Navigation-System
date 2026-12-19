#if UNITY_EDITOR
using UnityEngine;
using UnityEditor.Media;
using System.IO;
using System.Linq;
using System.Collections;
using Campus.Navigation;
public static class CampusCinema {
 static readonly string dir=Path.GetFullPath("Shots06")+Path.DirectorySeparatorChar;
 static string label;
 static void Log(string s){File.AppendAllText(dir+label+".txt",s+"\n");}
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Begin(){
 var a=Object.FindAnyObjectByType<CampusApp>();
 if(a && File.Exists(dir+"record.flag")){
 label="CampusJourney4K"; if(File.Exists(dir+label+".mp4"))return;
 File.WriteAllText(dir+label+".txt","Play mode\n");a.StartCoroutine(Film(a));
 }
 }
 static IEnumerator Film(CampusApp app){
 const int w=3840,h=2160;
 bool test=label.StartsWith("test");
 var end=new WaitForEndOfFrame();
 yield return new WaitForSecondsRealtime(2);
 var sun=Object.FindAnyObjectByType<CampusDaylight>();sun.useLiveTime=false;sun.previewHourIST=15.45f;sun.SendMessage("Refresh");
 RenderSettings.fog=true;RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogDensity=.0075f;
 RenderSettings.fogColor=new Color(.84f,.79f,.69f);
 var camera=new GameObject("UHD Camera").AddComponent<Camera>();camera.CopyFrom(app.mapCamera);
 camera.enabled=true;camera.orthographic=false;camera.nearClipPlane=.05f;camera.farClipPlane=350;
 camera.clearFlags=CameraClearFlags.Skybox;camera.rect=new Rect(0,0,1,1);
 camera.allowDynamicResolution=false;
 var rt=new RenderTexture(w,h,24,RenderTextureFormat.ARGBHalf);
 var target=new RenderTexture(w,h,0,RenderTextureFormat.ARGB32);
 camera.targetTexture=rt;camera.aspect=16f/9;
 var grade=new Material(Shader.Find("Hidden/Campus06/Grade"));
 var tex=new Texture2D(w,h,TextureFormat.RGBA32,false);
 var room=app.Data.rooms.First(r=>r.name=="Medical Room");
 app.SelectStart(System.Array.FindIndex(app.Data.checkpoints,c=>c.id=="gate-a"));
 app.SelectRoom(room);app.SetFollowView(true);
 Log("Room groups "+Object.FindObjectsByType<MeshRenderer>().Count(x=>x.name=="Room fittings")+" camera "+camera.pixelWidth+" x "+camera.pixelHeight);
 var t=camera.transform;
 t.position=new Vector3(-7,12,-40);t.LookAt(new Vector3(4,4,1));
 yield return new WaitForSecondsRealtime(3);
 MediaEncoder enc=null;
 int frame=0;
 try {
 if(!test)enc=new MediaEncoder(dir+label+".mp4",new VideoTrackAttributes{width=w,height=h,frameRate=new MediaRational(24),includeAlpha=false,bitRateMode=UnityEditor.VideoBitrateMode.Medium});
 Application.runInBackground=true;Time.captureDeltaTime=1f/24;
 int[] frames={61,70,87,60,48,56,44,46,65};
 float[] distances={99,66,59,47,28,6,0,0,0};
 for(int shot=0;shot<frames.Length;shot++){
 if(shot==1){app.Preview();Log(app.Status+" "+app.Remaining);}
 if(shot>=1&&shot<=6){
 camera.enabled=false;Time.timeScale=6;
 int ticks=0;
 while(!app.Arrived && app.Remaining>distances[shot] && ticks++<350)yield return null;
 camera.enabled=true;Time.timeScale=1;
 }
 if(shot==6){
 Log("Destination "+app.Status+" "+app.UserPosition);
 if(app.ShowRoutes)app.ToggleRoutes();app.enabled=false;app.Person.gameObject.SetActive(false);
 }
 if(shot==8){sun.previewHourIST=16.2f;sun.SendMessage("Refresh");}
 var start=app.Person.position;
 Log("Shot "+shot+" "+start+" frame "+frame);
 int count=frames[shot];
 for(int i=0;i<count;i++){
 float f=(float)i/(count-1),k=f*f*(3-2*f);
 var g=app.Person.position;
 Vector3 eye,aim;
 camera.fieldOfView=48;
 switch(shot){
 case 0: eye=Vector3.Lerp(new Vector3(-15,20,-44),new Vector3(-4,14,-37),f);aim=new Vector3(4,4,1+f*5);camera.fieldOfView=43;break;
 case 1: eye=g+new Vector3(-2.54f,1.48f,-1.03f-f*.23f);aim=g+new Vector3(.5f,.93f,.11f);camera.fieldOfView=42;break;
 case 2: eye=Vector3.Lerp(new Vector3(5.5f,1.92f,-14.75f),new Vector3(4.65f,1.58f,-14.55f),f);aim=g+Vector3.up*1.05f;camera.fieldOfView=32;break;
 case 3: eye=Vector3.Lerp(new Vector3(3.68f,1.35f,-6.7f),new Vector3(3.68f,1.65f,-1.6f),f);aim=new Vector3(3.7f,3.25f,11);camera.fieldOfView=58;break;
 case 4: eye=new Vector3(-2.45f,1.48f,g.z-2.58f);aim=new Vector3(-2.48f,1.06f,g.z+.48f);camera.fieldOfView=52;break;
 case 5: eye=new Vector3(-2.75f,1.51f,g.z-2.57f);aim=new Vector3(-2.75f,1.13f,g.z+.66f);camera.fieldOfView=52;break;
 case 6: eye=new Vector3(-2.78f+.17f*f,1.38f,34.78f+.82f*f);aim=new Vector3(-2.77f,1.09f,38.4f);camera.fieldOfView=52;break;
 case 7: eye=new Vector3(13.64f+.21f*f,1.49f,34.82f+f);aim=new Vector3(13.65f,1.12f,38.6f);camera.fieldOfView=55;break;
 default: eye=Vector3.Lerp(new Vector3(5,17,-29),new Vector3(22,32,-46),f);aim=new Vector3(3.7f,4,7);camera.fieldOfView=48;break;
 }
 t.SetPositionAndRotation(eye,Quaternion.LookRotation(aim-eye));
 yield return null;
 bool sample=i==0||i==count/2||i==count-1;
 if(test&&!sample)continue;
 Graphics.Blit(rt,target,grade);
 var old=RenderTexture.active;RenderTexture.active=target;
 tex.ReadPixels(new Rect(0,0,w,h),0,0,false);tex.Apply(false);RenderTexture.active=old;
 if(sample)File.WriteAllBytes(dir+label+"_"+shot+"_"+i+".jpg",tex.EncodeToJPG(87));
 if(enc!=null&&!enc.AddFrame(tex))throw new System.Exception("Encoder rejected frame");
 frame++;
 }
 }
 } finally {
 Time.captureDeltaTime=0;Time.timeScale=1;
 if(enc!=null)enc.Dispose();camera.targetTexture=null;camera.enabled=false;
 rt.Release();target.Release();Object.Destroy(tex);Object.Destroy(grade);
 }
 Log("Complete "+frame);
 }
}
#endif




