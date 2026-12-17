using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerModeCtrl : PlayerComponent
{
    PlayerState playerMode { get => playerData.playerMode; set => playerData.playerMode = value; }
    public GameObject eventsGObj;
    public ComponentsKeys keys;
    public ComponentsPlayer componentsPlayer;
    public float distanceMaxPossession;
    public TransparencyCtrl transparency;
    bool computerDistance;
    private void Awake()
    {
        transparency.GetListMaterials(componentsPlayer.transModelo);
        //transparency.SetOpaque(componentsPlayer.transModelo);
    }
    void Start()
    {
        //MatchEvents.kick.AddListener(Kick);
        
        //MatchEvents.losePossession.AddListener(LosePossession);
    }

    // Update is called once per frame
    void Update()
    {
        DistanceWithPossession();
    }
    void DistanceWithPossession()
    {
        Vector3 ballPos = componentsPlayer.componentsBall.transCenterBall.position;
        Vector3 bodyPos = componentsPlayer.transBody.position;
        float distance = Vector3.Distance(bodyPos, ballPos);
        if (distance > distanceMaxPossession)
        {
            transparency.SetOpaque(componentsPlayer.transModelo);
             
            
        }
        else
        {
            
          transparency.SetTransparency(componentsPlayer.transModelo);    
        }
    }
    public void LosePossession()
    {
        if (!enabled || !gameObject.activeInHierarchy) return;
        playerMode = PlayerState.LookingBall;
        transparency.SetTransparency(componentsPlayer.transModelo);
    }
    void Kick(KickEventArgs args)
    {
        if (!enabled || !gameObject.activeInHierarchy) return;
        if (args.playerID.Equals(ComponentsPlayer.myMonoPlayerID.playerIDStr))
        {
            Vector3 kickDirection = args.kickVelocity;
            if (playerMode == PlayerState.LookingBall || playerMode == PlayerState.WithPossession)
            {
                if (!playerData.passKick && !playerData.shotKick&&!playerData.managedKick)
                {
                    playerMode = PlayerState.WithPossession;
                    transparency.SetTransparency(componentsPlayer.transModelo);
                }
                else
                {
                    playerMode = PlayerState.LookingBall;
                    transparency.SetOpaque(componentsPlayer.transModelo);
                }
            }
        }
    }
}
