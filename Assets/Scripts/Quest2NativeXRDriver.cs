using UnityEngine;
using UnityEngine.XR;

/// <summary>Native OpenXR input bridge: tracked head/hands, stick locomotion, trigger web shots, grip tether, and primary-button punches.</summary>
[RequireComponent(typeof(CharacterController))]
public class Quest2NativeXRDriver : MonoBehaviour
{
    public Transform head,leftHand,rightHand;
    public LayerMask webAnchorMask=~0;
    public float moveSpeed=3.2f,gravity=-18f,webRange=45f,swingAcceleration=18f,releaseBoost=1.04f,takeoffSpeed=9f,punchDamage=28f,snapTurnDegrees=30f,turnCooldown=.35f,lookTurnSpeed=110f,lookPitchSpeed=75f;
    public LineRenderer leftWeb,rightWeb;
    [Header("Aerial Tricks")] public AerialTrickController aerialTricks;
    [Header("Voice Interaction")] public QuestVoiceInteraction voiceInteraction;
    CharacterController motor; InputDevice hmd,left,right; float nextTurn,lookPitch; Vector3 velocity,leftAnchor,rightAnchor;
    Transform leftArmVisual,rightArmVisual;
    Quaternion leftArmBaseRotation,rightArmBaseRotation;
    bool leftArmBaseCached,rightArmBaseCached;
    float leftWebShotAt=-10f,rightWebShotAt=-10f,landingAt=-10f,takeoffAt=-10f; bool leftAttached,rightAttached,leftGripWas,rightGripWas,leftTriggerWas,rightTriggerWas,leftShotValid,rightShotValid,leftPrimaryWas,rightPrimaryWas,leftSecondaryWas,rightSecondaryWas,leftStickClickWas,rightBWas; float leftSecondaryDownAt; bool leftSecondaryLongHandled; float rightBDownAt; bool rightBLongHandled; VRInteractableProp heldProp; Vector3 previousPropTarget;
    void Awake(){motor=GetComponent<CharacterController>();if(!aerialTricks)aerialTricks=GetComponent<AerialTrickController>();var identity=GetComponent<SpiderVRIdentityAndMap>();if(!identity)identity=gameObject.AddComponent<SpiderVRIdentityAndMap>();if(!identity.playerHead)identity.playerHead=head;if(!GetComponent<TrainStopSequence>())gameObject.AddComponent<TrainStopSequence>();RefreshDevices();}
    void OnEnable(){RefreshDevices();Application.onBeforeRender+=TrackPoses;}
    void OnDisable(){Application.onBeforeRender-=TrackPoses;}
    void LateUpdate()
    {
        AnimateSuitArm(true);
        AnimateSuitArm(false);
    }
    void AnimateSuitArm(bool isLeft)
    {
        Transform anchor = isLeft ? leftHand : rightHand;
        if (!anchor) return;
        Transform visual = isLeft ? leftArmVisual : rightArmVisual;
        if (!visual)
        {
            visual = anchor.Find(isLeft ? "LeftSpiderArm" : "RightSpiderArm");
            if (isLeft) leftArmVisual = visual; else rightArmVisual = visual;
        }
        if (!visual) return;
        if (isLeft ? !leftArmBaseCached : !rightArmBaseCached)
        {
            if (isLeft) { leftArmBaseRotation = visual.localRotation; leftArmBaseCached = true; }
            else { rightArmBaseRotation = visual.localRotation; rightArmBaseCached = true; }
        }
        Quaternion baseRotation = isLeft ? leftArmBaseRotation : rightArmBaseRotation;
        float shot = Mathf.Exp(-Mathf.Max(0f, Time.time - (isLeft ? leftWebShotAt : rightWebShotAt)) * 13f);
        float landing = Mathf.Exp(-Mathf.Max(0f, Time.time - landingAt) * 8f);
        float takeoff = Mathf.Exp(-Mathf.Max(0f, Time.time - takeoffAt) * 6f);
        float side = isLeft ? 1f : -1f;
        float pitch = -shot * 24f + landing * 11f + takeoff * 8f;
        float roll = side * (shot * 15f + landing * 8f - takeoff * 9f);
        visual.localRotation = baseRotation * Quaternion.Euler(pitch, 0f, roll);
    }
    void TrackPoses()
    {
        if(hmd.isValid&&head){if(hmd.TryGetFeatureValue(CommonUsages.devicePosition,out Vector3 hp))head.localPosition=hp;if(hmd.TryGetFeatureValue(CommonUsages.deviceRotation,out Quaternion hr))head.localRotation=Quaternion.Euler(lookPitch,0f,0f)*hr;}
        UpdateHand(left,leftHand);UpdateHand(right,rightHand);
    }
    void RefreshDevices(){hmd=InputDevices.GetDeviceAtXRNode(XRNode.Head);left=InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);right=InputDevices.GetDeviceAtXRNode(XRNode.RightHand);}
    void Update()
    {
        if(!hmd.isValid||!left.isValid||!right.isValid)RefreshDevices();
        if(!XRStatus.HeadsetActive)return;
        SetFloorOrigin();
        if(hmd.isValid&&head){if(hmd.TryGetFeatureValue(CommonUsages.devicePosition,out Vector3 hp))head.localPosition=hp;if(hmd.TryGetFeatureValue(CommonUsages.deviceRotation,out Quaternion hr))head.localRotation=hr;}
        FollowHead();UpdateHand(left,leftHand);UpdateHand(right,rightHand);
        if(Frozen||!motor.enabled)return;
        Vector2 stick=Vector2.zero;if(left.isValid)left.TryGetFeatureValue(CommonUsages.primary2DAxis,out stick);
        Vector2 stuntStick=Vector2.zero; bool stuntClick=false; if(right.isValid){right.TryGetFeatureValue(CommonUsages.primary2DAxis,out stuntStick);right.TryGetFeatureValue(CommonUsages.primary2DAxisClick,out stuntClick);} if(aerialTricks && stuntClick)aerialTricks.TryStart(stuntStick,true);
        Vector2 turn=stuntClick?Vector2.zero:stuntStick;
        if(!stuntClick)
        {
            if(Mathf.Abs(turn.x)>.08f) transform.Rotate(Vector3.up,turn.x*lookTurnSpeed*Time.deltaTime,Space.World);
            if(Mathf.Abs(turn.y)>.08f) lookPitch=Mathf.Clamp(lookPitch-turn.y*lookPitchSpeed*Time.deltaTime,-65f,65f);
        }
        Vector3 planar=(head?head.forward:transform.forward);planar.y=0;planar.Normalize();Vector3 side=(head?head.right:transform.right);side.y=0;side.Normalize();
        Vector3 move=(planar*stick.y+side*stick.x)*moveSpeed;
        if(motor.isGrounded&&velocity.y<0)velocity.y=-1.5f;velocity.y+=gravity*Time.deltaTime;
        Vector3 swing=Vector3.zero;if(leftAttached)swing+=(leftAnchor-head.position).normalized*swingAcceleration;if(rightAttached)swing+=(rightAnchor-head.position).normalized*swingAcceleration;
        if(leftAttached||rightAttached){velocity+=swing*Time.deltaTime;Vector3 anchor=leftAttached&&rightAttached?(leftAnchor+rightAnchor)*.5f:(leftAttached?leftAnchor:rightAnchor);Vector3 rope=head.position-anchor;float dist=rope.magnitude;if(dist>webRange){leftAttached=false;rightAttached=false;}else if(dist>3f){Vector3 radial=rope.normalized;float outward=Vector3.Dot(velocity,radial);if(outward>0)velocity-=radial*outward;}}
        // Grounded: direct stick control. Airborne: keep swing momentum and only steer gently.
        if(motor.isGrounded&&!leftAttached&&!rightAttached){velocity.x=move.x;velocity.z=move.z;}
        else{Vector3 flat=new Vector3(velocity.x,0,velocity.z);float limit=Mathf.Max(flat.magnitude,moveSpeed);flat=Vector3.ClampMagnitude(flat+move*(2f*Time.deltaTime),limit);velocity.x=flat.x;velocity.z=flat.z;}
        bool groundedBeforeMove = motor.isGrounded;
        CollisionFlags moveFlags = motor.Move(velocity*Time.deltaTime);
        if((moveFlags&CollisionFlags.Above)!=0&&velocity.y>0)velocity.y=0;
        if(!groundedBeforeMove && (moveFlags&CollisionFlags.Below)!=0)
        {
            float impact = Mathf.Clamp01(Mathf.Abs(velocity.y)/18f);
            if(impact > .18f) ProceduralCombatVFX.Burst(transform.position + Vector3.up*.08f, new Color(.72f,.78f,.86f), .25f + impact*.55f);
            if(impact > .28f) { PulseHaptics(left,.22f,.07f); PulseHaptics(right,.22f,.07f); }
            landingAt = Time.time;
            velocity.y = -1.5f;
        }
        bool wasSwinging=leftAttached||rightAttached;
        HandleGrip(left,leftHand,ref leftAttached,ref leftAnchor,ref leftGripWas,leftWeb);
        HandleGrip(right,rightHand,ref rightAttached,ref rightAnchor,ref rightGripWas,rightWeb);
        HandleThrowableProps();
        bool lt=false,rt=false;if(left.isValid)left.TryGetFeatureValue(CommonUsages.triggerButton,out lt);if(right.isValid)right.TryGetFeatureValue(CommonUsages.triggerButton,out rt);
        if(lt&&!leftTriggerWas)ShootWeb(leftHand,ref leftShotValid,ref leftAnchor,left);
        if(rt&&!rightTriggerWas)ShootWeb(rightHand,ref rightShotValid,ref rightAnchor,right);
        leftTriggerWas=lt;rightTriggerWas=rt;
        // A trigger shot not followed by grip expires, so no stale line or far-away anchor remains.
        if(lt||rt)shotExpires=Time.time+1.5f;
        if(Time.time>shotExpires){if(!leftAttached)leftShotValid=false;if(!rightAttached)rightShotValid=false;}
        if(heldProp){leftAttached=rightAttached=leftShotValid=rightShotValid=false;} // hands are full
        if(!wasSwinging&&motor.isGrounded&&((leftAttached&&leftAnchor.y>head.position.y+3f)||(rightAttached&&rightAnchor.y>head.position.y+3f)))
        {
            velocity.y=takeoffSpeed;
            ProceduralCombatVFX.Burst(motor.transform.position + Vector3.up*.12f, new Color(.8f,.9f,1f), .32f);
            takeoffAt = Time.time;
            PulseHaptics(left,.3f,.08f); PulseHaptics(right,.3f,.08f);
        }
        bool lp=false,rp=false;if(left.isValid)left.TryGetFeatureValue(CommonUsages.primaryButton,out lp);if(right.isValid)right.TryGetFeatureValue(CommonUsages.primaryButton,out rp);
        if(lp&&!leftPrimaryWas)Punch(leftHand);if(rp&&!rightPrimaryWas)Punch(rightHand);leftPrimaryWas=lp;rightPrimaryWas=rp;
        bool ls=false,rs=false,leftStickClick=false;if(left.isValid){left.TryGetFeatureValue(CommonUsages.secondaryButton,out ls);left.TryGetFeatureValue(CommonUsages.primary2DAxisClick,out leftStickClick);}if(right.isValid)right.TryGetFeatureValue(CommonUsages.secondaryButton,out rs);
        bool buttonB = rs;
        bool tricksEnabled = PlayerPrefs.GetInt("SpiderVR_ButtonBTricks", 1) == 1;
        if(buttonB && !rightBWas) { rightBDownAt=Time.time; rightBLongHandled=false; }
        if(buttonB && !rightBLongHandled && Time.time-rightBDownAt>=.65f)
        {
            rightBLongHandled=true;
            if(voiceInteraction) voiceInteraction.StartListening();
        }
        if(!buttonB && rightBWas && !rightBLongHandled && tricksEnabled && aerialTricks)
            aerialTricks.TryStart(Vector2.up, true);
        rightBWas = buttonB;
        if(ls&&!leftSecondaryWas){leftSecondaryDownAt=Time.time;leftSecondaryLongHandled=false;}
        if(ls&&!leftSecondaryLongHandled&&Time.time-leftSecondaryDownAt>=.85f){leftSecondaryLongHandled=true;var identity=GetComponent<SpiderVRIdentityAndMap>();if(identity)identity.ToggleMask();}
        if(!ls&&leftSecondaryWas&&!leftSecondaryLongHandled){var suits=GetComponent<VRSuitSelector>();if(suits)suits.Cycle();}
        if(rs&&!rightSecondaryWas && !tricksEnabled){var ui=FindObjectOfType<PrototypeBossFightUI>();if(ui)ui.TryPrimaryInteraction();}
        if(leftStickClick&&!leftStickClickWas){var symbiote=GetComponent<SymbioteVRAbility>();if(symbiote)symbiote.Activate();}
        leftSecondaryWas=ls;rightSecondaryWas=rs;leftStickClickWas=leftStickClick;
        Draw(leftWeb,leftHand,leftAttached||leftShotValid,leftAnchor);Draw(rightWeb,rightHand,rightAttached||rightShotValid,rightAnchor);
    }
    float shotExpires;
    bool floorSet;
    void SetFloorOrigin()
    {
        if(floorSet)return;
        var inputs=new System.Collections.Generic.List<XRInputSubsystem>();SubsystemManager.GetInstances(inputs);
        foreach(var i in inputs)if(i.TrySetTrackingOriginMode(TrackingOriginModeFlags.Floor))floorSet=true;
    }
    void UpdateHand(InputDevice d,Transform t){if(!t||!d.isValid)return;if(d.TryGetFeatureValue(CommonUsages.devicePosition,out Vector3 p))t.localPosition=p;if(d.TryGetFeatureValue(CommonUsages.deviceRotation,out Quaternion q))t.localRotation=q;}
    void ShootWeb(Transform hand,ref bool shotValid,ref Vector3 anchor,InputDevice device)
    {
        if(!hand)return;
        if(Physics.Raycast(hand.position,hand.forward,out RaycastHit hit,webRange,webAnchorMask,QueryTriggerInteraction.Ignore)){
            anchor=hit.point;shotValid=true;
            ProceduralCombatVFX.Burst(hand.position + hand.forward*.22f, Color.white, .2f);
            if (hand == leftHand) leftWebShotAt = Time.time; else rightWebShotAt = Time.time;
            PulseHaptics(device,.58f,.09f);bool grip=false;if(device.isValid)device.TryGetFeatureValue(CommonUsages.gripButton,out grip);if(grip){if(hand==leftHand)leftAttached=true;else rightAttached=true;}}
    }
    void HandleGrip(InputDevice d,Transform hand,ref bool attached,ref Vector3 anchor,ref bool was,LineRenderer line)
    {
        bool pressed=false;if(d.isValid)d.TryGetFeatureValue(CommonUsages.gripButton,out pressed);
        if(pressed&&!was&&!attached&&hand)
        {
            bool shot=hand==leftHand?leftShotValid:rightShotValid;
            if(!shot&&Physics.Raycast(hand.position,hand.forward,out RaycastHit hit,webRange,webAnchorMask,QueryTriggerInteraction.Ignore)){anchor=hit.point;shot=true;if(hand==leftHand)leftShotValid=true;else rightShotValid=true;}
            if(shot)attached=true;
        }
        if(!pressed&&was){if(attached){attached=false;velocity*=releaseBoost;}if(hand==leftHand)leftShotValid=false;else rightShotValid=false;}
        was=pressed;
    }

    void HandleThrowableProps()
    {
        bool lg=false,rg=false;if(left.isValid)left.TryGetFeatureValue(CommonUsages.gripButton,out lg);if(right.isValid)right.TryGetFeatureValue(CommonUsages.gripButton,out rg);
        Vector3 target=(leftHand.position+rightHand.position)*.5f+(head?head.forward:transform.forward)*.38f;
        if(lg&&rg&&heldProp==null)
        {
            VRInteractableProp[] props=FindObjectsOfType<VRInteractableProp>();float best=1.5f;VRInteractableProp choice=null;
            foreach(var p in props){float d=Mathf.Min(Vector3.Distance(p.transform.position,leftHand.position),Vector3.Distance(p.transform.position,rightHand.position));if(d<best){best=d;choice=p;}}
            if(choice){heldProp=choice;heldProp.NativeBeginHold();previousPropTarget=heldProp.transform.position;}
        }
        if(heldProp)
        {
            if(lg&&rg){Vector3 handVelocity=(target-previousPropTarget)/Mathf.Max(Time.deltaTime,.001f);heldProp.NativeUpdateHold(target);previousPropTarget=target;}
            else{Vector3 throwVelocity=(target-previousPropTarget)/Mathf.Max(Time.deltaTime,.001f);heldProp.NativeThrow(throwVelocity);heldProp=null;}
        }
    }
    static void PulseHaptics(InputDevice device,float amplitude,float duration)
    {
        if (!device.isValid) return;
        if (device.TryGetHapticCapabilities(out HapticCapabilities capabilities) && capabilities.supportsImpulse)
            device.SendHapticImpulse(0, amplitude, duration);
    }

    public bool Frozen { get; set; }
    public void ResetMotion()
    {
        velocity=Vector3.zero;leftAttached=rightAttached=leftShotValid=rightShotValid=false;
        if(leftWeb)leftWeb.enabled=false;if(rightWeb)rightWeb.enabled=false;
        if(heldProp){heldProp.NativeThrow(Vector3.zero);heldProp=null;}
    }
    // Keep the capsule under the headset so room-scale steps reach pickups and markers.
    void FollowHead()
    {
        if(!head||head.localPosition.y<.5f)return;
        motor.height=Mathf.Clamp(head.localPosition.y+.1f,1f,2.2f);
        motor.center=new Vector3(head.localPosition.x,motor.height*.5f,head.localPosition.z);
    }
    public void AddTrickImpulse(Vector3 impulse){velocity+=impulse;}
    void Punch(Transform hand)
    {
        if(!hand)return;
        BossCombatant boss=null;
        foreach(var c in Physics.OverlapSphere(hand.position,.3f,~0,QueryTriggerInteraction.Ignore)){boss=c.GetComponentInParent<BossCombatant>();if(boss)break;}
        if(!boss&&Physics.SphereCast(hand.position,.22f,hand.forward,out RaycastHit hit,2.5f,~0,QueryTriggerInteraction.Ignore))boss=hit.collider.GetComponentInParent<BossCombatant>();
        if(boss)boss.TakeDamage(punchDamage);
    }
    void Draw(LineRenderer line,Transform hand,bool attached,Vector3 anchor){if(!line||!hand)return;line.enabled=attached;if(attached){line.positionCount=2;line.SetPosition(0,hand.position);line.SetPosition(1,anchor);}}
}
