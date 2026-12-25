using System;
using UnityEngine;
using UnityEditor;
using Daybreak;

// Snapshot only in the running NightPairReview. Stop Play to return to the saved scene.
// unity command script run --file AgentScripts/NightLineup.cs --entry NightLineup.Frame --args '["Herbs",0,0]'
public static class NightLineup
{
    static readonly string[] Plants={"Mooncap","Inkcap","Shieldcap","Floatbud"};
    static readonly string[] Crew={"Sleepwalker","Bellringer"};
    public static string Frame(string group, float angle, float phase)
    {
        if (!Application.isPlaying) throw new InvalidOperationException("Run in Play Mode");
        var room=UnityEngine.Object.FindAnyObjectByType<NightPairReview>();
        if(!room) throw new InvalidOperationException("Open NightPairReview first");
        if(room.enabled) room.Hold(0);
        room.enabled=false;
        room.keeper.gameObject.SetActive(false);
        room.shooter.gameObject.SetActive(false);
        room.flame.enabled=false;
        var last=GameObject.Find("Night lineup");
        if(last)
        {
            last.SetActive(false);
            UnityEngine.Object.Destroy(last);
        }
        var rack=new GameObject("Night lineup").transform;
        bool herbs=group=="Herbs", crew=group=="Crew" || group=="Rush", growth=group=="Growth";
        var actors=herbs ? Plants : crew ? Crew : growth ? new[]{"Mooncap","Mooncap"} : group.Split(',');
        float space=actors.Length==4?1.67f:1.98f;
        float z=actors.Length==4 ? 8.88f : crew ? 10.36f : 11.33f;
        float y=crew?1.63f:1.52f;
        var eye=room.eye.transform;
        var focus=new Vector3(0,crew?1.14f:.729f,15);
        if(group=="Floatbud") focus.y=.262f;
        eye.position=group=="Floatbud" ? new Vector3(0,2.27f,13.36f) : new Vector3(0,y,z);
        eye.LookAt(focus);
        for(int i=0;i<actors.Length;i++)
        {
            var id=actors[i];
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/"+id+"Actor.prefab");
            float yaw=angle+(i-(actors.Length-1)*.5f)*9;
            var model=UnityEngine.Object.Instantiate(prefab,new Vector3(space*(i-(actors.Length-1)*.5f),0,15),
                Quaternion.Euler(0,180+yaw,0),rack).GetComponent<ActorSkin>();
            if(growth)
            {
                var plant=AssetDatabase.LoadAssetAtPath<PlantType>("Assets/Daybreak/Data/Night/Mooncap.asset");
                model.transform.localScale=Vector3.one*plant.SizeAt(i*50);
            }
            model.Charge(growth && i==0 ? 0 : .86f);
            var clip=phase<0 ? "Death" : phase==0 ? "Idle" : "Attack";
            if(group=="Rush") clip=i==0 ? "Dash" : "Walk";
            if(model.plates) model.plates.enabled=group!="Rush";
            model.animator.speed=0;
            model.animator.Play("Base Layer."+clip,0,Mathf.Abs(phase));
            model.animator.Update(0);
        }
        return string.Join(", ",actors);
    }
}
