using System.Collections.Generic;
using UnityEngine;

// A clothed, rounded character built around the existing animated joint transforms.
public sealed class CampusManAppearance : MonoBehaviour
{
    private bool built;
    private readonly List<Transform> ankles = new List<Transform>();
    private readonly List<Transform> legs = new List<Transform>();
    private readonly List<Object> ownedAssets = new List<Object>();
    private readonly List<Transform> knees = new List<Transform>();
    private readonly List<Transform> elbows = new List<Transform>();

    public void Build()
    {
        if (built) return;
        built = true;
        var shirt = Material("Teal cotton shirt", new Color(0.08f, 0.38f, 0.4f));
        var jeans = Material("Charcoal trousers", new Color(0.13f, 0.17f, 0.23f));
        var skin = Material("Warm skin", new Color(0.55f, 0.32f, 0.20f));
        var hair = Material("Dark hair", new Color(0.045f, 0.03f, 0.025f));
        var shoes = Material("Leather sneakers", new Color(0.055f, 0.06f, 0.07f));
        var white = Material("Eyes and sneaker soles", new Color(0.85f, 0.86f, 0.83f));
        var detail = Material("Shirt buttons", new Color(0.5f, 0.63f, 0.6f));
        foreach (Transform part in transform)
        {
            var renderer = part.GetComponent<Renderer>();
            if (renderer != null) renderer.enabled = false;
        }
        var body = transform.Find("ANIM_Companion_body");
        Shape("Tailored shirt", body, Vector3.zero,
            new[] { -0.32f, -0.25f, 0.02f, 0.22f, 0.29f, 0.32f },
            new[] { 0.14f, 0.15f, 0.18f, 0.235f, 0.19f, 0.09f },
            new[] { 0.105f, 0.115f, 0.13f, 0.125f, 0.105f, 0.075f }, shirt);
        Ellipsoid("Trouser hips", body, new Vector3(0,-0.34f,0), new Vector3(0.31f,0.2f,0.22f), jeans);
        Ellipsoid("Neck", body, new Vector3(0,0.355f,0), new Vector3(0.13f,0.18f,0.13f), skin);
        for (int i=0;i<4;i++)
            Ellipsoid("Button "+i, body, new Vector3(0,0.2f-i*0.11f,0.13f), Vector3.one*0.014f, detail);
        for (int s=-1;s<=1;s+=2)
            Ellipsoid("Collar", body, new Vector3(s*0.065f,0.285f,0.09f), new Vector3(0.09f,0.09f,0.035f), shirt);

        var head = transform.Find("ANIM_Companion_head");
        Shape("Face and jaw", head, Vector3.zero,
            new[] {-0.19f,-0.14f,-0.02f,0.12f,0.20f},
            new[] {0.055f,0.095f,0.125f,0.13f,0.075f},
            new[] {0.065f,0.095f,0.11f,0.11f,0.065f},skin);
        Ellipsoid("Hair",head,new Vector3(0,0.14f,-0.018f),new Vector3(0.27f,0.17f,0.24f),hair);
        Ellipsoid("Nose",head,new Vector3(0,-0.005f,0.12f),new Vector3(0.042f,0.07f,0.06f),skin);
        Ellipsoid("Mouth",head,new Vector3(0,-0.105f,0.095f),new Vector3(0.065f,0.012f,0.015f),hair);
        for(int s=-1;s<=1;s+=2)
        {
            Ellipsoid("Ear",head,new Vector3(s*0.13f,-0.015f,0),new Vector3(0.04f,0.085f,0.048f),skin);
            Ellipsoid("Eye",head,new Vector3(s*0.049f,0.044f,0.101f),new Vector3(0.043f,0.025f,0.022f),white);
            Ellipsoid("Pupil",head,new Vector3(s*0.049f,0.044f,0.113f),new Vector3(0.016f,0.018f,0.008f),hair);
            Ellipsoid("Eyebrow",head,new Vector3(s*0.049f,0.075f,0.1f),new Vector3(0.054f,0.012f,0.018f),hair);
        }
        foreach(var side in new[]{"L","R"})
        {
            var arm=transform.Find("ANIM_Companion_arm_"+side);
            Shape("Shirt sleeve",arm,Vector3.zero,new[]{0.06f,0.25f,0.32f},new[]{0.07f,0.08f,0.045f},new[]{0.07f,0.08f,0.045f},shirt);
            var elbow=new GameObject("Elbow").transform;
            elbow.SetParent(arm,false); elbow.localPosition=new Vector3(0,0.03f,0);
            elbows.Add(elbow);
            Ellipsoid("Elbow joint",elbow,Vector3.zero,Vector3.one*0.105f,skin);
            Shape("Forearm",elbow,Vector3.zero,new[]{-0.25f,-0.15f,0.015f},new[]{0.035f,0.046f,0.053f},new[]{0.035f,0.046f,0.053f},skin);
            Ellipsoid("Hand",elbow,new Vector3(0,-0.28f,0),new Vector3(0.08f,0.115f,0.055f),skin);
            Ellipsoid("Thumb",elbow,new Vector3(0.045f,-0.265f,0.01f),new Vector3(0.032f,0.065f,0.035f),skin);
            var leg=transform.Find("ANIM_Companion_leg_"+side);
            var knee=new GameObject("Knee").transform;
            knee.SetParent(leg,false);knee.localPosition=new Vector3(0,0.015f,0);
            knees.Add(knee);
            Shape("Trousers", leg, Vector3.zero,
                new[] { -.275f, -.135f, -.035f, .015f, .075f, .18f, .34f },
                new[] { .05f, .06f, .068f, .069f, .074f, .085f, .09f },
                new[] { .05f, .06f, .066f, .067f, .071f, .08f, .085f },
                jeans, knee);
            var ankle = new GameObject("Ankle").transform;
            ankle.SetParent(knee, false);
            ankle.localPosition = Vector3.down * .29f;
            ankles.Add(ankle);
            legs.Add(leg);
            Ellipsoid("Shoe",ankle,new Vector3(0,-0.01f,0.035f),new Vector3(0.135f,0.105f,0.24f),shoes);
            Ellipsoid("Sole",ankle,new Vector3(0,-0.048f,0.035f),new Vector3(0.14f,0.03f,0.245f),white);
        }
    }

    public void ApplyJointPose(float phase, float blend)
    {
        for (int i = 0; i < knees.Count; i++)
        {
            float step = phase + i * Mathf.PI;
            // Flex through the swing phase and extend before the next contact.
            float swingLift = Mathf.Max(0f, Mathf.Cos(step - .35f));
            float kneePitch = 36f * swingLift * swingLift * blend;
            knees[i].localRotation = Quaternion.Euler(kneePitch, 0f, 0f);
            float legPitch = Mathf.DeltaAngle(0f, legs[i].localEulerAngles.x);
            float anklePitch = -(legPitch + kneePitch) * Mathf.Lerp(.9f, .5f, swingLift);
            ankles[i].localRotation = Quaternion.Euler(anklePitch, 0f, 0f);

            float elbowPitch = -10f - (1f - Mathf.Sin(step)) * 5f * blend;
            elbows[i].localRotation = Quaternion.Euler(elbowPitch, 0f, 0f);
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

    private static float ProfileSlope(float[] heights, float[] radii, int index)
    {
        if (index == 0 || index == heights.Length - 1) return 0f;
        float before = (radii[index] - radii[index - 1]) / (heights[index] - heights[index - 1]);
        float after = (radii[index + 1] - radii[index]) / (heights[index + 1] - heights[index]);
        return before * after > 0f ? 2f * before * after / (before + after) : 0f;
    }

    private static float ProfileRadius(float[] heights, float[] radii, int segment, float t)
    {
        float span = heights[segment + 1] - heights[segment];
        float remaining = 1f - t;
        return remaining * remaining * ((1f + 2f * t) * radii[segment]
                   + t * span * ProfileSlope(heights, radii, segment))
             + t * t * ((3f - 2f * t) * radii[segment + 1]
                   - remaining * span * ProfileSlope(heights, radii, segment + 1));
    }

    private void Shape(string name, Transform parent, Vector3 position, float[] heights,
        float[] widths, float[] depths, Material material, Transform bend = null)
    {
        const int sides = 32;
        const int subdivisions = 4;
        int ringCount = (heights.Length - 1) * subdivisions + 1;
        var vertices = new List<Vector3>(ringCount * sides + 2);
        var triangles = new List<int>(ringCount * sides * 6);
        for (int ring = 0; ring < ringCount; ring++)
        {
            int segment = Mathf.Min(ring / subdivisions, heights.Length - 2);
            float t = (ring - segment * subdivisions) / (float)subdivisions;
            float height = Mathf.Lerp(heights[segment], heights[segment + 1], t);
            float width = ProfileRadius(heights, widths, segment, t);
            float depth = ProfileRadius(heights, depths, segment, t);
            for (int side = 0; side < sides; side++)
            {
                float angle = side * (2f * Mathf.PI / sides);
                vertices.Add(new Vector3(Mathf.Cos(angle) * width, height, Mathf.Sin(angle) * depth));
            }
        }
        for (int ring = 0; ring < ringCount - 1; ring++)
            for (int side = 0; side < sides; side++)
            {
                int a = ring * sides + side;
                int b = ring * sides + (side + 1) % sides;
                triangles.AddRange(new[] { a, a + sides, b, b, a + sides, b + sides });
            }
        for (int end = 0; end < 2; end++)
        {
            int ring = end == 0 ? 0 : ringCount - 1;
            int center = vertices.Count;
            vertices.Add(Vector3.up * heights[end == 0 ? 0 : heights.Length - 1]);
            for (int side = 0; side < sides; side++)
            {
                int a = ring * sides + side;
                int b = ring * sides + (side + 1) % sides;
                triangles.AddRange(end == 0 ? new[] { center, a, b } : new[] { center, b, a });
            }
        }
        var mesh = new Mesh { name = name };
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        ownedAssets.Add(mesh);

        var visual = new GameObject(name);
        visual.transform.SetParent(parent, false);
        visual.transform.localPosition = position;
        if (bend == null)
        {
            visual.AddComponent<MeshFilter>().sharedMesh = mesh;
            visual.AddComponent<MeshRenderer>().sharedMaterial = material;
            return;
        }

        var weights = new BoneWeight[vertices.Count];
        for (int i = 0; i < weights.Length; i++)
        {
            float lower = 1f - Mathf.SmoothStep(0f, 1f,
                Mathf.InverseLerp(bend.localPosition.y - .09f, bend.localPosition.y + .09f, vertices[i].y));
            weights[i] = new BoneWeight { boneIndex0 = 0, weight0 = 1f - lower, boneIndex1 = 1, weight1 = lower };
        }
        mesh.bindposes = new[]
        {
            parent.worldToLocalMatrix * visual.transform.localToWorldMatrix,
            bend.worldToLocalMatrix * visual.transform.localToWorldMatrix
        };
        mesh.boneWeights = weights;
        var renderer = visual.AddComponent<SkinnedMeshRenderer>();
        renderer.rootBone = parent;
        renderer.bones = new[] { parent, bend };
        renderer.sharedMesh = mesh;
        renderer.sharedMaterial = material;
        var bounds = mesh.bounds;
        bounds.Expand(.5f);
        renderer.localBounds = bounds;
    }

    private void OnDestroy()
    {
        foreach(var asset in ownedAssets) if(asset!=null) Destroy(asset);
    }
}
