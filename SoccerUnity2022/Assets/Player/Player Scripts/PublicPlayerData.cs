using CullPositionPoint;
using DOTS_ChaserDataCalculation;
using Photon.Realtime;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PublicPlayerData : MonoBehaviour
{
    public Variable<float> maxSpeedVar,velocityVar = new Variable<float>(),resistanceVar;
    public Variable<string> playerNameVar = new Variable<string>();
    public Variable<Vector3> initPosition = new Variable<Vector3>();
    public Variable<Quaternion> initRotation = new Variable<Quaternion>();
    public TypeFieldPosition.Type fieldPositionType;
    public float maxSpeed { get {return maxSpeedVar.Value; } set { maxSpeedVar.Value=value; } }
    public bool kickAvailable { get {return playerComponents.botKick.kickAvailable; }  }
    public BotKick BotKick { get {return playerComponents.botKick; }  }
    public BotControl BotControl { get {return playerComponents.BotControl; }  }
    public Vector3 velocity { get { return playerData.Velocity; } set { playerData.Velocity = value; } }
    public float EndForwardSpeed { get => playerComponents.movementValues.adjustedForwardVelocitySpeed; set => playerComponents.movementValues.adjustedForwardVelocitySpeed = value; }
    public float speed { get { return playerData.Speed; }}
    public float resistance { get { return resistanceVar.Value; } set { resistanceVar.Value = value; } }
    public float bodyRadio { get { return playerData.bodyRadio; } set { playerData.bodyRadio = value; } }
    public Rigidbody rigidbody { get { return playerComponents.rigidbody; } set { playerComponents.rigidbody = value; } }
    public Vector3 position { get { return bodyTransform.position; } set { bodyTransform.position = value; } }
    public Transform modelTransform { get { return playerComponents.modelTransform; } set { playerComponents.modelTransform = value; } }
    public Vector3 InitPosition { get { return initPosition.Value; } set { initPosition.Value = value; } }
    public Quaternion InitRotation { get { return initRotation.Value; } set { initRotation.Value = value; } }
    public NoPossessionMode NoPossessionMode { get { return playerData.noPossessionMode; } set { playerData.noPossessionMode = value; } }
    public float ballReachTime { get=>playerData.ballReachTime; set=> playerData.ballReachTime=value; }
    public Vector3 ballReachPosition { get => playerData.ballReachPosition; set => playerData.ballReachPosition = value; }
    public SoccerPlayerData SoccerPlayerData { get { return playerComponents.soccerPlayerData; }}
    //public float maximumJumpHeight { get; set; }
    public SortedList<float, Area> maximumJumpHeights { get; set; } = new SortedList<float, Area>();
    public string playerName { get { return playerNameVar.Value; } set { playerNameVar.Value = value; } }
    public string playerID { get { return playerIDMono.getStringID(); } set { playerIDMono.RemoteLoad(value); } }
    
    public List<ChaserData> ChaserDataList { get; set; } = new List<ChaserData>();
    //public MyEvent addedChaserDataEvent;
    public Variable<MyEvent> addedChaserDataEvent = new Variable<MyEvent>();
    public PlayerIDMonoBehaviour playerIDMono;
    public bool playerIDIsLoaded { get => playerIDMono.playerID != null; }
    public Transform bodyTransform;
    public CollisionEvent collisionEvent;
    public SetupModel setupModel;
    public NickNameHUDCtrl nickNameHUDCtrl;
    public bool useAccelerationInChaserDataCalculation=true;
    public bool addToOptimalPoint=true;
    public MovimentValues movimentValues { get => playerComponents.movementValues; }
    public PlayerData playerData { get => playerComponents.playerData; }
    public PlayerState playerMode{ get => playerData.playerMode; set => playerData.playerMode = value; }
    public PlayerComponents playerComponents;
    public virtual bool IsGoalkeeper { get => false; }
    public bool initPuppet;
    public bool IsBot{ get => playerType.Value==PlayerTypeID.Bot; }
    public bool IsPuppet{ get => playerType.Value==PlayerTypeID.Puppet; }
    public Team team { get; set; }
    public SideOfField SideOfField { get=>team.SideOfField;}
    public Team rivalTeam { get; set; }
    public bool HasPossession { get=>playerMode==PlayerState.WithPossession;}

    public bool canChangeType = true;
    public PlayerType playerType;
    public GameObject puppetBehaviour, botBehaviour;
    public Vector3 TargetPosition { get => playerComponents.TargetPosition; set => playerComponents.TargetPosition = value; }
    public float getTimeToReachPosition(Vector3 position,float scope)
    {
        return playerComponents.GetTimeToReachPosition.getTimeToReachPointDelegate(position,scope);
    }
    private void Start()
    {
        addedChaserDataEvent.Value = new MyEvent(nameof(addedChaserDataEvent) + GetInstanceID());
       
        playerComponents.defaultScope = playerComponents.ballScope*0.7f;
        playerComponents.scope = playerComponents.defaultScope;
        if (initPuppet) MatchComponents.currentMyPublicPlayerData = this;
        if(canChangeType)
            ChangePlayerType(playerType.Value, true);
    }
    public void SetNextNoPossesionMode()
    {
        playerData.noPossessionMode = playerData.GetNextNoPossessionMode();
    }
    public static void getPlayerData(PublicPlayerData publicPlayerData, int index, out PlayerDataComponent playerDataComponent)
    {

        float maximumJumpHeight = 0;
        if (publicPlayerData.maximumJumpHeights.Count > 0)
        {

            maximumJumpHeight = publicPlayerData.maximumJumpHeights.Keys[0];
        }
        MovimentValues movimentValues = publicPlayerData.movimentValues;
        PlayerComponents playerComponents = publicPlayerData.playerComponents;
        Vector3 bodyY0Forward = publicPlayerData.bodyTransform.forward;
        float maxSpeed = publicPlayerData.maxSpeed;
        bool isGoalkeeper = false;
        playerDataComponent = new PlayerDataComponent(publicPlayerData.useAccelerationInChaserDataCalculation, index, publicPlayerData.position, bodyY0Forward, playerComponents.Velocity, playerComponents.Velocity.normalized, maxSpeed, publicPlayerData.playerComponents.movementValues.forwardAcceleration, playerComponents.movementValues.forwardDeceleration, maximumJumpHeight, playerComponents.scope, playerComponents.Speed, movimentValues.minSpeedForRotateBody, movimentValues.maxAngleForRun, playerComponents.maxSpeedRotation, movimentValues.maxSpeedForReachBall, MatchComponents.ballRigidbody.drag, Vector3.up, MatchComponents.footballField.position, 0, publicPlayerData.playerComponents.bodyBallRadio, publicPlayerData.playerData.height, isGoalkeeper, publicPlayerData.movimentValues.NormalMaximumJumpHeight, -1, publicPlayerData.playerData.height * 0.75f, publicPlayerData.playerComponents.soccerPlayerData.maxKickForce);
    }
    public void addChaserData(ChaserData chaserData)
    {
        ChaserDataList.Add(chaserData);
        addedChaserDataEvent.Value?.Invoke();
    }
    public virtual bool maximumJumpHeightIsInArea(float maximumJumpHeight,Vector3 point)
    {
        return true;
    }
    public virtual float getMaximumJumpHeightOfPoint(Vector3 point)
    {
        foreach (var item in maximumJumpHeights)
        {
            if (item.Value == null){
                return item.Key;
            }
            else if (item.Value.PointIsInside(point))
            {
                return item.Key;
            }
        }
        return maximumJumpHeights.Count > 0 ? maximumJumpHeights.IndexOfKey(0) : 0;
    }
    public void addMaximumJumpHeight(float value,Area area)
    {
        if (!maximumJumpHeights.ContainsKey(value))
        {
            maximumJumpHeights.Add(value, area);
        }
    }
    public bool getFirstChaserData(out ChaserData chaserData)
    {
        if (ChaserDataList.Count > 0)
        {
            chaserData = ChaserDataList[0];
            return true;
        }
        else
        {
            chaserData = null;
            return false;
        }
    }
    public bool Kick(PassData passData)
    {

        return playerComponents.botKick.CheckKick(passData);
    }
    public bool ReachBall()
    {
        return playerComponents.botKick.ReachBall();
    }

    public void SetTargetPosition(Vector3 targetPosition)
    {
        playerComponents.ForwardDesiredSpeed = movimentValues.maxForwardSpeed;
        playerComponents.LookTarget = true;
        playerComponents.MinForwardSpeed = 0;
        playerComponents.TargetPosition = targetPosition;
        playerComponents.stopOffset = 0;
        playerComponents.movementCtrl.startMoveTimes();

    }
    public void ChangePlayerType(PlayerTypeID playerTypeID,bool reset)
    {
        if (!canChangeType) return;
        switch (playerTypeID)
        {
            case PlayerTypeID.Bot:
                if (this.playerType.Value != PlayerTypeID.Bot|| reset)
                {
                    puppetBehaviour.SetActive(false);
                    botBehaviour.SetActive(true);
                    this.playerType.Value= PlayerTypeID.Bot;
                }
                break;
            case PlayerTypeID.Puppet:
                if (this.playerType.Value != PlayerTypeID.Puppet || reset)
                {
                    puppetBehaviour.SetActive(true);
                    botBehaviour.SetActive(false);
                    this.playerType.Value = PlayerTypeID.Puppet;
                }
                break;
        }
    }
    public void ChangePlayerType(PlayerTypeID playerTypeID)
    {
        if (!canChangeType) return;
        switch (playerTypeID)
        {
            case PlayerTypeID.Bot:
                    puppetBehaviour.SetActive(false);
                    botBehaviour.SetActive(true);
                    this.playerType.Value = PlayerTypeID.Bot;
                    
                break;
            case PlayerTypeID.Puppet:
                    puppetBehaviour.SetActive(true);
                    botBehaviour.SetActive(false);
                    this.playerType.Value = PlayerTypeID.Puppet;
                    MatchComponents.currentMyPublicPlayerData = this;
                    ComponentsPlayer.currentComponentsPlayer = MatchComponents.currentMyPublicPlayerData.playerComponents.ComponentsPlayer;
                    ComponentsPlayer.myMonoPlayerID = MatchComponents.currentMyPublicPlayerData.playerIDMono;
                    ComponentsPlayer.currentComponentsPlayer.EnableAll();
                break;
        }
    }
    public void ChangeNoPossessionMode(NoPossessionMode NoPossessionMode)
    {
        if (!canChangeType) return;
        switch (NoPossessionMode)
        {
            case NoPossessionMode.Freelance:
                playerData.noPossessionMode = NoPossessionMode.Freelance;
                break;
            case NoPossessionMode.Automatic:
                playerData.noPossessionMode = NoPossessionMode.Automatic;
                break;
        }
    }
    public void ChangePlayerState(PlayerState PlayerState)
    {
        if (!canChangeType) return;
        switch (PlayerState)
        {
            case PlayerState.Free:
                if (playerData.playerMode != PlayerState.Free)
                {
                    playerData.playerMode = PlayerState.Free;
                    playerComponents.ComponentsPlayer.scriptsPlayer.cameraPosition.ChangeToFree();
                    playerComponents.ComponentsPlayer.scriptsPlayer.cameraRotation.ChangeToFree();
                }
                break;
            case PlayerState.LookingBall:
                playerData.playerMode = PlayerState.LookingBall;
                break;
            case PlayerState.WithPossession:
                playerData.playerMode = PlayerState.WithPossession;
                break;
        }
    }
    public void ChangeOtherPlayerType()
    {
        ChangePlayerType(playerType.GetOtherPlayerType(), true);
    }
}
