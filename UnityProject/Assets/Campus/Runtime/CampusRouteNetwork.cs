using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Campus.Navigation
{
    // The NavMesh contains all physical passages. This cached graph is data only: no route meshes or renderers.
    public sealed class CampusRouteNetwork
    {
        struct Edge { public int to; public Vector3 portal; public Edge(int t,Vector3 p){to=t;portal=p;} }
        readonly Vector3[] vertices,centres;
        readonly int[] triangles;
        readonly List<Edge>[] links;
        readonly Dictionary<long,float> penalties=new Dictionary<long,float>();
        public int TriangleCount=>centres.Length;

        public CampusRouteNetwork()
        {
            var mesh=NavMesh.CalculateTriangulation();vertices=mesh.vertices;triangles=mesh.indices;
            centres=new Vector3[triangles.Length/3];links=new List<Edge>[centres.Length];
            var weld=new Dictionary<Vector3Int,int>();var ids=new int[vertices.Length];
            for(int i=0;i<vertices.Length;i++)
            {
                var key=Vector3Int.RoundToInt(vertices[i]*1000);
                if(!weld.TryGetValue(key,out int id)){id=weld.Count;weld.Add(key,id);}ids[i]=id;
            }
            var owners=new Dictionary<long,int>();
            for(int t=0;t<centres.Length;t++){links[t]=new List<Edge>();centres[t]=(vertices[triangles[t*3]]+vertices[triangles[t*3+1]]+vertices[triangles[t*3+2]])/3;}
            for(int t=0;t<centres.Length;t++)for(int j=0;j<3;j++)
            {
                int a=triangles[t*3+j],b=triangles[t*3+(j+1)%3];long key=Key(ids[a],ids[b]);
                if(owners.TryGetValue(key,out int other))
                {
                    var p=(vertices[a]+vertices[b])*.5f;links[t].Add(new Edge(other,p));links[other].Add(new Edge(t,p));
                }
                else owners.Add(key,t);
            }
        }

        static long Key(int a,int b)=>((long)Math.Min(a,b)<<32)|(uint)Math.Max(a,b);
        public static bool Blocked(Vector3 a,Vector3 b,IReadOnlyList<Bounds> hazards)
        {
            if(hazards==null)return false;
            foreach(var box in hazards)
            {
                if(box.Contains(a)||box.Contains(b))return true;
                var d=b-a;float length=d.magnitude;
                if(length>0 && box.IntersectRay(new Ray(a,d/length),out float distance)&&distance<=length)return true;
            }
            return false;
        }
        public static bool Clear(Vector3[] points,IReadOnlyList<Bounds> hazards)
        {for(int i=1;i<points.Length;i++)if(Blocked(points[i-1],points[i],hazards))return false;return points.Length>0&&!Blocked(points[0],points[0],hazards);}

        int Locate(Vector3 p)
        {
            for(int t=0;t<centres.Length;t++)
            {
                var a=vertices[triangles[t*3]];var b=vertices[triangles[t*3+1]];var c=vertices[triangles[t*3+2]];
                float den=(b.z-c.z)*(a.x-c.x)+(c.x-b.x)*(a.z-c.z);if(Mathf.Abs(den)<.000001f)continue;
                float u=((b.z-c.z)*(p.x-c.x)+(c.x-b.x)*(p.z-c.z))/den;
                float v=((c.z-a.z)*(p.x-c.x)+(a.x-c.x)*(p.z-c.z))/den;
                float w=1-u-v;
                if(u>=-.001f&&v>=-.001f&&w>=-.001f&&Mathf.Abs(u*a.y+v*b.y+w*c.y-p.y)<.15f)return t;
            }
            return -1;
        }

        public List<Vector3[]> FindRoutes(Vector3 start,Vector3 end,IReadOnlyList<Bounds> hazards,int count=3)
        {
            var result=new List<Vector3[]>();penalties.Clear();
            if(!CampusRouting.TryRoute(start,end,out var direct,out _))return result;
            if(direct.corners.Length==0)return result;
            start=direct.corners[0];end=direct.corners[direct.corners.Length-1];
            if(Clear(direct.corners,hazards))result.Add(direct.corners);
            int from=Locate(start),to=Locate(end);if(from<0||to<0)return result;
            // Seed the alternative search by penalising the shortest route's triangle corridor.
            if(result.Count>0)Penalise(direct.corners);
            for(int attempt=0;attempt<10&&result.Count<count;attempt++)
            {
                var route=Search(from,to,start,end,hazards,out var used);
                if(route==null)break;
                foreach(long key in used){penalties.TryGetValue(key,out float value);penalties[key]=value+30;}
                route=Smooth(route,hazards);
                bool distinct=true;foreach(var existing in result)if(!Different(existing,route)){distinct=false;break;}
                if(distinct&&Clear(route,hazards))result.Add(route);
            }
            result.Sort((a,b)=>CampusRouting.Length(a).CompareTo(CampusRouting.Length(b)));return result;
        }

        void Penalise(Vector3[] route)
        {
            for(int a=0;a<centres.Length;a++)foreach(var edge in links[a])
                for(int i=1;i<route.Length;i++)if(Distance(edge.portal,route[i-1],route[i])<.5f){penalties[Key(a,edge.to)]=30;break;}
        }
        static float Distance(Vector3 p,Vector3 a,Vector3 b)
        {var d=b-a;return Vector3.Distance(p,a+d*Mathf.Clamp01(Vector3.Dot(p-a,d)/Mathf.Max(d.sqrMagnitude,.000001f)));}
        static bool Different(Vector3[] a,Vector3[] b)
        {
            for(float distance=1;distance<CampusRouting.Length(b);distance+=1)
            {
                var p=CampusRouting.Ahead(b,distance);float nearest=float.MaxValue;
                for(int i=1;i<a.Length;i++)nearest=Mathf.Min(nearest,Distance(p,a[i-1],a[i]));
                if(nearest>1)return true;
            }
            return false;
        }
        Vector3[] Smooth(Vector3[] raw,IReadOnlyList<Bounds> hazards)
        {
            var points=new List<Vector3>{raw[0]};int i=0;
            while(i<raw.Length-1)
            {
                int next=i+1;
                for(int j=raw.Length-1;j>i+1;j--)if(!Blocked(raw[i],raw[j],hazards)&&!NavMesh.Raycast(raw[i],raw[j],out _,NavMesh.AllAreas)){next=j;break;}
                points.Add(raw[next]);i=next;
            }
            return points.ToArray();
        }
        Vector3[] Search(int from,int to,Vector3 start,Vector3 end,IReadOnlyList<Bounds> hazards,out List<long> used)
        {
            used=new List<long>();if(Blocked(start,start,hazards)||Blocked(end,end,hazards))return null;
            int n=centres.Length;var cost=new float[n];var previous=new int[n];var portals=new Vector3[n];
            for(int i=0;i<n;i++){cost[i]=float.MaxValue;previous[i]=-1;}
            var queue=new SortedSet<(float score,int serial,int node)>();int serial=0;cost[from]=0;queue.Add((0,serial++,from));
            while(queue.Count>0)
            {
                var item=queue.Min;queue.Remove(item);int a=item.node;if(a==to)break;
                foreach(var e in links[a])
                {
                    var pa=a==from?start:centres[a];var pb=e.to==to?end:centres[e.to];
                    if(Blocked(pa,e.portal,hazards)||Blocked(e.portal,pb,hazards))continue;
                    penalties.TryGetValue(Key(a,e.to),out float penalty);
                    float value=cost[a]+Vector3.Distance(pa,e.portal)+Vector3.Distance(e.portal,pb)+penalty;
                    if(value>=cost[e.to])continue;cost[e.to]=value;previous[e.to]=a;portals[e.to]=e.portal;
                    queue.Add((value+Vector3.Distance(pb,end),serial++,e.to));
                }
            }
            if(from!=to&&previous[to]<0)return null;
            var chain=new List<int>();for(int v=to;v>=0;v=previous[v]){chain.Add(v);if(v==from)break;}chain.Reverse();
            var points=new List<Vector3>{start};
            for(int i=1;i<chain.Count;i++){int a=chain[i-1],b=chain[i];used.Add(Key(a,b));if(i>1)points.Add(centres[a]);points.Add(portals[b]);}
            points.Add(end);
            for(int i=1;i<points.Count;i++)if(NavMesh.Raycast(points[i-1],points[i],out _,NavMesh.AllAreas))return null;
            return points.ToArray();
        }
    }
}
