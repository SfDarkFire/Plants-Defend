using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Daybreak.Tests
{
    public class DayArtTests
    {
        const string Art = "Assets/Art/";

        [Test]
        public void DaytimeCastHasVertexPaintRigsAndRoleClips()
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(Art+"Orchard.mat");
            Assert.IsFalse(ShaderUtil.ShaderHasError(material.shader));
            foreach (var id in new[]{"Halo","Bastion","Chime","Ember","Thorn","Duet","Rivets","Courier","Apiarist","Potter"})
            {
                var actor = AssetDatabase.LoadAssetAtPath<GameObject>(Art+id+"Actor.prefab").GetComponent<ActorSkin>();
                Assert.AreEqual(Vector3.one, actor.transform.localScale, id);
                Assert.IsFalse(actor.animator.applyRootMotion, id);
                var parts=actor.GetComponentsInChildren<SkinnedMeshRenderer>();
                int tris=0;
                foreach(var part in parts)
                {
                    Assert.AreSame(material, part.sharedMaterial, id);
                    Assert.IsTrue(part.bones.All(b=>b!=null), id);
                    var mesh=part.sharedMesh;
                    Assert.AreEqual(mesh.vertexCount, mesh.colors.Length, id);
                    Assert.IsTrue(mesh.normals.All(n=>n.sqrMagnitude>.9f), id);
                    tris+=mesh.triangles.Length/3;
                }
                Assert.That(tris, Is.InRange(2000,6000), id);
                Assert.AreEqual(id=="Rivets" || id=="Potter", actor.plates!=null, id);
                Assert.AreEqual(id=="Halo", actor.lantern!=null, id);
                var clips=actor.animator.runtimeAnimatorController.animationClips;
                var walks=id=="Rivets" || id=="Potter" || id=="Courier" || id=="Apiarist";
                CollectionAssert.AreEquivalent(walks? new[]{"Idle","Walk","Attack","Death","Climb","Descend"}:
                    new[]{"Idle","Attack","Death"},clips.Select(c=>c.name),id);
                Assert.IsTrue(clips.All(c=>c.length>.5f && c.isLooping==(c.name=="Idle"||c.name=="Walk"||c.name=="Climb"||c.name=="Descend")), id);
            }
        }

        [Test]
        public void HomeHasTwoOpposingSlopesAndAClearFiveRowDeck()
        {
            var street=AssetDatabase.LoadAssetAtPath<GameObject>(Art+"GardenBlock.prefab").transform.Find("Neighborhood");
            var level=AssetDatabase.LoadAssetAtPath<YardLevel>("Assets/Daybreak/Data/Day/FrontYardDay.asset");
            var roof=street.Find("Sunroof").GetComponent<MeshFilter>();
            var house=street.Find("Hearth").GetComponent<MeshFilter>();
            Assert.AreEqual(house.transform.position,roof.transform.position);
            Assert.AreEqual(Vector3.one,roof.transform.localScale);
            var bounds=roof.sharedMesh.bounds;
            float run=5*level.spacing, width=5*level.laneWidth;
            Assert.That(bounds.size.x,Is.InRange(width,width+1));
            Assert.That(bounds.size.z,Is.InRange(3*run,3*run+1));
            // The central third now has staggered tiles, not long standing-seam panels.
            var vertices=roof.sharedMesh.vertices;
            for(int row=0;row<5;row++)
            {
                float z=bounds.center.z+(row-2)*level.spacing;
                Assert.Greater(vertices.Count(v=>Mathf.Abs(v.z-z)<level.spacing*.49f &&
                    Mathf.Abs(v.x)<width*.47f && v.y>bounds.max.y-.19f),250);
            }
            var probe=EditorUtility.CreateGameObjectWithHideFlags("Roof probe",HideFlags.HideAndDontSave,typeof(MeshCollider));
            try
            {
                var surface=probe.GetComponent<MeshCollider>();
                surface.sharedMesh=roof.sharedMesh;
                for(int lane=0;lane<5;lane++)
                {
                    float last=0;
                    for(int row=0;row<15;row++)
                    {
                        var origin=new Vector3(level.X(lane),bounds.max.y+1,bounds.center.z+(7-row)*level.spacing);
                        Assert.True(surface.Raycast(new Ray(origin,Vector3.down),out var hit,10),$"lane {lane} row {row}");
                        float delta=hit.point.y-last;
                        if(row>0 && row<5) Assert.That(delta,Is.InRange(.55f,.9f));
                        if(row>=5 && row<10) Assert.AreEqual(bounds.max.y,hit.point.y,.2f);
                        if(row>10) Assert.That(delta,Is.InRange(-.9f,-.55f));
                        last=hit.point.y;
                    }
                }
            }
            finally { Object.DestroyImmediate(probe); }
            Assert.False(house.sharedMesh.vertices.Any(v=>v.y>bounds.min.y+.3f && Mathf.Abs(v.x)<width/2));
        }

        [Test]
        public void EachNeighbourHasAnOpenWalkFromTheStepsToThePavement()
        {
            var street=AssetDatabase.LoadAssetAtPath<GameObject>(Art+"GardenBlock.prefab").transform.Find("Neighborhood");
            var meshes=street.GetComponentsInChildren<MeshRenderer>();
            var houses=meshes.Where(m=>m.name is "Cottage" or "Porch" or "Villa").ToArray();
            var road=meshes.Single(m=>m.name=="Road" && m.transform.position.x==0).bounds;
            var fences=meshes.Where(m=>m.name is "Picket" or "EndPost").ToArray();
            Assert.AreEqual(6,houses.Length);
            foreach(var house in houses)
            {
                float side=Mathf.Sign(road.center.z-house.bounds.center.z);
                Assert.AreEqual(side,house.transform.forward.z,.001f);
                var walk=meshes.Single(m=>m.name=="Walk" && Mathf.Abs(m.bounds.center.x-house.bounds.center.x)<.01f);
                Assert.AreEqual(house.bounds.center.z+side*house.bounds.extents.z,
                    walk.bounds.center.z-side*walk.bounds.extents.z,.02f);
                Assert.AreEqual(road.center.z-side*road.extents.z,
                    walk.bounds.center.z+side*walk.bounds.extents.z,.02f);
                Assert.False(fences.Any(f=>f.bounds.Intersects(walk.bounds)||f.bounds.Intersects(house.bounds)));
                Assert.False(houses.Any(h=>h!=house && h.bounds.Intersects(house.bounds)));
            }
            foreach(int k in new[]{-1,1})
            {
                var bend=meshes.Single(m=>m.name=="Bend" && k*m.bounds.center.x>0);
                var touching=meshes.Count(m=>m.name=="Road" && bend.bounds.SqrDistance(m.bounds.ClosestPoint(bend.bounds.center))<.001f);
                Assert.AreEqual(2,touching);
            }
        }

        [Test]
        public void NeighbourFencesJoinAtPostsExceptAtTheSixWalks()
        {
            var street=AssetDatabase.LoadAssetAtPath<GameObject>(Art+"GardenBlock.prefab").transform.Find("Neighborhood");
            var pieces=street.GetComponentsInChildren<MeshRenderer>();
            var panels=pieces.Where(r=>r.name=="Picket").Select(r=>r.transform).ToArray();
            // The authored panel spans 2.8 m and includes the post at local +X.
            Vector3 End(Transform t,int sign) => t.TransformPoint(Vector3.right*(sign*1.4f));
            var ends=panels.SelectMany(t=>new[]{End(t,1),End(t,-1)}).ToArray();
            var posts=panels.Select(t=>End(t,1)).Concat(pieces.Where(r=>r.name=="EndPost")
                .Select(r=>r.transform.position)).ToArray();
            bool Same(Vector3 a,Vector3 b) => (a-b).sqrMagnitude<.0001f;
            foreach(var end in ends)
                Assert.AreEqual(1,posts.Count(p=>Same(p,end)),"Missing or doubled post at "+end);
            // The two long garden fences continue behind the player's house.
            float rear=pieces.Single(r=>r.name=="Hearth").bounds.min.z;
            var openings=posts.Where(p=>p.z>rear && ends.Count(e=>Same(p,e))==1).ToArray();
            Assert.AreEqual(12,openings.Length);
            foreach(var walk in pieces.Where(r=>r.name=="Walk"))
            {
                var b=walk.bounds;
                var gate=openings.Where(p=>p.z>b.min.z && p.z<b.max.z && Mathf.Abs(p.x-b.center.x)<1.5f).ToArray();
                Assert.AreEqual(2,gate.Length,walk.transform.position.ToString());
                Assert.AreEqual(gate[0].z,gate[1].z,.01f);
                Assert.Less(gate.Min(p=>p.x),b.min.x-.15f);
                Assert.Greater(gate.Max(p=>p.x),b.max.x+.15f);
            }
        }

        [Test]
        public void YardSansContainsBakedRussianGlyphs()
        {
            var font=AssetDatabase.LoadAssetAtPath<TMPro.TMP_FontAsset>("Assets/Daybreak/Paint/YardSans.asset");
            Assert.AreEqual(TMPro.AtlasPopulationMode.Static,font.atlasPopulationMode);
            Assert.AreSame(font.atlasTexture,font.material.mainTexture);
            Assert.AreEqual(font.atlasWidth,font.atlasTexture.width);
            Assert.AreEqual(font.atlasHeight,font.atlasTexture.height);
            const string symbols="АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдеёжзийклмнопрстуфхцчшщъыьэюя0123456789×•–%WASDEF";
            foreach(char c in symbols)
            {
                var glyph=font.characterTable.SingleOrDefault(g=>g.unicode==c);
                Assert.NotNull(glyph,c.ToString());
                var rect=glyph.glyph.glyphRect;
                Assert.AreEqual(0,glyph.glyph.atlasIndex);
                Assert.Greater(rect.width*rect.height,0,c.ToString());
                Assert.LessOrEqual(rect.x+rect.width,font.atlasWidth);
                Assert.LessOrEqual(rect.y+rect.height,font.atlasHeight);
            }
        }

        [Test]
        public void FortyBedsAndClearCemeteryEntrance()
        {
            var yard=AssetDatabase.LoadAssetAtPath<GameObject>(Art+"GardenBlock.prefab");
            var meshes=yard.GetComponentsInChildren<MeshRenderer>();
            Assert.IsTrue(meshes.All(m=>m.sharedMaterial && m.GetComponent<MeshFilter>().sharedMesh));
            var beds=meshes.Where(m=>m.name=="Lawn"||m.name=="Stripe").ToArray();
            Assert.AreEqual(40,beds.Length);
            var level=AssetDatabase.LoadAssetAtPath<YardLevel>("Assets/Daybreak/Data/Day/FrontYardDay.asset");
            for(int i=0;i<5;i++)
                for(int j=0;j<8;j++)
                    Assert.AreEqual(1,beds.Count(b=>b.transform.position==level.Position(i,j)));
            var rail=meshes.Where(m=>m.name=="Gatepost"||m.name=="Ironwork"||m.name=="Column").ToArray();
            Assert.AreEqual(2,rail.Count(m=>m.name=="Gatepost"));
            var stones=meshes.Where(m=>m.name=="Memorial"||m.name=="OldStone"||m.name=="Cross").ToArray();
            Assert.AreEqual(24,stones.Length);
            foreach(var stone in stones)
                Assert.Greater(stone.bounds.min.z,rail.Max(m=>m.bounds.max.z)+1.5f);
            Assert.AreEqual(9,meshes.Count(m=>m.name=="Violet haze"));
        }
    }
}
