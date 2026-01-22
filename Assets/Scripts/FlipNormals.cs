using System.Linq;
using UnityEngine;

public class FlipNormals : MonoBehaviour
{


    // Update is called once per frame
    void Start()
    {

        Mesh mesh = GetComponent<MeshFilter>().mesh;
        mesh.triangles = mesh.triangles.Reverse().ToArray();

    }
}
