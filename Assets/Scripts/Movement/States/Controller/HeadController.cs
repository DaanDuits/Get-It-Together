using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Ignite.Movement.States.Controller
{
    [RequireComponent(typeof(CharacterController))]
    public class HeadController : MonoBehaviour, ILimbController, IPossessable
    {
        [SerializeField] private float radius;
        [SerializeField] private float rollSpeed;
        [SerializeField] private float panAmount = 10f;
        [SerializeField] private Vector2 panStart = new Vector2(0.3f, 0.3f);
        [SerializeField] private new Camera camera;
        [SerializeField] private LimbType type;
        [SerializeField] private AudioSource rollSound;

        private float _panMax = 0.5f;
        private CharacterController _controller;

        private HeadIdleState _idleState;
        private HeadRollState _rollState;

        private Vector3 _appliedMovement;

        private Vector2 _mousePos, _mouseInput;
        private bool _isActive;
        private bool _isPanLocked;

        public LimbMovementState CurrentState 
        { get; set; }
        public LimbType Type
        { get => type; }
        public ILimbController Controller
        { get => this; }

        public float Radius
        { get => radius; }
        public float RollSpeed
        { get => rollSpeed; }
        public Vector2 PanStart
        { get => panStart; }
        public AudioSource RollSound
        { get => rollSound; }
        public float AppliedMovementX
        {
            get => _appliedMovement.x;
            set => _appliedMovement.x = value;
        }
        public float AppliedMovementZ
        {
            get => _appliedMovement.z;
            set => _appliedMovement.z = value;
        }
        public Vector3 AppliedMovement
        { 
            get => _appliedMovement;
            set => _appliedMovement = value; 
        }
        public Vector2 MoveInput
        { get; private set; }
        public Vector2 MouseInput
        {
            get
            {
                _mouseInput = camera.ScreenToViewportPoint(_mousePos);
                _mouseInput -= new Vector2(_panMax, _panMax);
                return _mouseInput;
            } 
        }
        public Vector3 Position
        { get => transform.position; }
        public Quaternion Rotation
        { 
            get => transform.rotation; 
            set => transform.rotation = value; 
        }

        public Vector3 CameraPosition
        { get; set; }
        public Quaternion CameraRotation
        { get; set; }
        public Quaternion PanRotation
        { get; set; }

        public HeadIdleState IdleState
        { get => _idleState; }
        public HeadRollState RollState
        { get => _rollState; }

        private void Awake()
        {
            if (camera == null)
                camera = Camera.main;

            CameraPosition = transform.position + transform.forward * radius;
            CameraRotation = transform.rotation;
            _idleState = new HeadIdleState(this);
            _rollState = new HeadRollState(this);

            CurrentState = _idleState;

            _controller = GetComponent<CharacterController>();
        }

        private void Update()
        {
            PanRotation = Quaternion.Euler(-PanAngle(MouseInput.y, PanStart.x), PanAngle(MouseInput.x, PanStart.y), 0f);
            _mousePos = GameManager.Instance.InputMap.Player.MousePos.ReadValue<Vector2>();

            if (_isActive && _isPanLocked)
                return;

            camera.transform.rotation = CameraRotation * PanRotation;
        }

        public void EnterLimb()
        {
            _isActive = true;
        }
        public void UpdateLimb()
        {
            CurrentState.UpdateState();

            _controller.Move(_appliedMovement * Time.deltaTime);

            camera.transform.position = CameraPosition;
            
            if (!_isPanLocked)
                camera.transform.rotation = CameraRotation * PanRotation;

            MoveInput = GameManager.Instance.InputMap.Player.Move.ReadValue<Vector2>();
        }
        public void ExitLimb()
        {
            CurrentState.ExitState();
            _isActive = false;
        }

        public float PanAngle(float mousePos, float panExtend)
        {
            if (mousePos >= panExtend)
            {
                float t = (mousePos - panExtend) / (panExtend - _panMax);
                return Mathf.Lerp(0f, panAmount, -t);;
            }
            if (mousePos <= -panExtend)
            {
                float t = (mousePos - -panExtend) / (-panExtend - -_panMax);
                return Mathf.Lerp(0f, -panAmount, -t);
            }

            return 0f;
        }

        public void Destroy()
        {
            ExitLimb();
            Destroy(gameObject);
        }

        public void LockPan(bool locked)
        {
            _isPanLocked = locked;
        }
    }
}
