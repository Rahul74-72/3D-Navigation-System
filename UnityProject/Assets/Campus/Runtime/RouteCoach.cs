using System;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Campus.Navigation
{
    public static class RouteCoach
    {
        public static string Query(string raw)
        {
            string s=Regex.Replace((raw??"").Trim().TrimEnd('?','!','.'),@"\s+"," ");
            const RegexOptions opt=RegexOptions.IgnoreCase|RegexOptions.CultureInvariant;
            s=Regex.Replace(s,@"^(?:please )?(?:take me to|navigate to|go to|find|where is|directions to|how do i get to|mujhe) (?:the )?","",opt);
            s=Regex.Replace(s,@" (?:kahan hai|kaha hai|kidhar hai|le chalo|jana hai|ka rasta|please)$","",opt).Trim();
            switch(s.ToLowerInvariant()){
                case "first aid":case "clinic":case "infirmary":case "medical":return "Medical Room";
                case "toilet":case "restroom":case "bathroom":return "Washroom";
                case "girls washroom":case "ladies toilet":return "Female Washroom";
                case "boys washroom":case "mens toilet":return "Male Washroom";
                case "cafeteria":case "food":case "khana":return "Canteen";
                case "computer room":case "pc lab":return "Computer Lab";
                case "books":case "kitab":return "Library";
            }
            return Regex.Replace(s,@"^(?:room|class|classroom)\s*(\d+)$","Classroom $1",opt);
        }
        public static string Cue(Vector3 here,Vector3[] path,int next)
        {
            if(path==null || next<1 || next>=path.Length)return "";
            double walked=0,dx=0,dz=0;
            var prev=here;
            for(int i=next;i<path.Length;i++){
                var pt=path[i];
                double x=pt.x-prev.x,y=pt.y-prev.y,z=pt.z-prev.z;
                double flat=Math.Sqrt(x*x+z*z),len=Math.Sqrt(flat*flat+y*y);
                prev=pt;
                if(len<.025)continue;
                string action=null;
                if(Math.Abs(y)>.085 && Math.Abs(y)>.18*flat)
                    action=y>0?"Continue up":"Continue down";
                else if(flat>.12 && (dx!=0||dz!=0)){
                    double angle=Math.Atan2(dz*x-dx*z,dx*x+dz*z)*180/Math.PI;
                    if(Math.Abs(angle)>151)action="Turn around";
                    else if(Math.Abs(angle)>32)action=angle>0?"Turn right":"Turn left";
                }
                if(action!=null)return walked<.9?action:action+" in "+Math.Ceiling(walked)+" m";
                if(flat>.12){dx=x;dz=z;}
                walked+=len;
            }
            return walked<1?"Destination ahead":"Continue for "+Math.Ceiling(walked)+" m";
        }

        public static Vector3 Ahead(Vector3 here,Vector3[] path,int next,float metres)
        {
            if(path==null||next<1||metres<=0)return here;
            for(int i=next;i<path.Length;i++){
                var p=path[i];
                float x=p.x-here.x,y=p.y-here.y,z=p.z-here.z;
                float len=(float)Math.Sqrt(x*x+y*y+z*z);
                if(len>=metres && len>0){
                    float t=metres/len;
                    here.x+=t*x;here.y+=t*y;here.z+=t*z;
                    return here;
                }
                metres-=len;here=p;
            }
            return here;
        }
    }
}
