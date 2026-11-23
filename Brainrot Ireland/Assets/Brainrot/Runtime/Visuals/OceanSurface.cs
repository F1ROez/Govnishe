using System.Collections.Generic;
using UnityEngine;
namespace Brainrot
{
    /// <summary>One immutable ocean mesh: dense at the shore, sparse beyond the visible swell.
    /// All animation runs in the vertex shader; no CPU deformation, colliders or reflection camera.</summary>
    public static class OceanSurface
    {
        public static Mesh BuildMesh()
        {
            const int segments=256;
            var rings=new List<float>(96);
            for(float r=18;r<=96;r+=1.5f)rings.Add(r);
            for(float r=102;r<=240;r+=6)rings.Add(r);
            for(float r=264;r<=480;r+=24)rings.Add(r);
            rings.Add(640);rings.Add(960);rings.Add(1600);rings.Add(2400);
            var vertices=new Vector3[rings.Count*segments];
            var triangles=new int[(rings.Count-1)*segments*6];
            for(int row=0;row<rings.Count;row++)for(int i=0;i<segments;i++){
                float angle=i*Mathf.PI*2/segments;int index=row*segments+i;
                vertices[index]=new Vector3(Mathf.Cos(angle)*rings[row],0,Mathf.Sin(angle)*rings[row]);
                if(row==rings.Count-1)continue;
                int next=row*segments+(i+1)%segments,outer=index+segments,k=index*6;
                triangles[k]=index;triangles[k+1]=next;triangles[k+2]=outer;
                triangles[k+3]=next;triangles[k+4]=next+segments;triangles[k+5]=outer;
            }
            // Includes the largest configurable displacement, so crest tips cannot be culled.
            return new Mesh{name="Ocean — adaptive radial swell grid",vertices=vertices,triangles=triangles,
                bounds=new Bounds(Vector3.zero,new Vector3(4800,12,4800))};
        }
    }
}
