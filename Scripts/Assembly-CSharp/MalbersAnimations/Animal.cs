using System.Collections;
using System.Collections.Generic;
using MalbersAnimations.Events;
using UnityEngine;
using UnityEngine.Events;

namespace MalbersAnimations
{
	public class Animal : MonoBehaviour, iMalbersInputs, IAnimatorListener, IMDamagable
	{
		public enum Ground
		{
			walk = 1,
			trot = 2,
			run = 3
		}

		private List<Collider> _col_;

		public static List<Animal> Animals;

		protected Animator anim;

		protected Transform _transform;

		protected Rigidbody _rigidbody;

		protected Renderer animalMesh;

		protected Vector3 movementAxis;

		protected bool speed1;

		protected bool speed2;

		protected bool speed3;

		protected bool movementReleased;

		protected bool jump;

		protected bool fly;

		protected bool shift;

		protected bool down;

		protected bool dodge;

		protected bool fall;

		protected bool fallback;

		protected bool isInWater;

		protected bool isInAir;

		protected bool swim;

		protected bool underwater;

		protected bool stun;

		protected bool action;

		protected bool stand;

		protected bool backray;

		protected bool frontray;

		protected float speed;

		protected float direction;

		protected float groundSpeed;

		protected float slope;

		protected float idfloat;

		protected float _Height;

		protected float CurrentAttackDelay;

		protected int idInt;

		protected int actionID;

		protected int tired;

		protected int loops;

		public int animalTypeID;

		public LayerMask GroundLayer;

		public Ground StartSpeed;

		public float height;

		public Speeds walkSpeed;

		public Speeds trotSpeed;

		public Speeds runSpeed;

		protected float CurrentAnimatorSpeed;

		protected Transform platform;

		protected Vector3 platform_Pos;

		protected float platform_formAngle;

		public float airRotation;

		public bool forwardJumpControl;

		public float smoothJumpForward;

		public float movementS1;

		public float movementS2;

		public float movementS3;

		public float maxAngleSlope;

		public bool SlowSlopes;

		public int GotoSleep;

		public float SnapToGround;

		public float FallRayDistance;

		public float FallRayMultiplier;

		public float TurnMultiplier;

		public float YAxisPositiveMultiplier;

		public float YAxisNegativeMultiplier;

		public float waterLine;

		public Speeds swimSpeed;

		internal int WaterLayer;

		public bool canSwim;

		private float waterlevel;

		public bool CanGoUnderWater;

		public float bank;

		public Speeds underWaterSpeed;

		private Quaternion DeltaRotation;

		public Speeds flySpeed;

		public bool StartFlying;

		public bool canFly;

		public bool land;

		protected float LastGroundSpeed;

		public bool LockUp;

		public float life;

		public float defense;

		public float damageDelay;

		public float damageInterrupt;

		public int TotalAttacks;

		public int activeAttack;

		public float attackStrength;

		public float attackDelay;

		public bool inmune;

		protected bool attack1;

		protected bool attack2;

		protected bool isAttacking;

		protected bool isTakingDamage;

		protected bool damaged;

		protected bool death;

		protected List<AttackTrigger> Attack_Triggers;

		public float animatorSpeed;

		public float upDownSmoothness;

		public bool debug;

		protected RaycastHit hit_Hip;

		protected RaycastHit hit_Chest;

		protected Vector3 fall_Point;

		protected Vector3 _hitDirection;

		protected Vector3 UpVector;

		protected float turnAmount;

		protected float forwardAmount;

		protected float scaleFactor;

		protected float maxHeight;

		protected Pivots[] pivots;

		protected Pivots pivot_Chest;

		protected Pivots pivot_Hip;

		protected Pivots pivot_Water;

		protected Vector3 surfaceNormal;

		private bool hasFly;

		private bool hasDodge;

		private bool hasAttack2;

		private bool hasUpDown;

		private bool hasUnderwater;

		private bool hasSwim;

		public UnityEvent OnJump;

		public UnityEvent OnAttack;

		public FloatEvent OnGetDamaged;

		public UnityEvent OnDeathE;

		public UnityEvent OnAction;

		public UnityEvent OnSwim;

		public BoolEvent OnFly;

		public UnityEvent OnUnderWater;

		[HideInInspector]
		public UnityEvent OnSyncAnimator;

		private float swimChanged;

		private AnimatorStateInfo currentAnimState;

		private AnimatorStateInfo nextAnimState;

		[HideInInspector]
		public bool EditorGeneral;

		[HideInInspector]
		public bool EditorGround;

		[HideInInspector]
		public bool EditorWater;

		[HideInInspector]
		public bool EditorAir;

		[HideInInspector]
		public bool EditorAdvanced;

		[HideInInspector]
		public bool EditorAirControl;

		[HideInInspector]
		public bool EditorAttributes;

		[HideInInspector]
		public bool EditorEvents;

		public Rigidbody _RigidBody => null;

		public float GroundSpeed
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float Speed
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float Slope => 0f;

		public bool MovementReleased
		{
			get
			{
				return false;
			}
			private set
			{
			}
		}

		public bool Swim
		{
			get
			{
				return false;
			}
			private set
			{
			}
		}

		public float Direction => 0f;

		public bool IsFalling => false;

		public bool IsRecovering => false;

		public int Loops
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int IDInt
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public float IDFloat
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public int Tired
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public bool IsInWater => false;

		public bool Speed1
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool Speed2
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool Speed3
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool Jump
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool Underwater
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool Shift
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool Down
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool Dodge
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool Damaged
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool Fly
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool Death
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool Attack1
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool Attack2
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool Stun
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool Action
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public int ActionID
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public bool IsInAir
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool Stand => false;

		public Vector3 HitDirection
		{
			get
			{
				return default(Vector3);
			}
			set
			{
			}
		}

		public float ScaleFactor => 0f;

		public Pivots Pivot_Hip => null;

		public Pivots Pivot_Chest => null;

		public AnimatorStateInfo CurrentAnimState => default(AnimatorStateInfo);

		public AnimatorStateInfo NextAnimState => default(AnimatorStateInfo);

		public Animator Anim => null;

		public Vector3 Pivot_fall => default(Vector3);

		public float Chest_Pivot_Multiplier => 0f;

		public Vector3 Chest_Pivot_Point => default(Vector3);

		public RigidbodyConstraints Still_Constraints => default(RigidbodyConstraints);

		public Vector3 MovementAxis
		{
			get
			{
				return default(Vector3);
			}
			set
			{
			}
		}

		public float MovementForward
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float MovementRight
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float MovementUp
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public Vector3 SurfaceNormal => default(Vector3);

		public virtual void OnAnimatorBehaviourMessage(string message, object value)
		{
		}

		public virtual void getDamaged(DamageValues DV)
		{
		}

		public virtual void GetDamaged(Vector3 Mycenter, Vector3 Theircenter, float Amount = 0f)
		{
		}

		private IEnumerator IsTakingDamageTime(float time)
		{
			return null;
		}

		public virtual void ResetSpeed()
		{
		}

		public void AttackTrigger(int triggerIndex)
		{
		}

		public virtual void SetAttack()
		{
		}

		public virtual void SetLoop(int cycles)
		{
		}

		public virtual void SetAttack(int ID)
		{
		}

		public virtual void SetAttack(bool value)
		{
		}

		public virtual void SetSecondaryAttack()
		{
		}

		private IEnumerator ToogleAttack2()
		{
			return null;
		}

		public virtual bool RealAnimatorState(string tag, int layerIndex = 0)
		{
			return false;
		}

		public virtual bool RealAnimatorState(int tag, int layerIndex = 0)
		{
			return false;
		}

		public void SetIntID(int value)
		{
		}

		public void SetFloatID(float value)
		{
		}

		protected void SetIntIDRandom(int range)
		{
		}

		public virtual bool IsJumping(float normalizedTime, bool half)
		{
			return false;
		}

		public virtual bool IsJumping()
		{
			return false;
		}

		public virtual void StillConstraints(bool active)
		{
		}

		public virtual void EnableColliders(bool active)
		{
		}

		public virtual void Gravity(bool value)
		{
		}

		public virtual void InAir(bool active)
		{
		}

		public virtual void SetJump()
		{
		}

		public virtual void SetAction(int ID)
		{
		}

		public virtual void SetAction(string actionName)
		{
		}

		public virtual void SetStun(float time)
		{
		}

		public virtual void DisableAnimal()
		{
		}

		public virtual void SetFly(bool value)
		{
		}

		public virtual void SetToGlide(float value)
		{
		}

		private IEnumerator GravityDrag(float value)
		{
			return null;
		}

		private IEnumerator ToggleJump()
		{
			return null;
		}

		private IEnumerator ToggleAction()
		{
			return null;
		}

		private IEnumerator ToggleStun(float time)
		{
			return null;
		}

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void PerformanceSettings()
		{
		}

		protected virtual void SetStart()
		{
		}

		public virtual void Start_Flying()
		{
		}

		protected void OptionalAnimatorParameters()
		{
		}

		internal IEnumerator C_Attacking(float time)
		{
			return null;
		}

		public virtual void LinkingAnimator()
		{
		}

		public virtual void Move(Vector3 move, bool active = true)
		{
		}

		protected virtual void AdditionalTurn(float time)
		{
		}

		protected virtual void AdditionalSpeed(float time)
		{
		}

		public virtual void YAxisMovement(float v)
		{
		}

		private void UpdatePlatformMovement()
		{
		}

		protected void RayCasting()
		{
		}

		protected virtual void FixPosition(float time)
		{
		}

		protected virtual void Falling()
		{
		}

		protected virtual void Swimming(float time)
		{
		}

		protected virtual bool IsFallingBackwards(float ammount = 0.5f)
		{
			return false;
		}

		protected void MovementSystem(float s1 = 1f, float s2 = 2f, float s3 = 3f)
		{
		}

		private void FixedUpdate()
		{
		}

		private void Update()
		{
		}

		private void LateUpdate()
		{
		}
	}
}
