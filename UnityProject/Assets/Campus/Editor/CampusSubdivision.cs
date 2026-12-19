namespace Campus.Editor { public static class CampusSubdivision { public static void Apply(UnityEngine.Transform building) {
var root=building.gameObject;
var all=root.GetComponentsInChildren<UnityEngine.Renderer>(true);
UnityEngine.Renderer Find(string name){foreach(var r in all)if(r.name==name)return r;throw new System.Exception(name);}
var parent=root.transform.Find("Building B Classroom 1 subdivision");
if(parent==null){parent=new UnityEngine.GameObject("Building B Classroom 1 subdivision").transform;parent.SetParent(root.transform,true);UnityEditor.Undo.RegisterCreatedObjectUndo(parent.gameObject,"Divide Building B Classroom 1");}
var material=Find("OFFICE_Duplicate_F1_EntryPier0").sharedMaterial;
void Wall(string name,UnityEngine.Vector3 p,UnityEngine.Vector3 size){var t=parent.Find(name);var go=t==null?UnityEngine.GameObject.CreatePrimitive(UnityEngine.PrimitiveType.Cube):t.gameObject;go.name=name;go.transform.SetParent(parent,true);go.transform.position=p;go.transform.localScale=size;go.GetComponent<UnityEngine.Renderer>().sharedMaterial=material;}
Wall("Window room partition",new UnityEngine.Vector3(13.15f,1.65f,-4.5f),new UnityEngine.Vector3(.12f,3.3f,5));
Wall("Separate corridor door rooms",new UnityEngine.Vector3(11.9f,1.65f,-4.3f),new UnityEngine.Vector3(2.5f,3.3f,.12f));
foreach(string name in new[]{"MEASURED_Classroom_1_top_wall_5m_length_duplicate_opposite_side","OFFICE_Duplicate_F1_EntryPier0"}){var r=Find(name);UnityEditor.Undo.RecordObject(r.gameObject,"Open reception doorway");r.gameObject.SetActive(false);}
// Replace both overlapping wall spans with a single shared wall and a 1.1 m doorway.
Wall("Reception shared wall left",new UnityEngine.Vector3(12.1f,1.65f,-7.025f),new UnityEngine.Vector3(3.2f,3.3f,.15f));
Wall("Reception shared wall right",new UnityEngine.Vector3(15.525f,1.65f,-7.025f),new UnityEngine.Vector3(1.45f,3.3f,.15f));
Wall("Reception doorway lintel",new UnityEngine.Vector3(14.25f,2.775f,-7.025f),new UnityEngine.Vector3(1.1f,1.05f,.15f));
var doorMaterial=Find("ROOM_Duplicate_F1_C1_D1_Door").sharedMaterial;
Wall("Open door into Reception",new UnityEngine.Vector3(14.8f,1.1f,-7.58f),new UnityEngine.Vector3(.05f,2.2f,1.1f));
parent.Find("Open door into Reception").GetComponent<UnityEngine.Renderer>().sharedMaterial=doorMaterial;

Wall("Reception main entrance end pier",new UnityEngine.Vector3(17.365f,1.65f,-7.025f),new UnityEngine.Vector3(.03f,3.3f,.15f));
Wall("Reception main entrance lintel",new UnityEngine.Vector3(16.8f,2.775f,-7.025f),new UnityEngine.Vector3(1.1f,1.05f,.15f));
Wall("Reception old entrance infill",new UnityEngine.Vector3(9.9f,1.65f,-7.95f),new UnityEngine.Vector3(1.2f,3.3f,.1f));
Wall("Reception main door open",new UnityEngine.Vector3(17.32f,1.1f,-7.60f),new UnityEngine.Vector3(.05f,2.2f,1.1f));
parent.Find("Reception main door open").GetComponent<UnityEngine.Renderer>().sharedMaterial=doorMaterial;
foreach(var t in root.GetComponentsInChildren<UnityEngine.Transform>(true))if(t.name=="OFFICE_Duplicate_F1_CorridorDoor_Hinge")t.gameObject.SetActive(false);
var plate=Find("OfficeNameplate_B-F0-OFFICE");plate.transform.position=new UnityEngine.Vector3(16.8f,2.5f,-6.94f);

Find("MEASURED_interzone_top_after_class2_extended_5m_duplicate_opposite_side").gameObject.SetActive(false);
Wall("Gallery access divider left",new UnityEngine.Vector3(13.45f,1.65f,3),new UnityEngine.Vector3(5.6f,3.3f,.1f));
Wall("Gallery access divider right",new UnityEngine.Vector3(20,1.65f,3),new UnityEngine.Vector3(5.3f,3.3f,.1f));
Wall("Gallery access doorway lintel",new UnityEngine.Vector3(16.8f,2.775f,3),new UnityEngine.Vector3(1.1f,1.05f,.1f));
var asset=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.TextAsset>("Assets/Campus/Data/campus.json");
var data=UnityEngine.JsonUtility.FromJson<Campus.Navigation.CampusData>(asset.text);
foreach(var room in data.rooms)if(room.id=="B-F0-OFFICE"){room.name="Reception";room.position=new UnityEngine.Vector3(9.9f,.055f,-8.88f);}
System.IO.File.WriteAllText("Assets/Campus/Data/campus.json",UnityEngine.JsonUtility.ToJson(data,true));
foreach(var label in root.GetComponentsInChildren<TMPro.TextMeshPro>(true))
{
    if(label.name=="RoomName_B-F0-OFFICE_D1"){label.text="Reception\n<size=65%>Provisional</size>";label.transform.position=new UnityEngine.Vector3(16.8f,2.5f,-6.92f);}
    if(label.name=="RoomName_B-F0-R1_D1")label.text="Classroom 1A\n<size=65%>Provisional</size>";
    if(label.name=="RoomName_B-F0-R1_D2")label.text="Classroom 1B\n<size=65%>Provisional</size>";
    label.ForceMeshUpdate();
}

}}}
