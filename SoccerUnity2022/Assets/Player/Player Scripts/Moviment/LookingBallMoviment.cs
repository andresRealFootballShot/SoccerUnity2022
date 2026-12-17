using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
public enum NoPossessionMode
{
    Automatic, Freelance
}
public class LookingBallMoviment : Moviment
{
    public Sprint sprint;
    public CameraPosition cameraPosition;
    public Vector3 offsetPosition=new Vector3(-0.5f,0,0);
    NoPossessionMode noPossessionMode { get => playerData.noPossessionMode; set => playerData.noPossessionMode = value; }
    public Vector3 offset;
    void Start()
    {
    }
    
    void Update()
    {

        switch (noPossessionMode)
        {
            case NoPossessionMode.Automatic:
                AutomaticMode();
                break;
            case NoPossessionMode.Freelance:
                FreelanceMode();
                break;
        }
        movementValues.RestartAccelerations();
    }
    void AutomaticMode()
    {
        CullPassPoints cullPassPoints = MatchComponents.CullPassPoints;
        Vector3 ballPosition = MatchComponents.ballPosition;
        ballPosition.y = 0;
        Vector3 reachPosition= playerData.validReachPosition ? playerData.ballReachPosition : ballPosition;
        Vector3 lookDir = reachPosition - bodyPosition;
        lookDir.y = 0;
        LookTarget = true;
        TargetPosition = reachPosition + componentsPlayer.transCamera.TransformDirection(offset);
        float speed = MaxSpeed;
        if (BodyTargetXZDistance < ballScope + 0.2f)
        {

            ForwardDesiredSpeed = Mathf.Min(MatchComponents.ballXZSpeed, speed);
            movimentValues.maxSpeedForReachBall = Mathf.Min(MatchComponents.ballXZSpeed, speed);
        }
        else
        {
            ForwardDesiredSpeed = Mathf.Lerp(Mathf.Min(MatchComponents.ballXZSpeed, speed), movimentValues.defaultMaxForwardSpeed, (BodyBallXZDistance) / 2f);
            movimentValues.maxSpeedForReachBall = 0;
        }
        
        //DesiredLookDirection = lookDir;

        //DesiredDirection = lookDir;
        playerComponents.movementCtrl.BotMove(Time.deltaTime);
        //playerComponents.movementCtrl.getAdjustedForwardVelocitySpeed(Time.deltaTime);
        playerComponents.movementCtrl.animator(Time.deltaTime);
        cameraPosition.setPositionLookingBall(Time.unscaledDeltaTime);
    }
    void FreelanceMode()
    {
        Animator anim = componentsPlayer.animatorPlayer;

        Transform trace = componentsPlayer.transModelo;
        Transform transModelo = componentsPlayer.transBody;

        Transform transCamera = componentsPlayer.transCamera;
        
        /*verticalAxes = movimentValues.velocityCurveSpeed.Evaluate(resistanceController.Value) * Input.GetAxis("Vertical");
        horizontalAxes = movimentValues.velocityCurveSpeed.Evaluate(resistanceController.Value) * Input.GetAxis("Horizontal");
        sprintAxes = movimentValues.velocityCurveSprint.Evaluate(resistanceController.Value) * Input.GetAxis("Fire1");*/
        float ballRadio = componentsPlayer.componentsBall.sphereCollider.radius * componentsPlayer.componentsBall.transBall.localScale.x;
        float bodyRadio = componentsPlayer.colliderPlayer.radius * componentsPlayer.transBody.localScale.x;
        float radio = ballRadio + bodyRadio;
        verticalAxes = Input.GetAxis("Vertical");
        horizontalAxes = Input.GetAxis("Horizontal");

        sprintAxes = resistanceController.resistanceVar.Value * sprint.sprint;

        Rigidbody rigBall = componentsPlayer.componentsBall.rigBall;
        Vector3 ballVelocity = rigBall.velocity;

        angle = FindAngle(Vector3.forward, new Vector3(horizontalAxes, 0, verticalAxes));
        Vector3 ballPos;
        if (Mathf.Abs(angle) < 10)
        {
            CullPassPoints cullPassPoints = MatchComponents.CullPassPoints;
            Vector3 ballPosition = MatchComponents.ballPosition;
            ballPosition.y = 0;
            Vector3 reachPosition = playerData.validReachPosition ? playerData.ballReachPosition : ballPosition;
            ballPos = ballPosition;
            
            
        }
        else
        {
            ballPos = MatchComponents.ballPosition;
            ballPos.y = 0;
        }
        Vector3 ballPosY0 = MyFunctions.setYToVector3(ballPos, 0);
        Vector3 bodyPos = transModelo.position;
        float axisMagnitude = Mathf.Clamp01(new Vector3(horizontalAxes, 0, verticalAxes).magnitude);
        vertical = axisMagnitude;
        Vector3 right = Vector3.Cross(Vector3.up, MyFunctions.setY0ToVector3(ballPosY0 - bodyPos));
        right.Normalize();
        TargetPosition = ballPosY0 - right * 0.3f;
        //TargetPosition = ballPosY0 + transCamera.TransformDirection(offsetPosition);
        //float distance = Vector3.Distance(ballPos, bodyPos + transModelo.right * 0.3f) / controllerDistance.maxDistance;
        float offset = radio + 0.3f;
        float d = BodyTargetXZDistance;
        float distance = Mathf.Clamp01(d - offset) / (controllerDistance.maxDistance);
        distance = distance < 0.001f ? 0 : distance;
        float speed = movementValues.defaultMaxForwardSpeed;
        
        if (Input.GetKeyDown(KeyCode.X))
        {
            movementValues.isDefensivePosition = !movementValues.isDefensivePosition;

        }
        if (movementValues.isDefensivePosition)
        {
            DesiredLookDirection = DesiredDirection;
            Vector3 dirRotated = Quaternion.AngleAxis(angle, Vector3.up) * DesiredDirection;
            DesiredDirection = dirRotated;
        }
        else if (vertical != 0)
        {
            //Time.timeScale = 0.5f;
            if (Mathf.Abs(angle) < 30)
            {
                TargetPosition = ballPosY0 + transCamera.TransformDirection(offsetPosition);
                Vector3 dirRotated = Quaternion.AngleAxis(angle, Vector3.up) * DesiredDirection;
                DesiredLookDirection = dirRotated;
                movimentValues.maxSpeedForReachBall = Mathf.Min(MatchComponents.ballXZSpeed, speed);
            }
            else
            {
                Vector3 dirRotated = Quaternion.AngleAxis(angle, Vector3.up) * DesiredDirection;
                DesiredLookDirection = dirRotated;
                DesiredDirection = dirRotated;
                movimentValues.maxSpeedForReachBall = 0;
            }
        }
        else
        {
            movimentValues.maxSpeedForReachBall = 0;
        }
        
        float magnitudeBallVelocity = Mathf.Clamp01(ballVelocity.magnitude / movimentValues.maxVelocityBall);
        targetVelocityBall = Mathf.Lerp(targetVelocityBall, magnitudeBallVelocity, Time.deltaTime * movimentValues.speedChangeVelocityBall);
        curveVelocityEvaluated = movimentValues.curveVelocity.Evaluate(targetVelocityBall);

        //float distance = movimentValues.distanceCurve.Evaluate(distance);

        speedRotation2 = movimentValues.speedRotationCurve.Evaluate((1 - getSpeedRotation1(verticalAxes, horizontalAxes) / 180));
        //verticalRig = speedRotation2 * vertical *Mathf.Lerp(curveVelocityEvaluated * movimentValues.maxVelocityBall, movimentValues.MaxForwardRunSpeed + movimentValues.MaxForwardSprintSpeed * sprintAxes, distance+Mathf.Abs(angle/180));

        if (d < ballScope && Mathf.Abs(angle) < 30)
        {
            vertical = 0;
            verticalRig = Mathf.Min(MatchComponents.ballXZSpeed, speed);
            movimentValues.maxSpeedForReachBall = Mathf.Min(MatchComponents.ballXZSpeed, speed);
        }
        else
        {
            verticalRig = vertical * (playerComponents.getRunSpeed() + playerComponents.getSprintSpeed() * sprintAxes);
        }
        LookTarget = false;
        ForwardDesiredSpeed = verticalRig;
        playerComponents.movementCtrl.rotation(Time.deltaTime);
        playerComponents.movementCtrl.getAdjustedForwardVelocitySpeed(Time.deltaTime);
        
        playerComponents.movementCtrl.animator(Time.deltaTime);
        cameraPosition.setPositionLookingBall(Time.deltaTime);
        /*
        forwardAnim = Mathf.Lerp(forwardAnim, (componentsPlayer.playerComponents.playerData.Speed) /movimentValues.MaxForwardRunSpeed,Time.deltaTime*10);
        float horizontalSpeed = getHorizontalSpeed(componentsPlayer.transBody.forward * verticalRig);
        float verticalSpeed = getVerticalSpeed(componentsPlayer.transBody.forward * verticalRig);
        sprintAnim = Mathf.Lerp(sprintAnim,(componentsPlayer.playerComponents.playerData.Speed - movimentValues.MaxForwardRunSpeed) / (movimentValues.MaxForwardSprintSpeed),Time.deltaTime*10);

        anim.SetFloat("vertical", verticalSpeed, 0.1f,Time.deltaTime * GeneralPlayerParameters.speedAnim);
        anim.SetFloat("horizontal", horizontalSpeed, 0.1f, Time.deltaTime * GeneralPlayerParameters.speedAnim);*/

    }
    private void FixedUpdate()
    {
        if (!componentsPlayer.scriptsPlayer.raycastWall.isHitting)
        {
            Vector3 trace = componentsPlayer.transModelo.forward;
            
            //componentsPlayer.rigBody.MovePosition(componentsPlayer.rigBody.position + componentsPlayer.transBody.forward * verticalRig * Time.fixedDeltaTime);
        }
        if (playerComponents != null)
        {
            playerComponents.movementCtrl.movement(Time.fixedDeltaTime);
            //playerComponents.movementCtrl.ApplyMovement(Time.fixedDeltaTime);
        }
    }
    
}

