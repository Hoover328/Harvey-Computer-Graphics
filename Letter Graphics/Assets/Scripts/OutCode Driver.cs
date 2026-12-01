using JetBrains.Annotations;
using NUnit.Framework.Internal;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class OutCodeDriver : MonoBehaviour
{
    public GrapchicsPipeline gp;

    private void Start()
    {
        Vector2 point1 = new Vector2(0f, -2f);
        Vector2 point2 = new Vector2(0f, 2f);

        Vector2 point3 = new Vector2(-2f, -2f);
        Vector2 point4 = new Vector2(2f, 2f);

        Vector2 point5 = new Vector2(-0.5f, -0.5f);
        Vector2 point6 = new Vector2(0.5f, 0.5f);

        Vector2 point7 = new Vector2(-2f, 2f);
        Vector2 point8 = new Vector2(-1.5f, 2.5f);

        Vector2 point9 = new Vector2(0.5f, -2f);
        Vector2 point10 = new Vector2(0.5f, 2f);

        Vector2Int point11 = new Vector2Int(20, 15);
        Vector2Int point12 = new Vector2Int(30, 8);


        OutCode outCode1 = new OutCode(new Vector2(0f, -2f));   // "0100" (down)
        OutCode outCode2 = new OutCode(new Vector2(0f, 2f));    // "1000" (up)

        OutCode outCode3 = new OutCode(new Vector2(-2f, -2f)); // "0110" (down, left)
        OutCode outCode4 = new OutCode(new Vector2(2f, 2f));    // "1001" (up, right)

        OutCode outCode5 = new OutCode(new Vector2(-0.5f, -0.5f)); // "0000" (inside)
        OutCode outCode6 = new OutCode(new Vector2(0.5f, 0.5f));  // "0000" (inside)

        OutCode outCode7 = new OutCode(new Vector2(-2f, 2f));   // "1010" (up, left)
        OutCode outCode8 = new OutCode(new Vector2(-1.5f, 2.5f)); // "1010" (up, left)

        OutCode outCode9 = new OutCode(new Vector2(0.5f, -2f));  // "0100" (down)
        OutCode outCode10 = new OutCode(new Vector2(0.5f, 2f));  // "1000" (up)

        OutCode outCode11 = new OutCode(new Vector2(-2f, 0.5f)); // "0010" (left)
        OutCode outCode12 = new OutCode(new Vector2(2f, 0.5f));  // "0001" (right)

        string test = outCode1.displayOutcode();
        string test2 = outCode2.displayOutcode();

        OutCode or = outCode1 + outCode2;
        string test3 = or.displayOutcode();

        OutCode and = outCode1 * outCode2;
        string test4 = and.displayOutcode();

        bool isEqual = outCode1 == outCode2;
        string test5 = isEqual.ToString();


        List<Vector2Int> output = new List<Vector2Int>();
        output = gp.bresh(point11, point12);




        print("OUTCODE TESTS################################");
        print(test);
        print(test2);
        print(test3);
        print(test4);
        print(test5);
        print("LINECLIPPING TESTS################################");

        print("BRESHNAMM################################");

        foreach (Vector2Int point in output)
        {
            Debug.Log(point);
        }


    }
}
