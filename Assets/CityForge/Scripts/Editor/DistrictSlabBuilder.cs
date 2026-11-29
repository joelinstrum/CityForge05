using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using Object=UnityEngine.Object;

namespace CityForge.V5.Editor
{
    public static class DistrictSlabBuilder
    {
        public static void Build(GameObject root,Terrain terrain)
        {
            const string art="Assets/CityForge/Art/TestDistrict/";
            var previous=root.transform.Find("District earth slab");if(previous)Object.DestroyImmediate(previous.gameObject);
            var vertices=new List<Vector3>();var uv=new List<Vector2>();var tris=new[]{new List<int>(),new List<int>(),new List<int>()};
            var bounds=CityScale.TestDistrictBounds;
            var corners=new[]{new Vector2(bounds.xMin,bounds.yMin),new Vector2(bounds.xMin,bounds.yMax),new Vector2(bounds.xMax,bounds.yMax),new Vector2(bounds.xMax,bounds.yMin)};
            for(int side=0;side<4;side++)for(int i=0;i<512;i++)
            {
                var a=Vector2.Lerp(corners[side],corners[(side+1)%4],i/512f);
                var b=Vector2.Lerp(corners[side],corners[(side+1)%4],(i+1)/512f);
                float ah=terrain.SampleHeight(new Vector3(a.x,0,a.y))+terrain.transform.position.y;
                float bh=terrain.SampleHeight(new Vector3(b.x,0,b.y))+terrain.transform.position.y;
                float[] ay={ah,ah-1.5f,-18,-38},by={bh,bh-1.5f,-18,-38};
                for(int band=0;band<3;band++)
                {
                    int n=vertices.Count;
                    vertices.Add(new Vector3(a.x,ay[band],a.y));vertices.Add(new Vector3(a.x,ay[band+1],a.y));
                    vertices.Add(new Vector3(b.x,by[band+1],b.y));vertices.Add(new Vector3(b.x,by[band],b.y));
                    float u=i*2f/3,v=(i+1)*2f/3;
                    uv.Add(new Vector2(u,ay[band]/3));uv.Add(new Vector2(u,ay[band+1]/3));uv.Add(new Vector2(v,by[band+1]/3));uv.Add(new Vector2(v,by[band]/3));
                    tris[band].AddRange(new[]{n,n+1,n+2,n,n+2,n+3});
                }
            }
            int bottom=vertices.Count;
            foreach(var c in corners){vertices.Add(new Vector3(c.x,-38,c.y));uv.Add(c/3);}
            tris[2].AddRange(new[]{bottom,bottom+2,bottom+1,bottom,bottom+3,bottom+2});
            var mesh=new Mesh{name="1024 metre district earth cutaway"};mesh.SetVertices(vertices);mesh.SetUVs(0,uv);mesh.subMeshCount=3;
            for(int band=0;band<3;band++)mesh.SetTriangles(tris[band],band);
            mesh.RecalculateNormals();mesh.RecalculateBounds();
            string meshPath=art+"DistrictSlab.asset";var stored=AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
            if(stored){EditorUtility.CopySerialized(mesh,stored);Object.DestroyImmediate(mesh);mesh=stored;}else AssetDatabase.CreateAsset(mesh,meshPath);
            var materials=new Material[3];
            var colors=new[]{new Color(.42f,.32f,.21f),new Color(.53f,.39f,.25f),new Color(.32f,.25f,.18f)};
            for(int band=0;band<3;band++)
            {
                string path=art+"EarthStratum"+band+".mat";
                var material=AssetDatabase.LoadAssetAtPath<Material>(path);
                if(!material){material=new Material(Shader.Find("HDRP/Lit"));AssetDatabase.CreateAsset(material,path);}
                material.SetColor("_BaseColor",colors[band]);material.SetFloat("_Smoothness",.12f);
                material.SetTexture("_BaseColorMap",terrain.terrainData.terrainLayers[2].diffuseTexture);
                material.SetTexture("_NormalMap",terrain.terrainData.terrainLayers[2].normalMapTexture);
                HDMaterial.ValidateMaterial(material);EditorUtility.SetDirty(material);materials[band]=material;
            }
            var slab=new GameObject("District earth slab",typeof(MeshFilter),typeof(MeshRenderer));slab.transform.SetParent(root.transform,false);
            slab.GetComponent<MeshFilter>().sharedMesh=mesh;slab.GetComponent<MeshRenderer>().sharedMaterials=materials;
            slab.GetComponent<MeshRenderer>().shadowCastingMode=ShadowCastingMode.On;
            EditorUtility.SetDirty(mesh);
        }
    }
}
