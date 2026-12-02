using System;
using System.Collections.Generic;
using UnityEngine;

public class Model
{
    internal List<Vector3Int> faces = new List<Vector3Int>();
    internal List<Vector3> vertices = new List<Vector3>();
    public List<Vector2> texture_coordinates = new List<Vector2>();
    public List<Vector3Int> texture_index_list = new List<Vector3Int>();
    public List<Vector3> normals = new List<Vector3>();



    public Model()
    {
        addVertices();
        addFaces();
        addTextureCoords();
        addTextureIndex();
        addNormals();
  
    }


    private void addNormals()
    {
        normals.Add(new Vector3(0, 0, -1)); //0
        normals.Add(new Vector3(0, 0, -1)); //1
        normals.Add(new Vector3(0, 0, -1)); //2
        normals.Add(new Vector3(0, 0, -1)); //3
        normals.Add(new Vector3(0, 0, -1)); //4
        normals.Add(new Vector3(0, 0, -1)); //5
        normals.Add(new Vector3(0, 0, -1)); //6
        normals.Add(new Vector3(0, 0, -1)); //7

        normals.Add(new Vector3(0, 0, 1)); //8
        normals.Add(new Vector3(0, 0, 1)); //9
        normals.Add(new Vector3(0, 0, 1)); //10
        normals.Add(new Vector3(0, 0, 1)); //11
        normals.Add(new Vector3(0, 0, 1)); //12
        normals.Add(new Vector3(0, 0, 1)); //13
        normals.Add(new Vector3(0, 0, 1)); //14
        normals.Add(new Vector3(0, 0, 1)); //15

        normals.Add(new Vector3(-1, 0, 0)); //16
        normals.Add(new Vector3(-1, 0, 0)); //17

        normals.Add(new Vector3(1, 0, 0)); //18
        normals.Add(new Vector3(1, 0, 0)); //19

        normals.Add(new Vector3(0, 1, 0)); //20
        normals.Add(new Vector3(0, 1, 0)); //21

        normals.Add(new Vector3(0, -1, 0)); //22
        normals.Add(new Vector3(0, -1, 0)); //23

        normals.Add(new Vector3(1, 1, 0)); //24
        normals.Add(new Vector3(1, 1, 0)); //25

        normals.Add(new Vector3(-1, 1, 0)); //26
        normals.Add(new Vector3(-1, 1, 0)); //27

        normals.Add(new Vector3(1, -1, 0)); //28
        normals.Add(new Vector3(1, -1, 0)); //29

        normals.Add(new Vector3(-1, -1, 0)); //30
        normals.Add(new Vector3(-1, -1, 0)); //31

        normals.Add(new Vector3(-1, 0, 0)); //32
        normals.Add(new Vector3(-1, 0, 0)); //33

        normals.Add(new Vector3(1, 0, 0)); //34
        normals.Add(new Vector3(1, 0, 0)); //35

        normals.Add(new Vector3(-1, 0, 0)); //36
        normals.Add(new Vector3(-1, 0, 0)); //37

        normals.Add(new Vector3(1, 0, 0)); //38
        normals.Add(new Vector3(1, 0, 0)); //39





    }
    private void addTextureIndex()
    {
        texture_index_list.Add(new Vector3Int(4, 0, 12)); //0
        texture_index_list.Add(new Vector3Int(12, 0, 20)); //1
        texture_index_list.Add(new Vector3Int(16, 12, 20)); //2
        texture_index_list.Add(new Vector3Int(8, 12, 9)); //3
        texture_index_list.Add(new Vector3Int(13, 9, 12)); //4
        texture_index_list.Add(new Vector3Int(5, 13, 1)); //5
        texture_index_list.Add(new Vector3Int(13, 21, 1)); //6
        texture_index_list.Add(new Vector3Int(17, 21, 13)); //7

        texture_index_list.Add(new Vector3Int(6, 2, 14)); //8
        texture_index_list.Add(new Vector3Int(14, 2, 22)); //9
        texture_index_list.Add(new Vector3Int(18, 14, 22)); //10
        texture_index_list.Add(new Vector3Int(10, 14, 11)); //11
        texture_index_list.Add(new Vector3Int(15, 11, 14)); //12
        texture_index_list.Add(new Vector3Int(7, 15, 3)); //13
        texture_index_list.Add(new Vector3Int(15, 23, 3)); //14
        texture_index_list.Add(new Vector3Int(19, 23, 15)); //15

        texture_index_list.Add(new Vector3Int(32, 34, 33)); //16
        texture_index_list.Add(new Vector3Int(35, 33, 34)); //17

        texture_index_list.Add(new Vector3Int(32, 34, 33)); //18
        texture_index_list.Add(new Vector3Int(35, 33, 34)); //19

        texture_index_list.Add(new Vector3Int(24, 26, 25)); //20
        texture_index_list.Add(new Vector3Int(27, 25, 26)); //21

        texture_index_list.Add(new Vector3Int(24, 26, 25)); //22
        texture_index_list.Add(new Vector3Int(27, 25, 26)); //23

        texture_index_list.Add(new Vector3Int(28, 30, 29)); //24
        texture_index_list.Add(new Vector3Int(31, 29, 30)); //25

        texture_index_list.Add(new Vector3Int(28, 30, 29)); //26
        texture_index_list.Add(new Vector3Int(31, 29, 30)); //27

        texture_index_list.Add(new Vector3Int(28, 30, 29)); //28
        texture_index_list.Add(new Vector3Int(31, 29, 30)); //29

        texture_index_list.Add(new Vector3Int(28, 30, 29)); //30
        texture_index_list.Add(new Vector3Int(31, 29, 30)); //31

        texture_index_list.Add(new Vector3Int(28, 30, 29)); //32
        texture_index_list.Add(new Vector3Int(31, 29, 30)); //33

        texture_index_list.Add(new Vector3Int(28, 30, 29)); //34
        texture_index_list.Add(new Vector3Int(31, 29, 30)); //35

        texture_index_list.Add(new Vector3Int(28, 30, 29)); //36
        texture_index_list.Add(new Vector3Int(31, 29, 30)); //37

        texture_index_list.Add(new Vector3Int(28, 30, 29)); //38
        texture_index_list.Add(new Vector3Int(31, 29, 30)); //39
    }

    private void addTextureCoords()
    {
        texture_coordinates.Add(new Vector2(118 , 101)); //0
        texture_coordinates.Add(new Vector2(268 , 101)); //1
        texture_coordinates.Add(new Vector2(353 , 101)); //2
        texture_coordinates.Add(new Vector2(503 , 101)); //3
        texture_coordinates.Add(new Vector2(148 , 133)); //4
        texture_coordinates.Add(new Vector2(238 , 133)); //5
        texture_coordinates.Add(new Vector2(383, 133)); //6
        texture_coordinates.Add(new Vector2(473, 133)); //7
        texture_coordinates.Add(new Vector2(148, 165)); //8
        texture_coordinates.Add(new Vector2(238, 165)); //9
        texture_coordinates.Add(new Vector2(383 , 165)); //10
        texture_coordinates.Add(new Vector2(473 , 165)); //11
        texture_coordinates.Add(new Vector2(148, 197)); //12
        texture_coordinates.Add(new Vector2(238, 197)); //13
        texture_coordinates.Add(new Vector2(383, 197)); //14
        texture_coordinates.Add(new Vector2(473, 197)); //15
        texture_coordinates.Add(new Vector2(148, 229)); //16
        texture_coordinates.Add(new Vector2(238, 229)); //17
        texture_coordinates.Add(new Vector2(383, 229)); //18
        texture_coordinates.Add(new Vector2(473, 229)); //19
        texture_coordinates.Add(new Vector2(118, 261)); //20
        texture_coordinates.Add(new Vector2(268, 261)); //21
        texture_coordinates.Add(new Vector2(353, 261)); //22
        texture_coordinates.Add(new Vector2(503, 261)); //23

        
        texture_coordinates.Add(new Vector2(150 , 300)); //24
        texture_coordinates.Add(new Vector2(239 , 300)); //25
        texture_coordinates.Add(new Vector2(150 , 324)); //26
        texture_coordinates.Add(new Vector2(239 , 324)); //27

        texture_coordinates.Add(new Vector2(120 , 349)); //28
        texture_coordinates.Add(new Vector2(148 , 349)); //29
        texture_coordinates.Add(new Vector2(120 , 372)); //30
        texture_coordinates.Add(new Vector2(148 , 372)); //31

        texture_coordinates.Add(new Vector2(563, 100)); //32
        texture_coordinates.Add(new Vector2(616, 100)); //33
        texture_coordinates.Add(new Vector2(563, 259)); //34
        texture_coordinates.Add(new Vector2(616, 259)); //35

        texture_coordinates = normaliseTextureVerts(1024f);

    }

    private List<Vector2> normaliseTextureVerts(float r)
    {
        List<Vector2> hold = new List<Vector2>(); 
        foreach (Vector2 v in texture_coordinates)
        {
            hold.Add(new Vector2(v.x / r,1- v.y / r));
        }

        return hold;
    }

    private void addVertices()
    {
        ///Front Verts
        vertices.Add(new Vector3(-2.5f, 2.5f, -1f)); //0
        vertices.Add(new Vector3(2.5f, 2.5f, -1f)); //1
        vertices.Add(new Vector3(-1.5f, 1.5f, -1f)); //2
        vertices.Add(new Vector3(1.5f, 1.5f, -1f)); //3
        vertices.Add(new Vector3(-1.5f, 0.5f, -1f)); //4
        vertices.Add(new Vector3(1.5f, 0.5f, -1f)); //5
        vertices.Add(new Vector3(-1.5f, -0.5f, -1f)); //6
        vertices.Add(new Vector3(1.5f, -0.5f, -1f)); //7
        vertices.Add(new Vector3(-1.5f, -1.5f, -1f)); //8
        vertices.Add(new Vector3(1.5f, -1.5f, -1f)); //9
        vertices.Add(new Vector3(-2.5f, -2.5f, -1f)); //10
        vertices.Add(new Vector3(2.5f, -2.5f, -1f)); //11

        ///Back Verts
        vertices.Add(new Vector3(-2.5f, 2.5f, 1f)); //12
        vertices.Add(new Vector3(2.5f, 2.5f, 1f)); //13
        vertices.Add(new Vector3(-1.5f, 1.5f, 1f)); //14
        vertices.Add(new Vector3(1.5f, 1.5f, 1f)); //15
        vertices.Add(new Vector3(-1.5f, 0.5f, 1f)); //16
        vertices.Add(new Vector3(1.5f, 0.5f, 1f)); //17
        vertices.Add(new Vector3(-1.5f, -0.5f, 1f)); //18
        vertices.Add(new Vector3(1.5f, -0.5f, 1f)); //19
        vertices.Add(new Vector3(-1.5f, -1.5f, 1f)); //20
        vertices.Add(new Vector3(1.5f, -1.5f, 1f)); //21
        vertices.Add(new Vector3(-2.5f, -2.5f, 1f)); //22
        vertices.Add(new Vector3(2.5f, -2.5f, 1f)); //23


    }

    private void addFaces()
    {
        ///Front Faces
        faces.Add(new Vector3Int(2, 0, 6)); //0
        faces.Add(new Vector3Int(6, 0, 10)); //1
        faces.Add(new Vector3Int(8, 6, 10)); //2
        faces.Add(new Vector3Int(4, 6, 5)); //3
        faces.Add(new Vector3Int(7, 5, 6)); //4
        faces.Add(new Vector3Int(3, 7, 1)); //5
        faces.Add(new Vector3Int(7, 11, 1)); //6
        faces.Add(new Vector3Int(9, 11, 7)); //7

        ///Back Faces
        faces.Add(new Vector3Int(15, 13, 19)); //8
        faces.Add(new Vector3Int(19, 13, 23)); //9
        faces.Add(new Vector3Int(21, 19, 23)); //10
        faces.Add(new Vector3Int(17, 19, 16)); //11
        faces.Add(new Vector3Int(18, 16, 19)); //12
        faces.Add(new Vector3Int(14, 18,12)); //13
        faces.Add(new Vector3Int(18, 22, 12)); //14
        faces.Add(new Vector3Int(20, 22, 18)); //15

        
        ///Left Side Faces
        faces.Add(new Vector3Int(12, 22, 0)); //16
        faces.Add(new Vector3Int(10, 0, 22)); //17

        ///Right Side Faces
        faces.Add(new Vector3Int(1, 11, 13)); //18
        faces.Add(new Vector3Int(23, 13, 11)); //19

        ///Top Faces
        faces.Add(new Vector3Int(16, 4, 17)); //20
        faces.Add(new Vector3Int(5, 17, 4)); //21

        ///Bottom Faces
        faces.Add(new Vector3Int(6, 18, 7)); //22
        faces.Add(new Vector3Int(19, 7, 18)); //23

        ///Top Left Slant Faces
        faces.Add(new Vector3Int(0, 2, 12)); //24
        faces.Add(new Vector3Int(14, 12, 2)); //25

        ///Top Right Slant Faces
        faces.Add(new Vector3Int(13, 15, 1)); //26
        faces.Add(new Vector3Int(3, 1, 15)); //27

        ///Bottom Left Slant Faces
        faces.Add(new Vector3Int(8, 10, 20)); //28
        faces.Add(new Vector3Int(22, 20, 10)); //29

        ///Bottom Right Slant Faces
        faces.Add(new Vector3Int(21, 23, 9)); //30
        faces.Add(new Vector3Int(11, 9, 23)); //31

        ///Top Right Inside Side Faces
        faces.Add(new Vector3Int(15, 17, 3)); //32
        faces.Add(new Vector3Int(5, 3, 17)); //33

        ///Top Left Inside Sides Faces
        faces.Add(new Vector3Int(2, 4, 14)); //34
        faces.Add(new Vector3Int(16, 14, 4)); //35

        ///Bottom Right Inside Sides Faces
        faces.Add(new Vector3Int(19, 21, 7)); //36
        faces.Add(new Vector3Int(9, 7, 21)); //37

        ///Bottom Left Inside Sides Faces
        faces.Add(new Vector3Int(6, 8, 18)); //38
        faces.Add(new Vector3Int(20, 18, 8)); //39
        
    }

    public GameObject CreateUnityGameObject()
    {
        Mesh mesh = new Mesh();
        GameObject newGO = new GameObject();

        MeshFilter mesh_filter = newGO.AddComponent<MeshFilter>();
        MeshRenderer mesh_renderer = newGO.AddComponent<MeshRenderer>();

        List<Vector3> coords = new List<Vector3>();
        List<int> dummy_indices = new List<int>();
        List<Vector2> text_coords = new List<Vector2>();
        List<Vector3> normalz = new List<Vector3>();

        for (int i = 0; i < faces.Count; i++)
        {
            Vector3 normal_for_face = normals[i];

            normal_for_face = new Vector3(normal_for_face.x, normal_for_face.y, -normal_for_face.z);

            coords.Add(vertices[faces[i].x]); dummy_indices.Add(i * 3); text_coords.Add(texture_coordinates[texture_index_list[i].x]); normalz.Add(normal_for_face);

            coords.Add(vertices[faces[i].y]); dummy_indices.Add(i * 3 + 2); text_coords.Add(texture_coordinates[texture_index_list[i].y]); normalz.Add(normal_for_face);

            coords.Add(vertices[faces[i].z]); dummy_indices.Add(i * 3 + 1); text_coords.Add(texture_coordinates[texture_index_list[i].z]); normalz.Add(normal_for_face);
        }

        mesh.vertices = coords.ToArray();
        mesh.triangles = dummy_indices.ToArray();
        mesh.uv = text_coords.ToArray();
        mesh.normals = normalz.ToArray();
        mesh_filter.mesh = mesh;

        return newGO;
    }
}
