using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityStandardAssets.Vehicles.Ball;

public class ControllerAim : PlayerComponent
{
    public string strAim;
    public string strTouchManaged, strJoyStickChangeAim, strJoyManaged;
    public ComponentsKeys keys;
    public ComponentsPlayer componentsPlayer;
    public ImageCtrl imagePosition,gunSightImage;
    delegate void Vector2Delegate(Vector2 value);
    event Vector2Delegate ValueChangeEvent;
    public Vector2 position;
    Vector2 positionMouse,defensePositionMouse;
    bool computer,computerTouchManaged;
    public ControllerSpeedMouse controllerSpeedAim;
    public ControllerDistance controllerDistance;
    public ControllerZoneAim controllerZoneAim;
    public Color colorEnable, colorDisable;
    bool aimEnable,aimIsClose;
    public ColorImage colorImage,defensePointColor;
    public GameObject eventsGObj;
    public EmptyEvent2 losePossession;
    public Image defensePoint;
    public LayerMask layerMask;
    public string defenseObjectTag;
    MyRaycastHit myRaycast;
    
    void Start()
    {
        MatchEvents.losePossession.AddListener(LosePossession);
        myRaycast = componentsPlayer.scriptsPlayer.raycastAim;
        defensePoint.enabled = false;
    }
    void Awake()
    {
        position = new Vector2(Screen.width / 2, Screen.height / 2);
        ValueChangeEvent += imagePosition.ValueChanged;
    }
    public void LosePossession()
    {
        playerMode = PlayerState.LookingBall;
    }
   
    void Update()
    {
       
        
    }
    private void LateUpdate()
    {
        if (playerMode.Equals(PlayerState.Free))
        {
            
            if (gunSightImage.image.enabled)
            {
                gunSightImage.hideImage();
            }
            if (colorImage.gameObject.activeSelf)
            {
                colorImage.gameObject.SetActive(false);
            }
            
            //DefenseKick();
        }
        else
        {
            if (defensePoint.enabled)
            {
                defensePoint.enabled = false;
            }
            PlaceSight();
        }
    }
    void checkAimIsClose()
    {
        if (controllerDistance.isClose2())
        {
            aimIsClose = true;
            if (playerMode != PlayerState.Free)
            {
                gunSightImage.showImage();
                colorImage.gameObject.SetActive(true);
            }
        }
        else
        {
            aimIsClose = false;
            if (playerMode != PlayerState.Free)
            {
                gunSightImage.hideImage();
                colorImage.gameObject.SetActive(false);
            }
        }
    }
    public void FixedUpdate()
    {
        if(playerMode == PlayerState.Free)
        {
            bool shotKickDown = playerInput.actions["ShotKick"].WasPressedThisFrame();
            bool shotKickPressed = playerInput.actions["ShotKick"].IsPressed();
            bool shotKickUp = playerInput.actions["ShotKick"].WasReleasedThisFrame();
        }
        else
        {
            checkAimIsClose();
            if (aimIsClose)
            {
                if (myRaycast.isHitting)
                {
                    if (!aimEnable)
                    {
                        aimEnable = true;
                        colorImage.SetColor(colorEnable);
                    }
                }
                else
                {
                    if (aimEnable)
                    {
                        aimEnable = false;
                        colorImage.SetColor(colorDisable);
                    }
                }

            }
            else
            {
                if (aimEnable)
                {
                    aimEnable = false;
                    colorImage.SetColor(colorDisable);
                }
            }
        }
        
        

    }
    void resetPosition(Vector2 pos)
    {
        position = pos;
        ValueChangeEvent?.Invoke(Vector2.zero);
        positionMouse = Vector2.zero;
    }
    public void MoveAim()
    {
        Vector3 ballPosScreen = componentsPlayer.camera.WorldToScreenPoint(componentsPlayer.componentsBall.transBall.position);
        float scaleBall = componentsPlayer.componentsBall.transBall.localScale.x;
        Vector3 ballLimitPosScreen = componentsPlayer.camera.WorldToScreenPoint(componentsPlayer.componentsBall.transCenterBall.position+Vector3.up* componentsPlayer.componentsBall.radio);
        float limit = Vector2.Distance(new Vector2(ballPosScreen.x, ballPosScreen.y),new Vector2(ballLimitPosScreen.x,ballLimitPosScreen.y));


        positionMouse = controllerZoneAim.ControlZoneAim(positionMouse, limit,Time.unscaledDeltaTime);
        Vector2 centerBall = new Vector2(ballPosScreen.x, ballPosScreen.y) - new Vector2(Screen.width / 2, Screen.height / 2);

        ValueChangeEvent?.Invoke(positionMouse + centerBall);
        position = positionMouse + new Vector2(ballPosScreen.x,ballPosScreen.y);
        
        
    }
    public void DefenseKick()
    {
        if (!defensePoint.enabled)
        {
            defensePoint.enabled = true;
        }
        if (controllerDistance.isClose2())
        {
            Camera camara = componentsPlayer.camera;
            RectTransform circuloUI = defensePoint.rectTransform;
            Transform balon = MatchComponents.ballTransform;
            // 1. Centro del círculo en pantalla
            Vector2 centroCirculo = RectTransformUtility.WorldToScreenPoint(
                null,
                circuloUI.position
            );

            // 2. Radio del círculo en píxeles
            float radioCirculo =
                circuloUI.rect.width * circuloUI.lossyScale.x / 2f;

            // 3. Centro del balón en pantalla
            Vector3 centroBalon = camara.WorldToScreenPoint(balon.position);

            if (centroBalon.z <= 0)
                return;

            // 4. Radio real del balón en unidades de mundo
            float radioMundo = ballRadio;

            // 5. Proyectar el radio del balón a píxeles
            Vector3 puntoBorde = balon.position + camara.transform.right * radioMundo;

            Vector3 bordePantalla = camara.WorldToScreenPoint(puntoBorde);

            float radioBalonPantalla = Vector2.Distance(
                new Vector2(centroBalon.x, centroBalon.y),
                new Vector2(bordePantalla.x, bordePantalla.y)
            );

            // 6. Distancia entre centros
            float distancia = Vector2.Distance(
                centroCirculo,
                new Vector2(centroBalon.x, centroBalon.y)
            );

            // 7. Comprobar si se superponen
            if (distancia <= radioCirculo + radioBalonPantalla)
            {
                Debug.Log("¡El balón toca el círculo!");
            }
        }
            
    }
    void PlaceSight()
    {
        Vector3 ballPosScreen = componentsPlayer.camera.WorldToScreenPoint(componentsPlayer.componentsBall.transBall.position);
        Vector2 centerBall = new Vector2(ballPosScreen.x, ballPosScreen.y) - new Vector2(Screen.width / 2, Screen.height / 2);
        gunSightImage.ValueChanged(centerBall);
    }
    public void CenterAim()
    {
        Vector3 ballPosScreen = componentsPlayer.camera.WorldToScreenPoint(componentsPlayer.componentsBall.transCenterBall.position);
        Vector2 centerBall = new Vector2(ballPosScreen.x, ballPosScreen.y) - new Vector2(Screen.width / 2, Screen.height / 2);
        ValueChangeEvent?.Invoke(centerBall);
        position = new Vector2(ballPosScreen.x, ballPosScreen.y);
        positionMouse = Vector2.zero;

    }

}
