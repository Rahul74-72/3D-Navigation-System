using UnityEngine;
using System;
using UnityEngine.Rendering;

[RequireComponent(typeof(Light))]
[DefaultExecutionOrder(-800)]
public sealed class CampusDaylight : MonoBehaviour
{
    public bool furnishWings=true;
    public bool previewEntranceStreet=true;
    void Awake(){CampusDetails.Build(furnishWings,previewEntranceStreet);Grove.Plant();}
    [Tooltip("Approximate Neemrana location. Calibrate against survey before studying shadows.")]
    [Range(-89,89)] public float latitude=27.99f;
    [Range(-180,180)] public float longitude=76.39f;
    [Range(-180,180)] public float northYaw=-45f;
    public bool useLiveTime=true;
    [Range(0,24)] public float previewHourIST=9;
    Light lamp;

    // Approximate solar direction in east, up, north coordinates.
    public static double[] Direction(DateTime utc, double lat, double lon) {
        double t=utc.TimeOfDay.TotalHours;
        double g=2*Math.PI/(DateTime.IsLeapYear(utc.Year)?366:365)*(utc.DayOfYear-1+(t-12)/24);
        double dt=229.18*(.000075+.001868*Math.Cos(g)-.032077*Math.Sin(g)-.014615*Math.Cos(2*g)-.040849*Math.Sin(2*g));
        double dec=.006918-.399912*Math.Cos(g)+.070257*Math.Sin(g)-.006758*Math.Cos(2*g)+.000907*Math.Sin(2*g)-.002697*Math.Cos(3*g)+.00148*Math.Sin(3*g);
        double h=(t*15+lon+dt/4-180)*Math.PI/180;
        double p=lat*Math.PI/180;
        double x=Math.Cos(dec)*Math.Cos(h);
        return new[]{-Math.Cos(dec)*Math.Sin(h), Math.Sin(p)*Math.Sin(dec)+Math.Cos(p)*x,
                      Math.Cos(p)*Math.Sin(dec)-Math.Sin(p)*x};
    }
    System.Collections.IEnumerator Start(){yield return null;yield return null;FitSigns();}
    void FitSigns(){
        foreach(var r in UnityEngine.Object.FindObjectsByType<MeshRenderer>()){
            var tr=r.transform;
            if(!r.name.StartsWith("RoomName_")||tr.parent==null)continue;
            var plate=tr.parent.Find("Nameplate");
            if(!plate || Mathf.Abs(plate.position.z-34.455f)>.15f)continue;
            var b=r.bounds;
            if(b.size.x<.001f)continue;
            tr.localScale*=Mathf.Min(1.19f/b.size.x,.215f/Mathf.Max(.01f,b.size.y));
            tr.position=plate.position-Vector3.forward*.056f;
        }
    }
    void OnEnable() {
        lamp=GetComponent<Light>();
        RenderSettings.sun=lamp;
        RenderSettings.ambientMode=AmbientMode.Trilight;
        InvokeRepeating(nameof(Refresh),0,1);
    }
    void OnDisable(){CancelInvoke();}
    void Refresh() {
        DateTime now=DateTime.UtcNow;
        if(!useLiveTime)now=now.AddHours(5.5).Date.AddHours(previewHourIST-5.5);
        var d=Direction(now,latitude,longitude);
        var sun=Quaternion.Euler(0,northYaw,0)*new Vector3((float)d[0],(float)d[1],(float)d[2]);
        float day=Mathf.SmoothStep(0,1,Mathf.InverseLerp(-.12f,.22f,sun.y));
        float noon=Mathf.InverseLerp(0,.55f,sun.y);
        transform.rotation=Quaternion.LookRotation(sun.y>0?-sun:new Vector3(.3f,-.7f,.45f));
        lamp.shadows=sun.y>.04f?LightShadows.Soft:LightShadows.None;
        lamp.shadowStrength=.88f;
        lamp.shadowBias=.18f;
        lamp.shadowNormalBias=.25f;
        lamp.shadowNearPlane=.15f;
        Shader.SetGlobalFloat("_CampusNight",1-day);
        lamp.color=sun.y>0?Color.Lerp(new Color(1,.62f,.35f),new Color(1,.96f,.89f),noon):new Color(.49f,.65f,1);
        lamp.intensity=sun.y>0?Mathf.Lerp(.10f,1.65f,Mathf.Sqrt(noon)):.1f;
        RenderSettings.ambientSkyColor=Color.Lerp(new Color(.22f,.29f,.45f),new Color(.68f,.78f,.92f),day);
        RenderSettings.ambientEquatorColor=Color.Lerp(new Color(.2f,.23f,.33f),new Color(.56f,.58f,.64f),day);
        RenderSettings.ambientGroundColor=Color.Lerp(new Color(.15f,.16f,.22f),new Color(.52f,.46f,.39f),day);
    }
}


