using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;

namespace CuuThien {
 // Original procedural asset: golden phoenix and azure dragon, attached to the avatar rig.
 // One feather mesh per side, plus layered energy ribbons and two motion trails.
 public sealed class LongPhuongWings {
  readonly Transform root; readonly int side; readonly Color baseColor,lightColor;
  readonly LineRenderer[] ribbons=new LineRenderer[2]; readonly TrailRenderer[] trails=new TrailRenderer[2];
  readonly Vector3[][] ribbonPoints={new Vector3[32],new Vector3[32]};
  readonly ParticleSystem motes;
  static Material featherMaterial,energyMaterial;
  static Material FeatherMaterial(){if(!featherMaterial)featherMaterial=new Material(Resources.Load<Shader>("CelestialFeather"));return featherMaterial;}
  static Material EnergyMaterial(){if(!energyMaterial)energyMaterial=new Material(Resources.Load<Shader>("CelestialEnergy"));return energyMaterial;}
  public LongPhuongWings(Transform parent,int direction){
   side=direction; baseColor=side<0?new Color(.92f,.43f,.045f):new Color(.025f,.37f,.92f);
   lightColor=side<0?new Color(1,.91f,.53f):new Color(.40f,.92f,1);
   root=new GameObject(side<0?"Kim Phuong - golden wing":"Thanh Long - azure wing").transform;root.SetParent(parent,false);
   var b=new FeatherBuilder(side,baseColor,lightColor);
   // Broad overlapping flight feathers, secondary feathers, then small coverts.
   for(int i=0;i<12;i++){
    float u=i/11f;var a=new Vector3(.52f+u*1.75f,.36f+Mathf.Sin(u*2.25f)*.85f,-.10f-u*.13f);
    var z=new Vector3(2.00f+u*2.55f,-1.45f+u*3.75f,-.40f-u*.48f);
    b.Feather(a,z,.24f+u*.13f,.23f,1f);
   }
   for(int i=0;i<11;i++){
    float u=i/10f; var a=new Vector3(.16f+u*2.45f,.30f+Mathf.Sin(u*2.3f)*1.14f,.03f);
    var z=a+new Vector3(.65f+u*.70f,-.82f+u*.70f,-.28f);
    b.Feather(a,z,.25f,.13f,.8f);
   }
   for(int i=0;i<12;i++){
    float u=i/11f;var a=new Vector3(.12f+u*2.6f,.44f+Mathf.Sin(u*2.4f)*1.12f,.20f);
    b.Feather(a,a+new Vector3(.42f,-.44f,-.02f),.19f,.06f,.65f);
   }
   // Crest feathers and forked elemental silhouette near the leading edge.
   for(int i=0;i<5;i++){
    var a=new Vector3(1.35f+i*.25f,1.27f+i*.04f,.03f);
    b.Feather(a,a+new Vector3(.55f+i*.17f,.62f+i*.14f,-.28f),.15f,.11f,1f);
   }
   // Sculptural spirit-head emblems at the wing leading edges (not separate pets).
   if(side<0){
    b.Spine(new[]{new Vector3(1.85f,1.37f,.11f),new Vector3(2.18f,1.70f,.14f),new Vector3(2.45f,1.84f,.14f),new Vector3(2.65f,1.76f,.14f)},new[]{.27f,.24f,.20f,.11f});
    b.Spine(new[]{new Vector3(2.55f,1.78f,.14f),new Vector3(2.83f,1.74f,.14f),new Vector3(2.90f,1.57f,.14f)},new[]{.13f,.09f,.012f});
    for(int j=0;j<4;j++)b.Feather(new Vector3(2.38f-j*.08f,1.83f,.12f),new Vector3(2.20f-j*.12f,2.35f+j*.09f,.04f),.085f,.08f,1);
   }else{
    b.Spine(new[]{new Vector3(1.80f,1.37f,.12f),new Vector3(2.12f,1.63f,.14f),new Vector3(2.48f,1.79f,.14f),new Vector3(2.76f,1.72f,.14f),new Vector3(2.98f,1.69f,.14f)},new[]{.27f,.25f,.23f,.16f,.09f});
    b.Spine(new[]{new Vector3(2.49f,1.60f,.14f),new Vector3(2.76f,1.53f,.14f),new Vector3(2.98f,1.58f,.14f)},new[]{.13f,.09f,.045f});
    for(int j=0;j<2;j++){float depth=.15f-j*.28f;b.Spine(new[]{new Vector3(2.35f,1.91f,depth),new Vector3(2.20f,2.15f,depth),new Vector3(2.47f,2.39f,depth),new Vector3(2.64f,2.48f,depth)},new[]{.10f,.075f,.045f,.008f});}
    for(int j=0;j<5;j++)b.Feather(new Vector3(2.38f-j*.12f,1.76f,.02f),new Vector3(2.0f-j*.1f,2.12f+j*.07f,-.12f),.085f,.08f,1);
   }
   b.Attach(root);
   // Small luminous eyes on either face of the spirit relief.
   for(int j=-1;j<=1;j+=2)Art.Part("Spirit eye",PrimitiveType.Sphere,root,new Vector3(side*(side<0?2.49f:2.59f),1.80f,.14f+j*.18f),new Vector3(.08f,.065f,.055f),Color.Lerp(lightColor,Color.white,.65f),false,true);
   for(int i=0;i<2;i++){
    var obj=new GameObject("Linh khi - ribbon "+i);obj.transform.SetParent(root,false);
    var line=obj.AddComponent<LineRenderer>();line.useWorldSpace=false;line.sharedMaterial=EnergyMaterial();line.positionCount=32;line.widthMultiplier=i==0?.085f:.035f;line.numCornerVertices=2;line.numCapVertices=2;line.shadowCastingMode=ShadowCastingMode.Off;line.receiveShadows=false;
    line.colorGradient=FadeGradient(i==0?lightColor:baseColor);ribbons[i]=line;
    var tip=new GameObject("Flight wake "+i);tip.transform.SetParent(root,false);tip.transform.localPosition=new Vector3(side*(3.9f+i*.55f),1.1f+i*.7f,-.65f);
    var tr=tip.AddComponent<TrailRenderer>();tr.sharedMaterial=EnergyMaterial();tr.time=.47f;tr.minVertexDistance=.2f;tr.startWidth=i==0?.32f:.13f;tr.endWidth=0;tr.colorGradient=FadeGradient(i==0?lightColor:baseColor);tr.shadowCastingMode=ShadowCastingMode.Off;tr.receiveShadows=false;tr.emitting=false;trails[i]=tr;
   }
   var particleObj=new GameObject("Spirit motes");particleObj.transform.SetParent(root,false);particleObj.transform.localPosition=new Vector3(side*2.2f,.8f,-.2f);motes=particleObj.AddComponent<ParticleSystem>();motes.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
   var main=motes.main;main.loop=true;main.playOnAwake=false;main.startLifetime=.45f;main.startSpeed=.5f;main.startSize=new ParticleSystem.MinMaxCurve(.035f,.09f);main.startColor=lightColor;main.maxParticles=48;main.simulationSpace=ParticleSystemSimulationSpace.World;
   var shape=motes.shape;shape.shapeType=ParticleSystemShapeType.Box;shape.scale=new Vector3(2,1,.35f);var renderer=particleObj.GetComponent<ParticleSystemRenderer>();renderer.sharedMaterial=EnergyMaterial();renderer.shadowCastingMode=ShadowCastingMode.Off;
   root.gameObject.SetActive(false);
  }
  static Gradient FadeGradient(Color c){var g=new Gradient();g.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(c,.18f),new GradientColorKey(c,1)},new[]{new GradientAlphaKey(0,0),new GradientAlphaKey(.95f,.16f),new GradientAlphaKey(.55f,.65f),new GradientAlphaKey(0,1)});return g;}
  public void Tick(bool show,float spread,bool boost,int quality,float speed){
   if(root.gameObject.activeSelf!=show){root.gameObject.SetActive(show);Clear();if(show)motes.Play();}
   if(!show)return;
   float time=Time.time;root.localScale=Vector3.one*Mathf.Lerp(.12f,1,spread);
   for(int j=0;j<2;j++){
    ribbons[j].enabled=j==0||quality>=2;trails[j].enabled=j==0||quality>=2;
    if(ribbons[j].enabled){var points=ribbonPoints[j];for(int i=0;i<points.Length;i++){float u=i/(float)(points.Length-1);float phase=u*6.5f+time*(boost?6:3)+j*1.8f;points[i]=new Vector3(side*(.35f+u*4.1f),.35f+u*1.65f+Mathf.Sin(phase)*(.17f+j*.12f),-.45f+Mathf.Cos(phase)*.28f-u*.35f);}ribbons[j].SetPositions(points);}
    trails[j].time=boost?.75f:.35f;trails[j].emitting=spread>.85f&&speed>.1f&&trails[j].enabled;
   }
   var emission=motes.emission;emission.rateOverTime=quality==0?5:boost?28:14;
  }
  public void Clear(){foreach(var tr in trails){tr.emitting=false;tr.Clear();}motes.Clear();}
  sealed class FeatherBuilder {
   readonly int side; readonly Color baseColor,lightColor;readonly List<Vector3> v=new List<Vector3>();readonly List<Color> colors=new List<Color>();readonly List<int> tris=new List<int>();
   public FeatherBuilder(int s,Color b,Color l){side=s;baseColor=b;lightColor=l;}
   int Add(Vector3 p,Color c){p.x*=side;v.Add(p);colors.Add(c);return v.Count-1;}
   void Quad(int a,int b,int c,int d){if(side>0)tris.AddRange(new[]{a,b,c,a,c,d});else tris.AddRange(new[]{a,c,b,a,d,c});}
   public void Feather(Vector3 start,Vector3 end,float width,float curve,float shine){
    Vector3 direction=end-start;Vector3 cross=new Vector3(-direction.y,direction.x,0).normalized;int first=v.Count;const int rows=10;
    for(int i=0;i<=rows;i++){
     float t=i/(float)rows;float w=width*Mathf.Max(.025f,Mathf.Pow(Mathf.Max(0,Mathf.Sin(Mathf.PI*Mathf.Pow(t,.65f))),.72f));Vector3 center=Vector3.Lerp(start,end,t)+Vector3.back*(Mathf.Sin(t*Mathf.PI)*curve);
     Color edge=Color.Lerp(baseColor,lightColor,.65f+t*.3f);Color mid=Color.Lerp(baseColor,lightColor,.22f+t*.36f);Color rib=Color.Lerp(lightColor,Color.white,shine*.42f);
     Add(center-cross*w,edge);Add(center-cross*w*.48f+Vector3.back*w*.08f,mid);Add(center+Vector3.back*w*.24f,rib);Add(center+cross*w*.48f+Vector3.back*w*.08f,mid);Add(center+cross*w,edge);
     if(i>0){int a=first+(i-1)*5;for(int j=0;j<4;j++)Quad(a+j,a+j+1,a+j+6,a+j+5);}
    }
   }
   public void Spine(Vector3[] centers,float[] radii){
    int first=v.Count;const int sides=10;
    for(int i=0;i<centers.Length;i++){
     Vector3 axis=(centers[Mathf.Min(i+1,centers.Length-1)]-centers[Mathf.Max(i-1,0)]).normalized;Vector3 n=Vector3.Cross(axis,Vector3.forward).normalized;
     for(int j=0;j<sides;j++){float a=j*Mathf.PI*2/sides;Add(centers[i]+radii[i]*(n*Mathf.Cos(a)+Vector3.forward*Mathf.Sin(a)),Color.Lerp(baseColor,lightColor,.3f+.5f*Mathf.Abs(Mathf.Sin(a))));}
     if(i>0){int row=first+(i-1)*sides;for(int j=0;j<sides;j++){int k=(j+1)%sides;Quad(row+j,row+k,row+k+sides,row+j+sides);}}
    }
   }
   public void Attach(Transform parent){var mesh=new Mesh{name="Long Phuong layered plumage"};mesh.SetVertices(v);mesh.SetColors(colors);mesh.SetTriangles(tris,0);mesh.RecalculateNormals();mesh.RecalculateBounds();var obj=Art.MeshObj("Layered spirit feathers",parent,mesh,FeatherMaterial());var r=obj.GetComponent<MeshRenderer>();r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;}
  }
 }
}
