using Microsoft.Unity.VisualStudio.Editor;
using NUnit;
using System;
using System.Collections.Generic;
using Unity.VectorGraphics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;



public class GrapchicsPipeline : MonoBehaviour
{
    Texture2D screen;


    Dictionary<int, RangeX> scanlines;

    public GameObject screenGo;
    public Texture2D texture_file;
    float spin;
    Vector2 a_t;
    Vector2 b_t;
    Vector2 c_t;

    Vector2 a2;
    Vector2 b2;
    Vector2 c2;

    Vector2 A;
    Vector2 B;

    Vector2 A_t;
    Vector2 B_t;

    int x_p;
    int y_p;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        screen = new Texture2D(1024, 1024);

        
        Model myModel = new Model();
       // myModel.CreateUnityGameObject();

        List<Vector4> verts = Homage(myModel.vertices);

        print("Verts");
        Display(verts);

        ///First Rotation
        ///Rotation by 39 degrees about (21, -2, -2).normalised
        ///

        Vector3 axis = (new Vector3(21, -2, -2).normalized);

        Matrix4x4 rotationMatrix = Matrix4x4.TRS(Vector3.zero, Quaternion.AngleAxis(39, axis), Vector3.one);
        print("Rotation Matrix");
        Display(rotationMatrix);

        List<Vector4> imageAfterRotation = MatrixTransform(rotationMatrix, verts);
        print("After Rotation");
        Display(imageAfterRotation);


        ///2nd Transformation Scale by (3, 5, 4)
        ///

        Matrix4x4 scaleMatrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(3, 5, 4));
        print("Scale Matrix");
        Display(scaleMatrix);

        List<Vector4> imageAfterScale = MatrixTransform(scaleMatrix, imageAfterRotation);
        print("After Scale");
        Display(imageAfterScale);

        ///3rd Transformation Translation by (4, 3, -1)

        Matrix4x4 translationMatrix = Matrix4x4.TRS(new Vector3(4, 3, -1), Quaternion.identity, Vector3.one);
        print("Translation Matrix");
        Display(translationMatrix);


        List<Vector4> imageAfterTranslation = MatrixTransform(translationMatrix, imageAfterScale);
        print("After Translate");
        Display(imageAfterTranslation);


        Matrix4x4 singleMatrixOfTransformations = translationMatrix * scaleMatrix * rotationMatrix;
        print("Single Matrix");
         Display(singleMatrixOfTransformations);

        List<Vector4> imageAfterSingleMatrix = MatrixTransform(singleMatrixOfTransformations, verts);
        print("After Single");
         Display(imageAfterSingleMatrix);

        Vector3 camPosition = new Vector3(23, 1, 48);
        Vector3 camLookAt = new Vector3(-2, 3, 4);
        Vector3 camUp = new Vector3(-1, -2, 21).normalized;
        print("Look at");

        Matrix4x4 lookAtMatrix = Matrix4x4.LookAt(camPosition, camLookAt, camUp);
        Display(lookAtMatrix);

        print("After Look at");
        List<Vector4> imageAfterLookAtMatrix = MatrixTransform(lookAtMatrix, imageAfterTranslation);
        Display(imageAfterLookAtMatrix);

        ///Projection
        Matrix4x4 perspectiveMatrix = Matrix4x4.Perspective(100, 1, 1, 1000);
        print("Perspective Matrix");
        Display(perspectiveMatrix);

        List<Vector4> imageAfterPerspective = MatrixTransform(perspectiveMatrix, imageAfterLookAtMatrix);
        print("Image After Perspective");
        Display(imageAfterPerspective);

        Matrix4x4 everythingMatrix = perspectiveMatrix * lookAtMatrix * singleMatrixOfTransformations;
        print("Everything Matrix");
        Display(everythingMatrix);

        List<Vector4> imageAfterEverything = MatrixTransform(everythingMatrix, verts);
        print("Image After Everything");
        Display(imageAfterEverything);

        print("VERTS DIVIDED#############################");
        Display(VertsDividedByZ(imageAfterEverything));




        Draw(bresh(new Vector2Int(0,0), new Vector2Int(512,512)));
        screenGo.GetComponent<Renderer>().material.mainTexture = screen;
        screen.Apply();

    }

    private void Draw(List<Vector2Int> vector2Ints)
    {
        foreach (Vector2Int v in vector2Ints)
        {
            screen.SetPixel(v.x, v.y, Color.red);

            if (scanlines.TryGetValue(v.y, out RangeX instance) && instance != null)
            {
                instance.AddPoint(v.x);
            }
            else
            {
                RangeX scanl = new RangeX();
                scanlines[v.y] = scanl;
                scanl.AddPoint(v.x);
            }
          
        }
    }

    private List<Vector4> Homage(List<Vector3> vertices)
    {
        List<Vector4> result = new List<Vector4>();

        foreach(Vector3 v in vertices)
        {
            result.Add(new Vector4(v.x, v.y, v.z, 1f));
        }

        return result;
    }

    private List<Vector4> MatrixTransform(Matrix4x4 matrix, List<Vector4> verts)
    {
        List<Vector4> hold = new List<Vector4>();
        foreach (Vector4 v in verts)
        {
            hold.Add(matrix * v);
        }

        return hold;
    }

    private void Display(Matrix4x4 matrix)
    {
        for( int i=0; i<4; i++)
        {
            print(matrix.GetRow(i));
        }
    }

    void Display(List<Vector4> verts)
    {
        foreach (Vector4 v in verts)
        {
            print(v);
        }
    }

    private List<Vector4> VertsDividedByZ(List<Vector4> verts)
    {
        List<Vector4> vertsDivided = new List<Vector4>();
        foreach (Vector4 v in verts)
        {
             vertsDivided.Add(new Vector3(v.x / v.z, v.y / v.z, v.z));
        }

        return vertsDivided;
    }

    private Vector2 Project(Vector3 v)
    {

        return new Vector2(v.x / v.z, v.y / v.z);


    }

    public List<Vector2Int> bresh(Vector2Int s, Vector2Int e)
    {
        List<Vector2Int> output = new List<Vector2Int>();
        int dx = e.x - s.x;

        if (dx < 0)
        {
            return bresh(e, s);
        }

        int dy = e.y - s.y;

        if (dy < 0)
        {
            return NegY(bresh(NegY(s), NegY(e)));
        }

        if(dy > dx)
        {
            return SwapXY(bresh(SwapXY(s), SwapXY(e)));
        }

        int D = dy - dx;

        int N = 2 * D;

        int P = 2 * dy;

        int P0 = P - dx;

        output.Add(new Vector2Int(s.x, s.y));
        while (s.x != e.x)
        {
            s.x++;

            if(P0 < 0)
            {
                P0 += P; 
            }

            else
            {
                s.y++;
                P0 += N;
            }

            output.Add(new Vector2Int(s.x, s.y));
        }

        return output;
    }
    public bool LineClip(ref Vector2 start, ref Vector2 end)
    {
        OutCode O_Start = new OutCode(start);
        OutCode O_End = new OutCode(end);
        OutCode inViewPort = new OutCode();

        if (O_Start + O_End == inViewPort)
        {
            return true;
        }

        if (O_Start * O_End != inViewPort)
        {
            return false;
        }

        if (O_Start == inViewPort)
        {
            return LineClip(ref end, ref start);
        }

        Vector2 intersection = Intersect(ref start, ref end);

        if (float.IsNaN(intersection.x) || float.IsNaN(intersection.y))
        {
            float m = (end.y - start.y) / (end.x - start.x);

            if (O_Start.up == true)
            {
                intersection = new Vector2(start.x + (1f / m) * (1f - start.y), 1f);
            }

            if (O_Start.down == true)
            {
                intersection = new Vector2(start.x + (1f / m) * (-1f - start.y), -1f);
            }

            if (O_Start.left == true)
            {
                intersection = new Vector2(-1f, start.y + (m * (-1f - start.x)));

            }

            if (O_Start.right == true)
            {
                intersection = new Vector2(1f, start.y + (m * (1f - start.x)));
            }
        }
        start = intersection;
        return LineClip(ref start, ref end);
    }

    public static Vector2 Intersect(ref Vector2 start, ref Vector2 end)
    {
        OutCode O_Start = new OutCode(start);
        OutCode O_End = new OutCode(end);

        if (start.x == end.x)
        {
            if (O_Start.displayOutcode() == "1000")
            {
                return new Vector2(start.x, 1);
            }

            else if (O_End.displayOutcode() == "1000")
            {
                return new Vector2(start.x, 1);
            }

            if (O_Start.displayOutcode() == "0100")
            {
                return new Vector2(start.x, -1);
            }

            else if (O_End.displayOutcode() == "0100")
            {
                return new Vector2(start.x, -1);
            }
        }

        if (start.y == end.y)
        {
            if (O_Start.displayOutcode() == "0010")
            {
                return new Vector2(-1, start.y);
            }

            else if (O_End.displayOutcode() == "0010")
            {
                return new Vector2(-1, start.y);
            }

            if (O_Start.displayOutcode() == "0001")
            {
                return new Vector2(1, start.y);
            }

            else if (O_End.displayOutcode() == "0001")
            {
                return new Vector2(1, start.y);
            }
        }
        return new Vector2(float.NaN, float.NaN);
    }
    public List<Vector2Int> SwapXY(List<Vector2Int> vector2Ints)
    {
        List<Vector2Int> swappedList = new List<Vector2Int>();

        foreach (var v in vector2Ints)
        {
            swappedList.Add(SwapXY(v));
        }

        return swappedList;
    }

    public Vector2Int SwapXY(Vector2Int v)
    {
        return new Vector2Int(v.y, v.x);
    }


    public List<Vector2Int> NegY(List<Vector2Int> vector2Ints)
    {
        List<Vector2Int> negativeList = new List<Vector2Int>();

        foreach (var v in vector2Ints)
        {
            negativeList.Add(NegY(v));
        }

        return negativeList;
    }

    public Vector2Int NegY(Vector2Int v)
    {
        return new Vector2Int(v.x, -v.y);
    }



    // Update is called once per frame
    void Update()
    {
        Destroy(screen);
        screen = new Texture2D(1024, 1024);

        Model myModel = new Model();
       // myModel.CreateUnityGameObject();

        List<Vector4> verts = Homage(myModel.vertices);

        
        spin++;
        Matrix4x4 translate = Matrix4x4.TRS(new Vector3(0, 3, 4), Quaternion.identity, Vector3.one);

        Matrix4x4 world = Matrix4x4.TRS(new Vector3(0, 0, 0), Quaternion.AngleAxis(spin, (new Vector3(0, 0, 1)).normalized), Vector3.one) * translate;

        Matrix4x4 view = Matrix4x4.LookAt(Vector3.zero, new Vector3(0, 3, 4), Vector3.up);

        Matrix4x4 proj = Matrix4x4.Perspective(90, 1, 1, 1000);


        Matrix4x4 supermatrix = proj * view * world;

        List<Vector4> pts = MatrixTransform(supermatrix, verts);

        List<Vector4> projpts = VertsDividedByZ(pts);

        List<Vector2Int> pixelPts = convertTo2D(projpts);





        for (int i = 0; i < myModel.faces.Count; i++)
        {
            Vector3Int face = myModel.faces[i];
            Vector3Int texture = myModel.texture_index_list[i];

            a_t = myModel.texture_coordinates[texture.x];
            b_t = myModel.texture_coordinates[texture.y];
            c_t = myModel.texture_coordinates[texture.z];

            Vector3 a = pts[face.x];
            Vector3 b = pts[face.y];
            Vector3 c = pts[face.z];

            a2 = pixelize(Project(a));
            b2 = pixelize(Project(b));
            c2 = pixelize(Project(c));

            A = b2 - a2;
            B = c2 - a2;

            A_t = b_t - a_t;
            B_t = c_t - a_t;

            if (Vector3.Cross(b2 - a2, c2 - b2).z > 0)
            {
                scanlines = new Dictionary<int, RangeX>();

                Vector2 start1 = new Vector2(projpts[face.x].x, projpts[face.x].y);
                Vector2 end1 = new Vector2(projpts[face.y].x, projpts[face.y].y);

                Vector2 start2 = new Vector2(projpts[face.y].x, projpts[face.y].y);
                Vector2 end2 = new Vector2(projpts[face.z].x, projpts[face.z].y);

                Vector2 start3 = new Vector2(projpts[face.z].x, projpts[face.z].y);
                Vector2 end3 = new Vector2(projpts[face.x].x, projpts[face.x].y);

                clipProcess(ref start1, ref end1);
                clipProcess(ref start2, ref end2);
                clipProcess(ref start3, ref end3);

                foreach (KeyValuePair<int, RangeX> entry in scanlines)
                {
                    int y = entry.Key;
                    RangeX span = entry.Value;
                    int endX = span.end == -1 ? span.start : span.end;

                    for (int px = span.start; px <= endX; px++)
                    {
                        float dx = px - a2.x;
                        float dy = y - a2.y;

                        float r = (dx * B.y - dy * B.x) / (A.x * B.y - A.y * B.x);
                        float s = (A.x * dy - dx * A.y) / (A.x * B.y - A.y * B.x);

                        Vector2 texture_point = a_t + r * A_t + s * B_t;
                        texture_point *= texture_file.width;
                        Color color = texture_file.GetPixel((int)texture_point.x, (int)texture_point.y);
                        screen.SetPixel(px, y, color);
                    }
                }
            }
        }
        screenGo.GetComponent<Renderer>().material.mainTexture = screen;
        screen.Apply();

    }

    private List<Vector2Int> convertTo2D(List<Vector4> projpts)
    {
      List<Vector2Int> hold = new List<Vector2Int>();

        foreach (Vector4 p in projpts) 

            hold.Add(new Vector2Int( Mathf.RoundToInt((p.x - 1)*1023/2) , Mathf.RoundToInt((p.y-1) * 1023/2)));

         return hold;
    }

    private Vector2Int pixelize(Vector2 start)
    {
        return new Vector2Int((int)Math.Round((start.x + 1)*1023 / 2, 0), (int)Math.Round((start.y + 1) * 1023 / 2));
    }

    private void OnDestroy()
    {
        if(screen != null)
        {
            Destroy(screen);
        }
    }

    private void clipProcess(ref Vector2 start, ref Vector2 end)
    {
        if (LineClip(ref start, ref end))
        {
            Vector2Int s_p = pixelize(start);
            Vector2Int e_p = pixelize(end);

            Draw(bresh(s_p, e_p));
        }

    }

}
