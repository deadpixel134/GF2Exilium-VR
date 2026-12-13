#if GF2VR_TOUCH_PRIVATE && GF2VR_DIRTY_CONTACT
using System;
using UnityEngine;

namespace GF2.Private
{
    internal static class ContactPatchMath
    {
        private static void Accumulate(ref Matrix4x4 output, Matrix4x4 matrix, float weight)
        {
            for (int row=0;row<3;++row) for (int column=0;column<4;++column)
                output[row,column]+=matrix[row,column]*weight;
        }

        private static Matrix4x4 Blend(Matrix4x4[] matrices, BoneWeight weight)
        {
            Matrix4x4 result=new Matrix4x4();
            if (weight.weight0>0) Accumulate(ref result,matrices[weight.boneIndex0],weight.weight0);
            if (weight.weight1>0) Accumulate(ref result,matrices[weight.boneIndex1],weight.weight1);
            if (weight.weight2>0) Accumulate(ref result,matrices[weight.boneIndex2],weight.weight2);
            if (weight.weight3>0) Accumulate(ref result,matrices[weight.boneIndex3],weight.weight3);
            // SkinPoint uses affine point multiplication without homogeneous
            // division, even when imported weights have small rounding error.
            result[3,3]=1;
            return result;
        }

        private static bool InvertStable(Matrix4x4 matrix, out Matrix4x4 inverse)
        {
            inverse=new Matrix4x4();
            float determinant=matrix.determinant;
            if (!ContactMotion.Finite(determinant) || determinant==0) return false;
            inverse=matrix.inverse;
            float matrixNorm=0, inverseNorm=0;
            for (int row=0;row<3;++row) {
                float sum=0, inverseSum=0;
                for (int column=0;column<4;++column) {
                    if (!ContactMotion.Finite(matrix[row,column]) || !ContactMotion.Finite(inverse[row,column])) return false;
                    if (column<3) { sum+=Math.Abs(matrix[row,column]); inverseSum+=Math.Abs(inverse[row,column]); }
                }
                matrixNorm=Math.Max(matrixNorm,sum); inverseNorm=Math.Max(inverseNorm,inverseSum);
            }
            return ContactMotion.Finite(matrixNorm*inverseNorm) && matrixNorm*inverseNorm<=10000;
        }

        internal static bool InverseSkin(Matrix4x4[] matrices, BoneWeight weight, out Matrix4x4 inverse)
        { return InvertStable(Blend(matrices,weight),out inverse); }

        // Rigid parts of a face can contain thousands of copies of one weight.
        // A pass lives only while the matrix array is unchanged. Mixed weights
        // always go through the complete conditioned inverse.
        internal struct InversePass
        {
            internal readonly Matrix4x4[] Matrices;
            private int bone;
            private float amount;
            private Matrix4x4 cached;

            internal InversePass(Matrix4x4[] matrices)
            {
                Matrices=matrices;
                bone=-1; amount=0; cached=new Matrix4x4();
            }

            internal bool Get(BoneWeight weight, out Matrix4x4 inverse)
            {
                bool rigid=weight.weight0>0 && weight.weight1==0 && weight.weight2==0 && weight.weight3==0;
                if (rigid && weight.boneIndex0==bone && weight.weight0==amount) { inverse=cached; return true; }
                if (!InverseSkin(Matrices,weight,out inverse)) return false;
                if (rigid) { bone=weight.boneIndex0; amount=weight.weight0; cached=inverse; }
                return true;
            }
        }

        // Invert the complete weighted skin transform, not each bone separately.
        // This reconstructs rest geometry from a readable current BakeMesh even
        // when the original mesh has discarded its CPU vertex/index buffers.
        internal static bool RecoverRest(Matrix4x4[] matrices, Matrix4x4[] normalMatrices, BoneWeight weight,
            Vector3 worldPoint, Vector3 worldNormal, out Vector3 point, out Vector3 normal, out float error)
        {
            var points=new InversePass(matrices);
            var normals=new InversePass(normalMatrices);
            Matrix4x4 inverse;
            return RecoverRest(ref points,ref normals,weight,worldPoint,worldNormal,out point,out normal,out error,out inverse);
        }

        internal static bool RecoverRest(ref InversePass points, ref InversePass normals, BoneWeight weight,
            Vector3 worldPoint, Vector3 worldNormal, out Vector3 point, out Vector3 normal, out float error, out Matrix4x4 inversePoint)
        {
            point=normal=Vector3.zero; error=0;
            inversePoint=new Matrix4x4();
            Matrix4x4 inverseNormal;
            if (!ContactMotion.Finite(worldPoint) || !ContactMotion.Finite(worldNormal) || worldNormal.sqrMagnitude==0 ||
                !points.Get(weight,out inversePoint) || !normals.Get(weight,out inverseNormal)) return false;
            point=inversePoint.MultiplyPoint3x4(worldPoint);
            normal=inverseNormal.MultiplyVector(worldNormal);
            if (!ContactMotion.Finite(point) || !ContactMotion.Finite(normal) || normal.sqrMagnitude==0) return false;
            error=(SkinPoint(points.Matrices,weight,point)-worldPoint).magnitude;
            return ContactMotion.Finite(error);
        }

        // Closest point and the triangle edges containing it. Bit 1 is AB,
        // bit 2 is BC, bit 4 is CA. Interior points have no edge bits.
        internal static Vector3 Closest(Vector3 p, Vector3 a, Vector3 b, Vector3 c, out int edges)
        {
            // Keep the Voronoi tests in the same order while avoiding repeated
            // Vector3 subtraction and dot-product calls on the game's runtime.
            float abx=b.x-a.x, aby=b.y-a.y, abz=b.z-a.z;
            float acx=c.x-a.x, acy=c.y-a.y, acz=c.z-a.z;
            float x=p.x-a.x, y=p.y-a.y, z=p.z-a.z;
            float d1=abx*x+aby*y+abz*z, d2=acx*x+acy*y+acz*z;
            if (d1<=0 && d2<=0) { edges=5; return a; }
            x=p.x-b.x; y=p.y-b.y; z=p.z-b.z;
            float d3=abx*x+aby*y+abz*z, d4=acx*x+acy*y+acz*z;
            if (d3>=0 && d4<=d3) { edges=3; return b; }
            float vc=d1*d4-d3*d2;
            if (vc<=0 && d1>=0 && d3<=0) { edges=1; return a+new Vector3(abx,aby,abz)*(d1/(d1-d3)); }
            x=p.x-c.x; y=p.y-c.y; z=p.z-c.z;
            float d5=abx*x+aby*y+abz*z, d6=acx*x+acy*y+acz*z;
            if (d6>=0 && d5<=d6) { edges=6; return c; }
            float vb=d5*d2-d1*d6;
            if (vb<=0 && d2>=0 && d6<=0) { edges=4; return a+new Vector3(acx,acy,acz)*(d2/(d2-d6)); }
            float va=d3*d6-d5*d4;
            if (va<=0 && d4-d3>=0 && d5-d6>=0) {
                edges=2; return b+(c-b)*((d4-d3)/((d4-d3)+(d5-d6)));
            }
            float divisor=va+vb+vc;
            edges=0;
            return a+new Vector3(abx,aby,abz)*(vb/divisor)+new Vector3(acx,acy,acz)*(vc/divisor);
        }

        // Close each finite surface triangle toward the unmodified tissue core.
        // Membership is independent of mesh seams, winding and which surface
        // layer happens to contain the nearest point.
        private static bool Contains(Vector3 a, Vector3 b, Vector3 c, Vector3 hand, Vector3 core)
        {
            // Same barycentric test and tolerance. Stop on the first failed coordinate.
            float ax=a.x-core.x, ay=a.y-core.y, az=a.z-core.z;
            float bx=b.x-core.x, by=b.y-core.y, bz=b.z-core.z;
            float cx=c.x-core.x, cy=c.y-core.y, cz=c.z-core.z;
            float x=by*cz-bz*cy, y=bz*cx-bx*cz, z=bx*cy-by*cx;
            float volume=ax*x+ay*y+az*z;
            if (volume==0 || !ContactMotion.Finite(volume)) return false;
            float hx=hand.x-core.x, hy=hand.y-core.y, hz=hand.z-core.z;
            const float tolerance=1e-6f;
            float first=(hx*x+hy*y+hz*z)/volume;
            if (!(first>=-tolerance)) return false;
            float second=(ax*(hy*cz-hz*cy)+ay*(hz*cx-hx*cz)+az*(hx*cy-hy*cx))/volume;
            if (!(second>=-tolerance)) return false;
            float third=(ax*(by*hz-bz*hy)+ay*(bz*hx-bx*hz)+az*(bx*hy-by*hx))/volume;
            if (!(third>=-tolerance && first+second+third<=1+tolerance)) return false;
            double scale=(double)(ax*ax+ay*ay+az*az)*(bx*bx+by*by+bz*bz)*(cx*cx+cy*cy+cz*cz);
            return (double)volume*volume>scale*1e-12;
        }

        internal static bool Sample(Vector3[] vertices, Vector3[] normals, int[] triangles,
            Vector3 core, Vector3 minimum, Vector3 maximum, Vector3 hand, float handRadius,
            out Vector3 point, out Vector3 normal, out float penetration)
        {
            return Sample(vertices,normals,triangles,triangles.Length,core,minimum,maximum,hand,handRadius,out point,out normal,out penetration);
        }

        internal static bool Sample(Vector3[] vertices, Vector3[] normals, int[] triangles, int indexCount,
            Vector3 core, Vector3 minimum, Vector3 maximum, Vector3 hand, float handRadius,
            out Vector3 point, out Vector3 normal, out float penetration)
        {
            return SampleVolume(vertices,normals,triangles,indexCount,core,core,false,minimum,maximum,hand,handRadius,out point,out normal,out penetration,null);
        }

        internal static bool SampleDeferred(Vector3[] vertices, Func<int,Vector3> lookup, int[] triangles,
            Vector3 core, Vector3 minimum, Vector3 maximum, Vector3 hand, float handRadius,
            out Vector3 point, out Vector3 normal, out float penetration)
        {
            return SampleVolume(vertices,null,triangles,triangles.Length,core,core,false,minimum,maximum,hand,handRadius,out point,out normal,out penetration,lookup);
        }

        internal static bool SampleSegment(Vector3[] vertices, Vector3[] normals, int[] triangles, int indexCount,
            Vector3 start, Vector3 end, Vector3 minimum, Vector3 maximum, Vector3 hand, float handRadius,
            out Vector3 point, out Vector3 normal, out float penetration)
        {
            return SampleVolume(vertices,normals,triangles,indexCount,start,end,true,minimum,maximum,hand,handRadius,out point,out normal,out penetration,null);
        }

        private static bool SampleVolume(Vector3[] vertices, Vector3[] normals, int[] triangles, int indexCount,
            Vector3 core, Vector3 end, bool segment, Vector3 minimum, Vector3 maximum, Vector3 hand, float handRadius,
            out Vector3 point, out Vector3 normal, out float penetration, Func<int,Vector3> lookup)
        {
            int best=-1;
            point=normal=Vector3.zero; penetration=0;
            if (!ContactMotion.Finite(hand) || !ContactMotion.Finite(core) || (segment && !ContactMotion.Finite(end)) || !ContactMotion.Finite(handRadius) || handRadius<0 ||
                hand.x<minimum.x-handRadius || hand.y<minimum.y-handRadius || hand.z<minimum.z-handRadius ||
                hand.x>maximum.x+handRadius || hand.y>maximum.y+handRadius || hand.z>maximum.z+handRadius) return false;
            float nearest=Single.PositiveInfinity;
            Vector3 lower=new Vector3(Single.NegativeInfinity,Single.NegativeInfinity,Single.NegativeInfinity);
            Vector3 upper=new Vector3(Single.PositiveInfinity,Single.PositiveInfinity,Single.PositiveInfinity);
            // Conservative slack for rounding at triangle boundaries, scaled
            // by the bounds of this patch. Ambiguous cases keep the full test.
            float slack=1e-5f*(1+minimum.magnitude+maximum.magnitude);
            // A non-segment volume is bounded by its three corners and
            // the core. Pad well beyond the 1e-6 barycentric tolerance.
            float pad=slack*16;
            Vector3 margin=new Vector3(pad,pad,pad), lo=hand-margin, hi=hand+margin;
            bool inside=false;
            for (int i=0;i<indexCount;i+=3) {
                int ia=triangles[i], ib=triangles[i+1], ic=triangles[i+2];
                Vector3 a=vertices[ia], b=vertices[ib], c=vertices[ic];
                bool contains=false;
                if (!inside) {
                    bool separated=!segment && (
                        (core.x<lo.x && a.x<lo.x && b.x<lo.x && c.x<lo.x) ||
                        (core.x>hi.x && a.x>hi.x && b.x>hi.x && c.x>hi.x) ||
                        (core.y<lo.y && a.y<lo.y && b.y<lo.y && c.y<lo.y) ||
                        (core.y>hi.y && a.y>hi.y && b.y>hi.y && c.y>hi.y) ||
                        (core.z<lo.z && a.z<lo.z && b.z<lo.z && c.z<lo.z) ||
                        (core.z>hi.z && a.z>hi.z && b.z>hi.z && c.z>hi.z));
                    if (!separated) contains=Contains(a,b,c,hand,core);
                }
                // The convex hull of a surface triangle and a finite bone
                // segment is the union of these five tetrahedra. It retains
                // deep contact along the thigh axis without an infinite cone.
                if (!inside && !contains && segment) contains=Contains(a,b,c,hand,end) || Contains(a,b,core,hand,end) ||
                    Contains(a,c,core,hand,end) || Contains(b,c,core,hand,end);
                // A triangle wholly beyond one face of the nearest-point cube
                // cannot improve the distance. Its volume can still contain the hand.
                bool beyond=(a.x<lower.x && b.x<lower.x && c.x<lower.x) || (a.x>upper.x && b.x>upper.x && c.x>upper.x) ||
                    (a.y<lower.y && b.y<lower.y && c.y<lower.y) || (a.y>upper.y && b.y>upper.y && c.y>upper.y) ||
                    (a.z<lower.z && b.z<lower.z && c.z<lower.z) || (a.z>upper.z && b.z>upper.z && c.z>upper.z);
                if (beyond && !contains) continue;
                Vector3 candidate=default(Vector3);
                float squared=Single.PositiveInfinity;
                if (!beyond) {
                    int edges;
                    candidate=Closest(hand,a,b,c,out edges);
                    float dx=hand.x-candidate.x, dy=hand.y-candidate.y, dz=hand.z-candidate.z;
                    squared=dx*dx+dy*dy+dz*dz;
                }
                // Only a new nearest candidate or a possible interior hit
                // needs the non-degenerate area test. Keep the first tied face.
                if (!contains && !(squared<nearest)) continue;
                float abx=b.x-a.x, aby=b.y-a.y, abz=b.z-a.z;
                float acx=c.x-a.x, acy=c.y-a.y, acz=c.z-a.z;
                Vector3 cross=new Vector3(aby*acz-abz*acy,abz*acx-abx*acz,abx*acy-aby*acx);
                float length=cross.magnitude;
                if (!ContactMotion.Finite(length) || length<=1e-12f) continue;
                inside|=contains;
                if (!(squared<nearest)) continue;
                best=i; nearest=squared; point=candidate; normal=cross/length;
                float radius=(float)Math.Sqrt(nearest)+slack;
                lower=new Vector3(hand.x-radius,hand.y-radius,hand.z-radius);
                upper=new Vector3(hand.x+radius,hand.y+radius,hand.z+radius);
            }
            if (!ContactMotion.Finite(nearest)) return false;
            int u=triangles[best], v=triangles[best+1], w=triangles[best+2];
            Vector3 direction=lookup==null?normals[u]+normals[v]+normals[w]:lookup(u)+lookup(v)+lookup(w);
            if (Vector3.Dot(normal,direction)<0) normal=normal*-1;
            float distance=(float)Math.Sqrt(nearest);
            // A nearby open seam or inner clothing layer must not turn a
            // contained hand into separation. Outside the closed finite volume,
            // use ordinary distance so sides and the rear remain bounded.
            if (inside) distance=-distance;
            penetration=handRadius-distance;
            return ContactMotion.Finite(penetration) && penetration>0;
        }

        // The weights and their order are fixed at bind time. Cache only
        // their non-zero slots. Transforms and vertex positions remain live.
        internal sealed class SkinInfluences
        {
            private struct Entry { internal int Bone; internal float Weight; }
            private readonly Entry[] entries;
            private readonly int[] ends;

            internal SkinInfluences(BoneWeight[] weights)
            {
                int count=0;
                entries=new Entry[weights.Length*4];
                ends=new int[weights.Length];
                for (int i=0;i<weights.Length;++i) {
                    BoneWeight w=weights[i];
                    if (w.weight0>0) entries[count++]=new Entry {Bone=w.boneIndex0, Weight=w.weight0};
                    if (w.weight1>0) entries[count++]=new Entry {Bone=w.boneIndex1, Weight=w.weight1};
                    if (w.weight2>0) entries[count++]=new Entry {Bone=w.boneIndex2, Weight=w.weight2};
                    if (w.weight3>0) entries[count++]=new Entry {Bone=w.boneIndex3, Weight=w.weight3};
                    ends[i]=count;
                }
            }

            internal void Transform(Matrix4x4[] matrices, Vector3[] rest, Vector3[] output, int start)
            {
                int cursor=0;
                for (int v=0;v<rest.Length;++v) {
                    Vector3 result=default(Vector3);
                    int end=ends[v];
                    while (cursor<end) {
                        Entry e=entries[cursor++];
                        Vector3 p=matrices[e.Bone].MultiplyPoint3x4(rest[v]);
                        result.x+=p.x*e.Weight; result.y+=p.y*e.Weight; result.z+=p.z*e.Weight;
                    }
                    output[start+v]=result;
                }
            }
        }

        internal static Vector3 SkinPoint(Matrix4x4[] matrices, BoneWeight weight, Vector3 point)
        {
            Vector3 result=Vector3.zero;
            if (weight.weight0>0) result+=matrices[weight.boneIndex0].MultiplyPoint3x4(point)*weight.weight0;
            if (weight.weight1>0) result+=matrices[weight.boneIndex1].MultiplyPoint3x4(point)*weight.weight1;
            if (weight.weight2>0) result+=matrices[weight.boneIndex2].MultiplyPoint3x4(point)*weight.weight2;
            if (weight.weight3>0) result+=matrices[weight.boneIndex3].MultiplyPoint3x4(point)*weight.weight3;
            return result;
        }

        internal static Vector3 SkinNormal(Matrix4x4[] matrices, BoneWeight weight, Vector3 normal)
        {
            Vector3 result=Vector3.zero;
            if (weight.weight0>0) result+=matrices[weight.boneIndex0].MultiplyVector(normal)*weight.weight0;
            if (weight.weight1>0) result+=matrices[weight.boneIndex1].MultiplyVector(normal)*weight.weight1;
            if (weight.weight2>0) result+=matrices[weight.boneIndex2].MultiplyVector(normal)*weight.weight2;
            if (weight.weight3>0) result+=matrices[weight.boneIndex3].MultiplyVector(normal)*weight.weight3;
            return result;
        }
    }
}
#endif
