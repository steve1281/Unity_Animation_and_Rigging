----

[TOC]

----

# Unity Animations: Simple Animation and Animation Rigging
<pre style="background-color: #1a1a1a; color: #ffffff; padding:15px; margin:5px">
Two parts.  

First, animate a simple coin. Have it spin, have it bob up and down.

Second, add rigging to an existing model, show how it can be manipulated.

</pre>

## Unity, quick reminder of QWERTY tools:

| Command | Tool/Mode | Description |
| :--- | :--- | :--- |
| **Q** | Hand | For panning and navigating the Scene view. |
| **W** | Move | For translating (moving) objects along their X, Y, and Z axes. |
| **E** | Rotate | For rotating objects around their local or global axes. |
| **R** | Scale | For uniformly or non-uniformly scaling (stretching/resizing) objects. |
| **T** | Rect Transform | Primarily used for UI elements and 2D objects. |
| **Y** | Transform | A combination of the Move, Rotate, and Scale tools in a single gizmo. |

# Housekeeping
- I am using 6000.4.10f1 (Supported)
- Universal Render Pipeline is active
- In my notes, I  refer to panels as:

| &nbsp; Panel Name &nbsp; | &nbsp; Short Form &nbsp; | &nbsp; Description &nbsp; |
| :--- | :--- | :--- |
| &nbsp; Scene | &nbsp; **S** | &nbsp; Where you can drag objects and build 3D scene |
| &nbsp; Hierarchy | &nbsp; **H** | &nbsp;  See objects and their inheritance |
| &nbsp; Inspector | &nbsp; **I** | &nbsp; Detailed information on components for selected object &nbsp;|
| &nbsp; Project | &nbsp; **P** | &nbsp;  See resources relative to file directory |
| &nbsp; Game | &nbsp; **G** | &nbsp; Where the game is played |

## Create Project
- create a 3D (URP) Core project
- Name: Unity_Animation_And_Rigging
- [+ Create project]
- Wait
- Remove the Readme Assets from URP

# Part 1: Animate a Coin
## Credit to:
- link: [based on](https://youtu.be/JVFg9g4f-ME?si=V1oVVwZoZiO1nmhz)
- Author: https://www.youtube.com/@KetraGames

## Create an environment
- H, Main Camera
    - Position: 0 1 10
    - Rotation: 0 180 0 
    - Scale: 1 1 1
- rclick H; create 3D-Cube, rename Ground
    - Position: 0 0.1 0
    - Rotation: 0 0 0 
    - Scale: 50 0.2 50
    - drag P, Assets, Materials, Yellow (or Green) onto Ground
- Materials
    - rclick P, Assets; create folder Materials
    - rclick P, Assets, Materials; create Material - name Red, Base Map: Red
    - rclick P, Assets, Materials; create Material - name Green, Base Map: Green
    - rclick P, Assets, Materials; create Material - name Blue, Base Map: Blue
    - rclick P, Assets, Materials; create Material - name Yellow, Base Map: Yellow
    - rclick P, Assets, Materials; create Material - name Cyan, Base Map: Cyan
    - rclick P, Assets, Materials; create Material - name Magenta, Base Map: Magenta
- drag Green onto H, Ground

## Resources
- grab something to rotate; I choose coin from Free3D
- rclick P, Assets; create folder \_freed3d\_coin
- copy files into P, Assets, \_free3d\_coin
<pre style="background-color: #1a1a1a; color: #ffffff; padding:15px; margin:5px">
coin.fbx
gold.jpg  
coin-texture.jpg
</pre>


## Create a Coin Prefab
- rclick H; create empty; rename Coin Holder
    - Position: 0 2 0
    - Rotation: 0 0 0
    - Scale:   100 100 100
- drag P, Assets, \_free3d\_coin (fbx) onto H, Coin Holder
    - Position: 0 0 0 
    - Rotation: 0 0 0
    - Scale:    1 1 0.15
      <img src="044-Initial_Coin.png" width="400">
- rclick P, Assets; create folder; rename Prefabs
- drag H, Coin Holder onto P, Assets, Prefabs


## Create Spin and Bob Animation
- rclick P, Assets; create folder Animations
- H, Coin Holder; Window-Animation-Animation
    - [Create]
    - navigate to Assets, Animations; save as: Animations, Coin Idle.anim

- Click [Add Property], coin, Transform, Rotation \+
<img src="044-Adding_Property_To_Animation.png" width="400">
- first glitch; the video says we have a keyframe at start and end
- we don't have on at the end
- in the animation, the end key frame appears at 1:00
- so, enter in 60 (60fps), and press the white diamond to add a keyframe (I guess)
<img src="044-Add_Key_Frame.png" width="400">

### Rotation animation
- at 0, coin:Rotation, Rotation.y, 0
- at 60, coin:Rotation, Rotation.y, 360
- note: you can use the >| to jump to next key frame
- you can press the play button, and observe the rotation; its too fast
- use mouse wheel to zoom out the timescale
- zoom out until you see the 10 second marker
- drag the 1 second (60 frame) to the 10 second (600 frame)
- now if you press play it will rotate much slower

### Fix the pause
- observe that the coin slows down at the end
- you want a constant speed
- this is due to the animation "curve"
- select the Curves tab, located bottom right of the Animation panel
<img src="044-Default_Animation_Curve.png" width="400" height="600">
- we want it to be linear, so it doesn't slow down
- select Rotation.y
- right click first keyframe on curve: Both Tangents Linear
- right click second keyframe on curve: Both Tangents Linear
- play, observe the coin spins at a constant rate

### Add Bob Animation
- select the Dopesheet
- Click [Add Property], coin, Transform, Position \+
- again, no magical auto key frame
- so, select coin: Position, 600, press <> \+
- (like before)
- (author starts on about "easy way", pressing record (its not))
- select coin:Position, Position.y
- 2.5 seconds is 150 frames, 
- select coin: Position, 150, press <> \+
- set coin:Position, Position.y: -0.005
- (note: my coin is scaled)
- select coin: Position, 300, press <> \+
- set coin:Position, Position.y: 0.005
- select coin: Position, 450, press <> \+
- set coin:Position, Position.y: -0.005
- note, this will give us two bobs per rotation 
<img src="044-Rotating_Coin.gif" width="400">
- Update Prefab
    - H, CoinHolder, Overrides; Apply All
- Observe Animator tab, see our states (Coin Idle)
- we can, and may. create more states, but this ends bob/weave

----

# Part 2: Animation Rigging
- [based on](https://www.youtube.com/watch?v=Htl7ysv10Qs)
- author: https://www.youtube.com/@Brackeys
- note: this is a very old (4+ years) demo (version 2020.1)

## Some cleanup/setup
- rclick P, Assets, Scenes, SampleScene; rename CoinScene
- rclick P, Assets, Scenes; create scene; name RiggingScene
- drag H, Ground into P, Assets, Prefabs
- dclick P, Assets, Scenes, RiggingScene
- drag P, Assets, Prefabs, Ground onto H

## What is an animated thing in unity?
- a base object with a Animator
- with a child Mesh  
- with a child Skeleton (aka Rig)
    - a hierarchy of game objects that make up the bones
- the Animator moves the bones, the mesh is moved by the bones
- Animation rigging adds another rig, which we can manipulate in code


 
## Install Animation Rigging
- Package Manager
    - Unity Registry; search for Animation Rigging
    - find:
<pre style="background-color: #1a1a1a; color: #ffffff; padding:15px; margin:5px">
Animation Rigging 
1.4.1 . January 17, 2026 
From Unity Registry by Unity Technologies
</pre>
   - [Install] ; Wait

## Get a model 
- One approach: Asset Store
    - [link](http://assetstore.unity.com/packages/3d/characters/creatures/dungeon-skeletons-demo-71087)
    - its from 2016, comes with idle, walk, and attack animations
    - download, import
    - P, Assets, DungeonCharacters; rename \_DungeonCharacters
- drag P, Assets, \DungeonCharacters, Skeletons_demo, models, DungeonSkeleton\_demo onto H; rename Skeleton
- rclick P, Assets, Animations; create Animation, Animator Controller; rename Skeleton
- drag  P, Assets, Animations, Skeleton onto H, Skeleton
- click Animator Tab
- drag P, Assets, \_DungeonCharacters, Skeletons\_demo, animation, * into Animator tab
- rename animations to attack, idle and walk
- make idle the default
<img src="044-Initial_Skeleton_Animator.png" width="400">
- if run, you should see the skeleton idle
- drag H, Skeleton onto P, Assets, Prefabs
- Or: use custom package: Kenney\_Medium\_All\_jump\_idle\_run.unitypackage
    - drag P, Assets, \_kenney, Prefabs, SkaterFemale onto H; rename Character
    - drag Character into P, Assets, Prefabs  (as a Variant)
    - assign Animator to NPCController script
    

## Fix rendering of old models
- Edit-Rendering-Materials-Convert All Built In Materials to Current SRP
- extract materials
- re-assign materials

## Add Bone Render 
- animation rigging to show some of the bones that are making up our character
- H, Character; Animation Rigging - Bone Renderer Setup
- Observe: adds a component that references all of the transforms
<img src="044-Bone_Renderer.png" width="400">
## add extra Rig
- H, Character; Animation Rigging, Rig Setup
- adds a Rig Builder
- adds a Rig 1 under Character
- rclick H, Character, Rig 1; create Empty; rename HeadAim
    - add comp; Animation Rigging > MultiAim Constraint
    - drag Bip001 Head into Constrained Object:
    - Aim Axis: Y
    - Up Axis: Y (not mentioned in author video?)
- rclick Rig 1, Head Aim; create Empty; rename Target
- bottom right corner of scene, click the \+ 
<img src="044-Assign_Gizmo_To_Target.png" width="400">
    - click selector, search for effect, select Ball Effector
    - size to 0.2
- H, Character, Rig 1, Head Aim
    - Source Objects: \+. drag in H, Character, Rig 1, HeadAim, Target
    - Min Limit: -100
    - Max Limit: 100
<img src="044-Head_Tracking_demo.gif" width="400">
- H, Character, Rig 1, HeadAim, Target
    - Position: 0 1.8 0   (note: top of the head)
    - Rotation: 0 0 0
    - Scale: 1 1 1 
### Run Test
- move the Target around
- observe the head follow it.
- observe its a little odd; the body should move as well, a little




## Extend Rotation to Spine
- dupe H, Character, Rig 1, HeadAim; rename ChestAim
    - delete Target
- drag H, Character, Rig 1, HeadAim, Target to be child of Rig 1
- H, Character, Rig 1, ChestAim
    - Source; Constrained Object: Bip001 Spine 1
    - Weight: 0.2
- run, should give the movement a full body feel


## Add a Two Bone Rig on the Left Arm
- rename H, Character, Rig 1 to Head Rig
- H, Character; Animation Rigging - Rig Setup
- rename Rig 1 to Arm Rig
- rclick H, Character, Arm Rig; create empty, name: Arm Mover
    - add comp: Animation > Two Bone IK Constraint
    - Root: L UpperArm
    - Mid: L Forearm
    - Tip: L Hand
- rclick H, Character, Arm Rig, Arm Mover; create empty; rename Target Arm
- click Target_Arm, ctrl click Bip001 L Hand, Animation Rigging, Align transform
- give this a gizmo; square effector; .3
- H, Character, Arm Rig; Arm Mover
    - Target: Target Arm

## Save Prefab
- H, Character
    - Overrides, Apply All


# Part 3 Create a mini game

- drop come coins on the ground, had the Character look and point at them
- have a VR player run around collecting coins
- once the coin is collected, have the Character update it looking and pointing

##  Character and a Coin in a scene
### Environment Setup
- rclick P, Assets, Scenes; create Scene - Scene; rename Game
- drag P, Assets, Prefabs, Ground onto H
- drag P, Assets, Prefabs, Character Variant onto H; rename Character
    - Position: 0 0.1 0
    - Rotation: 0 0 0
    - Scale: 1 1 1
- drag P, Assets, Prefabs, Coin Holder onto H; rename Coin
    - Position: 0 1 5
    - Rotation: 0 0 0
    - Scale: 50 50 50
- H, Main Camera
    - Position: 0 2 20
    - Rotation: 0 180 0
    - Scale: 1 1 1
### Add GameManager script
<pre style="background-color: #1a1a1a; color: #ffffff; padding:15px; margin:5px">
this script should track coin spawn points, and provide spawn logic

</pre>
- rclick H; create empty; rename GameManager
- rclick P, Assets; create folder, rename Scripts
- rclick P, Assets, Scripts; create MonoBehaviourScript, name GameManager
- wait
- drag P, Assets, Scripts, GameManager to H, GameManager
- open GameManager in VS (dclick it)
<pre style="background-color: #1a1a1a; color: #ffffff; padding:15px; margin:5px">
    [Header("Coin Data")]
    [Tooltip("Spawn Points for the Coin")]
    [SerializeField] private List<Transform> coinTransformList;
    [Tooltip("Current Coin Location")]
    private GameObject currentCoin;
    [SerializeField] private GameObject coinPrefab;


    [Header("Tracking Target")]
    [SerializeField] private Transform armTarget; 
    private Transform lastKnownCoin = null;

    public static GameManager instance;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    void Start()
    {
        SpawnRandomCoin();
        Cursor.lockState = CursorLockMode.Locked;
    }
    public void SpawnRandomCoin()
    {
        int randomCoinTransform = Random.Range(0, coinTransformList.Count);
        Transform selectedCoin = coinTransformList[randomCoinTransform];

        currentCoin = Instantiate(coinPrefab, selectedCoin.position, selectedCoin.rotation);
        currentCoin.tag = "Coin";

        armTarget.position = selectedCoin.position;
        lastKnownCoin = currentCoin.transform;
    }
    public Transform GetCoinTransform()
    {
        return lastKnownCoin;
    }
</pre>
- Note: to simplify world positioning
- move H Character, Arm Rig, Arm Mover, Target Arm to H
- rclick H; create empty; rename Coin Spawn Points
- rclick H, Coin Spawn Points; create empty; rename CoinSpawn_0
    - Position: -20 3 20
- rclick H, Coin Spawn Points, CoinSpawn_0; dupe; rename CoinSpawn_1
    - Position: 0 3 20
- rclick H, Coin Spawn Points, CoinSpawn_0; dupe; rename CoinSpawn_2
    - Position: 20 3 20
- rclick H, Coin Spawn Points, CoinSpawn_0; dupe; rename CoinSpawn_3
    - Position: -20 3 10
- rclick H, Coin Spawn Points, CoinSpawn_0; dupe; rename CoinSpawn_4
    - Position: 0 3 10
- rclick H, Coin Spawn Points, CoinSpawn_0; dupe; rename CoinSpawn_5
    - Position: 20 3 10
- rclick H, Coin Spawn Points, CoinSpawn_0; dupe; rename CoinSpawn_6
    - Position: -20 3 -10
- rclick H, Coin Spawn Points, CoinSpawn_0; dupe; rename CoinSpawn_7
    - Position: 0 3 -20
- rclick H, Coin Spawn Points, CoinSpawn_0; dupe; rename CoinSpawn_8
    - Position: 20 3 -20
- assign these to the script
<img src="044-Assign_CoinSpawns_To_Script.png" width="400">
- drag P, Assets, Prefabs, Coin Holder into H, GameManager, Coin Prefab
- drag H, Character, Arm Rig, Arm Mover, Target Arm into H, GameManager
- H, any
    - Tag, Add Tag, \+. Coin, [Save]

### Add/Modify NPCController script
<pre style="background-color: #1a1a1a; color: #ffffff; padding:15px; margin:5px">
    public Animator animator;

    Dictionary<NPCAnimationState, String> behaviors = new()
    {
        {NPCAnimationState.Idle, "isIdling" },
        {NPCAnimationState.Jump, "isJumping" },
        {NPCAnimationState.Run, "isMoving" }
    };
    public enum NPCAnimationState
    {
        Idle, Jump, Run
    }

    [SerializeField] private NPCAnimationState initialState = NPCAnimationState.Idle;
    private NPCAnimationState currentState;

    void Start()
    {
        SetState(initialState);
    }
    private void Update()
    {
        transform.LookAt(GameManager.instance.GetCoinTransform());
    }
    public void SetState(NPCAnimationState state)
    {
        if (animator == null) return;
        animator.SetBool(behaviors[currentState], false);
        animator.SetBool(behaviors[state], true);
        currentState = state;
    }
</pre>

### Add A Player
- drag in P, Assets, _kenney, Prefabs, SkaterMale Variant; rename Player
    - Position 0 0 10
    - Rotation: 0 180 0
    - Scale: 1.0 1.0 1.0
    - remove NPC Controller Script
- rclick H, Player; create empty, rename Camera Offset
    - Position: 0 2.75 1
    - Rotation: 0 0 0
    - Scale: 1 1 1
- drag H, Main Camera onto H, Player, Camera Offset
    - Position: 0 0 0
    - Rotation: 0 0 0
    - Scale: 1 1 1
- H, Player; add component Character Controller
    - Center: 0 1.5 0
    - Radius: 0.3
-- add a PlayerController Script
- rclick P, Assets, Scripts; create MonoBehaviour Script PlayerController
- drag P, Assets, Scripts, PlayerController onto Player
- open PlayerController
<pre style="background-color: #1a1a1a; color: #ffffff; padding:15px; margin:5px">
    [Header("Movement Items")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private CharacterController charCon;
    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private InputActionReference lookAction;

    [Header("Camera Data")]
    [SerializeField] private Camera theCam;

    [Header("Locomotion Tuning")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float jumpForce;
    [SerializeField] private float minLookAngle;
    [SerializeField] private float maxLookAngle;
    [SerializeField] private float lookSpeed;

    private float ySpeed;
    private float horiRot;
    private float vertRot;
</pre>
- save, unity
- set values
<img src="044-Player_Controller_Script.png" width="400">
- open PlayerController script
- changes to Update to poll for movement
<pre style="background-color: #1a1a1a; color: #ffffff; padding:15px; margin:5px">
        Vector2 lookInput = lookAction.action.ReadValue();

        // left/right 
        horiRot += lookInput.x * Time.deltaTime * lookSpeed;
        transform.rotation = Quaternion.Euler(0f, horiRot, 0f);

        // up/down
        vertRot -= lookInput.y * Time.deltaTime * lookSpeed;
        vertRot = Mathf.Clamp(vertRot, minLookAngle, maxLookAngle);
        theCam.transform.localRotation = Quaternion.Euler(vertRot, 0f, 0f);


        Vector2 moveInput = moveAction.action.ReadValue();

        Vector3 vertMove = transform.forward * moveInput.y;
        Vector3 horiMove = transform.right * moveInput.x;

        Vector3 moveAmount = horiMove + vertMove;
        moveAmount = moveAmount.normalized;
        moveAmount = moveAmount * moveSpeed;

        if (charCon.isGrounded)
        {
            ySpeed = 0f;

            if (jumpAction.action.WasPressedThisFrame())
            {
                ySpeed = jumpForce;
            }
        }

        ySpeed = ySpeed + (Physics.gravity.y * Time.deltaTime);

        moveAmount.y = ySpeed;
        charCon.Move(moveAmount * Time.deltaTime);



</pre>

- drag H, Character, Head Rig, Target to H; rename Target Head
- open GameManager
- 
<pre style="background-color: #1a1a1a; color: #ffffff; padding:15px; margin:5px">
    [Header("Tracking object for NPC to track player")]
    [SerializeField] private Transform headTarget;
</pre>
- end of update
<pre style="background-color: #1a1a1a; color: #ffffff; padding:15px; margin:5px">
        headTarget.position = new Vector3(transform.position.x, 3.0f, transform.position.z);

    }
</pre>
- save, and assign Player, Head Target
- H, Character, Head Rig, HeadAim ; Aim Axis: Z
- H, Character, Head Rig, ChestAim ; Aim Axis: Z



### Coin Collection

- dclick P, Assets, Prefabs, Coin Holder
    - add comp; Sphere Collider; Radius: 0.02
    - Layer, Add Layer, Coins
    - Layer: Coins (this object only)
    - is Trigger [x]
- open PlayerController script

<pre style="background-color: #1a1a1a; color: #ffffff; padding:15px; margin:5px">
    [Header("Coin info")]
    [SerializeField] private int coinCnt = 0;
...
    private void OnTriggerEnter(Collider other)
    {
        // Check if the object we collided with is tagged as "Coin"
        if (other.CompareTag("Coin"))
        {
            coinCnt++;
            Debug.Log("Collected Coin");
            Destroy(other.gameObject);
            GameManager.instance.SpawnRandomCoin();
        }
    }
</pre>


### Add a UI
- rclick H, create UI canvas- Canvas; rename UI Canvas
- the system automatically brings in an EventSystem. For now, make it a child of UI Canvas.
    - UI Scale Mode: Scale with Screen Size.
    - Reference Resolution: 1920 1080
- dclick H, UI Canvas (to focus on it)
- 2D mode
- UI Canvas, Add UI Image, rename Center Dot
    - Width: 5 Height 5
- save, run
- observe a little white dot that tells us where we are looking
- rclick H, UI Canvas; Text; Import TMP Essentials; rename Score Label
    - Text: Score:
    - Color: Black
- dupe Score Label; rename Score
    - Test: 9999
- open PlayerController
<pre style="background-color: #1a1a1a; color: #ffffff; padding:15px; margin:5px">

    [Header("Score")]
    [SerializeField] private TextMeshProUGUI scoreValue;

...
    void Start()
    {
        scoreValue.text = coinCnt.ToString();
    }
...
    private void OnTriggerEnter(Collider other)
    {
        // Check if the object we collided with is tagged as "Coin"
        if (other.CompareTag("Coin"))
        {
            coinCnt++;
            scoreValue.text = coinCnt.ToString();
            Debug.Log("Collected Coin");
            Destroy(other.gameObject);
            GameManager.instance.SpawnRandomCoin();
        }
    }
</pre>


### Add a ding sound when coin picked up
- rclick P, Assets; create folder Sounds
- drag ding-sound-effect_2.mp3 into P, Assets, Sounds
- (or equivalent)
- H, Player; add component: Audio Source
    - Play On Awake [ ]
- open PlayerController script

<pre style="background-color: #1a1a1a; color: #ffffff; padding:15px; margin:5px">
    [Header("Sound")]
    [SerializeField] private AudioClip dingSound;
    private AudioSource audioSource;

...
    void Start()
    {
        scoreValue.text = coinCnt.ToString();
        audioSource = GetComponent<AudioSource>();
    }
...

    private void OnTriggerEnter(Collider other)
    {
        // Check if the object we collided with is tagged as "Coin"
        if (other.CompareTag("Coin"))
        {
            if (audioSource != null && dingSound != null)
            {
                // PlayOneShot is best for sound effects as it prevents overlapping audio distortion
                audioSource.PlayOneShot(dingSound);
            }

            coinCnt++;
            scoreValue.text = coinCnt.ToString();
            Debug.Log("Collected Coin");
            Destroy(other.gameObject);
            GameManager.instance.SpawnRandomCoin();
        }
    }
</pre>
- H, Player
    - Ding Sound: ding-sound-effect_2



# Part 4 Add VR Player

## Add XR Plug-In Management

- Edit - Project Settings - XR Plugin Management; Install XR Plugin Management
- Wait
- XR Plugin Management
    - [X] OpenXR
- XR Plugin Management, OpenXR; + add Enabled Interaction Profiles
<pre style="background-color: #1a1a1a; color: #ffffff; padding:15px; margin:5px">
     Oculus Touch Controller Profile
     Meta Quest Touch Pro Controller Profile 
     Meta Quest Touch Plus Controller Profile
</pre>
- Project Validation; Fix All
- Wait
- Close

## Add XR Interaction Toolkit
- Package Manager
- Unity Registry
- Find XR Interaction Toolkit; Install
- Wait
- Samples, Starter Assets, [Import], Wait, Close (maybe not)
- this will open Project Settings, Project Validation, Fix All, Wait, Close

## Add VR Player

- rclick Projects, Assets, P, Import Package, Custom Package
<pre style="background-color: #1a1a1a; color: #ffffff; padding:15px; margin:5px">
C:\Users\steve\unity_projects\Prefab_Packages\VR_Basic.unitypackage
</pre>
- drag P, Assets, _VR Player onto H
- disable H, Player

## Add VR detection
- open GameManager script
- accessors for players
<pre style="background-color: #1a1a1a; color: #ffffff; padding:15px; margin:5px">
    [Header("Player options")]
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject vr_player;
</pre>
- modify Awake
<pre style="background-color: #1a1a1a; color: #ffffff; padding:15px; margin:5px">
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }

        if (CheckVR())
        {
            vr_player.SetActive(true);
            player.SetActive(false);
            Debug.Log("GameManager::Awake VR detected.");
        }
        else
        {
            vr_player.SetActive(false);
            player.SetActive(true);
            Debug.Log("GameManager::Awake VR Not detected.");
        }
    }
</pre>
- add method to check
<pre style="background-color: #1a1a1a; color: #ffffff; padding:15px; margin:5px">
    private bool CheckVR()
    {
        if (XRGeneralSettings.Instance == null
           || XRGeneralSettings.Instance.Manager.activeLoader == null)
        {
            return false;
        }
        return true;
    }
</pre>
- save, unity
- H, Player; active true
- H, VR Player; active true
- H, GameManager; drag VR Player and Player into corresponding script entries
- save, run in nonVR, game should be ok

## Clean up Bugs, Finish Migration

-The character is too short I would say it needs to be twice as high
    - H, VR Player; Scale: 1.75 1.75 1.75

- make VRPlayerController desc of PlayerController
    - bug/ff: parameter list needs clarification
    - drop in VR Main Camera
    - drag in Target Head
    - sound file
    - assign Score
    - add empty Update; 

- Audio is not working
    - H, VR Player, Camera Offset, Main Camera
        - disable Audio Listener
    - H, Player, Camera Offset, Main Camera
        - disable Audio Listener
    - open GameManager script
    - modify Awake
<pre style="background-color: #1a1a1a; color: #ffffff; padding:15px; margin:5px">
        if (CheckVR())
        {
...
            vr_player.transform.Find("Camera Offset").Find("Main Camera").GetComponent&ltAudioListener&gt().enabled = true;
...
        }
        else
        {
...
            player.transform.Find("Camera Offset").Find("Main Camera").GetComponent&ltAudioListener&gt().enabled = true;
...
        }
</pre>
    - Need to toggle between mono and stereo sound
    - H, VR Player; add comp: Audio Source 

- NPC head tracking is not working
    - PlayerController script
    - extract UpdateNPCHeadPosition() logic
<pre style="background-color: #1a1a1a; color: #ffffff; padding:15px; margin:5px">
    void Update()
    {
...
        UpdateNPCHeadPosition();
    }
    public void UpdateNPCHeadPosition()
    {
        headTarget.position = new Vector3(transform.position.x, 3.0f, transform.position.z);
    }
</pre>
    - VRPLayerCOntroller script
    - note: might be better to add an accessor for this, but this works
<pre style="background-color: #1a1a1a; color: #ffffff; padding:15px; margin:5px">
    private void Update()
    {
        UpdateNPCHeadPosition();
    }
</pre>


- Overlay UI not visible in VR
   - dupe UI Canvas to VR UI Canvas
       - change the Render Mode from Screen Space - Overlay to World Space.
       - Event Camera: drag in H, VR Player, Camera Offset, Main Camera
       - Width: 1920
       - Height: 1080
       - Scale 0.002 0.002 0.002
   - drag UI Canvas to be a child of H, VR Player, Camera Offset, Main Camera
       - note: adjust values after VR Testing, to your comfort, e.g.:
           - Position 0 0 1
           - Scale 0.0005
   - drag VR UI Canvas, Panel, Score into VR Player, Score Value

- Multiple EventSystem
    - Two EventSystems in VR UI
    - drag one to H, EventSystem
    - delete the other


- Teleportation is not working
    - note: need to assign a teleport area
    - H, Ground; add comp: Teleportation Area
        - Distance Calculation: Collider Volume
        - Colliders, \+, Ground
        





